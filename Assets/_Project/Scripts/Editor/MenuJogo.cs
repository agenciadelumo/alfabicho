using System;
using System.Reflection;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace JogoDasSilabas.EditorTools
{
    public static class MenuJogo
    {
        const string CaminhoCena = "Assets/_Project/Scenes/Principal.unity";

        /// <summary>Cria a cena principal (câmera + Jogo) e coloca nas Build Settings.</summary>
        [MenuItem("Alfabicho/Criar cena principal")]
        public static void CriarCena()
        {
            // NewScene(Single) descartaria sem aviso o que estiver aberto e não salvo
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            MontarCena();
            Debug.Log("Cena criada em " + CaminhoCena + " — aperte Play!");
        }

        /// <summary>Cria e salva a cena principal sem perguntar nada (usado também pela compilação automática).</summary>
        public static void MontarCena()
        {
            var cena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var cam = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            cam.tag = "MainCamera";
            var c = cam.GetComponent<Camera>();
            c.orthographic = true;
            c.clearFlags = CameraClearFlags.SolidColor;
            c.backgroundColor = new Color(0.75f, 0.9f, 1f);
            new GameObject("Jogo").AddComponent<Jogo>();
            System.IO.Directory.CreateDirectory("Assets/_Project/Scenes");
            EditorSceneManager.SaveScene(cena, CaminhoCena);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(CaminhoCena, true) };
        }

        /// <summary>
        /// Deixa o projeto pronto de uma vez: TextMesh Pro Essentials, dados do produto (Alfabicho / Delumo),
        /// orientação paisagem e a cena principal. Pode ser chamado pela linha de comando:
        /// unity run &lt;projeto&gt; -- -executeMethod JogoDasSilabas.EditorTools.MenuJogo.PrepararProjeto
        /// </summary>
        [MenuItem("Alfabicho/Preparar projeto (tudo)")]
        public static void PrepararProjeto()
        {
            ImportarEssenciaisTMP();
            ConfigurarProduto();
            CriarCena();
            AssetDatabase.SaveAssets();
            Debug.Log("Alfabicho: projeto preparado. Aperte Play!");
        }

        /// <summary>Nome, empresa, identificador, orientação e ícone do Alfabicho.</summary>
        public static void ConfigurarProduto()
        {
            PlayerSettings.productName = "Alfabicho";
            PlayerSettings.companyName = "Delumo";
            foreach (var alvo in new[] { NamedBuildTarget.Android, NamedBuildTarget.iOS, NamedBuildTarget.Standalone })
                PlayerSettings.SetApplicationIdentifier(alvo, "com.delumo.alfabicho");
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.runInBackground = false;
            // WebGL: se o servidor não mandar o cabeçalho Content-Encoding, o build comprimido não abre
            PlayerSettings.WebGL.decompressionFallback = true;

            var icone = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/_Project/Resources/Marca/icone_alfabicho.png");
            if (icone != null) PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { icone }, IconKind.Any);
        }

        /// <summary>Importa o pacote "TMP Essential Resources" se ainda não estiver no projeto.</summary>
        public static void ImportarEssenciaisTMP()
        {
            if (AssetDatabase.FindAssets("t:TMP_Settings").Length > 0) return;
            // por reflexão: o nome do assembly do editor do TMP mudou entre versões do Unity
            Type t = null;
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                t = asm.GetType("TMPro.TMP_PackageResourceImporter");
                if (t != null) break;
            }
            var m = t?.GetMethod("ImportResources", BindingFlags.Public | BindingFlags.Static);
            if (m == null)
            {
                Debug.LogWarning("Não achei o importador do TextMesh Pro. Use Window → TextMeshPro → Import TMP Essential Resources.");
                return;
            }
            m.Invoke(null, new object[] { true, false, false });
            AssetDatabase.Refresh();
            Debug.Log("TMP Essential Resources importados.");
        }

        [MenuItem("Alfabicho/Apagar progresso salvo")]
        public static void ApagarProgresso()
        {
            PlayerPrefs.DeleteAll();
            Debug.Log("Progresso apagado.");
        }

        /// <summary>Cria o perfil com o alfabeto todo feito e escreve o texto dele no Console (ver Tools/testes/perfis/LEIA-ME.md).</summary>
        [MenuItem("Alfabicho/Criar perfil de A a Z")]
        public static void CriarPerfilDeAaZ()
        {
            var c = PerfisDeExemplo.DeAaZ();
            if (c == null) Debug.LogWarning("Já existe o perfil \"Teste A a Z\", ou o aparelho já tem 6 crianças.");
            else Debug.Log(JsonUtility.ToJson(c, true));
        }

        [MenuItem("Alfabicho/Reimportar arte e sons")]
        public static void Reimportar()
        {
            AssetDatabase.ImportAsset("Assets/_Project/Resources", ImportAssetOptions.ImportRecursive | ImportAssetOptions.ForceUpdate);
        }
    }
}
