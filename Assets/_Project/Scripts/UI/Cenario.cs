using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace JogoDasSilabas
{
    /// <summary>
    /// Fundo com profundidade: céu, sol, nuvens que passam devagar e colinas.
    /// Se existir Resources/Cenarios/fundo (arte final), ela substitui o céu e as colinas.
    /// </summary>
    public class Cenario : MonoBehaviour
    {
        readonly List<(RectTransform rt, float vel)> nuvens = new List<(RectTransform, float)>();
        RectTransform sol;
        float t;

        public void Montar()
        {
            var rt = (RectTransform)transform;
            var arte = Resources.Load<Sprite>("Cenarios/fundo");
            if (arte != null)
            {
                var img = UIKit.Imagem(rt, "Fundo", arte);
                img.preserveAspect = false;
                img.rectTransform.Esticar();
                img.gameObject.AddComponent<AspectRatioFitter>().aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
                img.GetComponent<AspectRatioFitter>().aspectRatio = arte.rect.width / arte.rect.height;
                img.raycastTarget = false;
                CriarNuvens(rt, 3);
                return;
            }

            var ceu = UIKit.Imagem(rt, "Ceu", Formas.Gradiente(Cores.CeuTopo, Color.Lerp(Cores.Ceu, Color.white, 0.5f)));
            ceu.preserveAspect = false;
            ceu.rectTransform.Esticar();
            ceu.raycastTarget = false;

            sol = UIKit.Imagem(rt, "Sol", Formas.Circulo, new Color(1f, 0.93f, 0.55f)).rectTransform;
            sol.Posicionar(new Vector2(0.88f, 0.86f), new Vector2(190, 190));
            var brilho = UIKit.Imagem(sol, "Brilho", Formas.Circulo, new Color(1f, 0.95f, 0.6f, 0.35f)).rectTransform;
            brilho.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(300, 300));
            brilho.SetAsFirstSibling();

            CriarNuvens(rt, 4);

            Colina(rt, new Vector2(0.15f, 0f), new Vector2(1500, 620), Color.Lerp(Cores.Verde, Cores.Ceu, 0.35f), -180);
            Colina(rt, new Vector2(0.85f, 0f), new Vector2(1700, 680), Color.Lerp(Cores.Verde, Cores.Ceu, 0.25f), -200);
            Colina(rt, new Vector2(0.5f, 0f), new Vector2(2600, 520), Cores.Verde, -260);
            var grama = UIKit.Imagem(rt, "Grama", Formas.Arredondado, Cores.VerdeEscuro, true).rectTransform;
            grama.anchorMin = new Vector2(0, 0);
            grama.anchorMax = new Vector2(1, 0);
            grama.pivot = new Vector2(0.5f, 0);
            grama.sizeDelta = new Vector2(200, 70);
            grama.anchoredPosition = new Vector2(0, -30);
            foreach (var g in rt.GetComponentsInChildren<Graphic>()) g.raycastTarget = false;
        }

        void Colina(RectTransform pai, Vector2 ancora, Vector2 tamanho, Color cor, float y)
        {
            var c = UIKit.Imagem(pai, "Colina", Formas.Circulo, cor);
            c.preserveAspect = false;
            c.rectTransform.Posicionar(ancora, tamanho, new Vector2(0, y));
        }

        void CriarNuvens(RectTransform pai, int quantas)
        {
            for (int i = 0; i < quantas; i++)
            {
                var n = UIKit.Novo("Nuvem", pai);
                n.anchorMin = n.anchorMax = new Vector2(0f, 0.62f + 0.3f * (i % 3) / 3f);
                n.sizeDelta = new Vector2(260, 110);
                n.anchoredPosition = new Vector2(Random.Range(0f, Jogo.Resolucao.x), Random.Range(-30f, 30f));
                float escala = Random.Range(0.7f, 1.2f);
                n.localScale = Vector3.one * escala;
                Bolha(n, new Vector2(-70, -10), 110);
                Bolha(n, new Vector2(0, 15), 140);
                Bolha(n, new Vector2(75, -12), 100);
                var base_ = UIKit.Imagem(n, "Base", Formas.Arredondado, Color.white, true).rectTransform;
                base_.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(240, 70), new Vector2(0, -30));
                nuvens.Add((n, Random.Range(12f, 28f) * escala));
            }
        }

        static void Bolha(RectTransform pai, Vector2 pos, float d)
        {
            var b = UIKit.Imagem(pai, "Bolha", Formas.Circulo, Color.white).rectTransform;
            b.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(d, d), pos);
            b.GetComponent<Image>().raycastTarget = false;
        }

        void Update()
        {
            t += Time.unscaledDeltaTime;
            foreach (var (rt, vel) in nuvens)
            {
                if (rt == null) continue;
                var p = rt.anchoredPosition;
                p.x += vel * Time.unscaledDeltaTime;
                if (p.x > Jogo.Resolucao.x + 300) p.x = -300;
                rt.anchoredPosition = p;
            }
            if (sol != null) sol.localScale = Vector3.one * (1f + Mathf.Sin(t * 1.3f) * 0.03f);
        }
    }

    public static class Efeitos
    {
        /// <summary>Chuva de confete sobre a tela.</summary>
        public static void Confete(int quantidade = 70)
        {
            var pai = Jogo.I.CamadaEfeitos;
            Som.I.Efeito("confete", 0f);
            for (int i = 0; i < quantidade; i++)
            {
                var img = UIKit.Imagem(pai, "Confete", i % 3 == 0 ? Formas.Circulo : Formas.Arredondado, Cores.DaSilaba(i), i % 3 != 0);
                img.raycastTarget = false;
                img.preserveAspect = false;
                var rt = img.rectTransform;
                rt.anchorMin = rt.anchorMax = new Vector2(Random.value, 1f);
                rt.sizeDelta = i % 3 == 0 ? new Vector2(22, 22) : new Vector2(16, 30);
                rt.anchoredPosition = new Vector2(0, Random.Range(20f, 300f));
                Anim.Rodar(rt, "cair", Cair(rt));
            }
        }

        static IEnumerator Cair(RectTransform rt)
        {
            float vel = Random.Range(380f, 650f);
            float giro = Random.Range(-360f, 360f);
            float balanco = Random.Range(1.5f, 3f);
            float fase = Random.value * 6f;
            float t = 0f;
            float x0 = rt.anchoredPosition.x;
            while (rt != null && rt.anchoredPosition.y > -Jogo.Resolucao.y - 100)
            {
                t += Time.unscaledDeltaTime;
                var p = rt.anchoredPosition;
                p.y -= vel * Time.unscaledDeltaTime;
                p.x = x0 + Mathf.Sin(t * balanco + fase) * 40f;
                rt.anchoredPosition = p;
                rt.localEulerAngles = new Vector3(0, Mathf.Sin(t * 4f + fase) * 70f, t * giro);
                yield return null;
            }
            if (rt != null) Object.Destroy(rt.gameObject);
        }

        /// <summary>Estrelinhas saindo de um ponto (acerto).</summary>
        public static void Brilho(RectTransform origem, int quantidade = 10)
        {
            var pai = Jogo.I.CamadaEfeitos;
            for (int i = 0; i < quantidade; i++)
            {
                var img = UIKit.Imagem(pai, "Brilho", Formas.Estrela, Cores.Amarelo);
                img.raycastTarget = false;
                var rt = img.rectTransform;
                rt.sizeDelta = new Vector2(46, 46);
                rt.position = origem.position;
                float ang = i * Mathf.PI * 2f / quantidade + Random.Range(-0.2f, 0.2f);
                Anim.Rodar(rt, "brilho", Espalhar(rt, new Vector2(Mathf.Cos(ang), Mathf.Sin(ang))));
            }
        }

        static IEnumerator Espalhar(RectTransform rt, Vector2 dir)
        {
            var ini = rt.anchoredPosition;
            float dist = Random.Range(140f, 240f);
            float t = 0f;
            while (t < 0.6f && rt != null)
            {
                t += Time.unscaledDeltaTime;
                float k = Ease.OutCubic(t / 0.6f);
                rt.anchoredPosition = ini + dir * dist * k;
                rt.localScale = Vector3.one * (1f - k * 0.8f);
                rt.localEulerAngles = new Vector3(0, 0, k * 180f);
                yield return null;
            }
            if (rt != null) Object.Destroy(rt.gameObject);
        }
    }
}
