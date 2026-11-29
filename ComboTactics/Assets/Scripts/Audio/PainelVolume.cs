using UnityEngine;
using UnityEngine.UI;

// Painel com os dois controles de volume (musica e efeitos). O valor vale na hora
// e fica salvo no perfil quando o painel fecha.
public class PainelVolume : MonoBehaviour
{
    public Slider controleMusica;
    public Slider controleEfeitos;

    void Awake()
    {
        controleMusica.onValueChanged.AddListener(_ => Mudar());
        controleEfeitos.onValueChanged.AddListener(_ => Mudar());
    }

    void OnEnable()
    {
        Perfil perfil = PerfilSalvo.Atual;
        controleMusica.SetValueWithoutNotify(perfil.volumeMusica);
        controleEfeitos.SetValueWithoutNotify(perfil.volumeEfeitos);
    }

    void OnDisable()
    {
        PerfilSalvo.Salvar();
    }

    void Mudar()
    {
        PerfilSalvo.Atual.MudarVolumes(controleMusica.value, controleEfeitos.value);
        TocadorAudio.Instancia.AplicarVolumes();
    }
}
