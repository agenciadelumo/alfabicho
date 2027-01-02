using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace JogoDasSilabas
{
    /// <summary>
    /// Palavra que é um bichinho (TATU, LEÃO…) usa o próprio personagem como figura, e o broche dele mostra a 1ª letra:
    /// na hora de ouvir, ler ou escrever a palavra, isso seria a resposta. Nas figuras de palavra o broche fica liso.
    /// Na cidade, na casa da letra e na apresentação o personagem continua com a letra no peito.
    /// Medidas em pixels do desenho, a partir do canto de cima à esquerda do recorte. Refez a figura em Letras/? Meça de novo.
    /// </summary>
    public static class BrocheVazio
    {
        readonly struct Broche
        {
            public readonly float x, y, raio, larg, alt;
            public readonly Color cor;

            public Broche(float x, float y, float raio, float larg, float alt, string feltro)
            {
                this.x = x; this.y = y; this.raio = raio; this.larg = larg; this.alt = alt;
                cor = ColorUtility.TryParseHtmlString("#" + feltro, out var c) ? c : Color.white;
            }
        }

        static readonly Dictionary<char, Broche> broches = new Dictionary<char, Broche>
        {
            ['B'] = new Broche(240, 424, 42, 554, 800, "DBDDE0"),
            ['D'] = new Broche(236, 462, 35, 547, 800, "D5D0C5"),
            ['E'] = new Broche(377, 443, 38, 629, 800, "DAD7D2"),
            ['H'] = new Broche(269, 444, 27, 578, 800, "D9D8D8"),
            ['I'] = new Broche(244, 441, 33, 558, 800, "DDDADC"),
            ['K'] = new Broche(177, 477, 47, 512, 800, "D8D0C4"),
            ['L'] = new Broche(265, 493, 33, 564, 800, "DDD7C9"),
            ['N'] = new Broche(246, 461, 40, 519, 800, "D3D3D5"),
            ['Q'] = new Broche(258, 414, 39, 626, 800, "D5D3D2"),
            ['R'] = new Broche(291, 517, 36, 591, 800, "DCD8D3"),
            ['T'] = new Broche(278, 501, 36, 502, 800, "DCD6CD"),
            ['U'] = new Broche(261, 497, 45, 561, 800, "DED6C9"),
            ['W'] = new Broche(290, 471, 51, 629, 800, "DBD4C6"),
            ['X'] = new Broche(265, 461, 49, 568, 800, "DCDAD6"),
            ['Y'] = new Broche(258, 478, 43, 564, 800, "DDD7CD"),
            ['Z'] = new Broche(223, 487, 38, 478, 800, "D4D5D5"),
        };

        /// <summary>Cobre a letra do broche. A figura precisa estar num quadro quadrado, sem distorcer (preserveAspect).</summary>
        public static void Cobrir(Image figura, string caminho)
        {
            const string pasta = "Letras/";
            if (caminho == null || !caminho.StartsWith(pasta) || caminho.Length != pasta.Length + 1) return;
            if (!broches.TryGetValue(caminho[pasta.Length], out var b)) return;
            float lado = Mathf.Max(b.larg, b.alt);
            var centro = new Vector2(0.5f + (b.x - b.larg / 2f) / lado, 0.5f + (b.alt / 2f - b.y) / lado);
            var meio = Vector2.one * (b.raio / lado);
            var feltro = UIKit.Imagem(figura.transform, "BrocheVazio", Formas.Circulo, b.cor);
            feltro.raycastTarget = false;
            var rt = feltro.rectTransform;
            rt.anchorMin = centro - meio;
            rt.anchorMax = centro + meio;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
        }
    }
}
