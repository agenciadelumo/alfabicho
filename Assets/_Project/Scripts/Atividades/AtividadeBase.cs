using System;
using System.Collections;
using System.Collections.Generic;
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

        protected IEnumerator FalarSom() => Som.I.FalarSomDaLetraEEsperar(letra);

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
            return img.gameObject.AddComponent<Vivo>().Quadros(l);
        }

        /// <summary>Figura da palavra que responde ao toque.</summary>
        protected Toque FiguraTocavel(Palavra p, Transform pai, Vector2 pos, float tamanho, Action<RectTransform> aoTocar)
        {
            var img = Figura(p, pai, new Vector2(0.5f, 0.5f), tamanho, pos);
            var t = img.gameObject.AddComponent<Toque>();
            t.acao = () => aoTocar(img.rectTransform);
            return t;
        }

        /// <summary>
        /// Nome da palavra numa plaquinha creme, embaixo da figura: legível sobre o cenário 3D
        /// (texto escuro direto sobre o chão de pedras some). A letra vem com um fundo claro, como marca-texto.
        /// </summary>
        public static TextMeshProUGUI RotuloPalavra(RectTransform pai, string palavra, Letra l, float tamanho, Vector2 deslocamento, string nome = "Rotulo")
        {
            var placa = UIKit.Imagem(pai, nome, Formas.Arredondado, Cores.Creme, true);
            placa.raycastTarget = false;
            var sombra = placa.gameObject.AddComponent<Shadow>();
            sombra.effectColor = new Color(0, 0, 0, 0.22f);
            sombra.effectDistance = new Vector2(0, -5);
            string texto = palavra.ToUpperInvariant();
            var t = UIKit.Texto(placa.rectTransform, texto, tamanho, Cores.Contorno);
            t.textWrappingMode = TextWrappingModes.NoWrap;
            float largura = t.GetPreferredValues(texto).x + tamanho * 0.9f;
            placa.rectTransform.Posicionar(new Vector2(0.5f, 0f), new Vector2(largura, tamanho * 1.45f), deslocamento);
            MarcaLetra.Escrever(t, palavra, l);
            return t;
        }

        /// <summary>Cartão com a palavra escrita, que responde ao toque (Leitura mágica e Qual é o sinal?).</summary>
        protected RectTransform CartaPalavra(Palavra p, Vector2 pos, float largura, Action<RectTransform> tocar)
        {
            var placa = Pele.Painel(area, "Palavra_" + p.id, new Vector2(largura, 150), false);
            var rt = placa.rectTransform;
            rt.Posicionar(new Vector2(0.5f, 0.5f), rt.sizeDelta, pos);
            var t = UIKit.Texto(rt, p.texto.ToUpperInvariant(), 72, Color.white, TextAlignmentOptions.Center, 0.18f);
            t.enableAutoSizing = true;
            t.fontSizeMin = 30;
            t.fontSizeMax = 72;
            t.characterSpacing = 4;
            MargemDaCarta(t);
            placa.gameObject.AddComponent<Toque>().acao = () => tocar(rt);
            return rt;
        }

        /// <summary>A palavra não passa por cima da borda do cartão quando ele encolhe.</summary>
        protected static void MargemDaCarta(TextMeshProUGUI t)
        {
            t.rectTransform.offsetMin = new Vector2(24, 0);
            t.rectTransform.offsetMax = new Vector2(-24, 0);
        }

        /// <summary>Larguras dos cartões de palavra, encolhidas juntas se a fileira não couber na área (celular, intérprete ligado).</summary>
        protected List<float> LargurasCartas(IList<Palavra> ps, float espaco)
        {
            var res = new List<float>();
            float soma = 0f;
            foreach (var p in ps)
            {
                float l = Mathf.Max(260f, 90f + p.texto.Length * 46f);
                res.Add(l);
                soma += l;
            }
            float cabe = (area.rect.width > 400f ? area.rect.width : 1500f) - 40f - espaco * (ps.Count - 1);
            if (soma > cabe) for (int i = 0; i < res.Count; i++) res[i] *= cabe / soma;
            return res;
        }
    }

    /// <summary>Toque simples (figuras, balões, cartas).</summary>
    public class Toque : MonoBehaviour, IPointerClickHandler
    {
        public Action acao;
        public bool ativo = true;
        float ultimo = -1f;

        public void OnPointerClick(PointerEventData e)
        {
            if (!ativo || Time.unscaledTime - ultimo < 0.25f) return; // toque duplo vale um
            ultimo = Time.unscaledTime;
            acao?.Invoke();
        }
    }

    /// <summary>
    /// Deixa um personagem "vivo": respira, dá pulinhos e inclina de vez em quando. Toque = pulinho e risada.
    /// Com os quadros 3D (Resources/Bichos/&lt;letra&gt;_boca, _olhos, _comemora, _pensando) ele também
    /// pisca e reage ao acerto e ao erro. Sem os quadros, fica só o sprite da letra.
    /// Os bichinhos não falam: toda voz é da Pipoca. <see cref="falando"/> marca o bicho de quem a
    /// Pipoca está falando, e ele fica quietinho (sem pulos) enquanto isso.
    /// </summary>
    public class Vivo : MonoBehaviour, IPointerClickHandler
    {
        public bool falando;
        public bool parado; // ex.: bichinho "dormindo" (ainda bloqueado): não anima, mas responde ao toque
        public Action aoTocar;
        float t, proximoPulo;
        RectTransform rt;

        // quadros (opcionais)
        static readonly System.Collections.Generic.List<Vivo> ativos = new System.Collections.Generic.List<Vivo>();
        Image img;
        Sprite sprFechada, sprPisca, sprComemora, sprPensando;
        float proximaPiscada, fimPiscada, fimReacao;

        void Awake()
        {
            rt = (RectTransform)transform;
            t = UnityEngine.Random.value * 10f;
            proximoPulo = Time.unscaledTime + UnityEngine.Random.Range(2f, 6f);
            proximaPiscada = Time.unscaledTime + UnityEngine.Random.Range(1.5f, 4f);
        }

        void OnEnable() => ativos.Add(this);
        void OnDisable() => ativos.Remove(this);

        /// <summary>Liga os quadros 3D do bicho da letra, se existirem.</summary>
        public Vivo Quadros(Letra l)
        {
            if (l == null || !TryGetComponent(out img)) return this;
            var fechada = Arte.Carregar("Bichos/" + l.letra + "_boca");
            if (fechada == null) return this; // arte antiga: sem quadros
            sprFechada = fechada;
            sprPisca = Arte.Carregar("Bichos/" + l.letra + "_olhos");
            sprComemora = Arte.Carregar("Bichos/" + l.letra + "_comemora");
            sprPensando = Arte.Carregar("Bichos/" + l.letra + "_pensando");
            img.sprite = parado && sprPisca != null ? sprPisca : sprFechada; // dormindo = olhos fechados
            img.preserveAspect = true;
            return this;
        }

        /// <summary>Todos os bichos na tela reagem (acerto: comemora; erro: pensa). Só muda a imagem.</summary>
        public static void ReagirTodos(bool acerto, float duracao = 1.3f)
        {
            foreach (var v in ativos) v.Reagir(acerto, duracao);
        }

        public void Reagir(bool acerto, float duracao = 1.3f)
        {
            var s = acerto ? sprComemora : sprPensando;
            if (img == null || s == null || parado) return;
            img.sprite = s;
            fimReacao = Time.unscaledTime + duracao;
        }

        void AtualizarQuadros(bool calmo)
        {
            float agora = Time.unscaledTime;
            if (parado)
            {
                if (sprPisca != null) img.sprite = sprPisca;
                return;
            }
            if (agora < fimReacao) return;
            // Os bichinhos não falam (decidido em 15/12/2026): toda voz é da Pipoca.
            // O bicho fica de boca fechada, só pisca e reage.
            if (sprPisca != null && agora >= proximaPiscada)
            {
                fimPiscada = agora + 0.14f;
                // calmo: piscadas mais espaçadas e sempre iguais
                proximaPiscada = agora + (calmo ? UnityEngine.Random.Range(5f, 8f) : UnityEngine.Random.Range(2.5f, 6f));
            }
            img.sprite = agora < fimPiscada && sprPisca != null ? sprPisca : sprFechada;
        }

        void Update()
        {
            bool calmo = Calmo.MenosMovimento;
            if (img != null && sprFechada != null) AtualizarQuadros(calmo);
            if (parado) return;
            t += Time.unscaledDeltaTime;
            if (sprFechada != null)
            {
                // bicho 3D: só respira, devagar. Nada de girar nem de achatar com a voz (a boca já fala);
                // movimento rápido e pequeno no pelo detalhado parece tremedeira.
                float r = Mathf.Sin(t * 1.6f) * (calmo ? 0.006f : 0.01f);
                if (!Anim.Ocupado(rt, "escala")) rt.localScale = new Vector3(1f - r * 0.4f, 1f + r, 1f);
                if (!Anim.Ocupado(rt, "girar")) rt.localEulerAngles = Vector3.zero;
                // um pulinho raro e pequeno, só fora do Modo Calmo e quando está quieto
                if (!calmo && Time.unscaledTime > proximoPulo && !falando)
                {
                    proximoPulo = Time.unscaledTime + UnityEngine.Random.Range(12f, 20f);
                    Anim.Pulo(rt, 0.35f);
                }
                return;
            }
            // arte antiga (sem quadros): só balança (o bicho não fala)
            // calmo: balança bem menos (x0,4) e não dá pulinhos de surpresa (movimento imprevisível)
            float resp = Mathf.Sin(t * 2.4f) * 0.018f;
            if (!Anim.Ocupado(rt, "escala"))
                rt.localScale = new Vector3(1f + resp * 0.5f, 1f + resp, 1f);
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
                Reagir(true, 0.7f);
            }
            aoTocar?.Invoke();
        }
    }
}
