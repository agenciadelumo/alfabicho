using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace JogoDasSilabas
{
    /// <summary>
    /// Base dos modos: instrução falada, rodadas curtas, retorno imediato e gentil,
    /// dica depois de 2 erros, e 1–3 estrelas no fim (nunca zero: toda tentativa é premiada).
    /// </summary>
    public abstract class ModoBase : MonoBehaviour
    {
        protected Jogo jogo;
        protected Modo modo;
        protected int nivel;
        protected RectTransform area;
        protected BarraProgresso barra;
        protected int erros;
        protected int errosNaRodada;
        protected virtual int Rodadas => 5;
        protected abstract string FalaInstrucao { get; }
        protected Pipoca Pipoca => jogo.Pipoca;

        Action<int> aoTerminar;
        int ultimoAcerto = -1;
        readonly List<RectTransform> emVoo = new List<RectTransform>(); // peças a caminho da vaga (na camada de efeitos)
        readonly HashSet<string> jaRespondeu = new HashSet<string>(); // perguntas já respondidas nesta rodada

        /// <summary>A letra da casa (a letra do dia). Nos jogos de sílabas, quem abre o jogo preenche.</summary>
        [NonSerialized] public Letra letra;
        Plano plano;
        /// <summary>Quem decide as rodadas: qual palavra, o que se pede, quanta ajuda e quais opções erradas.</summary>
        protected Plano Plano => plano ??= Dominio.PlanoDe(letra ?? Dominio.LetraAtual());

        /// <summary>
        /// Registra a resposta no motor. Só a primeira tentativa de cada pergunta da rodada conta; "item" separa
        /// perguntas diferentes da mesma habilidade (ex.: a posição da letra no Ditado).
        /// </summary>
        protected void Responder(string habilidade, bool certo, int opcoes, string escolhido = null, string item = "", string tipo = null) =>
            Dominio.Registrar(habilidade, certo, opcoes, jaRespondeu.Add(habilidade + "|" + item), escolhido, tipo);

        /// <summary>Já respondeu alguma coisa nesta rodada? (certo ou errado)</summary>
        protected bool JaRespondeu => jaRespondeu.Count > 0;

        public void Iniciar(Jogo jogo, Modo modo, int nivel, RectTransform area, BarraProgresso barra, Action<int> aoTerminar)
        {
            this.modo = modo;
            this.nivel = nivel;
            Comecar(jogo, area, barra, aoTerminar);
        }

        protected void Comecar(Jogo jogo, RectTransform area, BarraProgresso barra, Action<int> aoTerminar)
        {
            this.jogo = jogo;
            this.area = area;
            this.barra = barra;
            this.aoTerminar = aoTerminar;
            StartCoroutine(Fluxo());
        }

        /// <summary>Fala de instrução no começo (as atividades da letra acrescentam o som da letra).</summary>
        protected virtual IEnumerator Instrucao()
        {
            yield return Pipoca.Dizer(FalaInstrucao, Pipoca.Apontando);
        }

        IEnumerator Fluxo()
        {
            yield return new WaitForSecondsRealtime(0.4f);
            Preparar();
            barra.Configurar(Rodadas);
            yield return Instrucao();
            for (int i = 0; i < Rodadas; i++)
            {
                errosNaRodada = 0;
                jaRespondeu.Clear();
                yield return Rodada(i);
                MarcarProgresso(i + 1);
                // calmo: mais tempo entre as rodadas e a área some devagar (sem sumiço brusco)
                if (global::JogoDasSilabas.Calmo.MenosMovimento) yield return SumirArea(1.0f);
                else yield return new WaitForSecondsRealtime(0.5f);
                UIKit.Limpar(area);
                LimparSoltas();
            }
            aoTerminar?.Invoke(CalcularEstrelas());
        }

        /// <summary>
        /// Saiu no meio (voltar/fim): a comemoração roda no Anim e não para sozinha, e as peças arrastadas
        /// (ficam direto no Canvas) ou voando (camada de efeitos) estão fora da tela; sem isso ficariam por cima da próxima tela.
        /// </summary>
        protected virtual void OnDestroy()
        {
            Anim.Parar(this, "comemorar");
            LimparSoltas();
        }

        void LimparSoltas()
        {
            foreach (var p in emVoo) if (p != null) Destroy(p.gameObject);
            emVoo.Clear();
            if (Jogo.I == null || Jogo.I.Raiz == null) return;
            foreach (Transform t in Jogo.I.Raiz)
                if (t.GetComponent<Arrastavel>() != null) Destroy(t.gameObject);
        }

        protected virtual void MarcarProgresso(int feitas) => barra.Marcar(feitas);

        /// <summary>Um ponto de tela (ex.: onde a peça foi solta) está perto do alvo? (Canvas Overlay: mundo = pixels)</summary>
        protected static bool Perto(RectTransform alvo, Vector2 pontoTela, float folga = 1.3f)
        {
            if (alvo == null) return false;
            var tam = Vector2.Scale(alvo.rect.size, alvo.lossyScale) * 0.5f * folga;
            var c = alvo.TransformPoint(alvo.rect.center);
            return Mathf.Abs(pontoTela.x - c.x) <= tam.x && Mathf.Abs(pontoTela.y - c.y) <= tam.y;
        }

        /// <summary>Linha horizontal centralizada de cartões de sílaba (largura varia com o texto).</summary>
        protected static float LarguraCartao(string silaba, float tamanho) => Mathf.Max(tamanho, 60f + silaba.Length * tamanho * 0.32f);

        protected static List<float> PosicoesEmLinha(IList<float> larguras, float espaco)
        {
            float total = 0f;
            foreach (var l in larguras) total += l;
            total += espaco * (larguras.Count - 1);
            var res = new List<float>();
            float x = -total / 2f;
            foreach (var l in larguras)
            {
                res.Add(x + l / 2f);
                x += l + espaco;
            }
            return res;
        }

        /// <summary>Vaga tracejada onde uma sílaba vai encaixar.</summary>
        protected static RectTransform Vaga(Transform pai, Vector2 tamanho, Vector2 pos, bool interrogacao = true)
        {
            var v = UIKit.Imagem(pai, "Vaga", Formas.MolduraArredondada, Cores.Contorno, true);
            v.color = new Color(Cores.Contorno.r, Cores.Contorno.g, Cores.Contorno.b, 0.55f);
            v.rectTransform.Posicionar(new Vector2(0.5f, 0.5f), tamanho, pos);
            var fundo = UIKit.Imagem(v.transform, "Fundo", Formas.Arredondado, new Color(1, 1, 1, 0.45f), true);
            fundo.rectTransform.Esticar(6);
            fundo.transform.SetAsFirstSibling();
            if (interrogacao)
            {
                var t = UIKit.Texto(v.transform, "?", tamanho.y * 0.5f, new Color(Cores.Contorno.r, Cores.Contorno.g, Cores.Contorno.b, 0.5f));
                t.name = "Interrogacao";
            }
            return v.rectTransform;
        }

        /// <summary>
        /// Escreve a resposta bem clarinha dentro da vaga: a criança põe a peça igual (Ajuda.Modelo). Não conta no motor.
        /// </summary>
        protected static void MostrarModelo(RectTransform vaga, string texto)
        {
            var antigo = vaga.Find("Interrogacao");
            if (antigo != null) Destroy(antigo.gameObject);
            var t = UIKit.Texto(vaga, texto, vaga.sizeDelta.y * 0.5f, new Color(Cores.Contorno.r, Cores.Contorno.g, Cores.Contorno.b, 0.38f));
            t.name = "Modelo";
            t.textWrappingMode = TMPro.TextWrappingModes.NoWrap;
        }

        /// <summary>Encaixa a peça na vaga: voa até lá, fica no lugar da vaga e toca o som de encaixe.</summary>
        protected IEnumerator Encaixar(RectTransform peca, RectTransform vaga)
        {
            var a = peca.GetComponent<Arrastavel>();
            if (a != null) a.ativo = false;
            emVoo.Add(peca);
            Anim.Parar(peca, "mover");  // ainda voltava ou balançava de um erro:
            Anim.Parar(peca, "tremer"); // isso a levaria de volta no meio do voo
            peca.SetParent(Jogo.I.CamadaEfeitos, true);
            yield return Anim.MoverPara(peca, vaga, 0.28f, Ease.OutCubic);
            Som.I.Efeito("encaixe");
            peca.SetParent(vaga.parent, true);
            emVoo.Remove(peca);
            peca.anchorMin = peca.anchorMax = vaga.anchorMin;
            peca.anchoredPosition = vaga.anchoredPosition;
            vaga.gameObject.SetActive(false);
            Anim.Pulo(peca, 0.6f);
        }

        /// <summary>Chamado uma vez antes da primeira rodada (sortear palavras etc.).</summary>
        protected virtual void Preparar() { }

        IEnumerator SumirArea(float dur)
        {
            if (area == null) yield break;
            if (!area.TryGetComponent<CanvasGroup>(out var cg)) cg = area.gameObject.AddComponent<CanvasGroup>();
            yield return new WaitForSecondsRealtime(dur * 0.4f);
            if (cg == null) yield break;
            yield return Anim.Fade(cg, 0f, dur * 0.6f);
            if (cg != null) cg.alpha = 1f; // a área volta visível (vazia) para a próxima rodada
        }

        protected abstract IEnumerator Rodada(int indice);

        /// <summary>Botão "ouvir" (alto-falante): repete o áudio da rodada.</summary>
        public abstract void RepetirAudio();

        protected virtual int CalcularEstrelas()
        {
            if (erros <= 1) return 3;
            if (erros <= 4) return 2;
            return 1;
        }

        // ---------- retorno ----------

        protected IEnumerator Acertou(RectTransform onde = null)
        {
            Som.I.Efeito("acerto", 0f);
            bool simples = global::JogoDasSilabas.Calmo.ComemoracaoSimples;
            if (onde != null && !simples) Efeitos.Brilho(onde);
            if (Libras.Surdo) Clarao.Mostrar(jogo.CamadaEfeitos, Cores.Acerto, onde); // retorno que se vê (o "plim" não é ouvido)
            Pipoca.Comemorar();
            Vivo.ReagirTodos(true);
            if (simples)
            {
                // calmo: o elogio é sempre o mesmo (previsível) e não fala de velocidade
                yield return Pipoca.Dizer("acerto_2", Pipoca.Joinha);
                yield break;
            }
            int i;
            do i = UnityEngine.Random.Range(1, 6); while (i == ultimoAcerto);
            ultimoAcerto = i;
            yield return Pipoca.Dizer("acerto_" + i, Pipoca.Comemorando);
        }

        /// <summary>Erro gentil. Devolve true quando é hora de dar a dica (2º erro na rodada).</summary>
        protected bool Errou(RectTransform onde = null)
        {
            erros++;
            errosNaRodada++;
            Som.I.Efeito("erro", 0f);
            if (onde != null) Anim.Tremer(onde);
            if (Libras.Surdo) Clarao.Mostrar(jogo.CamadaEfeitos, Cores.Coral, null, 0.16f);
            Pipoca.Pensar();
            Vivo.ReagirTodos(false);
            Pipoca.DizerSemEsperar(errosNaRodada >= 3 ? "erro_3" : "erro_" + Mathf.Clamp(errosNaRodada, 1, 2), Pipoca.Pensando);
            // a dica pode vir já no 1º erro (ajuste do adulto no Modo Calmo); o registro no motor é o mesmo
            return errosNaRodada >= (global::JogoDasSilabas.Calmo.DicaNoPrimeiroErro ? 1 : 2);
        }

        // ---------- utilidades comuns ----------

        /// <summary>Na trilha da Pipoca: palavras com a letra da etapa (o jogo usa estas antes das do nível).</summary>
        [System.NonSerialized] public List<Palavra> palavrasDaTrilha;

        /// <summary>Palavras para o jogo: as da letra da trilha (se houver) e depois as do nível.</summary>
        protected List<Palavra> Pool(int minSilabas = 1)
        {
            var lista = new List<Palavra>();
            if (palavrasDaTrilha != null) lista.AddRange(palavrasDaTrilha.Where(p => p.Quantas >= minSilabas));
            return lista;
        }

        protected List<Palavra> Sortear(int quantas, int minSilabas = 1)
        {
            var daTrilha = Pool(minSilabas);
            if (daTrilha.Count >= quantas) return Sorteio.Alguns(daTrilha, quantas);
            var lista = Banco.DoNivel(nivel, minSilabas);
            if (lista.Count < quantas)
            {
                // completa com palavras de níveis anteriores
                for (int n = nivel - 1; n >= 1 && lista.Count < quantas; n--) lista.AddRange(Banco.DoNivel(n, minSilabas));
            }
            if (daTrilha.Count > 0)
            {
                // poucas palavras com a letra: todas entram, e o resto vem do nível
                var resto = Sorteio.Alguns(lista.Except(daTrilha).ToList(), quantas - daTrilha.Count);
                return daTrilha.Concat(resto).ToList();
            }
            return Sorteio.Alguns(lista, quantas);
        }

        /// <summary>Chave do som da sílaba: duas sílabas com a mesma chave soam (quase) iguais.</summary>
        protected static string SomSilaba(string s) => Texto.Som(s);

        /// <summary>Distratores de sílaba sem repetir o som da certa, das sílabas da palavra nem entre si.</summary>
        protected static List<string> DistratoresSilaba(string correta, int quantas, ICollection<string> evitar = null)
        {
            var sons = new HashSet<string> { SomSilaba(correta) };
            if (evitar != null) foreach (var e in evitar) sons.Add(SomSilaba(e));
            var res = new List<string>();
            foreach (var d in Banco.Distratores(correta, quantas + 12, evitar))
                if (res.Count < quantas && sons.Add(SomSilaba(d))) res.Add(d);
            return res;
        }

        protected Image Figura(Palavra p, Transform pai, Vector2 ancora, float tamanho, Vector2 deslocamento = default)
        {
            var cartao = UIKit.Imagem(pai, "Figura_" + p.id, Formas.Arredondado, Color.white, true);
            cartao.rectTransform.Posicionar(ancora, new Vector2(tamanho, tamanho), deslocamento);
            var sombra = cartao.gameObject.AddComponent<Shadow>();
            sombra.effectColor = new Color(0, 0, 0, 0.18f);
            sombra.effectDistance = new Vector2(0, -8);
            var img = UIKit.Imagem(cartao.transform, "Imagem", Banco.Imagem(p));
            img.rectTransform.Esticar(tamanho * 0.08f);
            img.raycastTarget = false;
            return cartao;
        }

        protected IEnumerator Soletrar(Palavra p)
        {
            yield return Som.I.FalarEEsperar(p.audioSoletrar, string.Join(" ", p.silabas) + " " + p.texto);
        }

        protected IEnumerator DizerPalavra(Palavra p)
        {
            yield return Som.I.FalarEEsperar(p.audio, p.texto);
        }

        /// <summary>Tempo para agir: maior no Modo Calmo (2,5×) e na chave "sem pressa" (1,6×).</summary>
        protected float Calmo(float normal) => global::JogoDasSilabas.Calmo.Tempo(normal);
    }

    /// <summary>
    /// Retorno visual para a criança surda: a borda da tela acende (verde no acerto, coral no erro)
    /// e, no acerto, um "certo" grande pula em cima da peça.
    /// </summary>
    public class Clarao : MonoBehaviour
    {
        CanvasGroup cg;
        float t, dur = 0.7f, forca;

        public static void Mostrar(RectTransform camada, Color cor, RectTransform onde = null, float forca = 0.3f)
        {
            if (camada == null) return;
            var raiz = UIKit.Novo("Clarao", camada).Esticar();
            var c = raiz.gameObject.AddComponent<Clarao>();
            c.forca = forca;
            c.cg = raiz.gameObject.AddComponent<CanvasGroup>();
            c.cg.blocksRaycasts = false;
            c.cg.interactable = false;
            var moldura = UIKit.Imagem(raiz, "Moldura", Formas.MolduraArredondada, cor, true);
            moldura.preserveAspect = false;
            moldura.rectTransform.Esticar(-30);
            moldura.pixelsPerUnitMultiplier = 0.25f; // borda bem grossa
            moldura.raycastTarget = false;
            if (onde != null)
            {
                var ok = UIKit.Imagem(raiz, "Certo", Pele.IcCerto, Color.white);
                ok.rectTransform.sizeDelta = new Vector2(180, 180);
                ok.rectTransform.position = onde.TransformPoint(onde.rect.center);
                ok.raycastTarget = false;
                Anim.Pop(ok.transform, 0.35f);
            }
        }

        void Update()
        {
            t += Time.unscaledDeltaTime;
            float k = t / dur;
            cg.alpha = forca * 3f * Mathf.Clamp01(1f - k) * Mathf.Clamp01(k * 8f);
            if (k >= 1f) Destroy(gameObject);
        }
    }
}
