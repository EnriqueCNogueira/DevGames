// O que aconteceu no ultimo golpe, para a tela mostrar sem refazer a conta
public struct ResultadoAtaque
{
    public int Atacante;   // 0 ou 1
    public TipoGolpe Golpe;
    public Reacao Reacao;  // resposta do defensor
    public int Dano;       // 0 quando o defensor desviou
    public int Saldo;      // saldo de vantagens (ver Efetividade)
    public bool Derrotou;  // o alvo caiu com este golpe

    // contra-ataque: o defensor devolve com o golpe basico
    public int DanoContra;
    public int SaldoContra;
    public bool ContraDerrotou; // o atacante caiu no contra-ataque

    // efeito aplicado no alvo (especial e, as vezes, tecnica do Mago)
    public bool AplicouEfeito;
    public TipoEfeito Efeito;

    // reforco que a tecnica deu ao atacante (Guerreiro: ataque, Tanque: defesa)
    public bool Reforcou;
    public bool ReforcoDeAtaque;
}

// Dano de um efeito no fim da rodada
public struct DanoDeEfeito
{
    public int Jogador;
    public int Indice;     // posicao na equipe (pode estar no banco)
    public TipoEfeito Tipo;
    public int Dano;
    public bool Derrotou;
}
