using System.Collections.Generic;
using UnityEngine;

// Regras da luta, sem nada de tela. A cena chama Atacar, UsarItem, Trocar e EscolherSubstituto.
//
// Como funciona uma rodada:
// - o personagem ativo mais rapido age primeiro, depois o outro
// - cada jogador ataca, usa um item ou troca de personagem (item e troca gastam a vez)
// - quem e atacado responde na janela de tempo: errou, desvio ou contra-ataque (GDD 5.5).
//   A tela mede o clique (ver Reacoes) e passa o resultado para Atacar.
// - no fim da rodada os efeitos (Chamas, Afogamento, Veneno) tiram vida de todos, ate no banco
// - se um personagem cai, o dono escolhe quem entra (de graca) e, se ele ainda
//   nao tinha agido, perde a vez naquela rodada
// - com arena ligada, ela e sorteada no inicio e muda a cada 3 rodadas (GDD 5.7)
public class Batalha
{
    public const int STAMINA_AO_CAUSAR_DANO = 20;
    public const int STAMINA_AO_SOFRER_DANO = 15;
    public const int STAMINA_AO_REAGIR = 25; // desvio ou contra-ataque (GDD 5.4)

    public Equipe[] Equipes = new Equipe[2];
    public int JogadorDaVez { get; private set; }
    public int Rodada { get; private set; }
    public int Vencedor { get; private set; }

    // os dois perderam o ultimo personagem no mesmo fim de rodada (so acontece pelos efeitos)
    public bool Empate { get; private set; }

    // null quando a batalha foi criada sem arena (os testes antigos usam assim)
    public Arena? ArenaAtual { get; private set; }
    public int RodadasParaMudarArena { get; private set; }
    // a arena mudou no comeco desta rodada (para a tela avisar)
    public bool ArenaMudouNestaRodada { get; private set; }

    // mensagens da luta, para mostrar na tela
    public List<string> Registro = new List<string>();

    // o ultimo golpe (dano, reacao, efeito, se derrubou alguem)
    public ResultadoAtaque UltimoAtaque { get; private set; }

    // o ultimo item usado (quem usou, qual, quanto curou)
    public ResultadoItem UltimoItem { get; private set; }

    // dano dos efeitos no ultimo fim de rodada. FinsDeRodada conta quantos ja houve,
    // para a tela saber quando tem coisa nova para mostrar.
    public List<DanoDeEfeito> EfeitosDaRodada { get; private set; }
    public int FinsDeRodada { get; private set; }

    bool[] jaAgiu = new bool[2];
    bool rodadaEncerrada; // os dois agiram, falta so escolher substituto
    readonly System.Random sorteio;

    public bool Terminou
    {
        get { return Vencedor != -1 || Empate; }
    }

    // sem arena, com sorteio qualquer
    public Batalha(Equipe jogador1, Equipe jogador2) : this(jogador1, jogador2, new System.Random(), false)
    {
    }

    // sorteio: desempate de velocidade, arena e chance da tecnica do Mago (os testes passam um com semente)
    public Batalha(Equipe jogador1, Equipe jogador2, System.Random sorteio, bool comArena)
    {
        Equipes[0] = jogador1;
        Equipes[1] = jogador2;
        Vencedor = -1;
        this.sorteio = sorteio ?? new System.Random();
        EfeitosDaRodada = new List<DanoDeEfeito>();

        if (comArena)
        {
            ArenaAtual = Arenas.TODAS[this.sorteio.Next(Arenas.TODAS.Length)];
            RodadasParaMudarArena = Arenas.INTERVALO;
            Registro.Add("A luta começa no " + Arenas.Nome(ArenaAtual.Value) + ".");
        }
        ComecarRodada();
    }

    public bool PrecisaDeSubstituto(int jogador)
    {
        return !Terminou && !Equipes[jogador].Ativo.EstaVivo;
    }

    // enquanto alguem precisa escolher substituto, ninguem ataca
    public bool AguardandoSubstituto()
    {
        return PrecisaDeSubstituto(0) || PrecisaDeSubstituto(1);
    }

    public bool PodeAgir()
    {
        return !Terminou && !AguardandoSubstituto();
    }

    // a tela pergunta antes de abrir a janela de reacao
    public bool PodeAtacar(TipoGolpe golpe)
    {
        if (!PodeAgir())
            return false;
        return golpe != TipoGolpe.Especial || Equipes[JogadorDaVez].EspecialDisponivel;
    }

    // janela de reacao do defensor contra este golpe (a tela usa para desenhar a barra)
    public JanelaReacao JanelaDoDefensor(TipoGolpe golpe)
    {
        Lutador atacante = Equipes[JogadorDaVez].Ativo;
        Lutador defensor = Equipes[Outro(JogadorDaVez)].Ativo;
        return Reacoes.Janela(defensor, atacante, golpe);
    }

    // reacao: como o defensor respondeu na janela de tempo. Sem janela (testes antigos), levou o golpe.
    public bool Atacar(TipoGolpe golpe, Reacao reacao = Reacao.Errou)
    {
        if (!PodeAtacar(golpe))
            return false;

        int jogador = JogadorDaVez;
        int outro = Outro(jogador);
        Equipe atacante = Equipes[jogador];
        Equipe defensor = Equipes[outro];
        Lutador quemAtaca = atacante.Ativo;
        Lutador alvo = defensor.Ativo;

        // o especial nao pode ser contra-atacado, so desviado
        if (golpe == TipoGolpe.Especial && reacao == Reacao.ContraAtaque)
            reacao = Reacao.Desvio;

        ResultadoAtaque resultado = new ResultadoAtaque { Atacante = jogador, Golpe = golpe, Reacao = reacao };
        Registro.Add(quemAtaca.Dados.nome + " usou " + quemAtaca.Dados.NomeDoGolpe(golpe) + ".");

        // usar o especial esvazia a barra, acertando ou nao
        if (golpe == TipoGolpe.Especial)
            atacante.ZerarStamina();

        // tecnica de Guerreiro e de Tanque: reforco proprio, mesmo se o golpe nao acertar
        if (golpe == TipoGolpe.Tecnica && (quemAtaca.Dados.classe == Classe.Guerreiro || quemAtaca.Dados.classe == Classe.Tanque))
        {
            bool deAtaque = quemAtaca.Dados.classe == Classe.Guerreiro;
            quemAtaca.TomarReforco(deAtaque, Rodada + Efeitos.RODADAS - 1);
            resultado.Reforcou = true;
            resultado.ReforcoDeAtaque = deAtaque;
            Registro.Add(quemAtaca.Dados.nome + (deAtaque ? " ficou mais forte." : " reforçou a guarda."));
        }

        if (reacao == Reacao.Errou)
            Acertar(quemAtaca, alvo, atacante, defensor, golpe, ref resultado);
        else
            Reagir(quemAtaca, alvo, atacante, defensor, reacao, ref resultado);

        UltimoAtaque = resultado;

        if (!alvo.EstaVivo)
        {
            Registro.Add(alvo.Dados.nome + " foi derrotado!");
            if (!defensor.TemAlguemVivo())
            {
                DeclararVencedor(jogador);
                return true;
            }
            // quem caiu perde a vez nesta rodada
            jaAgiu[outro] = true;
        }

        if (!quemAtaca.EstaVivo)
        {
            Registro.Add(quemAtaca.Dados.nome + " foi derrotado no contra-ataque!");
            if (!atacante.TemAlguemVivo())
            {
                DeclararVencedor(outro);
                return true;
            }
        }

        FimDaAcao();
        return true;
    }

    void Acertar(Lutador quemAtaca, Lutador alvo, Equipe atacante, Equipe defensor, TipoGolpe golpe, ref ResultadoAtaque resultado)
    {
        int dano = CalculadoraDano.Calcular(quemAtaca, alvo, golpe, Rodada, ArenaAtual);
        int saldo = Efetividade.Saldo(quemAtaca.Dados, alvo.Dados);
        alvo.ReceberDano(dano);

        string aviso = Efetividade.Rotulo(saldo);
        Registro.Add(alvo.Dados.nome + " levou " + dano + " de dano." + (aviso != null ? " " + aviso : ""));

        resultado.Dano = dano;
        resultado.Saldo = saldo;
        resultado.Derrotou = !alvo.EstaVivo;

        if (golpe != TipoGolpe.Especial)
            atacante.GanharStamina(STAMINA_AO_CAUSAR_DANO);
        defensor.GanharStamina(STAMINA_AO_SOFRER_DANO);

        // efeito do elemento: sempre no especial, metade das vezes na tecnica do Mago
        bool aplica = golpe == TipoGolpe.Especial
            || (golpe == TipoGolpe.Tecnica && quemAtaca.Dados.classe == Classe.Mago
                && sorteio.NextDouble() < Efeitos.CHANCE_TECNICA_MAGO);
        if (aplica && alvo.EstaVivo)
        {
            TipoEfeito tipo = Efeitos.DoElemento(quemAtaca.Dados.elemento);
            alvo.AplicarEfeito(tipo, Efeitos.DanoPorRodada(quemAtaca));
            resultado.AplicouEfeito = true;
            resultado.Efeito = tipo;
            Registro.Add(alvo.Dados.nome + " ficou com " + Efeitos.Nome(tipo) + ".");
        }
    }

    void Reagir(Lutador quemAtaca, Lutador alvo, Equipe atacante, Equipe defensor, Reacao reacao, ref ResultadoAtaque resultado)
    {
        defensor.GanharStamina(STAMINA_AO_REAGIR);

        if (reacao == Reacao.Desvio)
        {
            bool bloqueio = alvo.Dados.classe == Classe.Tanque;
            Registro.Add(alvo.Dados.nome + (bloqueio ? " bloqueou o golpe!" : " desviou do golpe!"));
            return;
        }

        // contra-ataque: devolve com o golpe basico, que nao pode ser respondido
        int dano = CalculadoraDano.Calcular(alvo, quemAtaca, TipoGolpe.Basico, Rodada, ArenaAtual);
        quemAtaca.ReceberDano(dano);
        atacante.GanharStamina(STAMINA_AO_SOFRER_DANO);

        resultado.DanoContra = dano;
        resultado.SaldoContra = Efetividade.Saldo(alvo.Dados, quemAtaca.Dados);
        resultado.ContraDerrotou = !quemAtaca.EstaVivo;
        Registro.Add(alvo.Dados.nome + " contra-atacou com " + alvo.Dados.NomeDoGolpe(TipoGolpe.Basico)
            + " e causou " + dano + " de dano.");
    }

    // pode usar o item agora? (Kit Medico nao serve com a vida cheia, Remedio so com efeito negativo)
    public bool PodeUsarItem(TipoItem tipo)
    {
        if (!PodeAgir() || !Itens.Disponivel(tipo))
            return false;

        Equipe equipe = Equipes[JogadorDaVez];
        if (!equipe.Mochila.Tem(tipo))
            return false;
        if (tipo == TipoItem.KitMedico)
            return !equipe.Ativo.VidaCheia;
        if (tipo == TipoItem.Remedio)
            return equipe.Ativo.TemEfeitoNegativo;
        return true;
    }

    // usar um item gasta a vez e nao carrega a stamina
    public bool UsarItem(TipoItem tipo)
    {
        if (!PodeUsarItem(tipo))
            return false;

        Equipe equipe = Equipes[JogadorDaVez];
        Lutador ativo = equipe.Ativo;
        equipe.Mochila.Tirar(tipo);

        int cura = 0;
        int removidos = 0;
        if (tipo == TipoItem.KitMedico)
        {
            cura = ativo.Curar(Mathf.RoundToInt(ativo.VidaMaxima * Itens.CURA_KIT_MEDICO));
            Registro.Add(ativo.Dados.nome + " usou " + Itens.Nome(tipo) + " e recuperou " + cura + " de vida.");
        }
        else if (tipo == TipoItem.Remedio)
        {
            removidos = ativo.RemoverEfeitos();
            Registro.Add(ativo.Dados.nome + " usou " + Itens.Nome(tipo) + " e se livrou dos efeitos.");
        }
        else
        {
            // vale nesta rodada e nas 3 seguintes
            ativo.TomarPocao(tipo, Rodada + Itens.RODADAS_POCAO);
            Registro.Add(ativo.Dados.nome + " tomou " + Itens.Nome(tipo) + ".");
        }

        UltimoItem = new ResultadoItem { Jogador = JogadorDaVez, Tipo = tipo, Cura = cura, Removidos = removidos };

        FimDaAcao();
        return true;
    }

    public bool Trocar(int indice)
    {
        if (!PodeAgir())
            return false;

        Equipe equipe = Equipes[JogadorDaVez];
        if (!equipe.PodeTrocarPara(indice))
            return false;

        string saiu = equipe.Ativo.Dados.nome;
        equipe.TrocarAtivo(indice);
        Registro.Add(saiu + " saiu e " + equipe.Ativo.Dados.nome + " entrou.");

        FimDaAcao();
        return true;
    }

    public bool EscolherSubstituto(int jogador, int indice)
    {
        if (!PrecisaDeSubstituto(jogador))
            return false;

        Equipe equipe = Equipes[jogador];
        if (!equipe.PodeTrocarPara(indice))
            return false;

        equipe.TrocarAtivo(indice);
        Registro.Add(equipe.Ativo.Dados.nome + " entrou na arena.");

        // se a rodada ja tinha acabado, so faltava o substituto. Se nao (o atacante caiu no
        // contra-ataque antes do outro agir), a rodada continua com a vez do outro.
        if (!AguardandoSubstituto() && rodadaEncerrada)
            ComecarRodada();
        return true;
    }

    void FimDaAcao()
    {
        jaAgiu[JogadorDaVez] = true;

        if (jaAgiu[0] && jaAgiu[1])
            FimDaRodada();
        else
            JogadorDaVez = Outro(JogadorDaVez);
    }

    void FimDaRodada()
    {
        AplicarEfeitos();
        if (Terminou)
            return;

        rodadaEncerrada = true;
        // se alguem caiu, a proxima rodada so comeca depois da escolha do substituto
        if (!AguardandoSubstituto())
            ComecarRodada();
    }

    // efeitos de todos os personagens vivos, dos dois lados, inclusive no banco
    void AplicarEfeitos()
    {
        List<DanoDeEfeito> danos = new List<DanoDeEfeito>();
        for (int j = 0; j < 2; j++)
        {
            List<Lutador> lutadores = Equipes[j].Lutadores;
            for (int i = 0; i < lutadores.Count; i++)
            {
                Lutador l = lutadores[i];
                if (!l.EstaVivo || !l.TemEfeitoNegativo)
                    continue;

                foreach (EfeitoAtivo e in l.PassarRodadaDosEfeitos())
                {
                    danos.Add(new DanoDeEfeito { Jogador = j, Indice = i, Tipo = e.Tipo, Dano = e.DanoPorRodada, Derrotou = !l.EstaVivo });
                    Registro.Add(l.Dados.nome + " sofreu " + e.DanoPorRodada + " de " + Efeitos.Nome(e.Tipo) + ".");
                }
                if (!l.EstaVivo)
                    Registro.Add(l.Dados.nome + " foi derrotado!");
            }
        }

        EfeitosDaRodada = danos;
        FinsDeRodada++;

        bool perdeu0 = !Equipes[0].TemAlguemVivo();
        bool perdeu1 = !Equipes[1].TemAlguemVivo();
        if (perdeu0 && perdeu1)
        {
            Empate = true;
            Registro.Add("Empate!");
        }
        else if (perdeu0)
            DeclararVencedor(1);
        else if (perdeu1)
            DeclararVencedor(0);
    }

    void DeclararVencedor(int jogador)
    {
        Vencedor = jogador;
        Registro.Add("Jogador " + (jogador + 1) + " venceu!");
    }

    void ComecarRodada()
    {
        Rodada++;
        jaAgiu[0] = false;
        jaAgiu[1] = false;
        rodadaEncerrada = false;
        ArenaMudouNestaRodada = false;

        // a arena muda a cada 3 rodadas: nas rodadas 4, 7, 10...
        if (ArenaAtual.HasValue && Rodada > 1)
        {
            RodadasParaMudarArena--;
            if (RodadasParaMudarArena <= 0)
            {
                ArenaAtual = Arenas.SortearOutra(ArenaAtual.Value, sorteio);
                RodadasParaMudarArena = Arenas.INTERVALO;
                ArenaMudouNestaRodada = true;
                Registro.Add("A arena virou " + Arenas.Nome(ArenaAtual.Value) + "! " + Arenas.Descricao(ArenaAtual.Value));
            }
        }

        JogadorDaVez = QuemComeca();
    }

    int QuemComeca()
    {
        int vel1 = Equipes[0].Ativo.Atributos.velocidade;
        int vel2 = Equipes[1].Ativo.Atributos.velocidade;

        if (vel1 > vel2) return 0;
        if (vel2 > vel1) return 1;
        return sorteio.Next(2); // empate: sorteia
    }

    int Outro(int jogador)
    {
        return 1 - jogador;
    }
}
