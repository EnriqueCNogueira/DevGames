using TMPro;
using UnityEngine;

// Mostra quem fez as musicas e os sons (a licenca CC-BY pede o credito visivel no jogo)
public class PainelCreditos : MonoBehaviour
{
    public TMP_Text texto;

    void OnEnable()
    {
        texto.text = CatalogoSons.CREDITOS;
    }
}
