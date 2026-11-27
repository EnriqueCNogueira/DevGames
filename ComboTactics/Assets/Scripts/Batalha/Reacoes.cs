using UnityEngine;

// Tamanho da janela de reacao de um golpe, em segundos.
public struct JanelaReacao
{
    public float Travessia; // tempo que o marcador leva para cruzar a barra inteira
    public float Bom;       // erro maximo para desviar
    public float Perfeito;  // erro maximo para contra-atacar (0 = nao da para contra-atacar)
    public bool Especial;
}

// Janela de reacao (GDD 5.5), portada do QTE do MVP.
// A tela mede a distancia, em segundos, entre o clique e o impacto; aqui so ficam os numeros e a regra.
//
// Diferenca para o MVP: la a janela crescia muito com a Velocidade do defensor (de 0,84x a 1,95x),
// e a simulacao mostrou os Guerreiros rapidos ganhando quase tudo. Aqui conta so a diferenca de
// Velocidade entre os dois, com limite de 0,85x a 1,2x, e o Tanque ganha uma guarda mais larga.
public static class Reacoes
{
    public const float BOM = 0.078f;
    public const float PERFEITO = 0.030f;
    public const float TRAVESSIA = 0.9f;

    public const float POR_PONTO_DE_VELOCIDADE = 1f / 200f;
    public const float MULTIPLICADOR_MINIMO = 0.85f;
    public const float MULTIPLICADOR_MAXIMO = 1.2f;
    public const float GUARDA_DO_TANQUE = 1.3f;

    // o especial chega mais rapido, com zona menor e sem contra-ataque
    public const float ESPECIAL_BOM = 0.6f;
    public const float ESPECIAL_TRAVESSIA = 0.6f;

    public static float Multiplicador(Lutador defensor, Lutador atacante)
    {
        int diferenca = defensor.Atributos.velocidade - atacante.Atributos.velocidade;
        float m = Mathf.Clamp(1f + diferenca * POR_PONTO_DE_VELOCIDADE, MULTIPLICADOR_MINIMO, MULTIPLICADOR_MAXIMO);
        if (defensor.Dados.classe == Classe.Tanque)
            m *= GUARDA_DO_TANQUE;
        return m;
    }

    public static JanelaReacao Janela(Lutador defensor, Lutador atacante, TipoGolpe golpe)
    {
        float m = Multiplicador(defensor, atacante);
        if (golpe == TipoGolpe.Especial)
        {
            return new JanelaReacao
            {
                Travessia = TRAVESSIA * ESPECIAL_TRAVESSIA,
                Bom = BOM * m * ESPECIAL_BOM,
                Perfeito = 0f,
                Especial = true,
            };
        }
        return new JanelaReacao { Travessia = TRAVESSIA, Bom = BOM * m, Perfeito = PERFEITO * m, Especial = false };
    }

    // erro: segundos entre o clique e o impacto (sinal tanto faz). Sem clique, use float.PositiveInfinity.
    public static Reacao Avaliar(float erro, JanelaReacao janela)
    {
        erro = Mathf.Abs(erro);
        if (janela.Perfeito > 0f && erro <= janela.Perfeito)
            return Reacao.ContraAtaque;
        if (erro <= janela.Bom)
            return Reacao.Desvio;
        return Reacao.Errou;
    }
}
