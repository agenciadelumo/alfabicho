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
        public static Cenario I { get; private set; }

        readonly List<(RectTransform rt, float vel)> nuvens = new List<(RectTransform, float)>();
        RectTransform sol;
        float t;
        Image arte, veu;
        CanvasGroup arteGrupo;
        AspectRatioFitter arteAjuste;
        string caminhoAtual;
        Coroutine troca;
        float escurecerAtual;
        bool veuCalmo; // o véu atual foi feito com o Modo Calmo (menos movimento) ligado?

        /// <summary>
        /// Troca o fundo para uma arte de Resources (ex.: "Cenarios/bosque") com fade.
        /// null = céu procedural. "escurecer" (0..1) põe um véu para destacar a interface.
        /// </summary>
        public void Definir(string caminho, float escurecer = 0f)
        {
            escurecerAtual = escurecer;
            if (veu != null) Anim.Rodar(veu, "veu", Veu(escurecer));
            if (caminho == caminhoAtual) return;
            caminhoAtual = caminho;
            var spr = string.IsNullOrEmpty(caminho) ? null : Resources.Load<Sprite>(caminho);
            if (troca != null) StopCoroutine(troca);
            troca = StartCoroutine(Trocar(spr));
        }

        IEnumerator Trocar(Sprite spr)
        {
            if (arteGrupo.alpha > 0f) yield return Anim.Fade(arteGrupo, 0f, 0.18f);
            if (spr == null) yield break;
            arte.sprite = spr;
            arteAjuste.aspectRatio = spr.rect.width / spr.rect.height;
            yield return Anim.Fade(arteGrupo, 1f, 0.3f);
        }

        IEnumerator Veu(float alvo)
        {
            var c0 = veu.color;
            // Modo Calmo: véu um pouco mais forte, para o fundo chamar menos atenção atrás da interface
            float a = alvo * 0.6f;
            veuCalmo = Calmo.MenosMovimento;
            if (veuCalmo) a = Mathf.Min(1f, a + 0.15f);
            var c1 = new Color(0.1f, 0.06f, 0.02f, a);
            for (float k = 0; k < 1f; k += Time.unscaledDeltaTime / 0.3f)
            {
                veu.color = Color.Lerp(c0, c1, k);
                yield return null;
            }
            veu.color = c1;
        }

        // Modo Calmo ligado ou desligado na hora (tela inicial, Opções): o véu se ajusta sem esperar a próxima tela.
        // Só refaz quando o calmo de fato mudou: o aviso também vem ao escolher a criança, e fora do calmo nada muda.
        void AoMudarCalmo()
        {
            if (veu != null && Calmo.MenosMovimento != veuCalmo) Anim.Rodar(veu, "veu", Veu(escurecerAtual));
        }

        void OnDestroy() => Calmo.AoMudar -= AoMudarCalmo;

        void MontarCamadaArte(RectTransform rt)
        {
            var grupo = UIKit.Novo("Arte", rt).Esticar();
            arteGrupo = grupo.gameObject.AddComponent<CanvasGroup>();
            arteGrupo.alpha = 0f;
            arteGrupo.blocksRaycasts = false;
            arte = UIKit.Imagem(grupo, "Imagem", null);
            arte.preserveAspect = false;
            arte.rectTransform.Esticar();
            arte.raycastTarget = false;
            arteAjuste = arte.gameObject.AddComponent<AspectRatioFitter>();
            arteAjuste.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            arteAjuste.aspectRatio = 16f / 9f;
            veu = UIKit.Imagem(rt, "Veu", Formas.Arredondado, new Color(0, 0, 0, 0), true);
            veu.preserveAspect = false;
            veu.rectTransform.Esticar(-20);
            veu.raycastTarget = false;
        }

        public void Montar()
        {
            I = this;
            Calmo.AoMudar += AoMudarCalmo;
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
                MontarCamadaArte(rt);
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
            MontarCamadaArte(rt);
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
                n.anchoredPosition = new Vector2(Random.Range(0f, Jogo.LarguraTela), Random.Range(-30f, 30f));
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
            // Modo Calmo: fundo parado (as nuvens não andam e o sol não pulsa)
            if (Calmo.MenosMovimento)
            {
                if (sol != null) sol.localScale = Vector3.one;
                return;
            }
            foreach (var (rt, vel) in nuvens)
            {
                if (rt == null) continue;
                var p = rt.anchoredPosition;
                p.x += vel * Time.unscaledDeltaTime;
                if (p.x > Jogo.LarguraTela + 300) p.x = -300;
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
            // Modo Calmo: comemoração simples não tem confete; só com menos movimento, poucas peças
            // em tons pastel, caindo devagar e sem girar
            if (Calmo.ComemoracaoSimples) return;
            bool calmo = Calmo.MenosMovimento;
            quantidade = Calmo.Qtd(quantidade, 10);
            var pai = Jogo.I.CamadaEfeitos;
            Som.I.Efeito("confete", 0f);
            for (int i = 0; i < quantidade; i++)
            {
                var cor = calmo ? Color.Lerp(Cores.DaSilaba(i), Color.white, 0.5f) : Cores.DaSilaba(i);
                var img = UIKit.Imagem(pai, "Confete", i % 3 == 0 ? Formas.Circulo : Formas.Arredondado, cor, i % 3 != 0);
                img.raycastTarget = false;
                img.preserveAspect = false;
                var rt = img.rectTransform;
                rt.anchorMin = rt.anchorMax = new Vector2(Random.value, 1f);
                rt.sizeDelta = i % 3 == 0 ? new Vector2(22, 22) : new Vector2(16, 30);
                rt.anchoredPosition = new Vector2(0, Random.Range(20f, 300f));
                Anim.Rodar(rt, "cair", Cair(rt, calmo));
            }
        }

        static IEnumerator Cair(RectTransform rt, bool calmo)
        {
            float vel = Random.Range(380f, 650f);
            float giro = Random.Range(-360f, 360f);
            float balanco = Random.Range(1.5f, 3f);
            float fase = Random.value * 6f;
            float amplitude = 40f;
            if (calmo)
            {
                // calmo: cai bem devagar, balança pouco e não gira
                vel *= 0.35f;
                balanco *= 0.5f;
                amplitude = 20f;
            }
            float t = 0f;
            float x0 = rt.anchoredPosition.x;
            // a altura real da camada (em 4:3 o Canvas tem ~1250 de altura): sumia antes de chegar ao chão
            float fim = -(rt.parent is RectTransform pai ? Mathf.Max(pai.rect.height, Jogo.Resolucao.y) : Jogo.Resolucao.y) - 100f;
            while (rt != null && rt.anchoredPosition.y > fim)
            {
                t += Time.unscaledDeltaTime;
                var p = rt.anchoredPosition;
                p.y -= vel * Time.unscaledDeltaTime;
                p.x = x0 + Mathf.Sin(t * balanco + fase) * amplitude;
                rt.anchoredPosition = p;
                if (!calmo) rt.localEulerAngles = new Vector3(0, Mathf.Sin(t * 4f + fase) * 70f, t * giro);
                yield return null;
            }
            if (rt != null) Object.Destroy(rt.gameObject);
        }

        /// <summary>Estrelinhas saindo de um ponto (acerto).</summary>
        public static void Brilho(RectTransform origem, int quantidade = 10)
        {
            // Modo Calmo: no máximo 3 estrelinhas, um pouco mais lentas e sem girar
            bool calmo = Calmo.MenosMovimento;
            quantidade = Calmo.Qtd(quantidade, 3);
            var pai = Jogo.I.CamadaEfeitos;
            for (int i = 0; i < quantidade; i++)
            {
                var img = UIKit.Imagem(pai, "Brilho", Formas.Estrela, Cores.Amarelo);
                img.raycastTarget = false;
                var rt = img.rectTransform;
                rt.sizeDelta = new Vector2(46, 46);
                rt.position = origem.position;
                float ang = i * Mathf.PI * 2f / quantidade + Random.Range(-0.2f, 0.2f);
                Anim.Rodar(rt, "brilho", Espalhar(rt, new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)), calmo));
            }
        }

        static IEnumerator Espalhar(RectTransform rt, Vector2 dir, bool calmo)
        {
            var ini = rt.anchoredPosition;
            float dist = Random.Range(140f, 240f);
            float dur = Calmo.Dur(0.6f);
            float t = 0f;
            while (t < dur && rt != null)
            {
                t += Time.unscaledDeltaTime;
                float k = Ease.OutCubic(t / dur);
                rt.anchoredPosition = ini + dir * dist * k;
                rt.localScale = Vector3.one * (1f - k * 0.8f);
                if (!calmo) rt.localEulerAngles = new Vector3(0, 0, k * 180f);
                yield return null;
            }
            if (rt != null) Object.Destroy(rt.gameObject);
        }
    }
}
