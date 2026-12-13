using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace JogoDasSilabas
{
    /// <summary>
    /// Base das 7 brincadeiras da casa de cada letra. Herda o fluxo dos modos (instrução, rodadas,
    /// retorno gentil, estrelas) e acrescenta a letra, o motor adaptativo e peças visuais do kit.
    /// </summary>
    public abstract class AtividadeBase : ModoBase
    {
        protected Letra letra;
        public abstract Atividade Tipo { get; }

        public void IniciarAtividade(Jogo jogo, Letra letra, RectTransform area, BarraProgresso barra, Action<int> aoTerminar)
        {
            this.letra = letra;
            Comecar(jogo, area, barra, aoTerminar);
        }

        protected override IEnumerator Instrucao()
        {
            yield return Pipoca.Dizer(FalaInstrucao, Pipoca.Apontando);
            yield return FalarSom();
        }

        protected IEnumerator FalarSom() => Som.I.FalarEEsperar(letra.audioSom, letra.som);

        protected void Responder(string habilidade, bool certo, int opcoes, string escolhido = null) =>
            Dominio.Registrar(habilidade, certo, opcoes, SegundosRodada, escolhido);

        /// <summary>Errou sem a Pipoca falar toda vez (para jogos rápidos, como os balões).</summary>
        protected void ErrouRapido(RectTransform onde)
        {
            erros++;
            errosNaRodada++;
            Som.I.Efeito("erro", 0f);
            if (onde != null)
            {
                // calmo: a peça errada não treme (o balão pararia de subir e daria um tranco); só fica apagadinha
                if (global::JogoDasSilabas.Calmo.MenosMovimento) Apagar(onde);
                else Anim.Tremer(onde);
            }
            if (errosNaRodada % 3 == 0) Pipoca.DizerSemEsperar("erro_2", Pipoca.Pensando);
        }

        /// <summary>
        /// Calmo: a peça fica meio transparente por um instante e volta (o "não é esta" sem movimento).
        /// Passageiro como o Tremer: a peça não fica marcada, senão viraria uma dica que o modo normal não dá.
        /// </summary>
        static void Apagar(RectTransform rt)
        {
            if (!rt.TryGetComponent<CanvasGroup>(out var cg)) cg = rt.gameObject.AddComponent<CanvasGroup>();
            Anim.Rodar(cg, "fade", ApagarEVoltar(cg));
        }

        static IEnumerator ApagarEVoltar(CanvasGroup cg)
        {
            float a0 = cg.alpha;
            for (float k = 0f; k < 1f; k += Time.unscaledDeltaTime / 0.3f)
            {
                if (cg == null) yield break;
                cg.alpha = Mathf.Lerp(a0, 0.55f, k);
                yield return null;
            }
            yield return new WaitForSecondsRealtime(0.3f);
            for (float k = 0f; k < 1f; k += Time.unscaledDeltaTime / 0.3f)
            {
                if (cg == null) yield break;
                cg.alpha = Mathf.Lerp(0.55f, 1f, k);
                yield return null;
            }
            if (cg != null) cg.alpha = 1f;
        }

        // ---------------- peças visuais ----------------

        public static float LarguraTile(string texto, float tamanho) => Mathf.Max(tamanho, tamanho * 0.45f + texto.Length * tamanho * 0.38f);

        /// <summary>Peça de letra/sílaba: tile do kit (centro creme, borda colorida) com o texto.</summary>
        public static RectTransform Tile(Transform pai, string texto, int cor, float tamanho)
        {
            var spr = Pele.Tile(cor);
            float largura = LarguraTile(texto, tamanho);
            if (spr == null)
            {
                var c = UIKit.CartaoSilaba(pai, texto, Cores.DaSilaba(cor), tamanho);
                c.sizeDelta = new Vector2(largura, tamanho);
                return c;
            }
            var img = UIKit.Imagem(pai, "Tile_" + texto, spr, Color.white, true);
            img.preserveAspect = false;
            var rt = img.rectTransform;
            rt.sizeDelta = new Vector2(largura, tamanho);
            var t = UIKit.Texto(rt, texto, tamanho * 0.56f, Cores.Contorno);
            t.rectTransform.offsetMin = new Vector2(0, tamanho * 0.06f);
            t.name = "Rotulo";
            return rt;
        }

        /// <summary>O bichinho da letra, "vivo" (respira, pula de vez em quando, fala).</summary>
        public static Vivo Bicho(Transform pai, Letra l, Vector2 ancora, float tamanho, Vector2 deslocamento = default)
        {
            var img = UIKit.Imagem(pai, "Bicho_" + l.letra, l.Sprite);
            img.rectTransform.Posicionar(ancora, new Vector2(tamanho, tamanho), deslocamento);
            img.rectTransform.pivot = new Vector2(0.5f, 0.1f);
            img.rectTransform.anchoredPosition += new Vector2(0, -tamanho * 0.4f);
            img.raycastTarget = true;
            return img.gameObject.AddComponent<Vivo>();
        }

        /// <summary>Figura da palavra que responde ao toque.</summary>
        protected Toque FiguraTocavel(Palavra p, Transform pai, Vector2 pos, float tamanho, Action<RectTransform> aoTocar)
        {
            var img = Figura(p, pai, new Vector2(0.5f, 0.5f), tamanho, pos);
            var t = img.gameObject.AddComponent<Toque>();
            t.acao = () => aoTocar(img.rectTransform);
            return t;
        }

        /// <summary>Texto com a letra destacada na cor do bichinho: "<b>M</b>acaco".</summary>
        public static string Destacar(string palavra, Letra l, bool maiusculas = true)
        {
            var hex = ColorUtility.ToHtmlStringRGB(l.Cor);
            var sb = new System.Text.StringBuilder();
            foreach (var ch in maiusculas ? palavra.ToUpperInvariant() : palavra)
            {
                bool eh = char.ToUpperInvariant(Alfabeto.Normalizar(ch.ToString())[0]) == l.C;
                sb.Append(eh ? $"<color=#{hex}>{ch}</color>" : ch.ToString());
            }
            return sb.ToString();
        }
    }

    /// <summary>Toque simples (figuras, balões, cartas).</summary>
    public class Toque : MonoBehaviour, IPointerClickHandler
    {
        public Action acao;
        public bool ativo = true;

        public void OnPointerClick(PointerEventData e)
        {
            if (ativo) acao?.Invoke();
        }
    }

    /// <summary>
    /// Deixa um personagem "vivo": respira, dá pulinhos e inclina de vez em quando,
    /// e achata no ritmo da voz quando é ele quem fala. Toque = pulinho e risada.
    /// </summary>
    public class Vivo : MonoBehaviour, IPointerClickHandler
    {
        public bool falando;
        public bool parado; // ex.: bichinho "dormindo" (ainda bloqueado): não anima, mas responde ao toque
        public Action aoTocar;
        float t, proximoPulo;
        RectTransform rt;

        void Awake()
        {
            rt = (RectTransform)transform;
            t = UnityEngine.Random.value * 10f;
            proximoPulo = Time.unscaledTime + UnityEngine.Random.Range(2f, 6f);
        }

        void Update()
        {
            if (parado) return;
            // calmo: balança bem menos (x0,4) e não dá pulinhos de surpresa (movimento imprevisível)
            bool calmo = Calmo.MenosMovimento;
            t += Time.unscaledDeltaTime;
            float v = falando && Som.I != null ? Som.I.NivelVoz : 0f;
            float resp = Mathf.Sin(t * 2.4f) * 0.018f;
            if (!Anim.Ocupado(rt, "escala"))
                rt.localScale = new Vector3(1f + resp * 0.5f + v * 0.03f, 1f + resp - v * 0.03f + Mathf.Abs(Mathf.Sin(t * 17f)) * v * 0.06f, 1f);
            if (!Anim.Ocupado(rt, "girar"))
                rt.localEulerAngles = new Vector3(0, 0, Mathf.Sin(t * 0.9f) * (calmo ? 1f : 2.5f));
            if (!calmo && Time.unscaledTime > proximoPulo && !falando)
            {
                proximoPulo = Time.unscaledTime + UnityEngine.Random.Range(4f, 9f);
                Anim.Pulo(rt, 0.5f);
            }
        }

        public void OnPointerClick(PointerEventData e)
        {
            if (parado) Anim.Tremer(rt, 10f, 0.3f);
            else
            {
                Anim.Pulo(rt, 0.8f);
                Som.I?.Efeito("pipoca_risada", 0.2f);
            }
            aoTocar?.Invoke();
        }
    }
}
