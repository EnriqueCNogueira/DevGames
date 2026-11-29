// Ambientes da arena (GDD 5.7). A arena e sorteada no inicio e muda a cada 3 rodadas,
// sempre para uma diferente. Ela mexe so no dano de quem ataca: +10% ou -10%.
// Na Lua vale a Velocidade: abaixo de 50 favorece, a partir de 70 prejudica (como no MVP).
public static class Arenas
{
    public const float BONUS = 1.1f;
    public const float PENALIDADE = 0.9f;
    public const int INTERVALO = 3;

    public const int LUA_LENTO_ABAIXO = 50;
    public const int LUA_RAPIDO_A_PARTIR = 70;

    public static readonly Arena[] TODAS = { Arena.Mar, Arena.Vulcao, Arena.Floresta, Arena.Lua };

    public static float Multiplicador(Arena arena, Lutador atacante)
    {
        if (arena == Arena.Lua)
        {
            int velocidade = atacante.Atributos.velocidade;
            if (velocidade < LUA_LENTO_ABAIXO) return BONUS;
            if (velocidade >= LUA_RAPIDO_A_PARTIR) return PENALIDADE;
            return 1f;
        }

        Elemento elemento = atacante.Dados.elemento;
        if (elemento == Favorecido(arena)) return BONUS;
        if (elemento == Prejudicado(arena)) return PENALIDADE;
        return 1f;
    }

    // so para Mar, Vulcao e Floresta
    public static Elemento Favorecido(Arena arena)
    {
        switch (arena)
        {
            case Arena.Mar: return Elemento.Agua;
            case Arena.Vulcao: return Elemento.Fogo;
            default: return Elemento.Planta;
        }
    }

    public static Elemento Prejudicado(Arena arena)
    {
        switch (arena)
        {
            case Arena.Mar: return Elemento.Fogo;
            case Arena.Vulcao: return Elemento.Planta;
            default: return Elemento.Agua;
        }
    }

    public static string Nome(Arena arena)
    {
        switch (arena)
        {
            case Arena.Mar: return "Mar";
            case Arena.Vulcao: return "Vulcão";
            case Arena.Floresta: return "Floresta";
            default: return "Lua";
        }
    }

    public static string Descricao(Arena arena)
    {
        switch (arena)
        {
            case Arena.Mar: return "Água +10%, Fogo -10%";
            case Arena.Vulcao: return "Fogo +10%, Planta -10%";
            case Arena.Floresta: return "Planta +10%, Água -10%";
            default: return "Lentos +10%, Rápidos -10%";
        }
    }

    // sorteia uma arena diferente da atual
    public static Arena SortearOutra(Arena atual, System.Random sorteio)
    {
        int i = sorteio.Next(TODAS.Length - 1);
        if (i >= (int)atual)
            i++;
        return TODAS[i];
    }
}
