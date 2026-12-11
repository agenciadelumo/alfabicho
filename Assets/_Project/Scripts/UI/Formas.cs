using System;
using System.Collections.Generic;
using UnityEngine;

namespace JogoDasSilabas
{
    /// <summary>
    /// Sprites gerados por código (cantos arredondados, círculo, estrela, ícones).
    /// Assim a interface funciona mesmo antes da arte final de UI existir.
    /// </summary>
    public static class Formas
    {
        static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();

        static Sprite Gerar(string chave, int w, int h, Func<float, float, float> alfa, Vector4 borda = default)
        {
            if (cache.TryGetValue(chave, out var s) && s != null) return s;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false)
            {
                name = "forma_" + chave,
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear,
            };
            var px = new Color32[w * h];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    float a = Mathf.Clamp01(alfa(x + 0.5f, y + 0.5f));
                    px[y * w + x] = new Color32(255, 255, 255, (byte)(a * 255));
                }
            tex.SetPixels32(px);
            tex.Apply(false, true);
            s = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, borda);
            s.name = chave;
            cache[chave] = s;
            return s;
        }

        // distância com sinal → alfa com borda suave de ~1.5px
        static float Suave(float dist) => Mathf.Clamp01(0.5f - dist / 1.5f);

        /// <summary>Retângulo arredondado fatiável (9-slice).</summary>
        public static Sprite Arredondado => Gerar("arred", 96, 96, (x, y) =>
        {
            const float r = 40f, c = 48f;
            float dx = Mathf.Max(Mathf.Abs(x - c) - (c - r), 0f);
            float dy = Mathf.Max(Mathf.Abs(y - c) - (c - r), 0f);
            return Suave(Mathf.Sqrt(dx * dx + dy * dy) - r);
        }, new Vector4(46, 46, 46, 46));

        public static Sprite Circulo => Gerar("circulo", 256, 256, (x, y) =>
            Suave(Vector2.Distance(new Vector2(x, y), new Vector2(128, 128)) - 126f));

        /// <summary>Anel (contorno de círculo) — para o buraco tracejado / vaga vazia.</summary>
        public static Sprite Anel => Gerar("anel", 256, 256, (x, y) =>
        {
            float d = Vector2.Distance(new Vector2(x, y), new Vector2(128, 128));
            return Suave(d - 126f) * Suave(116f - d);
        });

        /// <summary>Moldura arredondada vazada (vaga onde a sílaba se encaixa).</summary>
        public static Sprite MolduraArredondada => Gerar("moldura", 96, 96, (x, y) =>
        {
            const float r = 40f, c = 48f;
            float dx = Mathf.Max(Mathf.Abs(x - c) - (c - r), 0f);
            float dy = Mathf.Max(Mathf.Abs(y - c) - (c - r), 0f);
            float d = Mathf.Sqrt(dx * dx + dy * dy) - r;
            // tracejado ao longo do perímetro
            float ang = Mathf.Atan2(y - c, x - c);
            float traco = Mathf.Sin(ang * 24f + (x + y) * 0.02f) > -0.2f ? 1f : 0f;
            return Suave(d) * Suave(-d - 7f) * traco;
        }, new Vector4(46, 46, 46, 46));

        public static Sprite Estrela => Gerar("estrela", 256, 256, (x, y) =>
        {
            var p = new Vector2(x - 128f, y - 120f);
            return Suave(DistEstrela(p, 120f, 52f));
        });

        static float DistEstrela(Vector2 p, float rExt, float rInt)
        {
            // ponto dentro do polígono de 10 vértices (teste por ângulo)
            float ang = Mathf.Atan2(p.x, p.y);
            if (ang < 0) ang += Mathf.PI * 2f;
            float setor = Mathf.PI / 5f;
            float a = ang % (setor * 2f);
            float t = a / setor; // 0..2
            // vértices: externo em 0, interno em setor, externo em 2*setor
            Vector2 v0, v1;
            float baseAng = ang - a;
            if (t <= 1f)
            {
                v0 = Pol(baseAng, rExt);
                v1 = Pol(baseAng + setor, rInt);
            }
            else
            {
                v0 = Pol(baseAng + setor, rInt);
                v1 = Pol(baseAng + 2f * setor, rExt);
            }
            // distância com sinal até a aresta v0-v1 (positivo = fora)
            Vector2 e = v1 - v0;
            Vector2 n = new Vector2(e.y, -e.x).normalized;
            float d = Vector2.Dot(p - v0, n);
            if (Vector2.Dot(Vector2.zero - v0, n) > 0) d = -d;
            return d;
        }

        static Vector2 Pol(float ang, float r) => new Vector2(Mathf.Sin(ang) * r, Mathf.Cos(ang) * r);

        /// <summary>Triângulo apontando para a direita (play / próximo).</summary>
        public static Sprite Triangulo => Gerar("triangulo", 128, 128, (x, y) =>
        {
            return Suave(Tri(new Vector2(x, y), new Vector2(28, 14), new Vector2(28, 114), new Vector2(116, 64)));
        });

        // distância com sinal até a reta (positivo à esquerda de a→b)
        static float Aresta(Vector2 p, Vector2 a, Vector2 b)
        {
            Vector2 e = (b - a).normalized;
            Vector2 n = new Vector2(-e.y, e.x);
            return Vector2.Dot(p - a, n);
        }

        /// <summary>Alto-falante (repetir o áudio).</summary>
        public static Sprite AltoFalante => Gerar("altofalante", 128, 128, (x, y) =>
        {
            var p = new Vector2(x, y);
            float caixa = Mathf.Max(Mathf.Abs(x - 30f) - 12f, Mathf.Abs(y - 64f) - 16f);
            float cone = Mathf.Max(Mathf.Max(Aresta(p, new Vector2(70, 18), new Vector2(40, 48)), Aresta(p, new Vector2(40, 80), new Vector2(70, 110))), Mathf.Max(x - 70f, 38f - x));
            float corpo = Mathf.Min(caixa, cone);
            float d = Vector2.Distance(p, new Vector2(66, 64));
            float ondas = Mathf.Min(Mathf.Abs(d - 32f) - 5f, Mathf.Abs(d - 50f) - 5f);
            ondas = Mathf.Max(ondas, Mathf.Max(76f - x, Mathf.Abs(y - 64f) - (x - 66f)));
            return Suave(Mathf.Min(corpo, ondas));
        });

        /// <summary>Cadeado (nível bloqueado).</summary>
        public static Sprite Cadeado => Gerar("cadeado", 128, 128, (x, y) =>
        {
            float corpo = Mathf.Max(Mathf.Abs(x - 64f) - 38f, Mathf.Abs(y - 44f) - 30f);
            float d = Vector2.Distance(new Vector2(x, y), new Vector2(64, 76));
            float arco = Mathf.Max(Mathf.Abs(d - 26f) - 7f, 70f - y);
            return Suave(Mathf.Min(corpo, arco));
        });

        /// <summary>Seta circular (jogar de novo).</summary>
        public static Sprite Repetir => Gerar("repetir", 128, 128, (x, y) =>
        {
            var p = new Vector2(x, y);
            var c = new Vector2(64f, 64f);
            float d = (p - c).magnitude;
            float ang = Mathf.Atan2(y - 64f, x - 64f) * Mathf.Rad2Deg;
            float arco = Mathf.Abs(d - 38f) - 9f;
            if (ang > 55f && ang < 125f) arco = 99f; // abertura no topo
            float ponta = Tri(p, new Vector2(62, 112), new Vector2(92, 116), new Vector2(72, 78));
            return Suave(Mathf.Min(arco, ponta));
        });

        /// <summary>Distância com sinal até um triângulo (negativo = dentro), qualquer orientação.</summary>
        static float Tri(Vector2 p, Vector2 a, Vector2 b, Vector2 c)
        {
            float area = (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x);
            float e1 = Aresta(p, a, b), e2 = Aresta(p, b, c), e3 = Aresta(p, c, a);
            return area > 0f ? -Mathf.Min(e1, Mathf.Min(e2, e3)) : Mathf.Max(e1, Mathf.Max(e2, e3));
        }

        /// <summary>Engrenagem (opções).</summary>
        public static Sprite Engrenagem => Gerar("engrenagem", 128, 128, (x, y) =>
        {
            var p = new Vector2(x - 64f, y - 64f);
            float d = p.magnitude;
            float ang = Mathf.Atan2(p.y, p.x);
            float raio = 44f + (Mathf.Cos(ang * 8f) > 0.2f ? 12f : 0f);
            return Suave(d - raio) * Suave(16f - d);
        });

        /// <summary>Gradiente vertical para o céu.</summary>
        public static Sprite Gradiente(Color topo, Color baixo)
        {
            string chave = "grad_" + ColorUtility.ToHtmlStringRGB(topo) + ColorUtility.ToHtmlStringRGB(baixo);
            if (cache.TryGetValue(chave, out var s) && s != null) return s;
            var tex = new Texture2D(1, 64, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < 64; y++) tex.SetPixel(0, y, Color.Lerp(baixo, topo, y / 63f));
            tex.Apply();
            s = Sprite.Create(tex, new Rect(0, 0, 1, 64), new Vector2(0.5f, 0.5f));
            cache[chave] = s;
            return s;
        }
    }
}
