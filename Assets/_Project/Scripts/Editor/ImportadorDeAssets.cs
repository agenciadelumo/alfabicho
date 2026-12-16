using UnityEditor;
using UnityEngine;

namespace JogoDasSilabas.EditorTools
{
    /// <summary>
    /// Ajusta a importação automaticamente:
    ///  • imagens em _Project/Resources e _Project/Art → Sprite, transparência (mipmaps só nos personagens e figuras 3D);
    ///  • música → streaming; efeitos e voz → curtos, descomprimidos ao carregar, mono.
    /// </summary>
    public class ImportadorDeAssets : AssetPostprocessor
    {
        static bool NoProjeto(string caminho) =>
            caminho.StartsWith("Assets/_Project/Resources/") || caminho.StartsWith("Assets/_Project/Art/");

        // mudou a regra de importação? suba o número para o Unity reimportar as imagens
        public override uint GetVersion() => 4;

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
            ti.maxTextureSize = assetPath.Contains("/Cenarios/") || assetPath.Contains("/Marca/") ? 2048 : 1024;
            ti.textureCompression = TextureImporterCompression.Compressed;
            ti.crunchedCompression = true;
            // arte 3D de pelúcia (sombreado suave): crunch mais alto para não manchar os degradês
            bool arte3d = assetPath.Contains("/Letras/") || assetPath.Contains("/Bichos/") || assetPath.Contains("/Mascote/")
                || assetPath.Contains("/Palavras/") || assetPath.Contains("/Cenarios/");
            ti.compressionQuality = arte3d ? 85 : 60;
            // personagens e figuras 3D aparecem menores que o arquivo e se mexem (respiram):
            // sem mipmaps o pelo fino "ferve" e parece tremer. Com mipmaps (trilinear) fica liso.
            bool personagem = assetPath.Contains("/Letras/") || assetPath.Contains("/Bichos/")
                || assetPath.Contains("/Mascote/") || assetPath.Contains("/Palavras/");
            if (personagem)
            {
                // Figuras 3D: vêm numa tela quadrada em potência de 2 (Tools/preparar_texturas.py), porque no
                // navegador só assim comprimem com mipmaps. Sem isso ficavam descomprimidas (182 MB de download).
                // Entram como textura comum e o jogo recorta o desenho (Arte.Carregar + Data/recortes.json).
                ti.textureType = TextureImporterType.Default;
                ti.npotScale = TextureImporterNPOTScale.None;
                ti.mipmapEnabled = true;
                ti.mipmapFilter = TextureImporterMipFilter.KaiserFilter; // Kaiser: mais nítido que o Box
                ti.filterMode = FilterMode.Trilinear;
            }

            // kit de interface: bordas 9-slice vindas de Resources/UI/ui_kit.json
            if (assetPath.Contains("/Resources/UI/"))
            {
                ti.spriteImportMode = SpriteImportMode.Single;
                ti.textureCompression = TextureImporterCompression.CompressedHQ;
                ti.crunchedCompression = false;
                var b = BordaDoKit(assetPath);
                if (b != Vector4.zero)
                {
                    var cfg = new TextureImporterSettings();
                    ti.ReadTextureSettings(cfg);
                    cfg.spriteMeshType = SpriteMeshType.FullRect;
                    cfg.spriteBorder = b;
                    ti.SetTextureSettings(cfg);
                }
            }
        }

        /// <summary>Lê a borda [esq, baixo, dir, cima] do sprite no manifesto do kit.</summary>
        static Vector4 BordaDoKit(string caminho)
        {
            const string raiz = "Assets/_Project/Resources/UI/";
            var json = System.IO.Path.Combine(raiz, "ui_kit.json");
            if (!System.IO.File.Exists(json)) return Vector4.zero;
            string nome = caminho.Substring(raiz.Length);
            nome = nome.Substring(0, nome.Length - System.IO.Path.GetExtension(nome).Length);
            string s = System.IO.File.ReadAllText(json);
            int i = s.IndexOf("\"" + nome + "\": {", System.StringComparison.Ordinal);
            if (i < 0) return Vector4.zero;
            int a = s.IndexOf("\"borda\"", i, System.StringComparison.Ordinal);
            int fim = s.IndexOf('}', i); // a borda tem que ser desta entrada, não da seguinte
            if (a < 0 || (fim >= 0 && a > fim)) return Vector4.zero;
            a = s.IndexOf('[', a);
            int b = a < 0 ? -1 : s.IndexOf(']', a);
            if (a < 0 || b < 0) return Vector4.zero;
            var p = s.Substring(a + 1, b - a - 1).Split(',');
            if (p.Length != 4) return Vector4.zero;
            float F(string t) => float.Parse(t.Trim(), System.Globalization.CultureInfo.InvariantCulture);
            return new Vector4(F(p[0]), F(p[1]), F(p[2]), F(p[3]));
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
                // A voz já chega em MP3 96k (Tools/montar_voz.py); com 0.7 o build a regravava maior que a
                // fonte (18 MB viravam 27,7 MB). 0.5 ainda fica acima de 96k e deixa a fala igual de clara.
                s.quality = assetPath.Contains("/Voz/") ? 0.5f : 0.7f;
            }
            ai.defaultSampleSettings = s;
        }
    }
}
