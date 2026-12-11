using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace JogoDasSilabas.EditorTools
{
    public static class MenuJogo
    {
        const string CaminhoCena = "Assets/_Project/Scenes/Principal.unity";

        /// <summary>Cria a cena principal (câmera + Jogo) e coloca nas Build Settings.</summary>
        [MenuItem("Jogo das Sílabas/Criar cena principal")]
        public static void CriarCena()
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
            Debug.Log("Cena criada em " + CaminhoCena + " — aperte Play!");
        }

        [MenuItem("Jogo das Sílabas/Apagar progresso salvo")]
        public static void ApagarProgresso()
        {
            PlayerPrefs.DeleteAll();
            Debug.Log("Progresso apagado.");
        }

        [MenuItem("Jogo das Sílabas/Reimportar arte e sons")]
        public static void Reimportar()
        {
            AssetDatabase.ImportAsset("Assets/_Project/Resources", ImportAssetOptions.ImportRecursive | ImportAssetOptions.ForceUpdate);
        }
    }
}
