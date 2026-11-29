using System.Collections.Generic;

// Decide qual som e qual musica tocar em cada situacao. Nao toca nada: so devolve
// o nome do arquivo, e o TocadorAudio carrega pelo nome. E o unico lugar que
// conhece os nomes dos arquivos de Resources/Audio.
public static class CatalogoSons
{
    // musicas e vinhetas
    public const string MUSICA_MENU = "musica_menu";
    public const string MUSICA_TELAS = "musica_telas";
    public const string MUSICA_CHEFE = "musica_chefe";
    public const string VINHETA_VITORIA = "vinheta_vitoria";
    public const string VINHETA_DERROTA = "vinheta_derrota";

    // interface
    public const string CLIQUE = "efeito_clique";
    public const string CONFIRMAR = "efeito_confirmar";
    public const string VOLTAR = "efeito_voltar";
    public const string COMPRAR = "efeito_comprar";
    public const string MOEDAS = "efeito_moedas";
    public const string SELECAO = "efeito_selecao";

    // batalha
    public const string IMPACTO = "efeito_impacto";
    public const string IMPACTO_EFETIVO = "efeito_impacto_efetivo";
    public const string DESVIO = "efeito_desvio";
    public const string CONTRA_ATAQUE = "efeito_contra_ataque";
    public const string TROCA = "efeito_troca";
    public const string DERROTADO = "efeito_derrotado";
    public const string STAMINA_CHEIA = "efeito_stamina_cheia";
    public const string SUA_VEZ = "efeito_sua_vez";

    // itens e efeitos de status
    public const string CURA = "efeito_cura";
    public const string POCAO = "efeito_pocao";
    public const string REMEDIO = "efeito_remedio";
    public const string CHAMAS = "efeito_chamas";
    public const string AFOGAMENTO = "efeito_afogamento";
    public const string VENENO = "efeito_veneno";

    // sorteio da arena: o tique se repete, cada vez mais devagar, como uma roleta
    public const string ROLETA_TIQUE = "efeito_roleta_tique";
    public const string REVELACAO = "efeito_revelacao";

    static readonly string[] FIXOS =
    {
        MUSICA_MENU, MUSICA_TELAS, MUSICA_CHEFE, VINHETA_VITORIA, VINHETA_DERROTA,
        CLIQUE, CONFIRMAR, VOLTAR, COMPRAR, MOEDAS, SELECAO,
        IMPACTO, IMPACTO_EFETIVO, DESVIO, CONTRA_ATAQUE, TROCA, DERROTADO, STAMINA_CHEIA, SUA_VEZ,
        CURA, POCAO, REMEDIO, CHAMAS, AFOGAMENTO, VENENO,
        ROLETA_TIQUE, REVELACAO,
    };

    // ---------- musicas ----------

    // o Menu tem musica propria; Selecao e Loja dividem outra; a Batalha escolhe a sua (null aqui)
    public static string MusicaDaCena(string cena)
    {
        if (cena == Cenas.MENU)
            return MUSICA_MENU;
        if (cena == Cenas.SELECAO || cena == Cenas.LOJA)
            return MUSICA_TELAS;
        return null;
    }

    public static string MusicaDaArena(Arena arena)
    {
        return "musica_arena_" + arena.ToString().ToLowerInvariant();
    }

    // na campanha, cada guardiao usa a musica da arena do seu elemento
    public static string MusicaDoGuardiao(Elemento elemento)
    {
        return MusicaDaArena(ArenaDoElemento(elemento));
    }

    public static Arena ArenaDoElemento(Elemento elemento)
    {
        switch (elemento)
        {
            case Elemento.Agua: return Arena.Mar;
            case Elemento.Fogo: return Arena.Vulcao;
            default: return Arena.Floresta;
        }
    }

    // ---------- golpes, itens e vozes ----------

    public static string GolpeDoElemento(Elemento elemento, bool especial)
    {
        return (especial ? "efeito_especial_" : "efeito_golpe_") + elemento.ToString().ToLowerInvariant();
    }

    // ex.: voz_tanquefogo_especial (o id e o nome do asset do personagem)
    public static string Voz(DadosPersonagem personagem, MomentoVoz momento)
    {
        return "voz_" + personagem.name.ToLowerInvariant() + "_" + momento.ToString().ToLowerInvariant();
    }

    // quando o golpe comeca: o som do elemento e, no especial, a voz de quem ataca
    public static List<string> SonsDoGolpe(ResultadoAtaque resultado, DadosPersonagem atacante)
    {
        bool especial = resultado.Golpe == TipoGolpe.Especial;
        List<string> sons = new List<string> { GolpeDoElemento(atacante.elemento, especial) };
        if (especial)
            sons.Add(Voz(atacante, MomentoVoz.Especial));
        return sons;
    }

    // quando o golpe acerta (o defensor nao reagiu a tempo): impacto, mais forte com
    // vantagem; o efeito aplicado; e, se o alvo caiu, a voz de derrota dele
    public static List<string> SonsDoAcerto(ResultadoAtaque resultado, DadosPersonagem alvo)
    {
        List<string> sons = new List<string> { resultado.Saldo > 0 ? IMPACTO_EFETIVO : IMPACTO };
        if (resultado.AplicouEfeito)
            sons.Add(SomDoEfeito(resultado.Efeito));
        if (resultado.Derrotou)
        {
            sons.Add(DERROTADO);
            sons.Add(Voz(alvo, MomentoVoz.Derrota));
        }
        return sons;
    }

    // quando o contra-ataque acerta quem atacou
    public static List<string> SonsDoContraAtaque(ResultadoAtaque resultado, DadosPersonagem atacante)
    {
        List<string> sons = new List<string> { resultado.SaldoContra > 0 ? IMPACTO_EFETIVO : IMPACTO };
        if (resultado.ContraDerrotou)
        {
            sons.Add(DERROTADO);
            sons.Add(Voz(atacante, MomentoVoz.Derrota));
        }
        return sons;
    }

    // dano de Chamas, Afogamento ou Veneno no fim da rodada
    public static List<string> SonsDoEfeito(DanoDeEfeito dano, DadosPersonagem quemSofreu)
    {
        List<string> sons = new List<string> { SomDoEfeito(dano.Tipo) };
        if (dano.Derrotou)
        {
            sons.Add(DERROTADO);
            sons.Add(Voz(quemSofreu, MomentoVoz.Derrota));
        }
        return sons;
    }

    public static string SomDoEfeito(TipoEfeito efeito)
    {
        switch (efeito)
        {
            case TipoEfeito.Chamas: return CHAMAS;
            case TipoEfeito.Afogamento: return AFOGAMENTO;
            default: return VENENO;
        }
    }

    public static string SomDoItem(TipoItem tipo)
    {
        switch (tipo)
        {
            case TipoItem.KitMedico: return CURA;
            case TipoItem.Remedio: return REMEDIO;
            default: return POCAO;
        }
    }

    // som de clique pelo nome do botao: Voltar e Cancelar tem som proprio, Confirmar tambem
    public static string SomDoBotao(string nomeDoBotao)
    {
        string nome = nomeDoBotao.ToLowerInvariant();
        if (nome.Contains("voltar") || nome.Contains("cancelar"))
            return VOLTAR;
        if (nome.Contains("confirmar"))
            return CONFIRMAR;
        return CLIQUE;
    }

    // ---------- arquivos ----------

    // caminho para o Resources.Load, pela pasta de cada tipo de som
    public static string Caminho(string nome)
    {
        if (nome.StartsWith("voz_"))
            return "Audio/Vozes/" + nome;
        if (nome.StartsWith("efeito_"))
            return "Audio/Efeitos/" + nome;
        return "Audio/Musicas/" + nome;
    }

    // todos os nomes que o catalogo pode devolver para este elenco (usado no teste dos arquivos)
    public static List<string> TodosOsNomes(IEnumerable<DadosPersonagem> elenco)
    {
        List<string> nomes = new List<string>(FIXOS);
        foreach (Arena a in System.Enum.GetValues(typeof(Arena)))
            nomes.Add(MusicaDaArena(a));
        foreach (Elemento e in System.Enum.GetValues(typeof(Elemento)))
        {
            nomes.Add(GolpeDoElemento(e, false));
            nomes.Add(GolpeDoElemento(e, true));
        }
        foreach (DadosPersonagem p in elenco)
        {
            foreach (MomentoVoz m in System.Enum.GetValues(typeof(MomentoVoz)))
                nomes.Add(Voz(p, m));
        }
        return nomes;
    }

    public const string CREDITOS =
        "MÚSICA\n" +
        "Yubatake - JRPG Collection e JRPG Collection 2\n" +
        "OpenGameArt.org - licença CC-BY 4.0\n\n" +
        "EFEITOS SONOROS E VOZES\n" +
        "SubspaceAudio (Juhani Junkala) - 512 Sound Effects (8-bit style)\n" +
        "OpenGameArt.org - licença CC0\n" +
        "As vozes dos lutadores foram feitas a partir desses sons, com o tom alterado.";
}
