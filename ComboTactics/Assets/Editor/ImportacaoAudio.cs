using UnityEditor;
using UnityEngine;

// Configura sozinho a importacao dos sons de Resources/Audio, para o jogo ficar leve
// no navegador: musicas comprimidas e carregadas em segundo plano; efeitos e vozes
// curtos descomprimidos na memoria (tocam sem atraso), em 22 kHz.
public class ImportacaoAudio : AssetPostprocessor
{
    const string PASTA = "Assets/Resources/Audio";

    void OnPreprocessAudio()
    {
        if (!assetPath.StartsWith(PASTA))
            return;

        AudioImporter importador = (AudioImporter)assetImporter;
        importador.forceToMono = true;

        AudioImporterSampleSettings config = importador.defaultSampleSettings;
        config.compressionFormat = AudioCompressionFormat.Vorbis;
        if (assetPath.Contains("/Musicas/"))
        {
            config.loadType = AudioClipLoadType.CompressedInMemory;
            config.quality = 0.5f;
            importador.loadInBackground = true;
        }
        else
        {
            config.loadType = AudioClipLoadType.DecompressOnLoad;
            config.quality = 0.7f;
            config.sampleRateSetting = AudioSampleRateSetting.OverrideSampleRate;
            config.sampleRateOverride = 22050;
        }
        importador.defaultSampleSettings = config;
    }

    // os sons que entraram antes deste script precisam ser importados de novo
    [MenuItem("Combo Tactics/Reimportar audio")]
    static void Reimportar()
    {
        AssetDatabase.ImportAsset(PASTA, ImportAssetOptions.ImportRecursive | ImportAssetOptions.ForceUpdate);
        Debug.Log("Sons de " + PASTA + " reimportados.");
    }
}
