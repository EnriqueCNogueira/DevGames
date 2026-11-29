using NUnit.Framework;

public class ArenaTestes
{
    static Batalha CriarBatalha(bool comArena, int semente = 7)
    {
        Equipe j1 = new Equipe(Personagens.GuerreiroAgua(), Personagens.MagoFogo(), Personagens.TanquePlanta());
        Equipe j2 = new Equipe(Personagens.GuerreiroFogo(), Personagens.MagoAgua(), Personagens.TanqueFogo());
        return new Batalha(j1, j2, new System.Random(semente), comArena);
    }

    static void RodadaSemDano(Batalha b)
    {
        b.Atacar(TipoGolpe.Basico, Reacao.Desvio);
        b.Atacar(TipoGolpe.Basico, Reacao.Desvio);
    }

    [Test]
    public void SemArenaNaoTemAmbiente()
    {
        Batalha b = CriarBatalha(false);

        Assert.IsFalse(b.ArenaAtual.HasValue);
        for (int i = 0; i < 4; i++)
            RodadaSemDano(b);
        Assert.IsFalse(b.ArenaAtual.HasValue);
    }

    [Test]
    public void ArenaComecaSorteadaEMudaNaRodadaQuatro()
    {
        Batalha b = CriarBatalha(true);
        Assert.IsTrue(b.ArenaAtual.HasValue);
        Arena inicial = b.ArenaAtual.Value;
        Assert.AreEqual(Arenas.INTERVALO, b.RodadasParaMudarArena);

        RodadaSemDano(b); // rodada 2
        RodadaSemDano(b); // rodada 3
        Assert.AreEqual(inicial, b.ArenaAtual.Value);
        Assert.IsFalse(b.ArenaMudouNestaRodada);
        Assert.AreEqual(1, b.RodadasParaMudarArena);

        RodadaSemDano(b); // rodada 4
        Assert.AreEqual(4, b.Rodada);
        Assert.IsTrue(b.ArenaMudouNestaRodada);
        Assert.AreNotEqual(inicial, b.ArenaAtual.Value);
        Assert.AreEqual(Arenas.INTERVALO, b.RodadasParaMudarArena);

        RodadaSemDano(b); // rodada 5
        Assert.IsFalse(b.ArenaMudouNestaRodada);
    }

    [Test]
    public void SortearOutraNuncaRepeteAArena()
    {
        System.Random sorteio = new System.Random(3);
        foreach (Arena atual in Arenas.TODAS)
        {
            for (int i = 0; i < 50; i++)
                Assert.AreNotEqual(atual, Arenas.SortearOutra(atual, sorteio));
        }
    }

    [Test]
    public void MarFavoreceAguaEPrejudicaFogo()
    {
        Assert.AreEqual(Arenas.BONUS, Arenas.Multiplicador(Arena.Mar, new Lutador(Personagens.GuerreiroAgua())), 0.0001f);
        Assert.AreEqual(Arenas.PENALIDADE, Arenas.Multiplicador(Arena.Mar, new Lutador(Personagens.GuerreiroFogo())), 0.0001f);
        Assert.AreEqual(1f, Arenas.Multiplicador(Arena.Mar, new Lutador(Personagens.TanquePlanta())), 0.0001f);
    }

    [Test]
    public void VulcaoEFlorestaSeguemOCicloDosElementos()
    {
        Assert.AreEqual(Arenas.BONUS, Arenas.Multiplicador(Arena.Vulcao, new Lutador(Personagens.MagoFogo())), 0.0001f);
        Assert.AreEqual(Arenas.PENALIDADE, Arenas.Multiplicador(Arena.Vulcao, new Lutador(Personagens.TanquePlanta())), 0.0001f);
        Assert.AreEqual(Arenas.BONUS, Arenas.Multiplicador(Arena.Floresta, new Lutador(Personagens.TanquePlanta())), 0.0001f);
        Assert.AreEqual(Arenas.PENALIDADE, Arenas.Multiplicador(Arena.Floresta, new Lutador(Personagens.MagoAgua())), 0.0001f);
    }

    [Test]
    public void LuaFavoreceOsLentosEPrejudicaOsRapidos()
    {
        Assert.AreEqual(Arenas.BONUS, Arenas.Multiplicador(Arena.Lua, new Lutador(Personagens.TanquePlanta())), 0.0001f); // 23
        Assert.AreEqual(Arenas.PENALIDADE, Arenas.Multiplicador(Arena.Lua, new Lutador(Personagens.GuerreiroAgua())), 0.0001f); // 90
        Assert.AreEqual(1f, Arenas.Multiplicador(Arena.Lua, new Lutador(Personagens.MagoAgua())), 0.0001f); // 65
    }

    [Test]
    public void ArenaEntraNoDanoDoGolpe()
    {
        Batalha b = CriarBatalha(true);
        Lutador atacante = b.Equipes[0].Ativo;
        Lutador alvo = b.Equipes[1].Ativo;
        int semArena = CalculadoraDano.Calcular(atacante, alvo, TipoGolpe.Basico, b.Rodada);
        float multiplicador = Arenas.Multiplicador(b.ArenaAtual.Value, atacante);

        b.Atacar(TipoGolpe.Basico);

        Assert.AreEqual(semArena * multiplicador, b.UltimoAtaque.Dano, 1f);
    }
}
