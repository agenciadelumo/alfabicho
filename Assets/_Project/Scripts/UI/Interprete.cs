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
    /// Tela de sinais reutilizável: toca o vídeo de um sinal (StreamingAssets/Libras/&lt;id&gt;.mp4) e,
    /// quando o sinal não existe, soletra com as mãos do alfabeto manual (datilologia).
    /// Usada pelo intérprete do canto da tela e, em tamanho grande, pelas brincadeiras de Libras.
    /// </summary>
    public class PainelSinal : MonoBehaviour
    {
        public const float SegPorLetra = 0.75f;

        VideoPlayer vp;
        RenderTexture rt;
        RawImage tela;
        Image parado, mao;
        TextMeshProUGUI letraMao;
        Coroutine soletrando;
        bool temQuadro;
        string idAtual;

        /// <summary>1 = normal; 0,6 = devagar (botão da tartaruga).</summary>
        public float Velocidade = 1f;
        /// <summary>Letra da datilologia sendo mostrada agora (−1 = nenhuma), para destacar na legenda.</summary>
        public int LetraAtual { get; private set; } = -1;
        public event Action AoMudarLetra;
        public bool Ocupado => (vp != null && vp.isPlaying) || soletrando != null;

        public static PainelSinal Criar(Transform pai, string nome, float tamanho)
        {
            var raiz = UIKit.Novo(nome, pai);
            raiz.sizeDelta = new Vector2(tamanho, tamanho);
            var p = raiz.gameObject.AddComponent<PainelSinal>();
            p.Montar(tamanho);
            return p;
        }

        void Montar(float tamanho)
        {
            var fundo = UIKit.Imagem(transform, "Fundo", Formas.Arredondado, Cores.Creme, true);
            fundo.preserveAspect = false;
            fundo.rectTransform.Esticar();
            fundo.raycastTarget = false;
            var mascara = UIKit.Novo("Mascara", transform).Esticar(Mathf.Max(14f, tamanho * 0.03f)); // o vídeo é quadrado: as pontas não saem do canto arredondado
            mascara.gameObject.AddComponent<RectMask2D>();

            var avatar = Resources.Load<Sprite>("Libras/avatar");
            parado = UIKit.Imagem(mascara, "Parado", avatar != null ? avatar : Pele.IcMao, Color.white);
            parado.rectTransform.Esticar(avatar != null ? 0f : tamanho * 0.2f);
            parado.raycastTarget = false;

            int px = tamanho > 300 ? 512 : 320;
            rt = new RenderTexture(px, px, 0, RenderTextureFormat.ARGB32) { name = "Libras_" + name };
            rt.Create();
            tela = new GameObject("Video", typeof(RectTransform)).AddComponent<RawImage>();
            tela.transform.SetParent(mascara, false);
            tela.rectTransform.Esticar();
            tela.texture = rt;
            tela.raycastTarget = false;
            tela.enabled = false;

            mao = UIKit.Imagem(mascara, "Mao", null, Color.white);
            mao.rectTransform.Esticar(tamanho * 0.06f);
            mao.rectTransform.offsetMin = new Vector2(tamanho * 0.06f, tamanho * 0.2f);
            mao.raycastTarget = false;
            mao.enabled = false;
            letraMao = UIKit.Texto(mascara, "", tamanho * 0.16f, Cores.Contorno);
            letraMao.rectTransform.Posicionar(new Vector2(0.5f, 0f), new Vector2(tamanho, tamanho * 0.2f), new Vector2(0, tamanho * 0.11f));
            letraMao.enabled = false;

            vp = gameObject.AddComponent<VideoPlayer>();
            vp.playOnAwake = false;
            vp.source = VideoSource.Url;
            vp.renderMode = VideoRenderMode.RenderTexture;
            vp.targetTexture = rt;
            vp.audioOutputMode = VideoAudioOutputMode.None;
            vp.isLooping = false;
            vp.skipOnDrop = true;
            vp.waitForFirstFrame = true;
            vp.errorReceived += (_, msg) =>
            {
                Debug.LogWarning($"Libras: não consegui tocar {idAtual}: {msg}");
                tela.enabled = temQuadro;
            };
        }

        void Update()
        {
            // só troca a figura parada pelo vídeo quando o primeiro quadro do sinal já chegou
            if (vp != null && vp.isPlaying && vp.frame >= 1 && !tela.enabled)
            {
                tela.enabled = true;
                temQuadro = true;
            }
        }

        /// <summary>Toca o sinal gravado. Devolve quanto tempo ele leva.</summary>
        public float Tocar(string id)
        {
            if (!Libras.Tem(id)) return 0f;
            PararSoletrar();
            idAtual = id;
            vp.Stop();
            vp.url = Libras.Url(id);
            vp.playbackSpeed = Velocidade;
            vp.Play();
            return Libras.Duracao(id) / Mathf.Max(0.1f, Velocidade) + 0.35f;
        }

        /// <summary>Soletra com o alfabeto manual. Devolve quanto tempo leva.</summary>
        public float Soletrar(string texto)
        {
            var letras = Libras.Letras(texto);
            if (letras.Count == 0 || !gameObject.activeInHierarchy) return 0f;
            vp.Stop();
            PararSoletrar();
            float por = SegPorLetra / Mathf.Max(0.1f, Velocidade);
            soletrando = StartCoroutine(Datilologia(letras, por));
            return letras.Count * por + 0.25f;
        }

        IEnumerator Datilologia(List<char> letras, float por)
        {
            tela.enabled = false;
            parado.enabled = false;
            for (int i = 0; i < letras.Count; i++)
            {
                LetraAtual = i;
                AoMudarLetra?.Invoke();
                var s = Libras.Mao(letras[i]);
                mao.sprite = s;
                mao.enabled = s != null;
                mao.preserveAspect = true;
                letraMao.text = letras[i].ToString();
                letraMao.enabled = true;
                // letra repetida (ex.: "ARARA" não, mas "OSSO" sim): um pulinho mostra que é outra mão
                Anim.Pulo(mao.rectTransform, 0.35f, true); // é informação (letra repetida): vale também no Modo Calmo
                yield return new WaitForSecondsRealtime(por);
            }
            yield return new WaitForSecondsRealtime(0.25f);
            soletrando = null;
            FimSoletrar();
        }

        void FimSoletrar()
        {
            LetraAtual = -1;
            AoMudarLetra?.Invoke();
            mao.enabled = false;
            letraMao.enabled = false;
            parado.enabled = true;
            tela.enabled = temQuadro;
        }

        void PararSoletrar()
        {
            if (soletrando == null) return;
            StopCoroutine(soletrando);
            soletrando = null;
            FimSoletrar();
        }

        public void Parar()
        {
            if (vp != null) vp.Stop();
            PararSoletrar();
            // volta à figura parada: o vídeo cortado deixaria o avatar congelado no meio do gesto
            temQuadro = false;
            if (tela != null) tela.enabled = false;
            if (parado != null) parado.enabled = true;
        }

        void OnDisable()
        {
            if (soletrando != null)
            {
                soletrando = null;
                FimSoletrar();
            }
        }

        void OnDestroy()
        {
            if (rt != null)
            {
                rt.Release();
                Destroy(rt);
            }
        }
    }

    /// <summary>
    /// Intérprete de Libras no canto inferior direito de todas as telas (versões Surdo e Aprender Libras).
    /// Tudo o que a Pipoca e os bichinhos falam passa por aqui (Som.Falar): se há sinal gravado, ele
    /// sinaliza; letras e sílabas são soletradas com as mãos. Embaixo vai a legenda em português escrito
    /// (para a criança surda, o português é a segunda língua: ver a palavra junto do sinal é a ponte).
    /// Botões: repetir, devagar e esconder (vira uma bolinha com a mão).
    /// </summary>
    public class Interprete : MonoBehaviour
    {
        public static Interprete I { get; private set; }

        public const float Largura = 270f;
        const float Video = 246f;
        const float Legenda = 70f;
        const float Altura = Video + 24 + Legenda;

        PainelSinal sinal;
        RectTransform cartao, bolinha;
        TextMeshProUGUI legenda;
        Botao botaoLento;
        string ultimoId, ultimoTexto;
        bool ultimoSoletrado;

        static bool Minimizado
        {
            get => PlayerPrefs.GetInt("interprete_min", 0) == 1;
            set { PlayerPrefs.SetInt("interprete_min", value ? 1 : 0); PlayerPrefs.Save(); }
        }

        static float Velocidade
        {
            get => PlayerPrefs.GetFloat("interprete_vel", 1f);
            set { PlayerPrefs.SetFloat("interprete_vel", value); PlayerPrefs.Save(); }
        }

        /// <summary>Espaço que as áreas de jogo deixam livre à direita para o intérprete.</summary>
        public static float Reserva => Libras.Ativo ? Largura + 40f : 0f;

        public static Interprete Criar(RectTransform camada)
        {
            var go = UIKit.Novo("Interprete", camada).Esticar();
            I = go.gameObject.AddComponent<Interprete>();
            I.Montar();
            I.Atualizar();
            return I;
        }

        void Montar()
        {
            cartao = UIKit.Novo("Cartao", transform);
            cartao.anchorMin = cartao.anchorMax = cartao.pivot = new Vector2(1f, 0f);
            cartao.sizeDelta = new Vector2(Largura, Altura);
            cartao.anchoredPosition = new Vector2(-16, 16);
            var fundo = UIKit.Imagem(cartao, "Fundo", Formas.Arredondado, new Color(0.16f, 0.12f, 0.24f, 0.9f), true);
            fundo.preserveAspect = false;
            fundo.rectTransform.Esticar();

            sinal = PainelSinal.Criar(cartao, "Sinal", Video);
            var srt = (RectTransform)sinal.transform;
            srt.anchorMin = srt.anchorMax = srt.pivot = new Vector2(0.5f, 1f);
            srt.anchoredPosition = new Vector2(0, -12);
            sinal.Velocidade = Velocidade;
            sinal.AoMudarLetra += PintarLegenda;
            // tocar no intérprete repete o último sinal
            sinal.gameObject.AddComponent<Toque>().acao = Repetir;
            var alvo = sinal.gameObject.AddComponent<Image>();
            alvo.color = new Color(1, 1, 1, 0);

            legenda = UIKit.Texto(cartao, "", 30, Color.white, TextAlignmentOptions.Center, 0.15f);
            legenda.rectTransform.anchorMin = new Vector2(0f, 0f);
            legenda.rectTransform.anchorMax = new Vector2(1f, 0f);
            legenda.rectTransform.pivot = new Vector2(0.5f, 0f);
            legenda.rectTransform.sizeDelta = new Vector2(-20, Legenda);
            legenda.rectTransform.anchoredPosition = new Vector2(0, 6);
            legenda.enableAutoSizing = true;
            legenda.fontSizeMin = 18;
            legenda.fontSizeMax = 30;
            legenda.raycastTarget = false;

            // fileira de botões em cima do cartão
            const float y = 8 + 31;
            var rep = UIKit.Botao(cartao, "Repetir", new Vector2(62, 62), Cores.Azul, Repetir, null, Pele.IcPlay, Formas.Circulo);
            ((RectTransform)rep.transform).Posicionar(new Vector2(1f, 1f), new Vector2(62, 62), new Vector2(-Largura + 31, y));
            botaoLento = UIKit.Botao(cartao, "Lento", new Vector2(104, 62), Cores.Verde, AlternarLento, "Devagar");
            ((RectTransform)botaoLento.transform).Posicionar(new Vector2(1f, 1f), new Vector2(104, 62), new Vector2(-Largura + 62 + 8 + 52, y));
            var min = UIKit.Botao(cartao, "Esconder", new Vector2(62, 62), Cores.Cinza, () => Minimizar(true), "–", null, Formas.Circulo);
            ((RectTransform)min.transform).Posicionar(new Vector2(1f, 1f), new Vector2(62, 62), new Vector2(-31, y));
            PintarLento();

            var b = UIKit.Botao(transform, "Abrir", new Vector2(116, 116), Cores.Roxo, () => Minimizar(false), null, Pele.IcMao, Formas.Circulo);
            bolinha = (RectTransform)b.transform;
            bolinha.Posicionar(new Vector2(1f, 0f), new Vector2(116, 116), new Vector2(-16 - 58, 16 + 58));
        }

        /// <summary>Mostra ou esconde conforme a língua da criança atual.</summary>
        public void Atualizar()
        {
            bool ativo = Libras.Ativo;
            gameObject.SetActive(ativo);
            if (!ativo) return;
            bool min = Minimizado;
            cartao.gameObject.SetActive(!min);
            bolinha.gameObject.SetActive(min);
        }

        /// <summary>Volta a aparecer se estava escondido (brincadeira em que a pergunta só existe no sinal).</summary>
        public void Mostrar()
        {
            if (Libras.Ativo && Minimizado) Minimizar(false);
        }

        void Minimizar(bool sim)
        {
            Minimizado = sim;
            if (sim) sinal.Parar();
            Atualizar();
            if (!sim)
            {
                Anim.Pop(cartao, 0.3f);
                Repetir();
            }
        }

        void AlternarLento()
        {
            Velocidade = Velocidade < 0.9f ? 1f : 0.6f;
            sinal.Velocidade = Velocidade;
            PintarLento();
            Repetir();
        }

        void PintarLento() => botaoLento?.Pintar(Velocidade < 0.9f ? Cores.Acerto : Cores.Verde);

        bool Visivel => isActiveAndEnabled && cartao.gameObject.activeSelf;

        /// <summary>
        /// Chamado por Som.Falar com o áudio que vai tocar. Devolve quanto tempo o sinal leva
        /// (0 quando não há sinal), para quem espera a fala esperar a mão também.
        /// </summary>
        public float AoFalar(string caminho, string texto)
        {
            if (!Libras.Ativo) return 0f;
            string id = Libras.IdDaVoz(caminho);
            bool soletravel = id == null || id.StartsWith("letra_") || id.StartsWith("palavra_");
            return Sinalizar(id, texto, soletravel);
        }

        /// <summary>Sinaliza um id gravado; sem gravação, soletra (se permitido) e sempre mostra a legenda.</summary>
        public float Sinalizar(string id, string texto, bool soletrarSeFaltar = true)
        {
            if (!Libras.Ativo) return 0f;
            ultimoId = id;
            ultimoTexto = texto;
            ultimoSoletrado = false;
            PintarLegenda();
            bool gravado = Libras.Tem(id);
            int n = gravado || !soletrarSeFaltar || string.IsNullOrEmpty(texto) ? 0 : Libras.Letras(texto).Count;
            ultimoSoletrado = n > 0 && n <= 10; // mesmo escondido: ao abrir a bolinha, as mãos repetem
            if (!Visivel) return 0f;
            if (gravado) return sinal.Tocar(id);
            if (!ultimoSoletrado) return 0f;
            float d = sinal.Soletrar(texto);
            // criança ouvinte: a voz não precisa esperar a datilologia de cada sílaba
            return Libras.Surdo ? d : 0f;
        }

        public float Soletrar(string texto)
        {
            if (!Libras.Ativo) return 0f;
            ultimoId = null;
            ultimoTexto = texto;
            ultimoSoletrado = true;
            PintarLegenda();
            return Visivel ? sinal.Soletrar(texto) : 0f;
        }

        public void Repetir()
        {
            if (!Visivel) return;
            if (Libras.Tem(ultimoId)) sinal.Tocar(ultimoId);
            else if (ultimoSoletrado) sinal.Soletrar(ultimoTexto);
        }

        public void Parar()
        {
            if (sinal != null) sinal.Parar();
            ultimoTexto = null;
            ultimoId = null;
            if (legenda == null) return;
            legenda.text = "";
            AjustarAltura("");
        }

        /// <summary>Frase comprida: o cartão cresce para cima, senão a legenda sairia por baixo e cobriria o vídeo.</summary>
        void AjustarAltura(string t)
        {
            float extra = 0f;
            legenda.enableAutoSizing = true;
            if (t.Length > 50)
            {
                const float menor = 18f;
                legenda.enableAutoSizing = false;
                legenda.fontSize = menor;
                extra = Mathf.Ceil(legenda.GetPreferredValues(t, Largura - 20f, 0f).y - Legenda);
                if (extra <= 0f)
                {
                    extra = 0f;
                    legenda.enableAutoSizing = true; // cabe: usa a maior letra possível
                }
            }
            cartao.sizeDelta = new Vector2(Largura, Altura + extra);
            legenda.rectTransform.sizeDelta = new Vector2(-20, Legenda + extra);
        }

        void PintarLegenda()
        {
            if (legenda == null) return;
            var t = ultimoTexto ?? "";
            int k = sinal != null ? sinal.LetraAtual : -1;
            if (k < 0 || !ultimoSoletrado)
            {
                legenda.text = t;
                AjustarAltura(t);
                return;
            }
            // destaca a letra que a mão está mostrando
            var sb = new System.Text.StringBuilder();
            int idx = 0;
            foreach (var ch in t)
            {
                bool letra = char.IsLetter(ch);
                if (letra && idx == k) sb.Append("<color=#FFD54A><u>").Append(char.ToUpperInvariant(ch)).Append("</u></color>");
                else sb.Append(letra ? char.ToUpperInvariant(ch) : ch);
                if (letra) idx++;
            }
            legenda.text = sb.ToString();
            AjustarAltura(t);
        }
    }
}
