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
    /// </summary>
    public class Anim : MonoBehaviour
    {
        static Anim instancia;
        readonly Dictionary<(int, string), Coroutine> ativos = new Dictionary<(int, string), Coroutine>();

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
            var chave = (dono.GetInstanceID(), canal);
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
            var chave = (dono.GetInstanceID(), canal);
            if (instancia.ativos.TryGetValue(chave, out var c) && c != null) instancia.StopCoroutine(c);
            instancia.ativos.Remove(chave);
        }

        public static bool Ocupado(UnityEngine.Object dono, string canal) =>
            instancia != null && dono != null && instancia.ativos.ContainsKey((dono.GetInstanceID(), canal));

        public static Coroutine Esperar(IEnumerator rotina) => I.StartCoroutine(rotina);

        static IEnumerator Envolver((int, string) chave, IEnumerator rotina)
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
            return Rodar(tr, "escala", Interpolar(tr, dur, ease ?? Ease.OutCubic, k => tr.localScale = Vector3.LerpUnclamped(ini, alvo, k)));
        }

        public static Coroutine Mover(RectTransform rt, Vector2 alvo, float dur, Func<float, float> ease = null)
        {
            var ini = rt.anchoredPosition;
            return Rodar(rt, "mover", Interpolar(rt, dur, ease ?? Ease.OutCubic, k => rt.anchoredPosition = Vector2.LerpUnclamped(ini, alvo, k)));
        }

        /// <summary>Move até a posição de outro RectTransform (em coordenadas do mundo).</summary>
        public static Coroutine MoverPara(RectTransform rt, RectTransform destino, float dur, Func<float, float> ease = null)
        {
            var ini = rt.position;
            return Rodar(rt, "mover", Interpolar(rt, dur, ease ?? Ease.OutCubic, k =>
            {
                if (destino != null) rt.position = Vector3.LerpUnclamped(ini, destino.position, k);
            }));
        }

        public static Coroutine Girar(RectTransform rt, float anguloFinal, float dur, Func<float, float> ease = null)
        {
            float ini = rt.localEulerAngles.z;
            return Rodar(rt, "girar", Interpolar(rt, dur, ease ?? Ease.OutCubic, k => rt.localEulerAngles = new Vector3(0, 0, Mathf.LerpUnclamped(ini, anguloFinal, k))));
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
            yield return Interpolar(tr, dur, Ease.OutBack, k => tr.localScale = Vector3.one * k);
        }

        /// <summary>Pulinho de alegria (squash &amp; stretch).</summary>
        public static Coroutine Pulo(Transform tr, float forca = 1f)
        {
            return Rodar(tr, "escala", PuloRotina(tr, forca));
        }

        static IEnumerator PuloRotina(Transform tr, float forca)
        {
            Vector3 b = Vector3.one;
            yield return Interpolar(tr, 0.08f, Ease.OutCubic, k => tr.localScale = Vector3.Lerp(b, new Vector3(1f + 0.15f * forca, 1f - 0.15f * forca, 1f), k));
            yield return Interpolar(tr, 0.12f, Ease.OutCubic, k => tr.localScale = Vector3.Lerp(new Vector3(1f + 0.15f * forca, 1f - 0.15f * forca, 1f), new Vector3(1f - 0.1f * forca, 1f + 0.18f * forca, 1f), k));
            yield return Interpolar(tr, 0.35f, Ease.OutElastic, k => tr.localScale = Vector3.LerpUnclamped(new Vector3(1f - 0.1f * forca, 1f + 0.18f * forca, 1f), b, k));
        }

        /// <summary>Balançar de "não" (erro gentil).</summary>
        public static Coroutine Tremer(RectTransform rt, float amplitude = 18f, float dur = 0.4f)
        {
            return Rodar(rt, "tremer", TremerRotina(rt, amplitude, dur));
        }

        static IEnumerator TremerRotina(RectTransform rt, float amp, float dur)
        {
            var ini = rt.anchoredPosition;
            float t = 0f;
            while (t < dur && rt != null)
            {
                t += Time.unscaledDeltaTime;
                float k = 1f - t / dur;
                rt.anchoredPosition = ini + new Vector2(Mathf.Sin(t * 50f) * amp * k, 0f);
                yield return null;
            }
            if (rt != null) rt.anchoredPosition = ini;
        }

        /// <summary>Pulsa para chamar atenção (dica). Pare com Anim.Parar(tr, "pulsar").</summary>
        public static Coroutine Pulsar(Transform tr, float intensidade = 0.08f, float velocidade = 5f)
        {
            return Rodar(tr, "pulsar", PulsarRotina(tr, intensidade, velocidade));
        }

        static IEnumerator PulsarRotina(Transform tr, float intensidade, float velocidade)
        {
            float t = 0f;
            while (tr != null)
            {
                t += Time.unscaledDeltaTime;
                tr.localScale = Vector3.one * (1f + Mathf.Sin(t * velocidade) * intensidade);
                yield return null;
            }
        }

        public static void PararPulsar(Transform tr)
        {
            Parar(tr, "pulsar");
            if (tr != null) tr.localScale = Vector3.one;
        }
    }
}
