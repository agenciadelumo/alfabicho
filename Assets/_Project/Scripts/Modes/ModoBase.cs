using System;
using System.Collections;
using System.Collections.Generic;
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
        protected float inicioRodada;

        /// <summary>Segundos desde o começo da rodada (o motor adaptativo pesa acertos lentos).</summary>
        protected float SegundosRodada => Time.unscaledTime - inicioRodada;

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
                inicioRodada = Time.unscaledTime;
                yield return Rodada(i);
                MarcarProgresso(i + 1);
                yield return new WaitForSecondsRealtime(0.5f);
                UIKit.Limpar(area);
            }
            aoTerminar?.Invoke(CalcularEstrelas());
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

        /// <summary>Encaixa a peça na vaga: voa até lá, fica no lugar da vaga e toca o som de encaixe.</summary>
        protected IEnumerator Encaixar(RectTransform peca, RectTransform vaga)
        {
            var a = peca.GetComponent<Arrastavel>();
            if (a != null) a.ativo = false;
            peca.SetParent(Jogo.I.CamadaEfeitos, true);
            yield return Anim.MoverPara(peca, vaga, 0.28f, Ease.OutCubic);
            Som.I.Efeito("encaixe");
            peca.SetParent(vaga.parent, true);
            peca.anchorMin = peca.anchorMax = vaga.anchorMin;
            peca.anchoredPosition = vaga.anchoredPosition;
            vaga.gameObject.SetActive(false);
            Anim.Pulo(peca, 0.6f);
        }

        /// <summary>Chamado uma vez antes da primeira rodada (sortear palavras etc.).</summary>
        protected virtual void Preparar() { }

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
            if (onde != null) Efeitos.Brilho(onde);
            Pipoca.Comemorar();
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
            Pipoca.Pensar();
            Pipoca.DizerSemEsperar(errosNaRodada >= 3 ? "erro_3" : "erro_" + Mathf.Clamp(errosNaRodada, 1, 2), Pipoca.Pensando);
            return errosNaRodada >= 2;
        }

        // ---------- utilidades comuns ----------

        protected List<Palavra> Sortear(int quantas, int minSilabas = 1)
        {
            var lista = Banco.DoNivel(nivel, minSilabas);
            if (lista.Count < quantas)
            {
                // completa com palavras de níveis anteriores
                for (int n = nivel - 1; n >= 1 && lista.Count < quantas; n--) lista.AddRange(Banco.DoNivel(n, minSilabas));
            }
            return Sorteio.Alguns(lista, quantas);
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

        protected float Calmo(float normal) => Progresso.ModoCalmo ? normal * 1.6f : normal;
    }
}
