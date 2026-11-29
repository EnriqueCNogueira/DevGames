using UnityEngine;

// Formula de dano do GDD (secao 3.3):
// Dano = Ataque x Poder x (1 - 0,005 x Defesa) x vantagens do atacante x vantagens do alvo
public static class CalculadoraDano
{
    public const float PODER_BASICO = 1.2f;
    public const float PODER_TECNICA = 0.9f;
    public const float PODER_ESPECIAL = 2.2f;

    // Fogo -> Planta -> Agua -> Fogo
    public static bool TemVantagemDeElemento(Elemento atacante, Elemento alvo)
    {
        return (atacante == Elemento.Fogo && alvo == Elemento.Planta)
            || (atacante == Elemento.Planta && alvo == Elemento.Agua)
            || (atacante == Elemento.Agua && alvo == Elemento.Fogo);
    }

    // Guerreiro -> Mago -> Tanque -> Guerreiro (o Chefe nao tem vantagem de classe)
    public static bool TemVantagemDeClasse(Classe atacante, Classe alvo)
    {
        return (atacante == Classe.Guerreiro && alvo == Classe.Mago)
            || (atacante == Classe.Mago && alvo == Classe.Tanque)
            || (atacante == Classe.Tanque && alvo == Classe.Guerreiro);
    }

    // quantas vantagens (0, 1 ou 2) "a" tem sobre "b"
    public static int ContarVantagens(DadosPersonagem a, DadosPersonagem b)
    {
        int total = 0;
        if (TemVantagemDeElemento(a.elemento, b.elemento))
            total++;
        if (TemVantagemDeClasse(a.classe, b.classe))
            total++;
        return total;
    }

    public static float Poder(TipoGolpe golpe)
    {
        switch (golpe)
        {
            case TipoGolpe.Basico: return PODER_BASICO;
            case TipoGolpe.Tecnica: return PODER_TECNICA;
            default: return PODER_ESPECIAL;
        }
    }

    // com os atributos base, sem evolucao nem pocao
    public static int Calcular(DadosPersonagem atacante, DadosPersonagem alvo, TipoGolpe golpe)
    {
        return Calcular(atacante, atacante.ataque, alvo, alvo.defesa, golpe, 1f);
    }

    // na batalha: atributos com as evolucoes, pocoes e reforcos ativos de cada lado
    // e, se houver, a arena da rodada (null = sem arena)
    public static int Calcular(Lutador atacante, Lutador alvo, TipoGolpe golpe, int rodada, Arena? arena = null)
    {
        float multiplicador = 1f;
        if (atacante.TemPocaoAtaque(rodada))
            multiplicador *= 1f + Itens.BONUS_POCAO;
        if (alvo.TemPocaoDefesa(rodada))
            multiplicador *= 1f - Itens.BONUS_POCAO;
        if (atacante.TemReforcoAtaque(rodada))
            multiplicador *= 1f + Efeitos.BONUS_REFORCO;
        if (alvo.TemReforcoDefesa(rodada))
            multiplicador *= 1f - Efeitos.BONUS_REFORCO;
        if (arena.HasValue)
            multiplicador *= Arenas.Multiplicador(arena.Value, atacante);

        return Calcular(atacante.Dados, atacante.Atributos.ataque, alvo.Dados, alvo.Atributos.defesa, golpe, multiplicador);
    }

    // multiplicador: pocoes, reforcos e arena (1 = nenhum). Classe e elemento vem dos dados.
    static int Calcular(DadosPersonagem atacante, int ataque, DadosPersonagem alvo, int defesa,
        TipoGolpe golpe, float multiplicador)
    {
        float dano = ataque * Poder(golpe) * multiplicador;

        // cada ponto de defesa corta 0,5% do dano
        dano *= 1f - 0.005f * defesa;

        // vantagens do atacante aumentam o dano: +30% com uma, +50% com duas
        int vantagensAtacante = ContarVantagens(atacante, alvo);
        if (vantagensAtacante == 1) dano *= 1.3f;
        else if (vantagensAtacante == 2) dano *= 1.5f;

        // vantagens do alvo diminuem o dano recebido: -30% com uma, -50% com duas
        int vantagensAlvo = ContarVantagens(alvo, atacante);
        if (vantagensAlvo == 1) dano *= 0.7f;
        else if (vantagensAlvo == 2) dano *= 0.5f;

        return Mathf.RoundToInt(dano);
    }
}
