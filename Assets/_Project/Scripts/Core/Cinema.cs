using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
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

        // Modo Calmo: vídeos que a criança recusou ("Agora não") nesta sessão. Não pergunta de novo até
        // reabrir o jogo (e o vídeo não conta como visto). Fora do Modo Calmo fica sempre vazio.
        static readonly HashSet<string> recusados = new HashSet<string>();
        public static bool Recusado(string nome) => recusados.Contains(Chave(nome));
        public static void MarcarRecusado(string nome) => recusados.Add(Chave(nome));

        /// <summary>
        /// Toca um vídeo em tela cheia por cima de tudo. Dá para pular (botão ou toque) depois de
        /// <paramref name="pularApos"/> segundos. Termina quando o vídeo acaba, é pulado ou falha.
        /// </summary>
        public static IEnumerator Tocar(string nome, float pularApos = 1f)
        {
            if (Tocando || Jogo.I == null || !TalvezExista(nome)) yield break;
            Tocando = true;
            // Modo Calmo: entra e sai devagar, e o "Pular" fica à mão desde o começo (a criança decide)
            float fade = Calmo.MenosMovimento ? 0.8f : 0.35f;
            if (Calmo.AvisarVideos) pularApos = 0f;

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
                Anim.Fade(cg, 1f, fade);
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
                yield return Anim.Fade(cg, 0f, fade);
            }

            if (vp != null) vp.Stop();
            UnityEngine.Object.Destroy(raiz.gameObject);
            rt.Release();
            UnityEngine.Object.Destroy(rt);
            Tocando = false;
        }

        /// <summary>
        /// Como <see cref="Tocar"/>, mas no Modo Calmo (aviso de vídeos) o vídeo não começa sozinho: antes
        /// aparece um cartão calmo "Vamos ver um filminho?" com "Assistir" e "Agora não".
        /// <paramref name="assistiu"/> recebe true se o vídeo foi tocado (ou tentado) e false se a criança
        /// preferiu não ver ou se não havia vídeo para tocar.
        /// </summary>
        public static IEnumerator TocarSePermitido(string nome, Action<bool> assistiu = null)
        {
            bool pode = !Tocando && Jogo.I != null && TalvezExista(nome);
            if (!Calmo.AvisarVideos || !pode)
            {
                yield return Tocar(nome);
                assistiu?.Invoke(pode);
                yield break;
            }

            // enquanto pergunta, o cinema já conta como ocupado (não abre um segundo cartão por cima)
            Tocando = true;
            bool? escolha = null;
            var camada = UIKit.Novo("PerguntaVideo_" + nome, Jogo.I.Raiz).Esticar();
            camada.SetAsLastSibling();
            var cg = camada.gameObject.AddComponent<CanvasGroup>();
            cg.alpha = 0f;
            var veu = camada.gameObject.AddComponent<Image>();
            veu.color = new Color(0f, 0f, 0f, 0.45f); // também bloqueia toques nas telas de baixo

            var cartao = Pele.Painel(camada, "Cartao", new Vector2(1040, 640)).rectTransform;
            cartao.Posicionar(new Vector2(0.5f, 0.5f), cartao.sizeDelta);
            var titulo = UIKit.Texto(cartao, "Vamos ver um filminho?", 72, Cores.Contorno);
            titulo.rectTransform.Posicionar(new Vector2(0.5f, 0.7f), new Vector2(860, 150));
            BotaoGrande(cartao, "Assistir", "Assistir", Cores.Acerto, Pele.IcPlay, new Vector2(0.28f, 0.3f), () => escolha ??= true);
            BotaoGrande(cartao, "AgoraNao", "Agora não", Cores.Cinza, null, new Vector2(0.72f, 0.3f), () => escolha ??= false);

            // aparece devagar, sem "estourar"
            yield return Anim.Fade(cg, 1f, 0.4f);
            while (escolha == null && camada != null) yield return null;
            if (camada != null)
            {
                // o véu continua bloqueando toques durante o fade (a escolha já está feita; tocar de novo não muda nada)
                yield return Anim.Fade(cg, 0f, 0.3f);
                UnityEngine.Object.Destroy(camada.gameObject);
            }
            Tocando = false;

            if (escolha == true)
            {
                yield return Tocar(nome);
                assistiu?.Invoke(true);
            }
            else assistiu?.Invoke(false);
        }

        /// <summary>Botão grande do cartão de pergunta (ícone à esquerda e texto, como os da tela inicial).</summary>
        static void BotaoGrande(RectTransform pai, string nome, string rotulo, Color cor, Sprite icone, Vector2 ancora, Action acao)
        {
            var tam = new Vector2(400, 180);
            var b = UIKit.Botao(pai, nome, tam, cor, acao, rotulo);
            ((RectTransform)b.transform).Posicionar(ancora, tam);
            var texto = b.Conteudo.GetComponentInChildren<TextMeshProUGUI>();
            if (texto != null) texto.fontSizeMax = 54;
            if (icone == null) return;
            if (texto != null) texto.rectTransform.offsetMin = new Vector2(tam.y + 10f, texto.rectTransform.offsetMin.y);
            var ic = UIKit.Imagem(b.Conteudo, "Icone", icone, Color.white);
            ic.raycastTarget = false;
            ic.rectTransform.anchorMin = ic.rectTransform.anchorMax = new Vector2(0f, 0.5f);
            ic.rectTransform.sizeDelta = new Vector2(tam.y * 0.62f, tam.y * 0.62f);
            ic.rectTransform.anchoredPosition = new Vector2(tam.y * 0.62f, 0f);
        }
    }

    public partial class Jogo
    {
        /// <summary>
        /// Se a criança ainda não viu o vídeo <paramref name="nome"/>, toca e depois chama
        /// <paramref name="depois"/>, devolvendo true (quem chamou deve parar ali).
        /// No Modo Calmo (aviso de vídeos) pergunta antes se a criança quer assistir.
        /// </summary>
        bool VideoAntes(string nome, Action depois)
        {
            if (Cinema.Tocando || Cinema.Visto(nome) || Cinema.Recusado(nome) || !Cinema.TalvezExista(nome)) return false;
            StartCoroutine(TocarEntao(nome, depois));
            return true;
        }

        IEnumerator TocarEntao(string nome, Action depois)
        {
            if (!Calmo.AvisarVideos)
            {
                Cinema.MarcarVisto(nome); // marca antes: se o vídeo falhar, não tenta de novo em laço
                yield return Cinema.Tocar(nome);
            }
            // Modo Calmo: a criança escolhe. Só conta como visto se ela quis assistir; se recusou, não pergunta
            // de novo nesta sessão (senão o depois(), que volta à mesma tela, abriria o cartão em laço)
            else yield return Cinema.TocarSePermitido(nome, assistiu =>
            {
                if (assistiu) Cinema.MarcarVisto(nome);
                else Cinema.MarcarRecusado(nome);
            });
            depois?.Invoke();
        }
    }
}
