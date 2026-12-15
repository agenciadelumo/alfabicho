using System.Collections.Generic;
using UnityEngine;

namespace JogoDasSilabas
{
    /// <summary>
    /// Carrega as figuras 3D (Bichos/, Letras/, Mascote/, Palavras/).
    /// Elas ficam guardadas numa tela quadrada transparente (1024 ou 512), para o navegador
    /// conseguir comprimir (Tools/preparar_texturas.py). Aqui o sprite é recriado só com o
    /// recorte do desenho (Resources/Data/recortes.json), então o tamanho na tela não muda.
    /// Figura de outra pasta (ou sem recorte) é carregada como sprite comum.
    /// </summary>
    public static class Arte
    {
        [System.Serializable] class Item { public string id; public int x, y, w, h, caixa; }
        [System.Serializable] class Manifesto { public Item[] itens; }

        static Dictionary<string, Item> recortes;
        static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();

        public static Sprite Carregar(string caminho)
        {
            if (string.IsNullOrEmpty(caminho)) return null;
            if (cache.TryGetValue(caminho, out var s)) return s; // também guarda "não existe"

            s = Resources.Load<Sprite>(caminho); // importada como sprite (pastas comuns)
            if (s == null)
            {
                var tex = Resources.Load<Texture2D>(caminho);
                if (tex != null)
                {
                    var r = new Rect(0, 0, tex.width, tex.height);
                    if (Recortes().TryGetValue(caminho, out var c) && c.caixa > 0)
                    {
                        // se o Unity reduziu a textura (tamanho máximo), o recorte reduz junto
                        float k = tex.width / (float)c.caixa;
                        r = new Rect(c.x * k, c.y * k, Mathf.Min(c.w * k, tex.width), Mathf.Min(c.h * k, tex.height));
                    }
                    s = Sprite.Create(tex, r, new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
                    s.name = caminho;
                }
            }
            cache[caminho] = s;
            return s;
        }

        static Dictionary<string, Item> Recortes()
        {
            if (recortes != null) return recortes;
            recortes = new Dictionary<string, Item>();
            var txt = Resources.Load<TextAsset>("Data/recortes");
            if (txt == null) return recortes;
            var m = JsonUtility.FromJson<Manifesto>(txt.text);
            if (m?.itens != null)
                foreach (var it in m.itens) recortes[it.id] = it;
            return recortes;
        }
    }
}
