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

        /// <summary>Botão "de brinquedo": face colorida sobre uma sombra mais escura, afunda ao tocar.</summary>
        public static Botao Botao(Transform pai, string nome, Vector2 tamanho, Color cor, Action aoTocar,
            string rotulo = null, Sprite icone = null, Sprite forma = null)
        {
            forma = forma != null ? forma : Formas.Arredondado;
            bool fatiada = forma == Formas.Arredondado;
            var raiz = Novo(nome, pai);
            raiz.sizeDelta = tamanho;

            var sombra = Imagem(raiz, "Sombra", forma, Cores.Escurecer(cor, 0.7f), fatiada);
            sombra.preserveAspect = false;
            sombra.rectTransform.Esticar();
            sombra.rectTransform.offsetMax = new Vector2(0, -10);
            sombra.raycastTarget = true;

            var face = Imagem(raiz, "Face", forma, cor, fatiada);
            face.preserveAspect = false;
            face.rectTransform.Esticar();
            face.rectTransform.offsetMin = new Vector2(0, 10);
            face.raycastTarget = false;

            if (icone != null)
            {
                var ic = Imagem(face.transform, "Icone", icone, Color.white);
                ic.rectTransform.Esticar(Mathf.Min(tamanho.x, tamanho.y) * 0.2f);
                ic.raycastTarget = false;
                if (!string.IsNullOrEmpty(rotulo))
                {
                    ic.rectTransform.anchorMin = new Vector2(0f, 0.35f);
                }
            }
            if (!string.IsNullOrEmpty(rotulo))
            {
                var t = Texto(face.transform, rotulo, Mathf.Min(64f, tamanho.y * 0.42f), Color.white, TextAlignmentOptions.Center, 0.18f);
                if (icone != null)
                {
                    t.rectTransform.anchorMax = new Vector2(1f, 0.4f);
                    t.fontSize = tamanho.y * 0.16f;
                }
            }

            var b = raiz.gameObject.AddComponent<Botao>();
            b.face = face.rectTransform;
            b.aoTocar = aoTocar;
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
        float ultimoToque;

        public void OnPointerDown(PointerEventData e)
        {
            if (!interativo || face == null) return;
            face.offsetMin = new Vector2(0, 2);
            face.offsetMax = new Vector2(0, -8);
        }

        public void OnPointerUp(PointerEventData e) => Soltar();
        public void OnPointerExit(PointerEventData e) => Soltar();

        void Soltar()
        {
            if (face == null) return;
            face.offsetMin = new Vector2(0, 10);
            face.offsetMax = Vector2.zero;
        }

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

        void Awake()
        {
            rt = (RectTransform)transform;
        }

        public Vector2 PosicaoOriginal => posOriginal;

        public void OnPointerDown(PointerEventData e)
        {
            arrastou = false;
        }

        public void OnBeginDrag(PointerEventData e)
        {
            if (!ativo) return;
            arrastou = true;
            canvas = GetComponentInParent<Canvas>().rootCanvas;
            paiOriginal = rt.parent;
            posOriginal = rt.anchoredPosition;
            posMundoOriginal = rt.position;
            indiceOriginal = rt.GetSiblingIndex();
            rt.SetParent(canvas.transform, true);
            rt.SetAsLastSibling();
            Anim.Escala(rt, Vector3.one * 1.12f, 0.12f);
            Som.I?.Efeito("pegar_peca");
        }

        public void OnDrag(PointerEventData e)
        {
            if (!ativo || !arrastou) return;
            rt.position += (Vector3)(e.delta);
        }

        public void OnEndDrag(PointerEventData e)
        {
            if (!ativo || !arrastou) return;
            Anim.Escala(rt, Vector3.one, 0.12f);
            aoSoltar?.Invoke(this, e.position);
        }

        public void OnPointerClick(PointerEventData e)
        {
            if (!ativo || arrastou) return;
            aoTocar?.Invoke(this);
        }

        /// <summary>Volta para onde estava (encaixe errado).</summary>
        public void Voltar()
        {
            if (paiOriginal == null) return;
            rt.SetParent(paiOriginal, true);
            rt.SetSiblingIndex(indiceOriginal);
            Anim.Rodar(rt, "mover", VoltarRotina(posMundoOriginal));
        }

        System.Collections.IEnumerator VoltarRotina(Vector3 destinoMundo)
        {
            var ini = rt.position;
            float t = 0f;
            while (t < 0.3f)
            {
                t += Time.unscaledDeltaTime;
                rt.position = Vector3.LerpUnclamped(ini, destinoMundo, Ease.OutBack(t / 0.3f));
                yield return null;
            }
            rt.anchoredPosition = posOriginal;
        }
    }
}
