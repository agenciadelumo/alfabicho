using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace JogoDasSilabas
{
    /// <summary>
    /// 4. Estoura-letra (reconhecimento visual): balões sobem com letras maiúsculas e minúsculas;
    /// estoura só os da letra da rodada. As rodadas vêm do <see cref="Plano"/>: 3 da letra da casa e, se houver,
    /// 1 de uma letra que ficou fraca; as letras dos balões "errados" mudam a cada rodada.
    /// </summary>
    public class AtividadeEstoura : AtividadeBase
    {
        public override Atividade Tipo => Atividade.Estoura;
        protected override string FalaInstrucao => "instr_estoura";
        protected override int Rodadas => rodadas.Count;
        const int PorOnda = 4;
        const int MaxNaTelaCalmo = 3; // calmo: no máximo 3 balões subindo ao mesmo tempo

        int faltam;
        readonly List<BalaoLetra> baloes = new List<BalaoLetra>();
        List<RodadaPlano> rodadas = new List<RodadaPlano>();
        Letra daRodada; // a letra da rodada: a da casa ou uma de revisão
        List<Letra> erradas;

        protected override void Preparar() => rodadas = Plano.Estoura();

        protected override int CalcularEstrelas()
        {
            if (erros <= 2) return 3;
            if (erros <= 6) return 2;
            return 1;
        }

        protected override IEnumerator Rodada(int indice)
        {
            faltam = PorOnda;
            baloes.Clear();
            daRodada = Alfabeto.Get(rodadas[indice].letra);
            erradas = rodadas[indice].erradas.ConvertAll(x => Alfabeto.Get(x[0]));
            if (daRodada != letra) yield return LetraNova(daRodada);

            // modelo da letra no canto: "estoure M m"
            var modelo = Tile(area, daRodada.letra + " " + daRodada.minuscula, daRodada.ordem, 150);
            modelo.anchorMin = modelo.anchorMax = new Vector2(0f, 1f);
            modelo.anchoredPosition = new Vector2(modelo.sizeDelta.x / 2f + 10f, -90f);
            modelo.gameObject.AddComponent<Toque>().acao = RepetirAudio;

            if (indice > 0 && daRodada == letra) yield return FalarSom();
            float proximo = 0f;
            int criados = 0;
            while (faltam > 0)
            {
                proximo -= Time.unscaledDeltaTime;
                if (proximo <= 0f && CabeMaisUm())
                {
                    proximo = Calmo(0.95f) * UnityEngine.Random.Range(0.8f, 1.2f);
                    // garante alvos suficientes: a cada 2 balões, pelo menos 1 é da letra
                    bool alvo = criados % 2 == 0 || UnityEngine.Random.value < 0.35f;
                    CriarBalao(alvo);
                    criados++;
                }
                yield return null;
            }
            foreach (var b in baloes) if (b != null) b.Estourar(false);
            yield return Acertou();
        }

        /// <summary>Mudou a letra: o bichinho e a letra aparecem grandes no meio, com a fala dela, antes dos balões.</summary>
        IEnumerator LetraNova(Letra l)
        {
            var raiz = UIKit.Novo("LetraNova", area).Esticar();
            Bicho(raiz, l, new Vector2(0.5f, 0.5f), 360, new Vector2(-210, 0)).falando = true;
            var tile = Tile(raiz, l.letra + " " + l.minuscula, l.ordem, 240);
            tile.Posicionar(new Vector2(0.5f, 0.5f), tile.sizeDelta, new Vector2(200, 0));
            Anim.Pop(raiz, 0.4f);
            yield return Som.I.FalarSomDaLetraEEsperar(l);
            yield return Anim.Fade(raiz.gameObject.AddComponent<CanvasGroup>(), 0f, 0.3f);
            Destroy(raiz.gameObject);
        }

        /// <summary>
        /// Calmo: só nasce outro balão quando há menos de 3 na tela. Balão que vai embora (pelo alto ou
        /// sumindo) não conta nada no registro: só os toques contam, iguais aos do modo normal.
        /// </summary>
        bool CabeMaisUm()
        {
            if (!global::JogoDasSilabas.Calmo.MenosMovimento) return true;
            int naTela = 0, alvos = 0;
            BalaoLetra maisAntigo = null;
            foreach (var b in baloes)
            {
                if (b == null || b.Estourado) continue;
                naTela++;
                if (b.daLetra) alvos++;
                else if (maisAntigo == null) maisAntigo = b;
            }
            if (naTela < MaxNaTelaCalmo) return true;
            // tela cheia só de balões "errados": o mais antigo some devagar e abre lugar (a criança não fica esperando à toa)
            if (alvos == 0 && maisAntigo != null) maisAntigo.Estourar(false);
            return false;
        }

        void CriarBalao(bool alvo)
        {
            var l = alvo || erradas.Count == 0 ? daRodada : Sorteio.Um(erradas);
            bool maiuscula = UnityEngine.Random.value < 0.5f;
            string txt = maiuscula ? l.letra : l.minuscula;
            float w = area.rect.width > 400 ? area.rect.width : 1500f;
            var rt = UIKit.Novo("Balao_" + txt, area);
            rt.anchorMin = rt.anchorMax = new Vector2(0f, 0f);
            rt.sizeDelta = new Vector2(180, 230);
            // calmo (menos movimento): sobem bem devagar, 50-70 px/s
            float velocidade = global::JogoDasSilabas.Calmo.MenosMovimento ? UnityEngine.Random.Range(50f, 70f)
                : Calmo(1f) > 1f ? UnityEngine.Random.Range(80f, 115f) : UnityEngine.Random.Range(120f, 175f);
            float altura = area.rect.height > 300 ? area.rect.height : 900f;
            rt.anchoredPosition = new Vector2(LugarLivre(w, velocidade, altura), -160f);

            var cor = Cores.DaSilaba(UnityEngine.Random.Range(0, 5));
            var fio = UIKit.Imagem(rt, "Fio", Formas.Arredondado, new Color(0.35f, 0.25f, 0.2f, 0.7f), true);
            fio.preserveAspect = false;
            fio.rectTransform.Posicionar(new Vector2(0.5f, 0f), new Vector2(5, 110), new Vector2(0, -30));
            var corpo = UIKit.Imagem(rt, "Corpo", Formas.Circulo, cor);
            corpo.preserveAspect = false;
            corpo.rectTransform.Posicionar(new Vector2(0.5f, 0.58f), new Vector2(180, 205));
            var brilho = UIKit.Imagem(corpo.transform, "Brilho", Formas.Circulo, new Color(1, 1, 1, 0.45f));
            brilho.rectTransform.Posicionar(new Vector2(0.3f, 0.72f), new Vector2(40, 52));
            brilho.raycastTarget = false;
            var t = UIKit.Texto(corpo.transform, txt, 118, Color.white, TMPro.TextAlignmentOptions.Center, 0.22f);

            var b = rt.gameObject.AddComponent<BalaoLetra>();
            b.daLetra = l == daRodada;
            b.velocidade = velocidade;
            b.altura = altura;
            b.aoTocar = balao =>
            {
                // só o primeiro toque da rodada conta no motor (o Responder cuida disso); os outros errados só viram troca
                Responder(Dominio.Forma(daRodada), balao.daLetra, erradas.Count + 1, balao.daLetra ? null : l.letra);
                if (balao.daLetra)
                {
                    Som.I.Efeito("silaba_pega", 0.1f);
                    // calmo: o estouro é só um fade, sem estrelinhas voando
                    if (!global::JogoDasSilabas.Calmo.MenosMovimento && !global::JogoDasSilabas.Calmo.ComemoracaoSimples)
                        Efeitos.Brilho(balao.Rt, 8);
                    balao.Estourar(true);
                    faltam--;
                }
                else ErrouRapido(balao.Rt);
            };
            baloes.Add(b);
        }

        /// <summary>
        /// Um balão nunca tapa a letra do outro: sorteia alguns lugares e fica com o mais longe dos balões que o novo
        /// vai encontrar na subida (o que está logo acima ou o mais lento, que ele alcança antes de sair da tela).
        /// </summary>
        float LugarLivre(float largura, float velocidade, float altura)
        {
            float melhor = largura / 2f, folga = -1f;
            for (int i = 0; i < 16 && folga < 235f; i++)
            {
                float x = UnityEngine.Random.Range(140f, largura - 140f), menor = float.MaxValue;
                foreach (var b in baloes)
                {
                    if (b == null || b.Estourado) continue;
                    var p = b.Rt.anchoredPosition;
                    float distancia = p.y + 160f;
                    if (velocidade > b.velocidade) distancia -= (velocidade - b.velocidade) * (altura + 260f - p.y) / b.velocidade;
                    if (distancia < 260f) menor = Mathf.Min(menor, Mathf.Abs(p.x - x));
                }
                if (menor > folga) { folga = menor; melhor = x; }
            }
            return melhor;
        }

        public override void RepetirAudio() => StartCoroutine(Som.I.FalarSomDaLetraEEsperar(daRodada ?? letra));
    }

    /// <summary>Balão que sobe balançando; some lá no alto.</summary>
    public class BalaoLetra : MonoBehaviour, IPointerDownHandler
    {
        public float velocidade = 140f;
        public float altura = 900f;
        public bool daLetra; // balão da letra da rodada (o Modo Calmo usa para não lotar a tela só de "errados")
        public Action<BalaoLetra> aoTocar;
        float t, x0;
        bool estourado;
        float ultimoToque = -1f;

        public RectTransform Rt => (RectTransform)transform;
        public bool Estourado => estourado;

        void Start()
        {
            x0 = Rt.anchoredPosition.x;
            t = UnityEngine.Random.value * 6f;
        }

        void Update()
        {
            if (estourado) return;
            t += Time.unscaledDeltaTime;
            var p = Rt.anchoredPosition;
            p.y += velocidade * Time.unscaledDeltaTime;
            p.x = x0 + Mathf.Sin(t * 1.6f) * 22f;
            Rt.anchoredPosition = p;
            Rt.localEulerAngles = new Vector3(0, 0, Mathf.Sin(t * 1.6f + 0.5f) * 6f);
            if (p.y > altura + 260f) Destroy(gameObject);
        }

        public void OnPointerDown(PointerEventData e)
        {
            if (estourado || Time.unscaledTime - ultimoToque < 0.25f) return; // toque duplo vale um
            ultimoToque = Time.unscaledTime;
            aoTocar?.Invoke(this);
        }

        public void Estourar(bool comSom)
        {
            if (estourado) return;
            estourado = true;
            StartCoroutine(Sumir());
        }

        IEnumerator Sumir()
        {
            // calmo: o balão só some devagar (fade), sem crescer como uma explosão
            bool calmo = Calmo.MenosMovimento;
            float dur = calmo ? 0.4f : 0.2f;
            // o balão errado no calmo já tem CanvasGroup (o "não" apagadinho): para esse fade e some a partir de onde estava
            if (!TryGetComponent<CanvasGroup>(out var cg)) cg = gameObject.AddComponent<CanvasGroup>();
            else Anim.Parar(cg, "fade");
            float a0 = cg.alpha;
            cg.blocksRaycasts = false;
            for (float k = 0; k < 1f; k += Time.unscaledDeltaTime / dur)
            {
                if (!calmo) transform.localScale = Vector3.one * (1f + k * 0.5f);
                cg.alpha = a0 * (1f - k);
                yield return null;
            }
            Destroy(gameObject);
        }
    }
}
