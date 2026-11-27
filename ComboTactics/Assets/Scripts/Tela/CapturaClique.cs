using UnityEngine;
using UnityEngine.EventSystems;

// Marca quando a area foi clicada (usado na janela de reacao da Batalha).
// Quem le apaga a marca depois de usar.
public class CapturaClique : MonoBehaviour, IPointerDownHandler
{
    public bool Clicou;

    public void OnPointerDown(PointerEventData dados)
    {
        Clicou = true;
    }
}
