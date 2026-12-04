using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Toca as musicas e os efeitos do jogo. Existe um so: ele se cria quando o jogo abre
// e continua vivo entre as cenas, por isso a musica nao reinicia ao ir do Menu para a
// Selecao. Os sons sao carregados pelo nome, a partir de Resources/Audio.
//
// No navegador o som so comeca depois do primeiro clique na pagina; o Unity cuida disso.
public class TocadorAudio : MonoBehaviour
{
    static TocadorAudio instancia;

    AudioSource fonteMusica;
    AudioSource fonteEfeitos;
    AudioListener ouvinte; // so liga nas cenas que nao tem um (Menu, Selecao e Loja)
    string musicaAtual;
    readonly Dictionary<string, AudioClip> carregados = new Dictionary<string, AudioClip>();

    public static TocadorAudio Instancia
    {
        get
        {
            if (instancia == null)
                Criar();
            return instancia;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Criar()
    {
        if (instancia != null)
            return;
        GameObject objeto = new GameObject("TocadorAudio");
        DontDestroyOnLoad(objeto);
        instancia = objeto.AddComponent<TocadorAudio>();
    }

    void Awake()
    {
        fonteMusica = gameObject.AddComponent<AudioSource>();
        fonteMusica.playOnAwake = false;
        fonteMusica.loop = true;

        fonteEfeitos = gameObject.AddComponent<AudioSource>();
        fonteEfeitos.playOnAwake = false;

        ouvinte = gameObject.AddComponent<AudioListener>();

        AplicarVolumes();
        SceneManager.sceneLoaded += AoAbrirCena;
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= AoAbrirCena;
    }

    void AoAbrirCena(Scene cena, LoadSceneMode modo)
    {
        AjustarOuvinte();
        string musica = CatalogoSons.MusicaDaCena(cena.name);
        if (musica != null)
            TocarMusica(musica);
        LigarBotoes();
    }

    // Sem um AudioListener na cena nada se ouve. A camera da Batalha tem o dela; as do
    // Menu, da Selecao e da Loja nao. O tocador liga o proprio so quando a cena nao tem
    // nenhum, para nunca ficarem dois ligados ao mesmo tempo.
    void AjustarOuvinte()
    {
        bool cenaTemOuvinte = false;
        foreach (AudioListener a in FindObjectsByType<AudioListener>(FindObjectsSortMode.None))
        {
            if (a != ouvinte && a.enabled)
                cenaTemOuvinte = true;
        }
        ouvinte.enabled = !cenaTemOuvinte;
    }

    // todo botao da cena faz um som ao ser clicado (Voltar e Confirmar tem o seu)
    void LigarBotoes()
    {
        foreach (Button botao in FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            string som = CatalogoSons.SomDoBotao(botao.name);
            botao.onClick.AddListener(() => TocarEfeito(som));
        }
    }

    // a mesma musica que ja esta tocando continua de onde estava
    public void TocarMusica(string nome, bool repetir = true)
    {
        if (nome == musicaAtual && fonteMusica.isPlaying)
            return;

        AudioClip clip = Carregar(nome);
        if (clip == null)
            return;

        musicaAtual = nome;
        fonteMusica.clip = clip;
        fonteMusica.loop = repetir;
        fonteMusica.Play();
    }

    public void TocarEfeito(string nome)
    {
        AudioClip clip = Carregar(nome);
        if (clip != null)
            fonteEfeitos.PlayOneShot(clip);
    }

    public void TocarEfeitos(List<string> nomes)
    {
        foreach (string nome in nomes)
            TocarEfeito(nome);
    }

    // chamado quando o jogador mexe no volume
    public void AplicarVolumes()
    {
        Perfil perfil = PerfilSalvo.Atual;
        fonteMusica.volume = perfil.volumeMusica;
        fonteEfeitos.volume = perfil.volumeEfeitos;
    }

    AudioClip Carregar(string nome)
    {
        if (carregados.TryGetValue(nome, out AudioClip clip))
            return clip;

        clip = Resources.Load<AudioClip>(CatalogoSons.Caminho(nome));
        if (clip == null)
            Debug.LogWarning("Som nao encontrado: " + nome);
        carregados[nome] = clip; // guarda ate o "nao achei", para avisar uma vez so
        return clip;
    }
}
