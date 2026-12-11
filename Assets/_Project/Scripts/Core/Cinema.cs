using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace JogoDasSilabas
{
    /// <summary>
    /// Toca os vídeos de abertura, de cada fase e de encerramento (HappyWan, sem áudio próprio).
    /// Os arquivos ficam em Assets/StreamingAssets/Videos/&lt;nome&gt;.mp4 para funcionar em todas as
    /// plataformas, inclusive WebGL (que só toca vídeo por URL).
    /// Se o vídeo não existir ou der erro, o jogo segue normalmente: nada trava por falta de vídeo.
    /// </summary>
    public static class Cinema
    {
        public const string Abertura = "abertura";
        public const string Encerramento = "encerramento";
        public static string Fase(string regiao) => "fase_" + regiao;

        public static bool Tocando { get; private set; }

        public static string Url(string nome)
        {
            string raiz = Application.streamingAssetsPath;
            // em Android/WebGL streamingAssetsPath já é uma URL (jar:file:// ou http)
            return raiz + "/Videos/" + nome + ".mp4";
        }

        /// <summary>Em plataformas com arquivo local dá para saber antes; nas outras só tentando.</summary>
        public static bool TalvezExista(string nome)
        {
#if UNITY_WEBGL || UNITY_ANDROID
            return true;
#else
            return System.IO.File.Exists(Url(nome));
#endif
        }

        // "já vi este vídeo" é por criança: cada uma assiste à chegada em cada região uma vez
        static string Chave(string nome) => "video_" + (Perfis.AtualSeHouver?.id ?? "geral") + "_" + nome;
        public static bool Visto(string nome) => PlayerPrefs.GetInt(Chave(nome), 0) == 1;
        public static void MarcarVisto(string nome)
        {
            PlayerPrefs.SetInt(Chave(nome), 1);
            PlayerPrefs.Save();
        }

        /// <summary>
        /// Toca um vídeo em tela cheia por cima de tudo. Dá para pular (botão ou toque) depois de
        /// <paramref name="pularApos"/> segundos. Termina quando o vídeo acaba, é pulado ou falha.
        /// </summary>
        public static IEnumerator Tocar(string nome, float pularApos = 1f)
        {
            if (Tocando || Jogo.I == null || !TalvezExista(nome)) yield break;
            Tocando = true;

            var raiz = UIKit.Novo("Cinema_" + nome, Jogo.I.Raiz).Esticar();
            raiz.SetAsLastSibling();
            var cg = raiz.gameObject.AddComponent<CanvasGroup>();
            cg.alpha = 0f;

            var fundo = raiz.gameObject.AddComponent<Image>();
            fundo.color = Color.black; // também bloqueia toques nas telas de baixo

            var rt = new RenderTexture(1920, 1080, 0) { name = "Cinema" };
            var tela = UIKit.Novo("Video", raiz);
            var raw = tela.gameObject.AddComponent<RawImage>();
            raw.texture = rt;
            raw.raycastTarget = false;
            var fit = tela.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fit.aspectRatio = 16f / 9f;

            var vp = raiz.gameObject.AddComponent<VideoPlayer>();
            vp.playOnAwake = false;
            vp.source = VideoSource.Url;
            vp.url = Url(nome);
            vp.renderMode = VideoRenderMode.RenderTexture;
            vp.targetTexture = rt;
            vp.audioOutputMode = VideoAudioOutputMode.None;
            vp.isLooping = false;
            vp.skipOnDrop = true;
            vp.waitForFirstFrame = true;

            bool fim = false, pronto = false, erro = false;
            vp.prepareCompleted += _ => pronto = true;
            vp.loopPointReached += _ => fim = true;
            vp.errorReceived += (_, msg) => { erro = true; Debug.LogWarning($"Vídeo '{nome}' não tocou: {msg}"); };

            // botão "Pular" (aparece depois de um instante para não ser tocado sem querer)
            var pular = UIKit.Botao(raiz, "Pular", new Vector2(300, 130), Cores.Creme, () => fim = true, "Pular", Pele.IcPlay);
            ((RectTransform)pular.transform).Posicionar(new Vector2(1f, 0f), new Vector2(300, 130), new Vector2(-190, 105));
            pular.gameObject.SetActive(false);

            vp.Prepare();
            float espera = 0f;
            while (!pronto && !erro && espera < 10f)
            {
                espera += Time.unscaledDeltaTime;
                yield return null;
            }

            if (pronto && !erro)
            {
                vp.Play();
                Anim.Fade(cg, 1f, 0.35f);
                float t = 0f;
                double duracao = vp.length > 0 ? vp.length : 60.0;
                while (!fim && !erro && t < duracao + 2f)
                {
                    t += Time.unscaledDeltaTime;
                    if (t > pularApos && !pular.gameObject.activeSelf)
                    {
                        pular.gameObject.SetActive(true);
                        Anim.Pop(pular.transform);
                    }
                    yield return null;
                }
                yield return Anim.Fade(cg, 0f, 0.35f);
            }

            if (vp != null) vp.Stop();
            UnityEngine.Object.Destroy(raiz.gameObject);
            rt.Release();
            UnityEngine.Object.Destroy(rt);
            Tocando = false;
        }
    }

    public partial class Jogo
    {
        /// <summary>
        /// Se a criança ainda não viu o vídeo <paramref name="nome"/>, toca e depois chama
        /// <paramref name="depois"/>, devolvendo true (quem chamou deve parar ali).
        /// </summary>
        bool VideoAntes(string nome, Action depois)
        {
            if (Cinema.Tocando || Cinema.Visto(nome) || !Cinema.TalvezExista(nome)) return false;
            StartCoroutine(TocarEntao(nome, depois));
            return true;
        }

        IEnumerator TocarEntao(string nome, Action depois)
        {
            Cinema.MarcarVisto(nome); // marca antes: se o vídeo falhar, não tenta de novo em laço
            yield return Cinema.Tocar(nome);
            depois?.Invoke();
        }
    }
}
