using NUnit.Framework;

public class ReacaoTestes
{
    Batalha batalha;

    // Jogador 1: Guerreiro de Agua (vel 90) age primeiro. Jogador 2: Guerreiro de Fogo (vel 77).
    [SetUp]
    public void Preparar()
    {
        Equipe jogador1 = new Equipe(Personagens.GuerreiroAgua(), Personagens.MagoFogo(), Personagens.TanquePlanta());
        Equipe jogador2 = new Equipe(Personagens.GuerreiroFogo(), Personagens.MagoAgua(), Personagens.TanqueFogo());
        batalha = new Batalha(jogador1, jogador2);
    }

    [Test]
    public void DesvioNaoTiraVidaEDaStaminaAoDefensor()
    {
        batalha.Atacar(TipoGolpe.Basico, Reacao.Desvio);

        Assert.AreEqual(620, batalha.Equipes[1].Ativo.VidaAtual);
        Assert.AreEqual(Batalha.STAMINA_AO_REAGIR, batalha.Equipes[1].Stamina);
        Assert.AreEqual(0, batalha.Equipes[0].Stamina);
        Assert.AreEqual(Reacao.Desvio, batalha.UltimoAtaque.Reacao);
        Assert.AreEqual(0, batalha.UltimoAtaque.Dano);
        Assert.AreEqual(1, batalha.JogadorDaVez); // gasta a vez de quem atacou
    }

    [Test]
    public void ContraAtaqueDevolveComOGolpeBasicoDoDefensor()
    {
        Lutador atacante = batalha.Equipes[0].Ativo;
        Lutador defensor = batalha.Equipes[1].Ativo;
        int esperado = CalculadoraDano.Calcular(defensor, atacante, TipoGolpe.Basico, batalha.Rodada);

        batalha.Atacar(TipoGolpe.Basico, Reacao.ContraAtaque);

        Assert.AreEqual(620, defensor.VidaAtual);
        Assert.AreEqual(620 - esperado, atacante.VidaAtual);
        Assert.AreEqual(esperado, batalha.UltimoAtaque.DanoContra);
        Assert.AreEqual(Batalha.STAMINA_AO_REAGIR, batalha.Equipes[1].Stamina);
        Assert.AreEqual(Batalha.STAMINA_AO_SOFRER_DANO, batalha.Equipes[0].Stamina);
    }

    [Test]
    public void EspecialNaoPodeSerContraAtacado()
    {
        batalha.Equipes[0].GanharStamina(Equipe.STAMINA_MAXIMA);
        Lutador atacante = batalha.Equipes[0].Ativo;

        batalha.Atacar(TipoGolpe.Especial, Reacao.ContraAtaque);

        Assert.AreEqual(Reacao.Desvio, batalha.UltimoAtaque.Reacao);
        Assert.AreEqual(620, atacante.VidaAtual);
        Assert.AreEqual(620, batalha.Equipes[1].Ativo.VidaAtual);
        Assert.AreEqual(0, batalha.Equipes[0].Stamina); // a barra se gasta mesmo assim
    }

    [Test]
    public void AtacanteDerrubadoNoContraAtaqueEscolheSubstitutoEOOutroAindaJoga()
    {
        Lutador atacante = batalha.Equipes[0].Ativo;
        atacante.ReceberDano(atacante.VidaAtual - 1);

        batalha.Atacar(TipoGolpe.Basico, Reacao.ContraAtaque);

        Assert.IsTrue(batalha.UltimoAtaque.ContraDerrotou);
        Assert.IsTrue(batalha.PrecisaDeSubstituto(0));
        Assert.IsTrue(batalha.EscolherSubstituto(0, 1));

        // o Jogador 2 ainda nao agiu nesta rodada
        Assert.AreEqual(1, batalha.Rodada);
        Assert.AreEqual(1, batalha.JogadorDaVez);
        Assert.IsTrue(batalha.PodeAgir());
    }

    [Test]
    public void ContraAtaqueNoUltimoPersonagemDaAVitoriaAoDefensor()
    {
        foreach (Lutador l in batalha.Equipes[0].Lutadores)
            l.ReceberDano(l.VidaAtual - 1);
        batalha.Equipes[0].Lutadores[1].ReceberDano(1);
        batalha.Equipes[0].Lutadores[2].ReceberDano(1);

        batalha.Atacar(TipoGolpe.Basico, Reacao.ContraAtaque);

        Assert.IsTrue(batalha.Terminou);
        Assert.AreEqual(1, batalha.Vencedor);
    }

    [Test]
    public void PodeAtacarConfereABarraDoEspecial()
    {
        Assert.IsTrue(batalha.PodeAtacar(TipoGolpe.Basico));
        Assert.IsFalse(batalha.PodeAtacar(TipoGolpe.Especial));

        batalha.Equipes[0].GanharStamina(Equipe.STAMINA_MAXIMA);
        Assert.IsTrue(batalha.PodeAtacar(TipoGolpe.Especial));
    }

    [Test]
    public void AvaliarSeparaContraAtaqueDesvioEErro()
    {
        JanelaReacao janela = new JanelaReacao { Travessia = 1f, Bom = 0.08f, Perfeito = 0.03f };

        Assert.AreEqual(Reacao.ContraAtaque, Reacoes.Avaliar(0.01f, janela));
        Assert.AreEqual(Reacao.ContraAtaque, Reacoes.Avaliar(-0.03f, janela));
        Assert.AreEqual(Reacao.Desvio, Reacoes.Avaliar(-0.05f, janela));
        Assert.AreEqual(Reacao.Errou, Reacoes.Avaliar(0.2f, janela));
        Assert.AreEqual(Reacao.Errou, Reacoes.Avaliar(float.PositiveInfinity, janela));
    }

    [Test]
    public void JanelaDoEspecialEMenorESemContraAtaque()
    {
        Lutador defensor = new Lutador(Personagens.GuerreiroFogo());
        Lutador atacante = new Lutador(Personagens.MagoAgua());

        JanelaReacao normal = Reacoes.Janela(defensor, atacante, TipoGolpe.Basico);
        JanelaReacao especial = Reacoes.Janela(defensor, atacante, TipoGolpe.Especial);

        Assert.Less(especial.Bom, normal.Bom);
        Assert.Less(especial.Travessia, normal.Travessia);
        Assert.AreEqual(0f, especial.Perfeito);
        Assert.AreEqual(Reacao.Desvio, Reacoes.Avaliar(0f, especial));
    }

    [Test]
    public void VelocidadeMexePoucoNaJanelaEOTanqueTemGuarda()
    {
        Lutador rapido = new Lutador(Personagens.GuerreiroAgua()); // vel 90
        Lutador lento = new Lutador(Personagens.TanquePlanta());   // vel 23
        Lutador mago = new Lutador(Personagens.MagoAgua());        // vel 65

        // 1 + 67/200 passaria de 1,2: fica no teto
        Assert.AreEqual(Reacoes.MULTIPLICADOR_MAXIMO, Reacoes.Multiplicador(rapido, lento), 0.0001f);
        // o mago lento contra o rapido fica no piso
        Assert.AreEqual(Reacoes.MULTIPLICADOR_MINIMO, Reacoes.Multiplicador(new Lutador(Personagens.MagoFogo()), rapido), 0.0001f);
        // o Tanque lento ainda tem 0,85 x 1,3 por causa da guarda
        Assert.AreEqual(Reacoes.MULTIPLICADOR_MINIMO * Reacoes.GUARDA_DO_TANQUE, Reacoes.Multiplicador(lento, rapido), 0.0001f);
        // velocidades proximas: perto de 1
        Assert.AreEqual(1f + 25f / 200f, Reacoes.Multiplicador(rapido, mago), 0.0001f);
    }

    [Test]
    public void TanqueQueDesviaApareceComoBloqueioNoRegistro()
    {
        Equipe j1 = new Equipe(Personagens.GuerreiroAgua(), Personagens.MagoFogo(), Personagens.MagoAgua());
        Equipe j2 = new Equipe(Personagens.TanqueFogo(), Personagens.MagoAgua(), Personagens.GuerreiroFogo());
        Batalha b = new Batalha(j1, j2);

        b.Atacar(TipoGolpe.Basico, Reacao.Desvio);

        StringAssert.EndsWith("bloqueou o golpe!", b.Registro[b.Registro.Count - 1]);
    }
}
