using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public class CatalogoSonsTestes
{
    DadosPersonagem dragao;   // Tanque de Fogo
    DadosPersonagem tubarao;  // Guerreiro de Agua

    [SetUp]
    public void Preparar()
    {
        dragao = Personagens.TanqueFogo();
        dragao.name = "TanqueFogo";
        tubarao = Personagens.GuerreiroAgua();
        tubarao.name = "GuerreiroAgua";
    }

    ResultadoAtaque Golpe(TipoGolpe golpe, int saldo, bool derrotou)
    {
        return new ResultadoAtaque { Atacante = 0, Golpe = golpe, Dano = 50, Saldo = saldo, Derrotou = derrotou };
    }

    [Test]
    public void GolpeNormalTocaOElementoEOImpactoComum()
    {
        ResultadoAtaque r = Golpe(TipoGolpe.Basico, 0, false);

        CollectionAssert.AreEqual(new[] { "efeito_golpe_fogo" }, CatalogoSons.SonsDoGolpe(r, dragao));
        CollectionAssert.AreEqual(new[] { CatalogoSons.IMPACTO }, CatalogoSons.SonsDoAcerto(r, tubarao));
    }

    [Test]
    public void GolpeComVantagemTocaOImpactoEfetivo()
    {
        ResultadoAtaque r = Golpe(TipoGolpe.Tecnica, 1, false);

        CollectionAssert.AreEqual(new[] { CatalogoSons.IMPACTO_EFETIVO }, CatalogoSons.SonsDoAcerto(r, dragao));
    }

    [Test]
    public void GolpeComDesvantagemTocaOImpactoComum()
    {
        ResultadoAtaque r = Golpe(TipoGolpe.Basico, -2, false);

        CollectionAssert.AreEqual(new[] { CatalogoSons.IMPACTO }, CatalogoSons.SonsDoAcerto(r, dragao));
    }

    [Test]
    public void EspecialTocaOSomForteEAVozDeQuemAtaca()
    {
        ResultadoAtaque r = Golpe(TipoGolpe.Especial, 0, false);

        CollectionAssert.AreEqual(new[] { "efeito_especial_agua", "voz_guerreiroagua_especial" },
            CatalogoSons.SonsDoGolpe(r, tubarao));
    }

    [Test]
    public void GolpeQueDerrubaTocaAVozDeDerrotaDoAlvo()
    {
        ResultadoAtaque r = Golpe(TipoGolpe.Basico, 2, true);

        CollectionAssert.AreEqual(
            new[] { CatalogoSons.IMPACTO_EFETIVO, CatalogoSons.DERROTADO, "voz_tanquefogo_derrota" },
            CatalogoSons.SonsDoAcerto(r, dragao));
    }

    [Test]
    public void EfeitoAplicadoNoGolpeTocaOSomDoEfeito()
    {
        ResultadoAtaque r = Golpe(TipoGolpe.Especial, 0, false);
        r.AplicouEfeito = true;
        r.Efeito = TipoEfeito.Chamas;

        CollectionAssert.AreEqual(new[] { CatalogoSons.IMPACTO, CatalogoSons.CHAMAS }, CatalogoSons.SonsDoAcerto(r, tubarao));
    }

    [Test]
    public void ContraAtaqueQueDerrubaTocaAVozDeQuemAtacou()
    {
        ResultadoAtaque r = Golpe(TipoGolpe.Basico, 0, false);
        r.Reacao = Reacao.ContraAtaque;
        r.SaldoContra = 1;
        r.ContraDerrotou = true;

        CollectionAssert.AreEqual(
            new[] { CatalogoSons.IMPACTO_EFETIVO, CatalogoSons.DERROTADO, "voz_tanquefogo_derrota" },
            CatalogoSons.SonsDoContraAtaque(r, dragao));
    }

    [Test]
    public void DanoDeEfeitoTocaOSomDoEfeito()
    {
        DanoDeEfeito veneno = new DanoDeEfeito { Jogador = 1, Indice = 0, Tipo = TipoEfeito.Veneno, Dano = 30 };
        DanoDeEfeito afogou = new DanoDeEfeito { Jogador = 1, Indice = 0, Tipo = TipoEfeito.Afogamento, Dano = 30, Derrotou = true };

        CollectionAssert.AreEqual(new[] { CatalogoSons.VENENO }, CatalogoSons.SonsDoEfeito(veneno, dragao));
        CollectionAssert.AreEqual(new[] { CatalogoSons.AFOGAMENTO, CatalogoSons.DERROTADO, "voz_tanquefogo_derrota" },
            CatalogoSons.SonsDoEfeito(afogou, dragao));
    }

    [Test]
    public void CadaItemTemSeuSom()
    {
        Assert.AreEqual(CatalogoSons.CURA, CatalogoSons.SomDoItem(TipoItem.KitMedico));
        Assert.AreEqual(CatalogoSons.POCAO, CatalogoSons.SomDoItem(TipoItem.PocaoAtaque));
        Assert.AreEqual(CatalogoSons.POCAO, CatalogoSons.SomDoItem(TipoItem.PocaoDefesa));
        Assert.AreEqual(CatalogoSons.REMEDIO, CatalogoSons.SomDoItem(TipoItem.Remedio));
    }

    [Test]
    public void MenuTemMusicaPropriaESelecaoELojaDividemOutra()
    {
        Assert.AreEqual(CatalogoSons.MUSICA_MENU, CatalogoSons.MusicaDaCena(Cenas.MENU));
        Assert.AreEqual(CatalogoSons.MUSICA_TELAS, CatalogoSons.MusicaDaCena(Cenas.SELECAO));
        Assert.AreEqual(CatalogoSons.MUSICA_TELAS, CatalogoSons.MusicaDaCena(Cenas.LOJA));
        Assert.IsNull(CatalogoSons.MusicaDaCena(Cenas.BATALHA)); // a batalha escolhe pela arena
    }

    [Test]
    public void CadaArenaTemSuaMusica()
    {
        Assert.AreEqual("musica_arena_floresta", CatalogoSons.MusicaDaArena(Arena.Floresta));
        Assert.AreEqual("musica_arena_mar", CatalogoSons.MusicaDaArena(Arena.Mar));
        Assert.AreEqual("musica_arena_vulcao", CatalogoSons.MusicaDaArena(Arena.Vulcao));
        Assert.AreEqual("musica_arena_lua", CatalogoSons.MusicaDaArena(Arena.Lua));
    }

    [Test]
    public void GuardiaoUsaAMusicaDaArenaDoSeuElemento()
    {
        Assert.AreEqual("musica_arena_floresta", CatalogoSons.MusicaDoGuardiao(Elemento.Planta));
        Assert.AreEqual("musica_arena_mar", CatalogoSons.MusicaDoGuardiao(Elemento.Agua));
        Assert.AreEqual("musica_arena_vulcao", CatalogoSons.MusicaDoGuardiao(Elemento.Fogo));
    }

    [Test]
    public void VozSegueOPadraoDeNome()
    {
        Assert.AreEqual("voz_tanquefogo_entrada", CatalogoSons.Voz(dragao, MomentoVoz.Entrada));
        Assert.AreEqual("voz_guerreiroagua_derrota", CatalogoSons.Voz(tubarao, MomentoVoz.Derrota));
    }

    [Test]
    public void BotaoDeVoltarTemSomProprio()
    {
        Assert.AreEqual(CatalogoSons.VOLTAR, CatalogoSons.SomDoBotao("BotaoVoltar"));
        Assert.AreEqual(CatalogoSons.VOLTAR, CatalogoSons.SomDoBotao("BotaoCancelarSaida"));
        Assert.AreEqual(CatalogoSons.CONFIRMAR, CatalogoSons.SomDoBotao("BotaoConfirmar"));
        Assert.AreEqual(CatalogoSons.CLIQUE, CatalogoSons.SomDoBotao("BotaoLoja"));
    }

    [Test]
    public void CadaTipoDeSomFicaNaSuaPasta()
    {
        Assert.AreEqual("Audio/Musicas/musica_telas", CatalogoSons.Caminho("musica_telas"));
        Assert.AreEqual("Audio/Musicas/vinheta_vitoria", CatalogoSons.Caminho("vinheta_vitoria"));
        Assert.AreEqual("Audio/Efeitos/efeito_clique", CatalogoSons.Caminho("efeito_clique"));
        Assert.AreEqual("Audio/Vozes/voz_magoagua_entrada", CatalogoSons.Caminho("voz_magoagua_entrada"));
    }

    // todo som que o catalogo pode pedir precisa existir no projeto, com o nome certo
    [Test]
    public void TodosOsSonsDoCatalogoExistem()
    {
        List<DadosPersonagem> elenco = new List<DadosPersonagem>();
        foreach (string guid in AssetDatabase.FindAssets("t:DadosPersonagem", new[] { "Assets/Dados" }))
            elenco.Add(AssetDatabase.LoadAssetAtPath<DadosPersonagem>(AssetDatabase.GUIDToAssetPath(guid)));
        Assert.AreEqual(9, elenco.Count, "o elenco deveria ter os 9 personagens");

        List<string> faltando = new List<string>();
        foreach (string nome in CatalogoSons.TodosOsNomes(elenco))
        {
            if (Resources.Load<AudioClip>(CatalogoSons.Caminho(nome)) == null)
                faltando.Add(nome);
        }
        Assert.IsEmpty(faltando, "sons faltando: " + string.Join(", ", faltando));
    }
}
