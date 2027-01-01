using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace JogoDasSilabas
{
    /// <summary>
    /// Marca-texto atrás da letra do dia, dentro de uma palavra escrita. A letra continua no marrom das outras
    /// (contraste alto) e o fundo claro tem a cor do bichinho: quem não enxerga bem as cores também acha a letra.
    /// Regra do projeto: cor nunca vem sozinha; junto dela vem uma forma, um desenho ou uma palavra.
    /// </summary>
    public class MarcaLetra : MonoBehaviour
    {
        const float Forca = 0.7f; // 70% da cor do bicho: o contraste da letra fica acima de 5,9
        TextMeshProUGUI texto;
        RectTransform marcas;
        readonly List<Image> fundos = new List<Image>();

        /// <summary>Escreve a palavra em maiúsculas e marca todas as vezes em que a letra aparece (com ou sem acento).</summary>
        public static void Escrever(TextMeshProUGUI t, string palavra, Letra l)
        {
            if (!t.TryGetComponent<MarcaLetra>(out var m)) m = t.gameObject.AddComponent<MarcaLetra>();
            m.Marcar(t, palavra, l);
        }

        void Marcar(TextMeshProUGUI t, string palavra, Letra l)
        {
            texto = t;
            t.text = palavra.ToUpperInvariant();
            if (marcas == null)
            {
                // irmão que vem antes do texto: fica atrás dele
                marcas = UIKit.Novo("Marcas", t.transform.parent);
                marcas.SetSiblingIndex(t.transform.GetSiblingIndex());
            }
            Acompanhar();
            t.ForceMeshUpdate();
            int usados = 0;
            var info = t.textInfo;
            for (int i = 0; l != null && i < info.characterCount; i++)
            {
                var ch = info.characterInfo[i];
                if (!ch.isVisible || Texto.Simples(ch.character) != l.C) continue;
                if (usados == fundos.Count)
                {
                    var nova = UIKit.Imagem(marcas, "Marca", Formas.Arredondado, Color.white, true);
                    nova.preserveAspect = false;
                    nova.raycastTarget = false; // não é botão
                    fundos.Add(nova);
                }
                var img = fundos[usados++];
                float folga = ch.pointSize * 0.07f;
                Vector2 a = ch.bottomLeft, b = ch.topRight;
                img.color = Color.Lerp(Color.white, l.Cor, Forca);
                img.pixelsPerUnitMultiplier = 2.5f; // cantos pouco redondos, para não parecer vaga nem botão
                img.rectTransform.anchorMin = img.rectTransform.anchorMax = marcas.pivot;
                img.rectTransform.sizeDelta = new Vector2(b.x - a.x + folga * 2f, b.y - a.y + folga * 2f);
                img.rectTransform.anchoredPosition = (a + b) * 0.5f;
                img.gameObject.SetActive(true);
            }
            for (int i = usados; i < fundos.Count; i++) fundos[i].gameObject.SetActive(false);
        }

        /// <summary>As marcas andam junto com o texto (pulinho, entrada).</summary>
        void Acompanhar()
        {
            if (marcas == null || texto == null) return;
            var rt = texto.rectTransform;
            marcas.anchorMin = rt.anchorMin;
            marcas.anchorMax = rt.anchorMax;
            marcas.pivot = rt.pivot;
            marcas.sizeDelta = rt.sizeDelta;
            marcas.anchoredPosition = rt.anchoredPosition;
            marcas.localScale = rt.localScale;
            marcas.localRotation = rt.localRotation;
        }

        void LateUpdate() => Acompanhar();

        void OnDestroy()
        {
            if (marcas != null) Destroy(marcas.gameObject);
        }
    }
}
