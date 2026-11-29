using System.Collections.Generic;

// Um personagem durante a batalha. Os dados fixos (nome, golpes, sprites) ficam no
// DadosPersonagem; os atributos ja vem com as evolucoes do perfil aplicadas.
public class Lutador
{
    public DadosPersonagem Dados { get; private set; }
    public Atributos Atributos { get; private set; }
    public int VidaAtual { get; private set; }

    // ultima rodada em que cada pocao ainda vale (0 = sem pocao).
    // O bonus fica no personagem, mesmo no banco, e as rodadas contam do mesmo jeito.
    public int PocaoAtaqueAte { get; private set; }
    public int PocaoDefesaAte { get; private set; }

    // reforco da tecnica (Guerreiro: ataque, Tanque: defesa), contado em rodadas como as pocoes
    public int ReforcoAtaqueAte { get; private set; }
    public int ReforcoDefesaAte { get; private set; }

    // Chamas, Afogamento e Veneno ativos (no maximo um de cada)
    readonly List<EfeitoAtivo> efeitos = new List<EfeitoAtivo>();

    public IReadOnlyList<EfeitoAtivo> EfeitosAtivos
    {
        get { return efeitos; }
    }

    public bool TemEfeitoNegativo
    {
        get { return efeitos.Count > 0; }
    }

    public int VidaMaxima
    {
        get { return Atributos.vida; }
    }

    public bool EstaVivo
    {
        get { return VidaAtual > 0; }
    }

    public bool VidaCheia
    {
        get { return VidaAtual >= VidaMaxima; }
    }

    public Lutador(DadosPersonagem dados) : this(dados, Atributos.Base(dados))
    {
    }

    public Lutador(DadosPersonagem dados, Atributos atributos)
    {
        Dados = dados;
        Atributos = atributos;
        VidaAtual = atributos.vida;
    }

    public void ReceberDano(int dano)
    {
        VidaAtual -= dano;
        if (VidaAtual <= 0)
        {
            VidaAtual = 0;
            efeitos.Clear(); // quem cai perde os efeitos
        }
    }

    // devolve quanto curou de verdade (nao passa da vida maxima nem revive)
    public int Curar(int quantidade)
    {
        if (!EstaVivo || quantidade <= 0)
            return 0;
        int antes = VidaAtual;
        VidaAtual += quantidade;
        if (VidaAtual > VidaMaxima)
            VidaAtual = VidaMaxima;
        return VidaAtual - antes;
    }

    // usar de novo so renova a duracao, nao acumula
    public void TomarPocao(TipoItem pocao, int ateRodada)
    {
        if (pocao == TipoItem.PocaoAtaque)
            PocaoAtaqueAte = ateRodada;
        else if (pocao == TipoItem.PocaoDefesa)
            PocaoDefesaAte = ateRodada;
    }

    public bool TemPocaoAtaque(int rodada)
    {
        return rodada <= PocaoAtaqueAte;
    }

    public bool TemPocaoDefesa(int rodada)
    {
        return rodada <= PocaoDefesaAte;
    }

    // rodadas em que a pocao ainda vale, contando a atual, para mostrar na tela
    // (0 = sem pocao). Na rodada do uso mostra 3, como as 3 rodadas que ela cobre.
    public int RodadasRestantes(TipoItem pocao, int rodada)
    {
        int ate = pocao == TipoItem.PocaoAtaque ? PocaoAtaqueAte : PocaoDefesaAte;
        if (ate < rodada)
            return 0;
        return System.Math.Min(Itens.RODADAS_POCAO, ate - rodada + 1);
    }

    // reforco da tecnica: tambem renova sem acumular
    public void TomarReforco(bool ataque, int ateRodada)
    {
        if (ataque)
            ReforcoAtaqueAte = ateRodada;
        else
            ReforcoDefesaAte = ateRodada;
    }

    public bool TemReforcoAtaque(int rodada)
    {
        return rodada <= ReforcoAtaqueAte;
    }

    public bool TemReforcoDefesa(int rodada)
    {
        return rodada <= ReforcoDefesaAte;
    }

    public int RodadasDeReforco(bool ataque, int rodada)
    {
        int ate = ataque ? ReforcoAtaqueAte : ReforcoDefesaAte;
        if (ate < rodada)
            return 0;
        return System.Math.Min(Efeitos.RODADAS, ate - rodada + 1);
    }

    // aplicar o mesmo efeito de novo renova a duracao e fica com o dano novo
    public void AplicarEfeito(TipoEfeito tipo, int danoPorRodada)
    {
        if (!EstaVivo)
            return;
        RemoverEfeito(tipo);
        efeitos.Add(new EfeitoAtivo { Tipo = tipo, DanoPorRodada = danoPorRodada, RodadasRestantes = Efeitos.RODADAS });
    }

    public bool TemEfeito(TipoEfeito tipo)
    {
        foreach (EfeitoAtivo e in efeitos)
        {
            if (e.Tipo == tipo)
                return true;
        }
        return false;
    }

    // Remedio: tira todos e devolve quantos tirou
    public int RemoverEfeitos()
    {
        int quantos = efeitos.Count;
        efeitos.Clear();
        return quantos;
    }

    void RemoverEfeito(TipoEfeito tipo)
    {
        for (int i = efeitos.Count - 1; i >= 0; i--)
        {
            if (efeitos[i].Tipo == tipo)
                efeitos.RemoveAt(i);
        }
    }

    // Fim de rodada: cada efeito tira vida e conta uma rodada. Devolve o dano de cada um, na ordem.
    public List<EfeitoAtivo> PassarRodadaDosEfeitos()
    {
        List<EfeitoAtivo> aplicados = new List<EfeitoAtivo>();
        List<EfeitoAtivo> antes = new List<EfeitoAtivo>(efeitos);
        efeitos.Clear();

        foreach (EfeitoAtivo e in antes)
        {
            if (!EstaVivo)
                break;
            int dano = System.Math.Min(e.DanoPorRodada, VidaAtual);
            VidaAtual -= dano;
            aplicados.Add(new EfeitoAtivo { Tipo = e.Tipo, DanoPorRodada = dano, RodadasRestantes = e.RodadasRestantes - 1 });
            if (e.RodadasRestantes > 1)
                efeitos.Add(new EfeitoAtivo { Tipo = e.Tipo, DanoPorRodada = e.DanoPorRodada, RodadasRestantes = e.RodadasRestantes - 1 });
        }

        if (!EstaVivo)
            efeitos.Clear();
        return aplicados;
    }
}
