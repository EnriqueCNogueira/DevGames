using NUnit.Framework;
using UnityEngine;

public class VolumeTestes
{
    [Test]
    public void PerfilNovoComecaComMusicaEm60EEfeitosEm80()
    {
        Perfil p = new Perfil();

        Assert.AreEqual(0.6f, p.volumeMusica, 0.0001f);
        Assert.AreEqual(0.8f, p.volumeEfeitos, 0.0001f);
    }

    [Test]
    public void VolumeFicaEntreZeroEUm()
    {
        Perfil p = new Perfil();

        p.MudarVolumes(1.5f, -0.2f);

        Assert.AreEqual(1f, p.volumeMusica);
        Assert.AreEqual(0f, p.volumeEfeitos);
    }

    [Test]
    public void VolumeVoltaIgualDepoisDeSalvar()
    {
        Perfil p = new Perfil();
        p.MudarVolumes(0.25f, 0.5f);

        Perfil lido = JsonUtility.FromJson<Perfil>(JsonUtility.ToJson(p));

        Assert.AreEqual(0.25f, lido.volumeMusica, 0.0001f);
        Assert.AreEqual(0.5f, lido.volumeEfeitos, 0.0001f);
    }

    [Test]
    public void SaveAntigoSemVolumeCarregaOsValoresIniciais()
    {
        // perfil salvo antes de o jogo ter som
        Perfil lido = JsonUtility.FromJson<Perfil>("{\"moedas\":120,\"estoque\":[1,0,0,0],\"evolucoes\":[]}");

        Assert.AreEqual(120, lido.moedas);
        Assert.AreEqual(0.6f, lido.volumeMusica, 0.0001f);
        Assert.AreEqual(0.8f, lido.volumeEfeitos, 0.0001f);
    }
}
