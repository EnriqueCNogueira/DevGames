public enum Elemento
{
    Fogo,
    Agua,
    Planta
}

public enum Classe
{
    Guerreiro,
    Mago,
    Tanque,
    Chefe
}

public enum TipoGolpe
{
    Basico,
    Tecnica,
    Especial
}

// Resposta do defensor na janela de tempo (GDD 5.5). A tela mede o clique e manda o resultado.
public enum Reacao
{
    Errou,        // levou o golpe
    Desvio,       // nao leva dano (no Tanque aparece como bloqueio)
    ContraAtaque  // nao leva dano e devolve com o golpe basico
}

// Ambientes da arena (GDD 5.7)
public enum Arena
{
    Mar,
    Vulcao,
    Floresta,
    Lua
}

// Efeitos negativos de 3 rodadas (GDD 5.6), um por elemento
public enum TipoEfeito
{
    Chamas,
    Afogamento,
    Veneno
}
