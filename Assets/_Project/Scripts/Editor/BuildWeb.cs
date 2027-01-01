using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace JogoDasSilabas.EditorTools
{
    /// <summary>
    /// Compila o Alfabicho para navegador sem nenhum clique (usado pelo GitHub Actions):
    ///   Unity -batchmode -buildTarget WebGL -executeMethod JogoDasSilabas.EditorTools.BuildWeb.Build [-customBuildPath pasta]
    /// Importa o TMP Essentials, configura o produto, monta a cena e gera a pasta WebGL.
    /// </summary>
    public static class BuildWeb
    {
        const string Cena = "Assets/_Project/Scenes/Principal.unity";

        [MenuItem("Alfabicho/Compilar para navegador (WebGL)")]
        public static void BuildPeloMenu() => Compilar("Builds/WebGL", false);

        public static void Build() => Compilar(Argumento("-customBuildPath") ?? "build/WebGL/WebGL", true);

        static void Compilar(string saida, bool sairComErro)
        {
            try
            {
                ConferirPerfis.Conferir(); // perfil antigo que perderia progresso: para aqui
                GarantirTMP();
                MenuJogo.ConfigurarProduto();
                ConfigurarWeb();
                MenuJogo.MontarCena();
                AssetDatabase.SaveAssets();

                var rel = BuildPipeline.BuildPlayer(new BuildPlayerOptions
                {
                    scenes = new[] { Cena },
                    locationPathName = saida,
                    target = BuildTarget.WebGL,
                    options = BuildOptions.None,
                });
                var r = rel.summary;
                Debug.Log($"Alfabicho WebGL: {r.result}, {r.totalSize / (1024f * 1024f):0.0} MB, {r.totalErrors} erros, em {r.totalTime} → {saida}");
                if (r.result != BuildResult.Succeeded) throw new Exception("compilação falhou: " + r.result);
            }
            catch (Exception e)
            {
                Debug.LogError("Alfabicho WebGL: " + e);
                if (sairComErro) EditorApplication.Exit(1);
                else throw;
            }
        }

        static void ConfigurarWeb()
        {
            // gzip + descompressão no navegador: abre em qualquer servidor, sem depender de cabeçalhos
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
            PlayerSettings.WebGL.decompressionFallback = true;
            PlayerSettings.WebGL.dataCaching = true;
            PlayerSettings.WebGL.nameFilesAsHashes = true; // nome novo a cada versão: o cache nunca serve arquivo velho
            PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.ExplicitlyThrownExceptionsOnly;
            if (File.Exists("Assets/WebGLTemplates/Alfabicho/index.html"))
                PlayerSettings.WebGL.template = "PROJECT:Alfabicho";
            PlayerSettings.SplashScreen.backgroundColor = new Color(0.75f, 0.9f, 1f);
            // Sem a tela "Made with Unity" (opcional desde o Unity 6): a tela de carregamento já é a da cidade,
            // e o logotipo dela pesava 2,7 MB no download.
            PlayerSettings.SplashScreen.show = false;
            PlayerSettings.colorSpace = ColorSpace.Gamma;
            AtivarAsDuasEntradas();
        }

        /// <summary>"Active Input Handling = Both": funciona com ou sem o pacote Input System.</summary>
        static void AtivarAsDuasEntradas()
        {
            var get = typeof(PlayerSettings).GetMethod("GetSerializedObject", BindingFlags.NonPublic | BindingFlags.Static);
            if (!(get?.Invoke(null, null) is SerializedObject so)) return;
            var p = so.FindProperty("activeInputHandler");
            if (p == null || p.intValue == 2) return;
            p.intValue = 2;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // ---------- TextMesh Pro Essentials ----------

        /// <summary>
        /// O importador oficial do TMP é assíncrono no batchmode e às vezes só termina depois da compilação.
        /// Aqui o .unitypackage é descompactado direto em Assets/, de forma síncrona.
        /// </summary>
        static void GarantirTMP()
        {
            if (TemTMP()) return;
            var pacote = AcharPacoteTMP();
            if (pacote != null)
            {
                int n = ExtrairUnityPackage(pacote);
                AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
                Debug.Log($"TMP Essentials: {n} arquivos extraídos de {pacote}");
            }
            if (!TemTMP())
            {
                MenuJogo.ImportarEssenciaisTMP();
                AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            }
            if (!TemTMP()) throw new Exception("não consegui importar o TMP Essential Resources");
        }

        static bool TemTMP() => AssetDatabase.FindAssets("t:TMP_Settings").Length > 0;

        static string AcharPacoteTMP()
        {
            var raizes = new List<string>();
            foreach (var nome in new[] { "com.unity.ugui", "com.unity.textmeshpro" })
            {
                try { raizes.Add(Path.GetFullPath("Packages/" + nome)); } catch { }
                var info = UnityEditor.PackageManager.PackageInfo.FindForAssetPath("Packages/" + nome);
                if (info != null) raizes.Add(info.resolvedPath);
            }
            foreach (var r in raizes.Where(Directory.Exists).Distinct())
            {
                var achado = Directory.GetFiles(r, "*.unitypackage", SearchOption.AllDirectories)
                    .FirstOrDefault(f => Path.GetFileName(f).IndexOf("Essential", StringComparison.OrdinalIgnoreCase) >= 0);
                if (achado != null) return achado;
            }
            return null;
        }

        /// <summary>Um .unitypackage é um tar.gz com pastas &lt;guid&gt;/{pathname, asset, asset.meta}.</summary>
        static int ExtrairUnityPackage(string arquivo)
        {
            var porGuid = new Dictionary<string, Dictionary<string, byte[]>>();
            using (var fs = File.OpenRead(arquivo))
            using (var gz = new GZipStream(fs, CompressionMode.Decompress))
            {
                var cab = new byte[512];
                string nomeLongo = null;
                while (LerTudo(gz, cab, 512))
                {
                    if (cab.All(b => b == 0)) break;
                    string nome = Texto(cab, 0, 100);
                    string prefixo = Texto(cab, 345, 155);
                    if (prefixo.Length > 0) nome = prefixo + "/" + nome;
                    long tamanho = Convert.ToInt64(Texto(cab, 124, 12).Trim().Length == 0 ? "0" : Texto(cab, 124, 12).Trim(), 8);
                    char tipo = (char)cab[156];
                    var dados = new byte[tamanho];
                    if (!LerTudo(gz, dados, (int)tamanho)) break;
                    int resto = (int)((512 - tamanho % 512) % 512);
                    if (resto > 0) LerTudo(gz, new byte[resto], resto);

                    if (tipo == 'L') { nomeLongo = Encoding.UTF8.GetString(dados).TrimEnd('\0'); continue; }
                    if (tipo == 'x' || tipo == 'g') continue; // cabeçalhos PAX
                    if (nomeLongo != null) { nome = nomeLongo; nomeLongo = null; }
                    if (tipo != '0' && tipo != '\0') continue;

                    nome = nome.TrimStart('.', '/');
                    int barra = nome.IndexOf('/');
                    if (barra <= 0) continue;
                    string guid = nome.Substring(0, barra), parte = nome.Substring(barra + 1);
                    if (!porGuid.TryGetValue(guid, out var d)) porGuid[guid] = d = new Dictionary<string, byte[]>();
                    d[parte] = dados;
                }
            }

            int n = 0;
            foreach (var d in porGuid.Values)
            {
                if (!d.TryGetValue("pathname", out var pn) || !d.TryGetValue("asset", out var asset)) continue;
                string destino = Encoding.UTF8.GetString(pn).Split('\n')[0].Trim();
                if (!destino.StartsWith("Assets/") || destino.Contains("..")) continue;
                Directory.CreateDirectory(Path.GetDirectoryName(destino));
                File.WriteAllBytes(destino, asset);
                if (d.TryGetValue("asset.meta", out var meta)) File.WriteAllBytes(destino + ".meta", meta);
                n++;
            }
            return n;
        }

        static bool LerTudo(Stream s, byte[] buf, int n)
        {
            int lido = 0;
            while (lido < n)
            {
                int k = s.Read(buf, lido, n - lido);
                if (k <= 0) return false;
                lido += k;
            }
            return true;
        }

        static string Texto(byte[] b, int ini, int len)
        {
            int fim = ini;
            while (fim < ini + len && b[fim] != 0) fim++;
            return Encoding.UTF8.GetString(b, ini, fim - ini);
        }

        static string Argumento(string nome)
        {
            var a = Environment.GetCommandLineArgs();
            for (int i = 0; i < a.Length - 1; i++)
                if (a[i] == nome) return a[i + 1];
            return null;
        }
    }
}
