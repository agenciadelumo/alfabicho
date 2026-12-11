using UnityEditor;
using UnityEngine;

namespace JogoDasSilabas.EditorTools
{
    /// <summary>
    /// Ajusta a importação automaticamente:
    ///  • imagens em _Project/Resources e _Project/Art → Sprite, sem mipmaps, transparência;
    ///  • música → streaming; efeitos e voz → curtos, descomprimidos ao carregar, mono.
    /// </summary>
    public class ImportadorDeAssets : AssetPostprocessor
    {
        static bool NoProjeto(string caminho) =>
            caminho.StartsWith("Assets/_Project/Resources/") || caminho.StartsWith("Assets/_Project/Art/");

        void OnPreprocessTexture()
        {
            if (!NoProjeto(assetPath) || assetPath.Contains("/_Fontes/")) return;
            var ti = (TextureImporter)assetImporter;
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.mipmapEnabled = false;
            ti.alphaIsTransparency = true;
            ti.alphaSource = TextureImporterAlphaSource.FromInput;
            ti.wrapMode = TextureWrapMode.Clamp;
            ti.filterMode = FilterMode.Bilinear;
            ti.maxTextureSize = assetPath.Contains("/Cenarios/") ? 2048 : 1024;
            ti.textureCompression = TextureImporterCompression.Compressed;
            ti.crunchedCompression = true;
            ti.compressionQuality = 60;
        }

        void OnPreprocessAudio()
        {
            if (!NoProjeto(assetPath)) return;
            var ai = (AudioImporter)assetImporter;
            var s = ai.defaultSampleSettings;
            if (assetPath.Contains("/Musica/"))
            {
                s.loadType = AudioClipLoadType.Streaming;
                s.compressionFormat = AudioCompressionFormat.Vorbis;
                s.quality = 0.6f;
            }
            else
            {
                ai.forceToMono = true;
                s.loadType = AudioClipLoadType.DecompressOnLoad;
                s.compressionFormat = AudioCompressionFormat.Vorbis;
                s.quality = 0.7f;
            }
            ai.defaultSampleSettings = s;
        }
    }
}
