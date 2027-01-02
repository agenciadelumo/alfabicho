using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace JogoDasSilabas
{
    /// <summary>
    /// Cantinho da Calma (Modo Calmo, TEA): um lugar quieto para a criança se acalmar quando quiser,
    /// sem tempo e sem pontos. Três jeitos, todos só com imagem (servem para quem ouve e para quem é surdo):
    ///   Respirar com o balão: o balão enche devagar (puxa o ar) e murcha mais devagar ainda (solta o ar);
    ///   Apertar a almofada: segura e a almofada afunda, solta e ela volta devagar;
    ///   Contar estrelinhas: toca nas 5 estrelas e elas acendem, uma de cada vez, com o número.
    /// Abre por cima de tudo e não muda nada do jogo (só apresentação). "Pronto!" volta para onde estava.
    /// Não abre durante uma brincadeira (elas seguem o relógio); fica na Vila, na casa da letra e na agenda.
    /// </summary>
    public class CantinhoCalma : MonoBehaviour
    {
        static CantinhoCalma aberto;
        public static bool Aberto => aberto != null;

        RectTransform palco;
        CanvasGroup grupo;
        TextMeshProUGUI instrucao;
        Action aoFechar;
        Coroutine exercicio;
        bool fechando;

        static readonly Color CeuCalmo = Cores.Hex("C9DDF7");
        static readonly Color ChaoCalmo = Cores.Hex("F4EAF8");
        static readonly Color Balao = Cores.Hex("8EC5F2");
        static readonly Color Almofada = Cores.Hex("F7B6C8");

        /// <summary>Botão redondo do Cantinho (a florzinha na água), para as telas que o oferecem.</summary>
        public static Botao CriarBotao(Transform pai, Vector2 ancora, Vector2 deslocamento, Action depois = null)
        {
            var b = UIKit.Botao(pai, "CantinhoCalma", new Vector2(130, 130), Cores.Azul, () => Abrir(depois),
                null, Pele.Icone("calmo", Formas.Circulo), Formas.Circulo);
            ((RectTransform)b.transform).Posicionar(ancora, new Vector2(130, 130), deslocamento);
            return b;
        }

        public static void Abrir(Action aoFechar = null)
        {
            if (aberto != null || Jogo.I == null) return;
            Som.I.Calar();
            Jogo.I.Pipoca.Calar();
            var raiz = UIKit.Novo("CantinhoCalma", Jogo.I.Raiz).Esticar(); // cobre até o intérprete: o "Pronto!" fica no lugar dele
            raiz.SetAsLastSibling();
            aberto = raiz.gameObject.AddComponent<CantinhoCalma>();
            aberto.aoFechar = aoFechar;
            aberto.Montar(raiz);
        }

        void OnDestroy()
        {
            if (aberto == this) aberto = null;
        }

        void Montar(RectTransform raiz)
        {
            grupo = raiz.gameObject.AddComponent<CanvasGroup>();
            grupo.alpha = 0f;

            // fundo suave que cobre tudo e segura os toques (nada atrás responde)
            var fundo = UIKit.Imagem(raiz, "Fundo", Formas.Gradiente(CeuCalmo, ChaoCalmo));
            fundo.preserveAspect = false;
            fundo.rectTransform.Esticar();

            var seguro = UIKit.Novo("AreaSegura", raiz).Esticar();
            seguro.gameObject.AddComponent<AreaSegura>();

            var icone = UIKit.Imagem(seguro, "Flor", Pele.Icone("calmo", Formas.Circulo));
            icone.rectTransform.Posicionar(new Vector2(0.5f, 1f), new Vector2(96, 96), new Vector2(-330, -80));
            icone.raycastTarget = false;
            var titulo = UIKit.Texto(seguro, "Cantinho da Calma", 64, Color.white, TextAlignmentOptions.Center, 0.2f);
            titulo.rectTransform.Posicionar(new Vector2(0.5f, 1f), new Vector2(620, 100), new Vector2(40, -80));

            // a Pipoca fica quietinha no canto, fazendo companhia
            var pipoca = UIKit.Imagem(seguro, "Pipoca", Arte.Carregar("Mascote/joinha"));
            pipoca.rectTransform.Posicionar(new Vector2(0f, 0f), new Vector2(300, 300), new Vector2(170, 170));
            pipoca.raycastTarget = false;

            // os três jeitos de se acalmar, à esquerda
            var escolhas = new (string nome, Sprite icone, Color cor, Func<IEnumerator> rotina)[]
            {
                ("Respirar", Formas.Circulo, Cores.Azul, Respirar),
                ("Almofada", Pele.IcCoracao, Cores.Rosa, Apertar),
                ("Estrelas", Pele.Icone("estrela", Formas.Estrela), Cores.Amarelo, Estrelas),
            };
            for (int i = 0; i < escolhas.Length; i++)
            {
                var e = escolhas[i];
                var b = UIKit.Botao(seguro, "Jeito_" + e.nome, new Vector2(230, 190), e.cor, () => Trocar(e.rotina), e.nome, e.icone);
                ((RectTransform)b.transform).Posicionar(new Vector2(0f, 0.5f), new Vector2(230, 190), new Vector2(170, 320 - i * 215));
            }

            palco = UIKit.Novo("Palco", seguro);
            palco.Posicionar(new Vector2(0.55f, 0.5f), new Vector2(1000, 720), new Vector2(0, -10));

            instrucao = UIKit.Texto(seguro, "", 54, Cores.Contorno, TextAlignmentOptions.Center);
            instrucao.rectTransform.Posicionar(new Vector2(0.55f, 0f), new Vector2(1000, 120), new Vector2(0, 110));
            instrucao.enableAutoSizing = true;
            instrucao.fontSizeMin = 30;
            instrucao.fontSizeMax = 54;

            var pronto = UIKit.Botao(seguro, "Pronto", new Vector2(300, 140), Cores.Acerto, Fechar, "Pronto!", Pele.IcCerto);
            ((RectTransform)pronto.transform).Posicionar(new Vector2(1f, 0f), new Vector2(300, 140), new Vector2(-190, 110));

            Anim.Fade(grupo, 1f, 0.6f);
            Trocar(Respirar);
        }

        void Trocar(Func<IEnumerator> rotina)
        {
            if (fechando) return;
            if (exercicio != null) StopCoroutine(exercicio);
            UIKit.Limpar(palco);
            instrucao.text = "";
            exercicio = StartCoroutine(rotina());
        }

        void Fechar()
        {
            if (fechando) return;
            fechando = true;
            StartCoroutine(Sair());
        }

        IEnumerator Sair()
        {
            grupo.blocksRaycasts = false;
            yield return Anim.Fade(grupo, 0f, 0.4f);
            var depois = aoFechar;
            Destroy(gameObject);
            depois?.Invoke();
        }

        static IEnumerator Interpolar(float dur, Action<float> passo)
        {
            for (float t = 0f; t < dur; t += Time.unscaledDeltaTime)
            {
                passo(Ease.InOutSine(t / dur));
                yield return null;
            }
            passo(1f);
        }

        // ---------------------------------------------------------------- respirar com o balão

        IEnumerator Respirar()
        {
            const float menor = 220f, maior = 460f;
            var balao = UIKit.Imagem(palco, "Balao", Formas.Circulo, Balao);
            balao.rectTransform.Posicionar(new Vector2(0.5f, 0.56f), new Vector2(menor, menor * 1.1f));
            balao.preserveAspect = false; // oval, como a conta do fio espera (senão o fio fica solto)
            balao.raycastTarget = false;
            var brilho = UIKit.Imagem(balao.transform, "Brilho", Formas.Circulo, new Color(1f, 1f, 1f, 0.45f));
            brilho.rectTransform.anchorMin = new Vector2(0.22f, 0.6f);
            brilho.rectTransform.anchorMax = new Vector2(0.4f, 0.78f);
            brilho.rectTransform.offsetMin = brilho.rectTransform.offsetMax = Vector2.zero;
            brilho.raycastTarget = false;
            var fio = UIKit.Imagem(palco, "Fio", null, Cores.Contorno);
            fio.preserveAspect = false;
            fio.raycastTarget = false;

            // 5 bolinhas: uma acende a cada respiração (sem cobrança: depois de 5, recomeça)
            var bolinhas = new Image[5];
            for (int i = 0; i < 5; i++)
            {
                bolinhas[i] = UIKit.Imagem(palco, "Vez" + i, Formas.Circulo, new Color(1f, 1f, 1f, 0.6f));
                bolinhas[i].rectTransform.Posicionar(new Vector2(0.5f, 0f), new Vector2(40, 40), new Vector2((i - 2) * 60f, 20f));
                bolinhas[i].raycastTarget = false;
            }

            void Tamanho(float k)
            {
                float d = Mathf.Lerp(menor, maior, k);
                balao.rectTransform.sizeDelta = new Vector2(d, d * 1.1f);
                // o fio sai de baixo do balão
                float baseY = 0.56f * 720f - 360f - d * 0.55f;
                fio.rectTransform.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(6, 90), new Vector2(0, baseY - 45f));
            }

            Tamanho(0f);
            int vezes = 0;
            yield return new WaitForSecondsRealtime(0.8f);
            while (true)
            {
                instrucao.text = "Puxa o ar devagar… o balão vai enchendo.";
                yield return Interpolar(4f, Tamanho);
                instrucao.text = "Segura um pouquinho…";
                yield return new WaitForSecondsRealtime(1.2f);
                instrucao.text = "Agora solta o ar bem devagar…";
                yield return Interpolar(5f, k => Tamanho(1f - k));
                bolinhas[vezes % 5].color = Cores.Amarelo;
                vezes++;
                if (vezes % 5 == 0)
                {
                    instrucao.text = "Muito bem! Pode ficar aqui o tempo que quiser.";
                    yield return new WaitForSecondsRealtime(2.5f);
                    foreach (var b in bolinhas) b.color = new Color(1f, 1f, 1f, 0.6f);
                }
                else yield return new WaitForSecondsRealtime(1f);
            }
        }

        // ---------------------------------------------------------------- apertar a almofada

        IEnumerator Apertar()
        {
            var almofada = UIKit.Imagem(palco, "Almofada", Formas.Circulo, Almofada);
            almofada.preserveAspect = false;
            almofada.rectTransform.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(560, 400));
            var coracao = UIKit.Imagem(almofada.transform, "Coracao", Pele.IcCoracao, new Color(1f, 1f, 1f, 0.9f));
            coracao.rectTransform.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(150, 134));
            coracao.raycastTarget = false;
            almofada.gameObject.AddComponent<Apertavel>();
            instrucao.text = "Aperta e segura a almofada. Depois solta devagar.";
            yield break;
        }

        /// <summary>Afunda enquanto o dedo segura e volta devagar quando solta.</summary>
        class Apertavel : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
        {
            bool segurando;
            float k;

            public void OnPointerDown(PointerEventData e)
            {
                segurando = true;
                Som.I.Efeito("encaixe");
            }

            public void OnPointerUp(PointerEventData e) => segurando = false;
            public void OnPointerExit(PointerEventData e) => segurando = false;

            void Update()
            {
                // afunda em ~0,6 s e volta em ~1 s
                k = Mathf.MoveTowards(k, segurando ? 1f : 0f, Time.unscaledDeltaTime * (segurando ? 1.7f : 1f));
                float e = Ease.InOutSine(k);
                transform.localScale = new Vector3(1f + 0.12f * e, 1f - 0.2f * e, 1f);
            }
        }

        // ---------------------------------------------------------------- contar estrelinhas

        IEnumerator Estrelas()
        {
            var apagada = new Color(1f, 1f, 1f, 0.35f);
            var estrelas = new Image[5];
            var numeros = new TextMeshProUGUI[5];
            int acesas = 0;
            bool recomecando = false;
            for (int i = 0; i < 5; i++)
            {
                // num arco suave, como um sorriso
                float x = (i - 2) * 180f;
                float y = 40f - Mathf.Abs(i - 2) * -30f;
                var e = UIKit.Imagem(palco, "Estrela" + i, Formas.Estrela, apagada);
                e.rectTransform.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(170, 170), new Vector2(x, y));
                estrelas[i] = e;
                var n = UIKit.Texto(palco, "", 60, Cores.Contorno);
                n.rectTransform.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(170, 80), new Vector2(x, y - 140f));
                numeros[i] = n;
                int idx = i;
                e.gameObject.AddComponent<Toque>().acao = () =>
                {
                    if (recomecando || estrelas[idx].color == Cores.Amarelo) return;
                    estrelas[idx].color = Cores.Amarelo;
                    acesas++;
                    numeros[idx].text = acesas.ToString();
                    Som.I.Efeito("estrela");
                    StartCoroutine(Interpolar(0.5f, t => estrelas[idx].transform.localScale = Vector3.one * (1f + 0.1f * Mathf.Sin(t * Mathf.PI))));
                };
            }
            instrucao.text = "Toca nas estrelinhas e conta junto: 1, 2, 3, 4, 5.";
            while (true)
            {
                yield return new WaitUntil(() => acesas >= 5);
                recomecando = true;
                instrucao.text = "Muito bem! Vamos contar de novo?";
                yield return new WaitForSecondsRealtime(2.5f);
                // apagam devagar, todas juntas
                yield return Interpolar(1.5f, t =>
                {
                    foreach (var e in estrelas) e.color = Color.Lerp(Cores.Amarelo, apagada, t);
                });
                foreach (var e in estrelas) e.color = apagada;
                foreach (var n in numeros) n.text = "";
                acesas = 0;
                recomecando = false;
                instrucao.text = "Toca nas estrelinhas e conta junto: 1, 2, 3, 4, 5.";
            }
        }
    }
}
