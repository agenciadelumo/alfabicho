using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace JogoDasSilabas
{
    /// <summary>
    /// Música (com "ducking" quando a Pipoca fala), efeitos e voz.
    /// Todos os clipes vêm de Resources: Musica/, SFX/, Voz/.
    /// </summary>
    public class Som : MonoBehaviour
    {
        public static Som I { get; private set; }

        AudioSource musica, efeitos, voz;
        readonly Dictionary<string, AudioClip> cache = new Dictionary<string, AudioClip>();
        readonly HashSet<string> faltando = new HashSet<string>();
        readonly float[] amostras = new float[256];
        float duck = 1f;
        float fimVozSimulada; // quando o áudio da voz ainda não existe, simulamos a duração pelo texto

        /// <summary>0..1 — intensidade atual da voz (para a boca da Pipoca).</summary>
        public float NivelVoz { get; private set; }
        public bool Falando => voz.isPlaying || Time.unscaledTime < fimVozSimulada;

        public static Som Criar()
        {
            if (I != null) return I;
            var go = new GameObject("[Som]");
            DontDestroyOnLoad(go);
            I = go.AddComponent<Som>();
            return I;
        }

        void Awake()
        {
            musica = gameObject.AddComponent<AudioSource>();
            musica.loop = true;
            musica.playOnAwake = false;
            efeitos = gameObject.AddComponent<AudioSource>();
            efeitos.playOnAwake = false;
            voz = gameObject.AddComponent<AudioSource>();
            voz.playOnAwake = false;
        }

        void Update()
        {
            bool falando = Falando;
            duck = Mathf.MoveTowards(duck, falando ? 0.3f : 1f, Time.unscaledDeltaTime * (falando ? 4f : 1.5f));
            musica.volume = Progresso.VolumeMusica * 0.5f * duck;
            efeitos.volume = Progresso.VolumeEfeitos;
            voz.volume = Progresso.VolumeVoz;

            float alvo = 0f;
            if (voz.isPlaying)
            {
#if UNITY_WEBGL && !UNITY_EDITOR
                // WebGL não suporta GetOutputData: boca abre e fecha em ritmo de fala.
                alvo = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 22f);
#else
                voz.GetOutputData(amostras, 0);
                float soma = 0f;
                for (int i = 0; i < amostras.Length; i++) soma += amostras[i] * amostras[i];
                alvo = Mathf.Clamp01(Mathf.Sqrt(soma / amostras.Length) * 8f);
#endif
            }
            else if (Time.unscaledTime < fimVozSimulada)
            {
                alvo = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 22f);
            }
            NivelVoz = Mathf.Lerp(NivelVoz, alvo, Time.unscaledDeltaTime * 25f);
        }

        AudioClip Clip(string caminho)
        {
            if (string.IsNullOrEmpty(caminho)) return null;
            if (cache.TryGetValue(caminho, out var c)) return c;
            c = Resources.Load<AudioClip>(caminho);
            if (c == null && faltando.Add(caminho)) Debug.LogWarning($"Som: áudio não encontrado em Resources/{caminho}");
            cache[caminho] = c;
            return c;
        }

        // ---------- música ----------

        public void TocarMusica(string nome)
        {
            var c = Clip("Musica/" + nome);
            if (c == null || musica.clip == c && musica.isPlaying) return;
            musica.loop = !nome.StartsWith("vinheta"); // vinheta toca uma vez só (não fica repetindo a cada 8 s)
            musica.clip = c;
            musica.Play();
        }

        public void PararMusica() => musica.Stop();

        // ---------- efeitos ----------

        public void Efeito(string nome, float variarTom = 0.05f)
        {
            var c = Clip("SFX/" + nome);
            if (c == null) return;
            efeitos.pitch = 1f + Random.Range(-variarTom, variarTom);
            efeitos.PlayOneShot(c);
        }

        // ---------- voz ----------

        /// <summary>
        /// Toca um áudio de voz. Devolve a duração (ou uma estimativa, se o arquivo faltar).
        /// Nas versões em Libras o intérprete sinaliza junto, e a duração passa a ser a maior das duas
        /// (quem espera a fala espera também a mão terminar).
        /// </summary>
        public float Falar(string caminho, string textoReserva = null, bool sinalizar = true)
        {
            // sinalizar = false: a própria tela já mostra o sinal em tamanho grande (não duplica no canto)
            float sinal = sinalizar && Interprete.I != null ? Interprete.I.AoFalar(caminho, textoReserva) : 0f;
            return Mathf.Max(sinal, Voz(caminho, textoReserva));
        }

        float Voz(string caminho, string textoReserva)
        {
            voz.Stop();
            var c = Clip(caminho);
            if (c != null)
            {
                fimVozSimulada = 0f;
                voz.clip = c;
                voz.Play();
                return c.length;
            }
            float est = string.IsNullOrEmpty(textoReserva) ? 0.8f : 0.4f + textoReserva.Length * 0.06f;
            fimVozSimulada = Time.unscaledTime + est;
            return est;
        }

        public void Calar()
        {
            voz.Stop();
            fimVozSimulada = 0f;
            Interprete.I?.Parar();
        }

        /// <summary>Corrotina que fala e espera terminar.</summary>
        public IEnumerator FalarEEsperar(string caminho, string textoReserva = null, float folga = 0.15f, bool sinalizar = true)
        {
            float d = Falar(caminho, textoReserva, sinalizar);
            yield return new WaitForSecondsRealtime(d + folga);
        }

        public IEnumerator FalarSilabas(Palavra p, float pausa = 0.35f)
        {
            for (int i = 0; i < p.Quantas; i++)
            {
                string audio = p.audioSilabas != null && i < p.audioSilabas.Length ? p.audioSilabas[i] : null;
                yield return FalarEEsperar(audio, p.silabas[i], pausa);
            }
        }
    }
}
