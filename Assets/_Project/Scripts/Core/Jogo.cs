using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace JogoDasSilabas
{
    /// <summary>
    /// Ponto de entrada. Monta câmera, Canvas, cenário, a Pipoca e controla a troca de telas.
    /// Basta apertar Play em qualquer cena: se não houver um Jogo, ele se cria sozinho.
    /// </summary>
    public partial class Jogo : MonoBehaviour
    {
        public static Jogo I { get; private set; }

        public Pipoca Pipoca { get; private set; }
        public Canvas Canvas { get; private set; }
        public RectTransform Raiz { get; private set; }

        RectTransform camadaTelas, camadaPipoca, camadaInterprete, camadaEfeitos;
        RectTransform telaAtual;
        bool trocando;

        public static readonly Vector2 Resolucao = new Vector2(1920, 1080);

        /// <summary>Largura real do Canvas (maior que 1920 em celular 20:9, quando a altura manda).</summary>
        public static float LarguraTela => I != null && I.Raiz != null && I.Raiz.rect.width > 0f ? I.Raiz.rect.width : Resolucao.x;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void AutoIniciar()
        {
            if (FindAnyObjectByType<Jogo>() == null) new GameObject("Jogo").AddComponent<Jogo>();
        }

        void Awake()
        {
            if (I != null && I != this)
            {
                Destroy(gameObject);
                return;
            }
            I = this;
#if !UNITY_WEBGL
            Application.targetFrameRate = 60; // no WebGL o navegador cadencia os quadros (requestAnimationFrame)
#endif
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            Som.Criar();
            GarantirCamera();
            GarantirEventSystem();
            MontarCanvas();
        }

        void Start() => StartCoroutine(Inicio());

        // guarda o tempo de uso e o progresso quando o app vai para o segundo plano ou fecha
        void OnApplicationPause(bool pausado)
        {
            if (pausado)
            {
                Perfis.AcumularTempo();
                Perfis.Salvar();
            }
            else Perfis.RecomecarContagem();
        }

        void OnApplicationQuit()
        {
            Perfis.AcumularTempo();
            Perfis.Salvar();
        }

        /// <summary>
        /// Primeiro a tela inicial (Iniciar / Iniciar Libras / Iniciar Modo Calmo). O vídeo de abertura
        /// só toca depois da escolha, e no Modo Calmo não toca sozinho (nada de estímulo forte logo de cara).
        /// </summary>
        IEnumerator Inicio()
        {
            Som.I.TocarMusica("tema_menu");
            MostrarAbertura();
            yield break;
        }

        void GarantirCamera()
        {
            if (Camera.main != null)
            {
                // sem AudioListener na cena o jogo fica mudo
                if (FindAnyObjectByType<AudioListener>() == null) Camera.main.gameObject.AddComponent<AudioListener>();
                return;
            }
            var go = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            go.tag = "MainCamera";
            var cam = go.GetComponent<Camera>();
            cam.orthographic = true;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Cores.Ceu;
        }

        void GarantirEventSystem()
        {
            if (FindAnyObjectByType<EventSystem>() != null) return;
            var go = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM
            go.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
            go.AddComponent<StandaloneInputModule>();
#endif
        }

        void MontarCanvas()
        {
            var go = new GameObject("Canvas", typeof(RectTransform));
            go.layer = 5;
            go.transform.SetParent(transform, false);
            Canvas = go.AddComponent<Canvas>();
            Canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = Resolucao;
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            go.AddComponent<AjusteDeTela>();
            go.AddComponent<GraphicRaycaster>();
            Raiz = (RectTransform)go.transform;

            var cenario = UIKit.Novo("Cenario", Raiz).Esticar();
            cenario.gameObject.AddComponent<Cenario>().Montar();

            // área segura (notch de celular)
            var seguro = UIKit.Novo("AreaSegura", Raiz).Esticar();
            seguro.gameObject.AddComponent<AreaSegura>();

            camadaTelas = UIKit.Novo("Telas", seguro).Esticar();
            camadaPipoca = UIKit.Novo("CamadaPipoca", seguro).Esticar();
            camadaEfeitos = UIKit.Novo("Efeitos", Raiz).Esticar();
            // por cima dos efeitos: o véu das comemorações escurecia o intérprete justo quando ele sinalizava o prêmio
            var seguroInterprete = UIKit.Novo("AreaSeguraInterprete", Raiz).Esticar();
            seguroInterprete.gameObject.AddComponent<AreaSegura>();
            camadaInterprete = UIKit.Novo("CamadaInterprete", seguroInterprete).Esticar();

            Pipoca = Pipoca.Criar(camadaPipoca);
            Interprete.Criar(camadaInterprete); // avatar de Libras no canto inferior direito (versões em Libras)
        }

        /// <summary>Coloca a Pipoca num ponto da tela (âncora 0..1). balaoCima: o balão em cima da cabeça, não do lado.</summary>
        public void PosicionarPipoca(Vector2 ancora, float escala, bool balaoDireita = true, bool visivel = true, bool balaoCima = false)
        {
            var rt = (RectTransform)Pipoca.transform;
            rt.gameObject.SetActive(visivel);
            rt.anchorMin = rt.anchorMax = ancora;
            rt.pivot = new Vector2(0.5f, 0f);
            Anim.Mover(rt, Vector2.zero, 0.5f, Ease.OutBack);
            rt.localScale = Vector3.one * escala;
            if (balaoCima) Pipoca.BalaoCima(ancora.x * camadaPipoca.rect.width, escala);
            else Pipoca.BalaoDireita(balaoDireita);
        }

        public RectTransform CamadaEfeitos => camadaEfeitos;

        /// <summary>Troca de tela com fade. "montar" recebe a raiz da nova tela.</summary>
        public void TrocarTela(Action<RectTransform> montar)
        {
            if (trocando) return;
            StartCoroutine(Trocar(montar));
        }

        IEnumerator Trocar(Action<RectTransform> montar)
        {
            trocando = true;
            Som.I.Calar();
            Pipoca.Calar(); // não deixa o balão (e a pose) da tela anterior para trás
            Som.I.Efeito("transicao", 0f);
            if (telaAtual != null)
            {
                var cgVelho = telaAtual.GetComponent<CanvasGroup>();
                cgVelho.blocksRaycasts = false;
                yield return Anim.Fade(cgVelho, 0f, 0.2f);
                telaAtual.gameObject.SetActive(false); // para já as rotinas da tela velha
                Destroy(telaAtual.gameObject);
                // uma fala da tela velha pode ter começado durante o fade: sem isto o balão ficaria preso
                Som.I.Calar();
                Pipoca.Calar();
            }
            telaAtual = UIKit.Novo("Tela", camadaTelas).Esticar();
            var cg = telaAtual.gameObject.AddComponent<CanvasGroup>();
            cg.alpha = 0f;
            cg.blocksRaycasts = false; // um toque no fade-in fazia a ação do botão, mas a troca era ignorada
            try { montar(telaAtual); }
            catch (Exception e) { Debug.LogException(e); } // uma tela com erro não pode travar todas as trocas
            yield return Anim.Fade(cg, 1f, 0.25f);
            if (cg != null) cg.blocksRaycasts = true;
            trocando = false;
        }
    }

    /// <summary>Ajusta a área útil para não ficar sob o "notch" de celulares.</summary>
    public class AreaSegura : MonoBehaviour
    {
        Rect ultima;

        void Update()
        {
            var s = Screen.safeArea;
            if (s == ultima || Screen.width == 0) return;
            ultima = s;
            var rt = (RectTransform)transform;
            rt.anchorMin = new Vector2(s.x / Screen.width, s.y / Screen.height);
            rt.anchorMax = new Vector2((s.x + s.width) / Screen.width, (s.y + s.height) / Screen.height);
            rt.offsetMin = rt.offsetMax = Vector2.zero;
        }
    }

    /// <summary>
    /// Escolhe como a tela de 1920x1080 se encaixa no aparelho. Em telas mais largas
    /// que 16:9 (celular deitado, 19,5:9 ou 20:9) a altura manda, e sobra espaço dos lados.
    /// Em telas mais estreitas (tablet 4:3 ou 3:2) a largura manda, e sobra espaço em cima e embaixo.
    /// Assim nada fica cortado nas bordas.
    /// </summary>
    [RequireComponent(typeof(CanvasScaler))]
    public class AjusteDeTela : MonoBehaviour
    {
        CanvasScaler scaler;
        int largura, altura;

        void Awake() => scaler = GetComponent<CanvasScaler>();

        void Update()
        {
            if (Screen.width == largura && Screen.height == altura) return;
            largura = Screen.width; altura = Screen.height;
            if (largura == 0 || altura == 0) return;
            float aspecto = (float)largura / altura;
            float referencia = Jogo.Resolucao.x / Jogo.Resolucao.y;
            scaler.matchWidthOrHeight = aspecto >= referencia ? 1f : 0f;
        }
    }
}
