using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace JogoDasSilabas
{
    /// <summary>
    /// "Pele" do jogo: o kit de interface ilustrado (Resources/UI, gerado no Higgsfield e recortado por
    /// Tools/extrair_ui.py). Se uma peça não existir, quem chamou usa a forma procedural (Formas.*).
    /// As bordas 9-slice vêm de Resources/UI/ui_kit.json; se o importador ainda não as aplicou,
    /// o sprite é recriado aqui com a borda certa.
    /// </summary>
    public static class Pele
    {
        [Serializable] class Item { public int[] tamanho; public int[] borda; public string tipo; }

        static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();
        static Dictionary<string, Vector4> bordas;

        public static bool Ativa => Get("botao_verde") != null;

        static void CarregarBordas()
        {
            bordas = new Dictionary<string, Vector4>();
            var txt = Resources.Load<TextAsset>("UI/ui_kit");
            if (txt == null) return;
            // JsonUtility não lê dicionário: extraímos "nome": {... "borda": [l,b,r,t] ...} na mão.
            string s = txt.text;
            int i = 0;
            while ((i = s.IndexOf("\"borda\"", i, StringComparison.Ordinal)) >= 0)
            {
                int fimNome = s.LastIndexOf("\": {", i, StringComparison.Ordinal);
                int iniNome = s.LastIndexOf('"', fimNome - 1);
                string nome = s.Substring(iniNome + 1, fimNome - iniNome - 1);
                int a = s.IndexOf('[', i), b = s.IndexOf(']', a);
                var partes = s.Substring(a + 1, b - a - 1).Split(',');
                if (partes.Length == 4)
                    bordas[nome] = new Vector4(Num(partes[0]), Num(partes[1]), Num(partes[2]), Num(partes[3]));
                i = b;
            }
        }

        static float Num(string t) => float.Parse(t.Trim(), System.Globalization.CultureInfo.InvariantCulture);

        /// <summary>Sprite do kit (ex.: "botao_verde", "Icones/estrela"), ou null.</summary>
        public static Sprite Get(string nome)
        {
            if (cache.TryGetValue(nome, out var s)) return s;
            s = Resources.Load<Sprite>("UI/" + nome);
            if (s != null)
            {
                if (bordas == null) CarregarBordas();
                if (s.border == Vector4.zero && bordas.TryGetValue(nome, out var b) && b != Vector4.zero)
                {
                    s = Sprite.Create(s.texture, s.rect, new Vector2(0.5f, 0.5f), s.pixelsPerUnit, 0, SpriteMeshType.FullRect, b);
                    s.name = nome;
                }
            }
            cache[nome] = s;
            return s;
        }

        public static Sprite Icone(string nome, Sprite reserva = null) => Get("Icones/" + nome) ?? reserva;

        public static Sprite IcPlay => Icone("play", Formas.Triangulo);
        public static Sprite IcVoltar => Icone("voltar", Formas.Triangulo);
        public static Sprite IcSom => Icone("som", Formas.AltoFalante);
        public static Sprite IcEngrenagem => Icone("engrenagem", Formas.Engrenagem);
        public static Sprite IcCadeado => Icone("cadeado", Formas.Cadeado);
        public static Sprite IcCasa => Icone("casa", Formas.Circulo);
        public static Sprite IcCerto => Icone("certo", Formas.Estrela);
        public static Sprite IcAlbum => Icone("album", Formas.Estrela);
        public static Sprite IcTrofeu => Icone("trofeu", Formas.Estrela);
        public static Sprite IcMedalha => Icone("medalha", Formas.Estrela);
        public static Sprite IcMapa => Icone("mapa", Formas.Circulo);
        public static Sprite IcMao => Icone("mao", Formas.Circulo);
        public static Sprite IcSemente => Icone("semente", Formas.Circulo);
        public static Sprite IcCoracao => Icone("coracao", Formas.Circulo);

        // ---------------- cores dos botões ----------------

        static readonly (string nome, Color cor)[] coresKit =
        {
            ("verde", new Color(0.40f, 0.74f, 0.30f)),
            ("azul", new Color(0.29f, 0.62f, 0.90f)),
            ("coral", new Color(0.95f, 0.45f, 0.40f)),
            ("amarelo", new Color(1.00f, 0.80f, 0.22f)),
            ("roxo", new Color(0.60f, 0.42f, 0.86f)),
            ("cinza", new Color(0.62f, 0.62f, 0.62f)),
            ("creme", new Color(0.97f, 0.93f, 0.83f)),
        };

        /// <summary>Nome da cor do kit mais parecida com a cor pedida.</summary>
        public static string NomeCor(Color c)
        {
            string melhor = "verde";
            float dist = float.MaxValue;
            Color.RGBToHSV(c, out float h, out float sat, out float v);
            foreach (var (nome, cor) in coresKit)
            {
                Color.RGBToHSV(cor, out float h2, out float s2, out float v2);
                float dh = Mathf.Abs(h - h2);
                dh = Mathf.Min(dh, 1f - dh);
                // cores pouco saturadas (cinza, creme) comparam por saturação e brilho
                float d = (sat < 0.25f || s2 < 0.25f)
                    ? Mathf.Abs(sat - s2) * 2f + Mathf.Abs(v - v2) + (sat < 0.25f && s2 < 0.25f ? 0f : 1f)
                    : dh * 4f + Mathf.Abs(sat - s2) * 0.5f + Mathf.Abs(v - v2) * 0.5f;
                if (d < dist) { dist = d; melhor = nome; }
            }
            return melhor;
        }

        public static Sprite BotaoRetangular(Color c) => Get("botao_" + NomeCor(c));
        public static Sprite BotaoRedondo(Color c) => Get("redondo_" + NomeCor(c));

        public static Sprite Tile(int indice)
        {
            string[] nomes = { "tile_laranja", "tile_azul", "tile_verde", "tile_roxo", "tile_rosa", "tile_amarelo" };
            return Get(nomes[Mathf.Abs(indice) % nomes.Length]);
        }

        // ---------------- estrelas ----------------

        public static void PintarEstrela(Image img, bool cheia)
        {
            var s = Icone(cheia ? "estrela" : "estrela_vazia");
            if (s != null)
            {
                img.sprite = s;
                img.color = Color.white;
            }
            else
            {
                img.sprite = Formas.Estrela;
                img.color = cheia ? Cores.Amarelo : new Color(1, 1, 1, 0.45f);
            }
        }

        // ---------------- painéis ----------------

        // quanto a moldura de madeira passa para fora do painel: no desenho, as folhas ficam na margem e a madeira
        // só acaba uns 75 px para dentro. Assim o tamanho pedido é todo de papel, livre para títulos e botões
        static readonly Vector2 molduraBaixoEsq = new Vector2(56f, 60f), molduraCimaDir = new Vector2(62f, 56f);

        /// <summary>
        /// Painel de fundo: moldura de madeira com folhas (grande) ou creme simples.
        /// <paramref name="tamanho"/> é a área útil: a moldura fica em volta dela.
        /// </summary>
        public static Image Painel(Transform pai, string nome, Vector2 tamanho, bool moldura = true)
        {
            bool comMoldura = moldura && tamanho.x >= 470 && tamanho.y >= 360 && Get("painel_moldura") != null;
            var spr = comMoldura ? Get("painel_moldura") : Get("painel_simples");
            Image img;
            if (comMoldura)
            {
                img = UIKit.Imagem(pai, nome, null, new Color(1f, 1f, 1f, 0f)); // a área útil só segura o toque
                var borda = UIKit.Imagem(img.transform, "Moldura", spr, Color.white, true);
                borda.preserveAspect = false;
                borda.raycastTarget = false;
                borda.rectTransform.Esticar();
                borda.rectTransform.offsetMin = -molduraBaixoEsq;
                borda.rectTransform.offsetMax = molduraCimaDir;
            }
            else if (spr != null)
            {
                img = UIKit.Imagem(pai, nome, spr, Color.white, true);
            }
            else
            {
                img = UIKit.Imagem(pai, nome, Formas.Arredondado, Cores.Creme, true);
                var sombra = img.gameObject.AddComponent<Shadow>();
                sombra.effectColor = new Color(0, 0, 0, 0.25f);
                sombra.effectDistance = new Vector2(0, -12);
            }
            img.preserveAspect = false;
            img.rectTransform.sizeDelta = tamanho;
            return img;
        }

        /// <summary>Contador em pílula com ícone (sementes, estrelas…).</summary>
        public static TMPro.TextMeshProUGUI Contador(Transform pai, string icone, string valor, Vector2 ancora, Vector2 deslocamento)
        {
            var fundoSpr = Get("barra_contador");
            var fundo = fundoSpr != null
                ? UIKit.Imagem(pai, "Contador", fundoSpr, Color.white, true)
                : UIKit.Imagem(pai, "Contador", Formas.Arredondado, new Color(1, 1, 1, 0.85f), true);
            fundo.preserveAspect = false;
            fundo.rectTransform.Posicionar(ancora, new Vector2(250, 86), deslocamento);
            var ic = UIKit.Imagem(fundo.transform, "Icone", Icone(icone, Formas.Estrela), Get("Icones/" + icone) != null ? Color.white : Cores.Amarelo);
            ic.rectTransform.Posicionar(new Vector2(0f, 0.5f), new Vector2(96, 96), new Vector2(34, 2));
            var t = UIKit.Texto(fundo.transform, valor, 52, Cores.Contorno);
            t.rectTransform.offsetMin = new Vector2(80, 0);
            return t;
        }
    }
}
