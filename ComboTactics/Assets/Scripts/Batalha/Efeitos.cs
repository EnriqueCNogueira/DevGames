using UnityEngine;

// Um efeito negativo no personagem: dano por rodada, ja calculado na hora em que foi aplicado
public struct EfeitoAtivo
{
    public TipoEfeito Tipo;
    public int DanoPorRodada;
    public int RodadasRestantes;
}

// Efeitos de status (GDD 5.6), com os numeros do MVP:
// - o especial aplica o efeito do elemento de quem ataca (Fogo: Chamas, Agua: Afogamento, Planta: Veneno)
// - a tecnica do Mago tem 50% de chance de aplicar o mesmo efeito
// - o dano e 20% do Ataque de quem aplicou, ao fim de cada rodada, por 3 rodadas
// - ignora Defesa e vantagens, acompanha o personagem no banco e pode derrubar
// - aplicar de novo renova a duracao, sem acumular; o Remedio remove todos
//
// A tecnica de Guerreiro e de Tanque da um reforco proprio de 3 rodadas:
// Guerreiro +15% no dano causado, Tanque -15% no dano recebido.
public static class Efeitos
{
    public const int RODADAS = 3;
    public const float DANO_DO_ATAQUE = 0.2f;
    public const float CHANCE_TECNICA_MAGO = 0.5f;
    public const float BONUS_REFORCO = 0.15f;

    public static TipoEfeito DoElemento(Elemento elemento)
    {
        switch (elemento)
        {
            case Elemento.Fogo: return TipoEfeito.Chamas;
            case Elemento.Agua: return TipoEfeito.Afogamento;
            default: return TipoEfeito.Veneno;
        }
    }

    public static int DanoPorRodada(Lutador quemAplicou)
    {
        return Mathf.Max(1, Mathf.RoundToInt(quemAplicou.Atributos.ataque * DANO_DO_ATAQUE));
    }

    public static string Nome(TipoEfeito tipo)
    {
        switch (tipo)
        {
            case TipoEfeito.Chamas: return "Chamas";
            case TipoEfeito.Afogamento: return "Afogamento";
            default: return "Veneno";
        }
    }
}
