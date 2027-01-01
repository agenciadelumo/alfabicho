using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace JogoDasSilabas
{
    public static class Ease
    {
        public static float Linear(float t) => t;
        public static float OutCubic(float t) => 1f - Mathf.Pow(1f - t, 3f);
        public static float InCubic(float t) => t * t * t;
        public static float InOutSine(float t) => -(Mathf.Cos(Mathf.PI * t) - 1f) / 2f;

        public static float OutBack(float t)
        {
            const float c1 = 1.70158f, c3 = c1 + 1f;
            return 1f + c3 * Mathf.Pow(t - 1f, 3f) + c1 * Mathf.Pow(t - 1f, 2f);
        }

        public static float OutElastic(float t)
        {
            if (t <= 0f) return 0f;
            if (t >= 1f) return 1f;
            const float c4 = 2f * Mathf.PI / 3f;
            return Mathf.Pow(2f, -10f * t) * Mathf.Sin((t * 10f - 0.75f) * c4) + 1f;
        }

        public static float OutBounce(float t)
        {
            const float n1 = 7.5625f, d1 = 2.75f;
            if (t < 1f / d1) return n1 * t * t;
            if (t < 2f / d1) return n1 * (t -= 1.5f / d1) * t + 0.75f;
            if (t < 2.5f / d1) return n1 * (t -= 2.25f / d1) * t + 0.9375f;
            return n1 * (t -= 2.625f / d1) * t + 0.984375f;
        }
    }

    /// <summary>
    /// Tweens simples por corrotina (sem dependências externas).
    /// Cada (objeto, canal) só tem uma animação ativa: começar outra interrompe a anterior.
    /// No Modo Calmo os atalhos ficam suaves sozinhos: nada passa do ponto nem quica, pulos e
    /// tremidas são bem menores e nada pulsa sem parar (WCAG 2.2.2 e 2.3.3).
    /// </summary>
    public class Anim : MonoBehaviour
    {
        static Anim instancia;
        readonly Dictionary<(UnityEngine.Object, string), Coroutine> ativos = new Dictionary<(UnityEngine.Object, string), Coroutine>();

        static Anim I
        {
            get
            {
                if (instancia == null)
                {
                    var go = new GameObject("[Anim]");
                    DontDestroyOnLoad(go);
                    instancia = go.AddComponent<Anim>();
                }
                return instancia;
            }
        }

        public static Coroutine Rodar(UnityEngine.Object dono, string canal, IEnumerator rotina)
        {
            var chave = (dono, canal);
            Parar(dono, canal);
            // marca antes de começar: se a rotina terminar já no primeiro passo (ex.: alvo destruído),
            // o Envolver remove a marca e não fica uma entrada "ocupada" para sempre
            I.ativos[chave] = null;
            var c = I.StartCoroutine(Envolver(chave, rotina));
            if (I.ativos.ContainsKey(chave)) I.ativos[chave] = c;
            return c;
        }

        public static void Parar(UnityEngine.Object dono, string canal)
        {
            if (instancia == null || dono == null) return;
            var chave = (dono, canal);
            if (instancia.ativos.TryGetValue(chave, out var c) && c != null) instancia.StopCoroutine(c);
            instancia.ativos.Remove(chave);
        }

        public static bool Ocupado(UnityEngine.Object dono, string canal) =>
            instancia != null && dono != null && instancia.ativos.ContainsKey((dono, canal));

        public static Coroutine Esperar(IEnumerator rotina) => I.StartCoroutine(rotina);

        static IEnumerator Envolver((UnityEngine.Object, string) chave, IEnumerator rotina)
        {
            yield return rotina;
            I.ativos.Remove(chave);
        }

        static IEnumerator Interpolar(UnityEngine.Object alvo, float dur, Func<float, float> ease, Action<float> aplicar)
        {
            float t = 0f;
            while (t < dur)
            {
                if (alvo == null) yield break;
                t += Time.unscaledDeltaTime;
                aplicar(ease(Mathf.Clamp01(t / dur)));
                yield return null;
            }
            if (alvo != null) aplicar(1f);
        }

        // ---------- atalhos ----------

        public static Coroutine Escala(Transform tr, Vector3 alvo, float dur, Func<float, float> ease = null)
        {
            var ini = tr.localScale;
            return Rodar(tr, "escala", Interpolar(tr, dur, Calmo.Suave(ease ?? Ease.OutCubic), k => tr.localScale = Vector3.LerpUnclamped(ini, alvo, k)));
        }

        public static Coroutine Mover(RectTransform rt, Vector2 alvo, float dur, Func<float, float> ease = null)
        {
            var ini = rt.anchoredPosition;
            return Rodar(rt, "mover", Interpolar(rt, dur, Calmo.Suave(ease ?? Ease.OutCubic), k => rt.anchoredPosition = Vector2.LerpUnclamped(ini, alvo, k)));
        }

        /// <summary>Move até a posição de outro RectTransform (em coordenadas do mundo).</summary>
        public static Coroutine MoverPara(RectTransform rt, RectTransform destino, float dur, Func<float, float> ease = null)
        {
            var ini = rt.position;
            return Rodar(rt, "mover", Interpolar(rt, dur, Calmo.Suave(ease ?? Ease.OutCubic), k =>
            {
                if (destino != null) rt.position = Vector3.LerpUnclamped(ini, destino.position, k);
            }));
        }

        public static Coroutine Girar(RectTransform rt, float anguloFinal, float dur, Func<float, float> ease = null)
        {
            float ini = rt.localEulerAngles.z;
            return Rodar(rt, "girar", Interpolar(rt, dur, Calmo.Suave(ease ?? Ease.OutCubic), k => rt.localEulerAngles = new Vector3(0, 0, Mathf.LerpUnclamped(ini, anguloFinal, k))));
        }

        public static Coroutine Fade(CanvasGroup cg, float alvo, float dur)
        {
            float ini = cg.alpha;
            return Rodar(cg, "fade", Interpolar(cg, dur, Ease.Linear, k => cg.alpha = Mathf.Lerp(ini, alvo, k)));
        }

        /// <summary>Aparece "estourando" (0 → 1 com OutBack).</summary>
        public static Coroutine Pop(Transform tr, float dur = 0.35f, float atraso = 0f)
        {
            tr.localScale = Vector3.zero;
            return Rodar(tr, "escala", PopRotina(tr, dur, atraso));
        }

        static IEnumerator PopRotina(Transform tr, float dur, float atraso)
        {
            if (atraso > 0f) yield return new WaitForSecondsRealtime(atraso);
            // calmo: cresce devagar até o tamanho certo, sem "estourar" além dele
            if (Calmo.MenosMovimento) yield return Interpolar(tr, dur * 1.3f, Ease.OutCubic, k => tr.localScale = Vector3.one * k);
            else yield return Interpolar(tr, dur, Ease.OutBack, k => tr.localScale = Vector3.one * k);
        }

        /// <summary>
        /// Pulinho de alegria (squash &amp; stretch). No Modo Calmo fica bem menor e sem balançar no fim,
        /// a não ser quando o pulo é informação (sempre = true: o pulinho da datilologia em Libras).
        /// </summary>
        public static Coroutine Pulo(Transform tr, float forca = 1f, bool sempre = false)
        {
            bool suave = Calmo.MenosMovimento && !sempre;
            return Rodar(tr, "escala", PuloRotina(tr, suave ? forca * 0.35f : forca, suave));
        }

        static IEnumerator PuloRotina(Transform tr, float forca, bool suave)
        {
            Vector3 b = Vector3.one;
            yield return Interpolar(tr, 0.08f, Ease.OutCubic, k => tr.localScale = Vector3.Lerp(b, new Vector3(1f + 0.15f * forca, 1f - 0.15f * forca, 1f), k));
            yield return Interpolar(tr, 0.12f, Ease.OutCubic, k => tr.localScale = Vector3.Lerp(new Vector3(1f + 0.15f * forca, 1f - 0.15f * forca, 1f), new Vector3(1f - 0.1f * forca, 1f + 0.18f * forca, 1f), k));
            yield return Interpolar(tr, 0.35f, suave ? Ease.OutCubic : Ease.OutElastic, k => tr.localScale = Vector3.LerpUnclamped(new Vector3(1f - 0.1f * forca, 1f + 0.18f * forca, 1f), b, k));
        }

        /// <summary>Balançar de "não" (erro gentil).</summary>
        public static Coroutine Tremer(RectTransform rt, float amplitude = 18f, float dur = 0.4f)
        {
            // calmo: um "não" lento e pequeno (cerca de 3 vaivéns por segundo), sem sacudir
            bool suave = Calmo.MenosMovimento;
            // já está balançando: recomeçar do meio tiraria a peça um pouco do lugar a cada toque
            if (Ocupado(rt, "tremer")) return null;
            return Rodar(rt, "tremer", TremerRotina(rt, suave ? Mathf.Min(amplitude, 6f) : amplitude, suave ? dur * 1.5f : dur, suave ? 18f : 50f));
        }

        static IEnumerator TremerRotina(RectTransform rt, float amp, float dur, float freq)
        {
            // peça errada que foi arrastada: primeiro volta ao lugar, depois balança (senão pararia perto da vaga)
            while (rt != null && Ocupado(rt, "mover")) yield return null;
            if (rt == null) yield break;
            var ini = rt.anchoredPosition;
            float t = 0f;
            while (t < dur && rt != null)
            {
                t += Time.unscaledDeltaTime;
                float k = 1f - t / dur;
                rt.anchoredPosition = ini + new Vector2(Mathf.Sin(t * freq) * amp * k, 0f);
                yield return null;
            }
            if (rt != null) rt.anchoredPosition = ini;
        }

        /// <summary>Pulsa para chamar atenção (dica). Pare com Anim.Parar(tr, "pulsar").</summary>
        public static Coroutine Pulsar(Transform tr, float intensidade = 0.08f, float velocidade = 5f)
        {
            // calmo: metade da força e da velocidade, e para depois de 2 ciclos (nada se mexe sem fim)
            if (Calmo.MenosMovimento) return Rodar(tr, "pulsar", PulsarRotina(tr, intensidade * 0.5f, velocidade * 0.5f, 2));
            return Rodar(tr, "pulsar", PulsarRotina(tr, intensidade, velocidade, 0));
        }

        static IEnumerator PulsarRotina(Transform tr, float intensidade, float velocidade, int ciclos)
        {
            float t = 0f, fim = ciclos > 0 ? ciclos * 2f * Mathf.PI / velocidade : float.MaxValue;
            while (tr != null && t < fim)
            {
                t += Time.unscaledDeltaTime;
                tr.localScale = Vector3.one * (1f + Mathf.Sin(t * velocidade) * intensidade);
                yield return null;
            }
            if (tr != null) tr.localScale = Vector3.one;
        }

        public static void PararPulsar(Transform tr)
        {
            Parar(tr, "pulsar");
            if (tr != null) tr.localScale = Vector3.one;
        }
    }
}
