using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace JogoDasSilabas
{
    /// <summary>Paleta da Bíblia de Arte (Docs/BibliaDeArte.md).</summary>
    public static class Cores
    {
        public static readonly Color Ceu = Hex("BFE6FF");
        public static readonly Color CeuTopo = Hex("8FD0FF");
        public static readonly Color Verde = Hex("5DBB63");
        public static readonly Color VerdeEscuro = Hex("3F9A4A");
        public static readonly Color Amarelo = Hex("FFC93C");
        public static readonly Color Acerto = Hex("3BB273");
        public static readonly Color Coral = Hex("FF7A45");
        public static readonly Color Creme = Hex("FFF6E5");
        public static readonly Color Contorno = Hex("3B2A20");
        public static readonly Color Pipoca = Hex("C98A4B");
        public static readonly Color Azul = Hex("4AA8FF");
        public static readonly Color Roxo = Hex("A77BFF");
        public static readonly Color Rosa = Hex("FF8FB8");
        public static readonly Color Cinza = Hex("B8B0A6");

        /// <summary>Cada posição de sílaba tem sempre a mesma cor (1ª coral, 2ª azul…).</summary>
        public static readonly Color[] Silaba = { Coral, Azul, Verde, Roxo, Rosa };

        public static Color DaSilaba(int i) => Silaba[i % Silaba.Length];

        public static Color Hex(string h)
        {
            ColorUtility.TryParseHtmlString("#" + h, out var c);
            return c;
        }

        public static Color Escurecer(Color c, float k = 0.75f) => new Color(c.r * k, c.g * k, c.b * k, c.a);
    }

    public static class UIKit
    {
        static TMP_FontAsset fonte;

        public static TMP_FontAsset Fonte
        {
            get
            {
                if (fonte != null) return fonte;
                var ttf = Resources.Load<Font>("Fontes/Baloo2");
                if (ttf != null)
                {
                    fonte = TMP_FontAsset.CreateFontAsset(ttf);
                    fonte.name = "Baloo2 (dinâmica)";
                }
                if (fonte == null) fonte = TMP_Settings.defaultFontAsset;
                return fonte;
            }
        }

        public static RectTransform Novo(string nome, Transform pai)
        {
            var go = new GameObject(nome, typeof(RectTransform));
            go.layer = 5; // UI
            var rt = (RectTransform)go.transform;
            rt.SetParent(pai, false);
            return rt;
        }

        public static RectTransform Esticar(this RectTransform rt, float margem = 0f)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(margem, margem);
            rt.offsetMax = new Vector2(-margem, -margem);
            return rt;
        }

        /// <summary>Âncora num ponto relativo da tela (0..1) com tamanho fixo.</summary>
        public static RectTransform Posicionar(this RectTransform rt, Vector2 ancora, Vector2 tamanho, Vector2 deslocamento = default)
        {
            rt.anchorMin = rt.anchorMax = ancora;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = tamanho;
            rt.anchoredPosition = deslocamento;
            return rt;
        }

        public static Image Imagem(Transform pai, string nome, Sprite sprite, Color? cor = null, bool fatiada = false)
        {
            var rt = Novo(nome, pai);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.color = cor ?? Color.white;
            if (fatiada) img.type = Image.Type.Sliced;
            else img.preserveAspect = true;
            return img;
        }

        public static TextMeshProUGUI Texto(Transform pai, string texto, float tamanho, Color? cor = null,
            TextAlignmentOptions alinhamento = TextAlignmentOptions.Center, float contorno = 0f)
        {
            var rt = Novo("Texto", pai);
            var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
            t.font = Fonte;
            t.text = texto;
            t.fontSize = tamanho;
            t.fontStyle = FontStyles.Bold;
            t.color = cor ?? Cores.Contorno;
            t.alignment = alinhamento;
            t.raycastTarget = false;
            t.textWrappingMode = TextWrappingModes.Normal;
            t.overflowMode = TextOverflowModes.Overflow;
            if (contorno > 0f)
            {
                t.outlineWidth = contorno;
                t.outlineColor = Cores.Contorno;
            }
            rt.Esticar();
            return t;
        }

        /// <summary>
        /// Botão "de brinquedo". Com o kit ilustrado (Pele), usa o botão desenhado da cor mais próxima
        /// (redondo para formas circulares ou quadradinhas); sem o kit, face colorida sobre sombra.
        /// </summary>
        public static Botao Botao(Transform pai, string nome, Vector2 tamanho, Color cor, Action aoTocar,
            string rotulo = null, Sprite icone = null, Sprite forma = null)
        {
            var raiz = Novo(nome, pai);
            raiz.sizeDelta = tamanho;
            bool redondo = forma == Formas.Circulo || (forma == null && Mathf.Abs(tamanho.x - tamanho.y) < 1f && tamanho.x <= 200f);
            Sprite pele = forma == null || forma == Formas.Arredondado || forma == Formas.Circulo
                ? (redondo ? Pele.BotaoRedondo(cor) : Pele.BotaoRetangular(cor))
                : null;

            Image face;
            var b = raiz.gameObject.AddComponent<Botao>();
            if (pele != null)
            {
                var alvo = raiz.gameObject.AddComponent<Image>();
                alvo.color = new Color(1, 1, 1, 0); // só recebe o toque
                face = Imagem(raiz, "Face", pele, Color.white, !redondo);
                face.preserveAspect = false;
                face.rectTransform.Esticar();
                face.raycastTarget = false;
                b.pele = true;
                b.redondo = redondo;
            }
            else
            {
                forma = forma != null ? forma : Formas.Arredondado;
                bool fatiada = forma == Formas.Arredondado;
                var sombra = Imagem(raiz, "Sombra", forma, Cores.Escurecer(cor, 0.7f), fatiada);
                sombra.preserveAspect = false;
                sombra.rectTransform.Esticar();
                sombra.rectTransform.offsetMax = new Vector2(0, -10);
                sombra.raycastTarget = true;

                face = Imagem(raiz, "Face", forma, cor, fatiada);
                face.preserveAspect = false;
                face.rectTransform.Esticar();
                face.rectTransform.offsetMin = new Vector2(0, 10);
                face.raycastTarget = false;
            }

            // conteúdo fica um pouco acima da borda 3D de baixo do botão ilustrado
            var conteudo = face.rectTransform;
            if (pele != null)
            {
                conteudo = Novo("Conteudo", face.transform).Esticar();
                conteudo.offsetMin = new Vector2(0, tamanho.y * 0.08f);
            }

            bool claro = Pele.NomeCor(cor) == "creme" || Pele.NomeCor(cor) == "amarelo";
            bool comTexto = !string.IsNullOrEmpty(rotulo);
            // ícone e texto juntos: lado a lado no botão comprido, um em cima do outro no quadrado
            bool ladoALado = comTexto && icone != null && tamanho.x >= tamanho.y * 1.5f;
            if (icone != null)
            {
                var ic = Imagem(conteudo, "Icone", icone, Color.white);
                ic.raycastTarget = false;
                if (ladoALado) ic.rectTransform.Posicionar(new Vector2(0f, 0.5f), Vector2.one * (tamanho.y * 0.56f), new Vector2(tamanho.y * 0.54f, 0f));
                else if (comTexto)
                {
                    ic.rectTransform.Esticar(tamanho.y * 0.1f);
                    ic.rectTransform.anchorMin = new Vector2(0f, 0.34f);
                }
                else ic.rectTransform.Esticar(Mathf.Min(tamanho.x, tamanho.y) * (pele != null ? 0.22f : 0.2f));
            }
            if (comTexto)
            {
                float letra = Mathf.Min(64f, tamanho.y * 0.42f);
                var t = Texto(conteudo, rotulo, letra, claro ? Cores.Contorno : Color.white,
                    TextAlignmentOptions.Center, claro ? 0f : 0.18f);
                // o texto para antes da costura da borda do botão (uns 16 px no desenho)
                float lado = Mathf.Clamp(tamanho.x * 0.08f, 10f, 28f);
                t.rectTransform.offsetMin = new Vector2(ladoALado ? tamanho.y * 0.86f : lado, 8f);
                t.rectTransform.offsetMax = new Vector2(-lado, -8f);
                t.lineSpacing = -25; // rótulo de duas linhas: a entrelinha da fonte é alta e empurraria o texto para a costura
                t.enableAutoSizing = true;
                t.fontSizeMin = 18;
                t.fontSizeMax = ladoALado ? Mathf.Min(54f, letra) : letra;
                if (icone != null && !ladoALado)
                {
                    t.rectTransform.anchorMax = new Vector2(1f, 0.42f);
                    t.rectTransform.offsetMax = new Vector2(-lado, 0f);
                    t.fontSizeMax = tamanho.y * 0.19f;
                }
            }

            b.face = face.rectTransform;
            b.aoTocar = aoTocar;
            b.Soltar();
            return b;
        }

        /// <summary>Cartão de sílaba (cor pela posição dela na palavra).</summary>
        public static RectTransform CartaoSilaba(Transform pai, string silaba, Color cor, float tamanho = 170f)
        {
            var raiz = Novo("Silaba_" + silaba, pai);
            raiz.sizeDelta = new Vector2(Mathf.Max(tamanho, 60f + silaba.Length * tamanho * 0.32f), tamanho);
            var sombra = Imagem(raiz, "Sombra", Formas.Arredondado, Cores.Escurecer(cor, 0.7f), true);
            sombra.rectTransform.Esticar();
            sombra.rectTransform.offsetMax = new Vector2(0, -9);
            var face = Imagem(raiz, "Face", Formas.Arredondado, cor, true);
            face.rectTransform.Esticar();
            face.rectTransform.offsetMin = new Vector2(0, 9);
            face.raycastTarget = false;
            Texto(face.transform, silaba, tamanho * 0.5f, Color.white, TextAlignmentOptions.Center, 0.2f);
            return raiz;
        }

        public static void Limpar(Transform t)
        {
            for (int i = t.childCount - 1; i >= 0; i--) UnityEngine.Object.Destroy(t.GetChild(i).gameObject);
        }
    }

    /// <summary>Botão com "afundar" ao tocar, som e trava contra toque duplo.</summary>
    public class Botao : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler, IPointerExitHandler
    {
        public RectTransform face;
        public Action aoTocar;
        public bool somAoTocar = true;
        public bool interativo = true;
        public bool pele, redondo;
        float ultimoToque;

        public void OnPointerDown(PointerEventData e)
        {
            if (!interativo || face == null) return;
            if (pele)
            {
                face.offsetMin = new Vector2(3, -7);
                face.offsetMax = new Vector2(-3, -7);
            }
            else
            {
                face.offsetMin = new Vector2(0, 2);
                face.offsetMax = new Vector2(0, -8);
            }
        }

        public void OnPointerUp(PointerEventData e) => Soltar();
        public void OnPointerExit(PointerEventData e) => Soltar();

        public void Soltar()
        {
            if (face == null) return;
            face.offsetMin = pele ? Vector2.zero : new Vector2(0, 10);
            face.offsetMax = Vector2.zero;
        }

        /// <summary>Troca a cor do botão (com o kit, troca o desenho; sem ele, tinge).</summary>
        public void Pintar(Color cor)
        {
            var img = face != null ? face.GetComponent<Image>() : null;
            if (img == null) return;
            if (pele)
            {
                var s = redondo ? Pele.BotaoRedondo(cor) : Pele.BotaoRetangular(cor);
                if (s != null) img.sprite = s;
            }
            else img.color = cor;
        }

        /// <summary>Área onde ícones/textos extras devem ser colocados.</summary>
        public RectTransform Conteudo => face != null && face.Find("Conteudo") is RectTransform c ? c : face;

        public void OnPointerClick(PointerEventData e)
        {
            if (!interativo || Time.unscaledTime - ultimoToque < 0.25f) return;
            ultimoToque = Time.unscaledTime;
            if (somAoTocar) Som.I?.Efeito("botao");
            aoTocar?.Invoke();
        }
    }

    /// <summary>
    /// Peça que pode ser arrastada OU tocada (crianças pequenas preferem tocar).
    /// Ao soltar, avisa a posição; o modo de jogo decide se encaixou.
    /// </summary>
    public class Arrastavel : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler, IPointerDownHandler
    {
        public Action<Arrastavel> aoTocar;
        public Action<Arrastavel, Vector2> aoSoltar; // posição de tela
        public bool ativo = true;
        public object dado;

        RectTransform rt;
        Canvas canvas;
        Transform paiOriginal;
        Vector2 posOriginal;
        Vector3 posMundoOriginal;
        int indiceOriginal;
        bool arrastou;
        const int Nenhum = int.MinValue;
        int dedo = Nenhum;      // o dedo que está arrastando; os outros não mexem na peça
        float longe;            // até onde este arrasto foi, em pixels da tela
        float ultimoToque = -1f;
        Vector2 repouso;        // o lugar dela antes de balançar

        void Awake()
        {
            rt = (RectTransform)transform;
        }

        public Vector2 PosicaoOriginal => posOriginal;

        void OnDisable() => dedo = Nenhum;

        public void OnPointerDown(PointerEventData e)
        {
            if (dedo != Nenhum)
            {
                if (e.pointerId != dedo && EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(dedo)) return;
                // o arrasto se perdeu (o mouse mexeu junto com o dedo e tomou o lugar dele): a peça volta e vale o toque novo
                dedo = Nenhum;
                if (ativo) Voltar();
            }
            arrastou = false;
            if (!Anim.Ocupado(rt, "mover") && !Anim.Ocupado(rt, "tremer")) repouso = rt.anchoredPosition;
        }

        public void OnBeginDrag(PointerEventData e)
        {
            if (!ativo || dedo != Nenhum) return;
            dedo = e.pointerId;
            arrastou = true;
            longe = 0f;
            canvas = GetComponentInParent<Canvas>().rootCanvas;
            // pegou de novo enquanto ela voltava ou balançava: o lugar dela continua sendo o de antes
            bool voltando = paiOriginal != null && (Anim.Ocupado(rt, "mover") || Anim.Ocupado(rt, "tremer"));
            bool balancando = Anim.Ocupado(rt, "tremer");
            Anim.Parar(rt, "mover");
            Anim.Parar(rt, "tremer");
            if (!voltando)
            {
                if (balancando) rt.anchoredPosition = repouso;
                paiOriginal = rt.parent;
                posOriginal = rt.anchoredPosition;
                posMundoOriginal = rt.position;
                indiceOriginal = rt.GetSiblingIndex();
            }
            rt.SetParent(canvas.transform, true);
            rt.SetAsLastSibling();
            // Modo Calmo: a peça cresce só um pouquinho ao ser pega e sem som
            Anim.Escala(rt, Vector3.one * (Calmo.MenosMovimento ? 1.05f : 1.12f), 0.12f);
            if (!Calmo.SonsSuaves) Som.I?.Efeito("pegar_peca");
        }

        public void OnDrag(PointerEventData e)
        {
            if (!ativo || !arrastou || e.pointerId != dedo) return;
            if (Orfa()) return;
            longe = Mathf.Max(longe, (e.position - e.pressPosition).magnitude);
            rt.position += (Vector3)(e.delta);
        }

        public void OnEndDrag(PointerEventData e)
        {
            if (e.pointerId != dedo) return;
            dedo = Nenhum;
            if (!ativo || !arrastou) return;
            if (Orfa()) return;
            Anim.Escala(rt, Vector3.one, 0.12f);
            // o dedo só escorregou um pouquinho: valeu como toque
            if (aoTocar != null && longe < rt.rect.width * rt.lossyScale.x * 0.25f)
            {
                if (Time.unscaledTime - ultimoToque < 0.25f) { Voltar(); return; } // toque duplo vale um
                ultimoToque = Time.unscaledTime;
                aoTocar(this);
            }
            else aoSoltar?.Invoke(this, e.position);
        }

        public void OnPointerClick(PointerEventData e)
        {
            if (!ativo || arrastou || Time.unscaledTime - ultimoToque < 0.25f) return; // toque duplo vale um
            ultimoToque = Time.unscaledTime;
            aoTocar?.Invoke(this);
        }

        /// <summary>
        /// Durante o arrasto a peça fica na raiz do Canvas; se a tela dela foi trocada nesse meio-tempo,
        /// a peça ficaria "solta" por cima das telas seguintes. Nesse caso ela some.
        /// </summary>
        bool Orfa()
        {
            if (paiOriginal != null || rt.parent != canvas?.transform) return false;
            Destroy(gameObject);
            return true;
        }

        /// <summary>Volta para onde estava (encaixe errado).</summary>
        public void Voltar()
        {
            if (Orfa()) return;
            if (paiOriginal == null) return;
            rt.SetParent(paiOriginal, true);
            rt.SetSiblingIndex(indiceOriginal);
            Anim.Rodar(rt, "mover", VoltarRotina(posMundoOriginal));
        }

        System.Collections.IEnumerator VoltarRotina(Vector3 destinoMundo)
        {
            var ini = rt.position;
            var ease = Calmo.Suave(Ease.OutBack); // calmo: volta sem passar do ponto
            float t = 0f;
            while (t < 0.3f && rt != null)
            {
                t += Time.unscaledDeltaTime;
                rt.position = Vector3.LerpUnclamped(ini, destinoMundo, ease(t / 0.3f));
                yield return null;
            }
            if (rt != null) rt.anchoredPosition = posOriginal;
        }
    }
}
