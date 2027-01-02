using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace JogoDasSilabas
{
    /// <summary>
    /// Modo 1 — Complete a palavra: a figura aparece, falta uma sílaba na palavra.
    /// A criança toca (ou arrasta) a sílaba certa entre 2 e 4 opções. O Plano escolhe a palavra, a sílaba que falta
    /// (sempre uma que ela já pode ler) e as peças erradas.
    /// </summary>
    public class ModoCompletar : ModoBase
    {
        const float Tam = 170f;
        List<RodadaPlano> rodadas = new List<RodadaPlano>();
        RodadaPlano rodada;
        Palavra atual;
        int falta;
        bool resolvido, ocupado;
        RectTransform vaga;
        readonly List<Arrastavel> opcoes = new List<Arrastavel>();

        protected override string FalaInstrucao => "instr_completar";

        protected override int Rodadas => rodadas.Count;

        protected override void Preparar() => rodadas = Plano.Completar();

        protected override IEnumerator Rodada(int indice)
        {
            rodada = rodadas[indice];
            atual = rodada.palavra;
            falta = rodada.item;
            resolvido = ocupado = false;
            opcoes.Clear();

            var fig = Figura(atual, area, new Vector2(0.5f, 0.74f), 360);
            var bFig = fig.gameObject.AddComponent<Botao>();
            bFig.somAoTocar = false;
            bFig.aoTocar = () => StartCoroutine(DizerPalavra(atual, !ocupado));
            Anim.Pop(fig.transform, 0.4f);

            // palavra com a lacuna
            var linha = UIKit.Novo("Palavra", area);
            linha.Posicionar(new Vector2(0.5f, 0.4f), new Vector2(10, Tam));
            var larguras = new List<float>();
            foreach (var s in atual.silabas) larguras.Add(LarguraCartao(s, Tam));
            var xs = PosicoesEmLinha(larguras, 18f);
            for (int i = 0; i < atual.Quantas; i++)
            {
                if (i == falta)
                {
                    vaga = Vaga(linha, new Vector2(larguras[i], Tam), new Vector2(xs[i], 0));
                    if (rodada.ajuda == Ajuda.Modelo) MostrarModelo(vaga, rodada.certa);
                    // calmo: a vaga fica parada (o contorno tracejado e o "?" já mostram onde falta)
                    if (!global::JogoDasSilabas.Calmo.MenosMovimento) Anim.Pulsar(vaga, 0.04f, 3f);
                }
                else
                {
                    var c = UIKit.CartaoSilaba(linha, atual.silabas[i], Cores.DaSilaba(i), Tam);
                    c.Posicionar(new Vector2(0.5f, 0.5f), c.sizeDelta, new Vector2(xs[i], 0));
                    Anim.Pop(c, 0.35f, 0.1f * i);
                }
            }

            // opções (mesma cor da vaga, para a cor não entregar a resposta)
            var textos = new List<string> { rodada.certa };
            textos.AddRange(rodada.erradas);
            Sorteio.Embaralhar(textos);
            var lOp = new List<float>();
            foreach (var t in textos) lOp.Add(LarguraCartao(t, Tam));
            var xOp = PosicoesEmLinha(lOp, 70f);
            var linhaOp = UIKit.Novo("Opcoes", area);
            linhaOp.Posicionar(new Vector2(0.5f, 0.1f), new Vector2(10, Tam));
            for (int i = 0; i < textos.Count; i++)
            {
                var c = UIKit.CartaoSilaba(linhaOp, textos[i], Cores.DaSilaba(falta), Tam);
                c.Posicionar(new Vector2(0.5f, 0.5f), c.sizeDelta, new Vector2(xOp[i], 0));
                var a = c.gameObject.AddComponent<Arrastavel>();
                a.dado = textos[i];
                a.aoTocar = Tentar;
                a.aoSoltar = (peca, pos) =>
                {
                    if (Perto(vaga, pos, 1.6f)) Tentar(peca);
                    else peca.Voltar();
                };
                opcoes.Add(a);
                Anim.Pop(c, 0.35f, 0.3f + 0.1f * i);
            }

            yield return Soletrar(atual, true);
            yield return new WaitUntil(() => resolvido);
        }

        void Tentar(Arrastavel a)
        {
            if (resolvido || ocupado)
            {
                a.Voltar(); // solta durante o encaixe de outra peça: não pode ficar largada fora do lugar
                return;
            }
            var rt = (RectTransform)a.transform;
            bool certo = (string)a.dado == rodada.certa;
            if (rodada.conta) Responder(Dominio.Silaba(rodada.certa), certo, opcoes.Count, (string)a.dado);
            if (certo)
            {
                ocupado = true;
                StartCoroutine(Certo(rt));
            }
            else
            {
                a.Voltar();
                if (Errou(rt)) Dica();
            }
        }

        IEnumerator Certo(RectTransform peca)
        {
            Anim.PararPulsar(vaga);
            foreach (var o in opcoes) Anim.PararPulsar(o.transform);
            yield return Encaixar(peca, vaga);
            yield return Som.I.FalarEEsperar(atual.audioSilabas[falta], atual.silabas[falta]);
            yield return Acertou(peca);
            yield return Soletrar(atual);
            resolvido = true;
        }

        void Dica()
        {
            foreach (var o in opcoes)
                if ((string)o.dado == rodada.certa) Anim.Pulsar(o.transform, 0.1f, 6f);
            StartCoroutine(DicaFala());
        }

        IEnumerator DicaFala()
        {
            yield return new WaitForSecondsRealtime(1.6f);
            if (!resolvido && !ocupado) Som.I.Falar(atual.audioSilabas[falta], atual.silabas[falta]);
        }

        public override void RepetirAudio()
        {
            if (atual != null && !ocupado) StartCoroutine(Soletrar(atual, true));
        }
    }
}
