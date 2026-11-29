using NUnit.Framework;

public class EfeitosTestes
{
    // Jogador 1: Guerreiro de Agua (vel 90) age primeiro. Jogador 2: Guerreiro de Fogo (vel 77).
    static Batalha CriarBatalha(Mochila mochila1 = null)
    {
        Equipe j1 = new Equipe(new[] { Personagens.GuerreiroAgua(), Personagens.MagoFogo(), Personagens.TanquePlanta() }, null, mochila1);
        Equipe j2 = new Equipe(new[] { Personagens.GuerreiroFogo(), Personagens.MagoAgua(), Personagens.TanqueFogo() }, null, null);
        return new Batalha(j1, j2);
    }

    // uma rodada inteira em que os dois desviam: ninguem perde vida pelos golpes
    static void RodadaSemDano(Batalha b)
    {
        b.Atacar(TipoGolpe.Basico, Reacao.Desvio);
        b.Atacar(TipoGolpe.Basico, Reacao.Desvio);
    }

    [Test]
    public void EspecialAplicaOEfeitoDoElementoDeQuemAtaca()
    {
        Batalha b = CriarBatalha();
        b.Equipes[0].GanharStamina(Equipe.STAMINA_MAXIMA);

        b.Atacar(TipoGolpe.Especial);

        Assert.IsTrue(b.UltimoAtaque.AplicouEfeito);
        Assert.AreEqual(TipoEfeito.Afogamento, b.UltimoAtaque.Efeito);
        Assert.IsTrue(b.Equipes[1].Ativo.TemEfeito(TipoEfeito.Afogamento));
    }

    [Test]
    public void EspecialDesviadoNaoAplicaEfeito()
    {
        Batalha b = CriarBatalha();
        b.Equipes[0].GanharStamina(Equipe.STAMINA_MAXIMA);

        b.Atacar(TipoGolpe.Especial, Reacao.Desvio);

        Assert.IsFalse(b.UltimoAtaque.AplicouEfeito);
        Assert.IsFalse(b.Equipes[1].Ativo.TemEfeitoNegativo);
    }

    [Test]
    public void EfeitoTiraVidaNoFimDeCadaRodadaPorTresRodadas()
    {
        Batalha b = CriarBatalha();
        Lutador alvo = b.Equipes[1].Ativo;
        alvo.AplicarEfeito(TipoEfeito.Chamas, 30);

        RodadaSemDano(b);
        Assert.AreEqual(590, alvo.VidaAtual);
        Assert.AreEqual(1, b.EfeitosDaRodada.Count);
        Assert.AreEqual(30, b.EfeitosDaRodada[0].Dano);

        RodadaSemDano(b);
        RodadaSemDano(b);
        Assert.AreEqual(530, alvo.VidaAtual);
        Assert.IsFalse(alvo.TemEfeitoNegativo);

        RodadaSemDano(b);
        Assert.AreEqual(530, alvo.VidaAtual);
    }

    [Test]
    public void DanoDoEfeitoEVinteporCentoDoAtaqueDeQuemAplicou()
    {
        Lutador mago = new Lutador(Personagens.MagoFogo()); // ataque 171

        Assert.AreEqual(34, Efeitos.DanoPorRodada(mago));
    }

    [Test]
    public void EfeitoContinuaNoBanco()
    {
        Batalha b = CriarBatalha();
        Lutador noBanco = b.Equipes[1].Lutadores[1];
        noBanco.AplicarEfeito(TipoEfeito.Veneno, 20);

        RodadaSemDano(b);

        Assert.AreEqual(540, noBanco.VidaAtual);
        Assert.AreEqual(1, b.EfeitosDaRodada[0].Indice);
    }

    [Test]
    public void ReaplicarRenovaSemAcumular()
    {
        Lutador l = new Lutador(Personagens.GuerreiroFogo());
        l.AplicarEfeito(TipoEfeito.Chamas, 10);
        l.PassarRodadaDosEfeitos();
        l.AplicarEfeito(TipoEfeito.Chamas, 25);

        Assert.AreEqual(1, l.EfeitosAtivos.Count);
        Assert.AreEqual(Efeitos.RODADAS, l.EfeitosAtivos[0].RodadasRestantes);
        Assert.AreEqual(25, l.EfeitosAtivos[0].DanoPorRodada);
    }

    [Test]
    public void EfeitoQueDerrubaPedeSubstitutoAntesDaProximaRodada()
    {
        Batalha b = CriarBatalha();
        Lutador alvo = b.Equipes[1].Ativo;
        alvo.ReceberDano(alvo.VidaAtual - 1);
        alvo.AplicarEfeito(TipoEfeito.Chamas, 30);

        RodadaSemDano(b);

        Assert.IsFalse(alvo.EstaVivo);
        Assert.IsTrue(b.EfeitosDaRodada[0].Derrotou);
        Assert.IsTrue(b.PrecisaDeSubstituto(1));
        Assert.AreEqual(1, b.Rodada);

        Assert.IsTrue(b.EscolherSubstituto(1, 1));
        Assert.AreEqual(2, b.Rodada);
    }

    [Test]
    public void EmpateQuandoOsDoisCaemPelosEfeitosNaMesmaRodada()
    {
        Batalha b = CriarBatalha();
        for (int j = 0; j < 2; j++)
        {
            Equipe e = b.Equipes[j];
            e.Lutadores[1].ReceberDano(e.Lutadores[1].VidaAtual);
            e.Lutadores[2].ReceberDano(e.Lutadores[2].VidaAtual);
            e.Ativo.ReceberDano(e.Ativo.VidaAtual - 1);
            e.Ativo.AplicarEfeito(TipoEfeito.Veneno, 10);
        }

        RodadaSemDano(b);

        Assert.IsTrue(b.Terminou);
        Assert.IsTrue(b.Empate);
        Assert.AreEqual(-1, b.Vencedor);
    }

    [Test]
    public void RemedioTiraOsEfeitosESoServeComEfeito()
    {
        Mochila m = new Mochila();
        m.Adicionar(TipoItem.Remedio);
        Batalha b = CriarBatalha(m);
        Lutador ativo = b.Equipes[0].Ativo;

        Assert.IsFalse(b.PodeUsarItem(TipoItem.Remedio));

        ativo.AplicarEfeito(TipoEfeito.Chamas, 30);
        ativo.AplicarEfeito(TipoEfeito.Veneno, 20);
        Assert.IsTrue(b.UsarItem(TipoItem.Remedio));

        Assert.IsFalse(ativo.TemEfeitoNegativo);
        Assert.AreEqual(2, b.UltimoItem.Removidos);
        Assert.AreEqual(1, b.JogadorDaVez);
    }

    [Test]
    public void QuemCaiPerdeOsEfeitos()
    {
        Lutador l = new Lutador(Personagens.GuerreiroFogo());
        l.AplicarEfeito(TipoEfeito.Chamas, 10);

        l.ReceberDano(l.VidaAtual);

        Assert.IsFalse(l.TemEfeitoNegativo);
    }

    [Test]
    public void TecnicaDoGuerreiroDaReforcoDeAtaquePorTresRodadas()
    {
        Batalha b = CriarBatalha();
        Lutador guerreiro = b.Equipes[0].Ativo;

        b.Atacar(TipoGolpe.Tecnica, Reacao.Desvio); // vale mesmo se o golpe nao acertar

        Assert.IsTrue(b.UltimoAtaque.Reforcou);
        Assert.IsTrue(b.UltimoAtaque.ReforcoDeAtaque);
        Assert.IsTrue(guerreiro.TemReforcoAtaque(3));
        Assert.IsFalse(guerreiro.TemReforcoAtaque(4));
        Assert.AreEqual(3, guerreiro.RodadasDeReforco(true, 1));
    }

    [Test]
    public void ReforcoDeAtaqueAumentaODanoEmQuinzePorCento()
    {
        Lutador atacante = new Lutador(Personagens.GuerreiroAgua());
        Lutador alvo = new Lutador(Personagens.GuerreiroFogo());
        int sem = CalculadoraDano.Calcular(atacante, alvo, TipoGolpe.Basico, 1);

        atacante.TomarReforco(true, 3);
        int com = CalculadoraDano.Calcular(atacante, alvo, TipoGolpe.Basico, 1);

        Assert.AreEqual(sem * 1.15f, com, 1f);
    }

    [Test]
    public void TecnicaDoTanqueReforcaADefesa()
    {
        // Tanque de Agua (vel 40) age antes do Tanque de Fogo (vel 27)
        Equipe j1 = new Equipe(Personagens.TanqueAgua(), Personagens.MagoFogo(), Personagens.GuerreiroAgua());
        Equipe j2 = new Equipe(Personagens.TanqueFogo(), Personagens.MagoAgua(), Personagens.GuerreiroFogo());
        Batalha b = new Batalha(j1, j2);
        Lutador tanque = b.Equipes[0].Ativo;
        int sem = CalculadoraDano.Calcular(b.Equipes[1].Ativo, tanque, TipoGolpe.Basico, 1);

        b.Atacar(TipoGolpe.Tecnica);
        int com = CalculadoraDano.Calcular(b.Equipes[1].Ativo, tanque, TipoGolpe.Basico, 1);

        Assert.IsTrue(tanque.TemReforcoDefesa(1));
        Assert.IsFalse(b.UltimoAtaque.ReforcoDeAtaque);
        Assert.AreEqual(sem * 0.85f, com, 1f);
    }

    [Test]
    public void TecnicaDoMagoAplicaEfeitoSoAlgumasVezes()
    {
        int aplicou = 0;
        const int vezes = 40;
        for (int semente = 0; semente < vezes; semente++)
        {
            // Mago de Fogo (vel 52) age antes do Tanque de Planta (vel 23)
            Equipe j1 = new Equipe(Personagens.MagoFogo(), Personagens.GuerreiroAgua(), Personagens.TanqueAgua());
            Equipe j2 = new Equipe(Personagens.TanquePlanta(), Personagens.MagoAgua(), Personagens.GuerreiroFogo());
            Batalha b = new Batalha(j1, j2, new System.Random(semente), false);

            b.Atacar(TipoGolpe.Tecnica);
            if (b.UltimoAtaque.AplicouEfeito)
            {
                aplicou++;
                Assert.AreEqual(TipoEfeito.Chamas, b.UltimoAtaque.Efeito);
            }
        }

        Assert.Greater(aplicou, 0);
        Assert.Less(aplicou, vezes);
    }
}
