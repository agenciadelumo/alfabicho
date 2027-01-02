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
        float fatorMusica = 1f; // Modo Calmo: a música de fundo some (ou fica baixa) devagar, sem corte brusco
        float fimFila;        // duas falas seguidas (o som do K): "falando" até o fim da segunda
        Coroutine fila;
        float fimVozSimulada; // quando o áudio da voz ainda não existe, simulamos a duração pelo texto

        /// <summary>0..1 — intensidade atual da voz (para a boca da Pipoca).</summary>
        public float NivelVoz { get; private set; }
        public bool Falando => voz.isPlaying || Time.unscaledTime < fimVozSimulada || Time.unscaledTime < fimFila;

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
            bool calmo = Calmo.Ativo;
            // calmo: a música abaixa mais quando a Pipoca fala e volta mais devagar
            duck = Mathf.MoveTowards(duck, falando ? (calmo ? 0.15f : 0.3f) : 1f, Time.unscaledDeltaTime * (falando ? 4f : (calmo ? 0.8f : 1.5f)));
            float alvoMusica = !Calmo.MusicaDeFundo ? 0f : (calmo ? 0.5f : 1f);
            fatorMusica = Mathf.MoveTowards(fatorMusica, alvoMusica, Time.unscaledDeltaTime * 0.6f);
            musica.volume = Progresso.VolumeMusica * 0.5f * duck * fatorMusica;
            efeitos.volume = Progresso.VolumeEfeitos * (Calmo.SonsSuaves ? 0.6f : 1f);
            voz.volume = Progresso.VolumeVoz;

            float alvo = 0f;
            if (voz.isPlaying)
            {
#if UNITY_WEBGL && !UNITY_EDITOR
                // WebGL não suporta GetOutputData: boca abre e fecha em ritmo de fala (mais devagar no calmo).
                alvo = BocaSimulada();
#else
                voz.GetOutputData(amostras, 0);
                float soma = 0f;
                for (int i = 0; i < amostras.Length; i++) soma += amostras[i] * amostras[i];
                alvo = Mathf.Clamp01(Mathf.Sqrt(soma / amostras.Length) * 8f);
#endif
            }
            else if (Time.unscaledTime < fimVozSimulada)
            {
                alvo = BocaSimulada();
            }
            NivelVoz = Mathf.Lerp(NivelVoz, alvo, Time.unscaledDeltaTime * 25f);
        }

        static float BocaSimulada() => Calmo.MenosMovimento
            ? 0.35f + 0.35f * Mathf.Sin(Time.unscaledTime * 14f)
            : 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 22f);

        AudioClip Clip(string caminho, bool avisar = true)
        {
            if (string.IsNullOrEmpty(caminho)) return null;
            if (cache.TryGetValue(caminho, out var c)) return c;
            c = Resources.Load<AudioClip>(caminho);
            if (c == null && avisar && faltando.Add(caminho)) Debug.LogWarning($"Som: áudio não encontrado em Resources/{caminho}");
            cache[caminho] = c;
            return c;
        }

        // ---------- música ----------

        public void TocarMusica(string nome)
        {
            AudioClip c = null;
            if (Calmo.Ativo)
            {
                // calmo: sem vinheta de vitória (é um estímulo súbito); se existir, a versão calma da trilha
                if (nome.StartsWith("vinheta")) return;
                c = Clip("Musica/" + nome + "_calmo", false);
            }
            c ??= Clip("Musica/" + nome);
            if (c == null || musica.clip == c && musica.isPlaying) return;
            musica.loop = !nome.StartsWith("vinheta"); // vinheta toca uma vez só (não fica repetindo a cada 8 s)
            musica.clip = c;
            musica.Play();
        }

        public void PararMusica() => musica.Stop();

        // ---------- efeitos ----------

        public void Efeito(string nome, float variarTom = 0.05f)
        {
            // calmo: sons de susto não tocam; os outros são sempre iguais (previsíveis) e, se houver, a versão suave
            if (!Calmo.PodeSom(nome)) return;
            bool suave = Calmo.SonsSuaves;
            var c = suave ? Clip("SFX/" + nome + "_suave", false) : null;
            c ??= Clip("SFX/" + nome);
            if (c == null) return;
            efeitos.pitch = suave ? 1f : 1f + Random.Range(-variarTom, variarTom);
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
            PararFila();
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
            PararFila();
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

        /// <summary>
        /// Fala que é a própria pergunta (a palavra a completar, a sílaba a formar). A criança surda recebe a pergunta pelo
        /// sinal. A ouvinte que aprende Libras só ouve: a legenda do intérprete escreveria a resposta. O sinal dela vem
        /// depois do acerto, com <see cref="Falar"/>.
        /// </summary>
        public float Perguntar(string caminho, string textoReserva = null)
        {
            if (!Libras.Surdo) Interprete.I?.Parar(); // tira do canto a palavra da rodada anterior
            return Falar(caminho, textoReserva, Libras.Surdo);
        }

        /// <summary>Corrotina que pergunta e espera terminar.</summary>
        public IEnumerator PerguntarEEsperar(string caminho, string textoReserva = null, float folga = 0.15f)
        {
            yield return new WaitForSecondsRealtime(Perguntar(caminho, textoReserva) + folga);
        }

        void PararFila()
        {
            if (fila != null) StopCoroutine(fila);
            fila = null;
            fimFila = 0f;
        }

        /// <summary>
        /// Som da letra, variando a palavra de exemplo (ver <see cref="Letra.SomDaVez"/>). Toda tela que fala o som
        /// da letra passa por aqui. Com <see cref="Letra.somPulado"/> (o K, até a fala ser regravada: KIWI não começa
        /// com "cá"), toca o nome da letra e depois a palavra do bichinho.
        /// </summary>
        public float FalarSomDaLetra(Letra l)
        {
            var bicho = l.somPulado ? Banco.Palavra(l.animal) : null;
            if (bicho != null)
            {
                const float pausa = 0.35f;
                float nome = Falar(l.audioNome, l.letra) + pausa;
                var c = Clip(bicho.audio);
                float total = nome + (c != null ? c.length : 0.8f);
                fila = StartCoroutine(Depois(nome, bicho));
                fimFila = Time.unscaledTime + total;
                return total;
            }
            var (audio, texto) = l.SomDaVez();
            return Falar(audio, texto);
        }

        /// <summary>A segunda fala toca sem sinal novo, para as mãos do intérprete não correrem.</summary>
        IEnumerator Depois(float espera, Palavra p)
        {
            yield return new WaitForSecondsRealtime(espera);
            fila = null;
            Voz(p.audio, p.texto);
        }

        public IEnumerator FalarSomDaLetraEEsperar(Letra l, float folga = 0.15f)
        {
            float d = FalarSomDaLetra(l);
            yield return new WaitForSecondsRealtime(d + folga);
        }

        public IEnumerator FalarSilabas(Palavra p, float pausa = 0.7f)
        {
            for (int i = 0; i < p.Quantas; i++)
            {
                string audio = p.audioSilabas != null && i < p.audioSilabas.Length ? p.audioSilabas[i] : null;
                yield return FalarEEsperar(audio, p.silabas[i], pausa);
            }
        }
    }
}
