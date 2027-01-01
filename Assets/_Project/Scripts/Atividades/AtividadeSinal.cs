using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

namespace JogoDasSilabas
{
    /// <summary>
    /// 8. Qual é o sinal? (só nas versões em Libras). O avatar faz o sinal de uma palavra da letra.
    ///  • Criança surda: escolhe a palavra ESCRITA (Libras L1 → português escrito L2; quando ela já vai bem,
    ///    entram palavras com a mesma letra, para obrigar a ler a palavra toda). Ao acertar aparece a figura.
    ///  • Criança ouvinte aprendendo Libras: escolhe a FIGURA; ao acertar ouve e vê a palavra escrita.
    /// </summary>
    public class AtividadeSinal : AtividadeBase
    {
        public override Atividade Tipo => Atividade.Sinal;
        protected override string FalaInstrucao => "instr_sinal";
        protected override int Rodadas => rodadas.Count;
        List<RodadaPlano> rodadas = new List<RodadaPlano>();
        Palavra atual;
        PainelSinal tela;

        protected override IEnumerator Instrucao()
        {
            if (rodadas.Count == 0) yield break; // nenhuma palavra da letra com sinal: termina sem perguntar nada
            yield return Pipoca.Dizer(FalaInstrucao, Pipoca.Apontando);
        }

        static bool TemSinal(Palavra p) => Libras.Tem(Libras.IdPalavra(p)) && Banco.Imagem(p) != null;

        protected override void Preparar() => rodadas = Plano.Sinal(TemSinal);

        protected override IEnumerator Rodada(int indice)
        {
            atual = rodadas[indice].palavra;
            bool escrita = Libras.Surdo;

            tela = PainelSinal.Criar(area, "Sinal", 360);
            ((RectTransform)tela.transform).Posicionar(new Vector2(0.5f, 0.74f), new Vector2(360, 360));
            tela.gameObject.AddComponent<Toque>().acao = Sinalizar;
            var alvoToque = tela.gameObject.AddComponent<UnityEngine.UI.Image>();
            alvoToque.color = new Color(1, 1, 1, 0);
            Anim.Pop(tela.transform, 0.4f);

            var opcoes = new List<Palavra>(rodadas[indice].palavrasErradas) { atual };
            Sorteio.Embaralhar(opcoes);

            bool certo = false;
            RectTransform cartaCerta = null;
            float tam = escrita ? 0f : (opcoes.Count >= 4 ? 260 : 300);
            var larguras = escrita ? LargurasCartas(opcoes, 40) : opcoes.Select(_ => tam).ToList();
            var xs = PosicoesEmLinha(larguras, escrita ? 40 : 56);
            for (int i = 0; i < opcoes.Count; i++)
            {
                var p = opcoes[i];
                System.Action<RectTransform> tocar = rt =>
                {
                    if (certo) return;
                    if (p == atual)
                    {
                        certo = true;
                        Responder("sinal:" + atual.id, true, opcoes.Count);
                        Anim.Rodar(this, "comemorar", Comemorar(rt, escrita));
                    }
                    else
                    {
                        Responder("sinal:" + atual.id, false, opcoes.Count, p.id);
                        if (Errou(rt))
                        {
                            Anim.Pulsar(cartaCerta, 0.06f, 5f);
                            Sinalizar();
                        }
                    }
                };
                RectTransform carta;
                if (escrita) carta = CartaPalavra(p, new Vector2(xs[i], -250), larguras[i], tocar);
                else carta = (RectTransform)FiguraTocavel(p, area, new Vector2(xs[i], -200), tam, tocar).transform;
                if (p == atual) cartaCerta = carta;
                Anim.Pop(carta, 0.35f, 0.3f + i * 0.08f);
            }

            yield return new WaitForSecondsRealtime(0.3f);
            Sinalizar();
            while (!certo) yield return null;
            while (Anim.Ocupado(this, "comemorar")) yield return null;
        }

        void Sinalizar()
        {
            if (tela != null && atual != null) tela.Tocar(Libras.IdPalavra(atual));
        }

        IEnumerator Comemorar(RectTransform rt, bool escrita)
        {
            Anim.PararPulsar(rt);
            if (escrita)
            {
                // a figura aparece em cima da palavra: palavra escrita = sinal = coisa
                var fig = Figura(atual, rt, new Vector2(0.5f, 1f), 200, new Vector2(0, 120));
                Anim.Pop(fig.transform, 0.4f);
            }
            else
            {
                RotuloPalavra(rt, atual.texto, letra, 54, new Vector2(0, -54));
            }
            float d = tela != null ? tela.Tocar(Libras.IdPalavra(atual)) : 0f;
            // a voz (para a criança ouvinte e a família) sem repetir o sinal no canto; espera a mão terminar
            float v = Som.I.Falar(atual.audio, atual.texto, false);
            yield return new WaitForSecondsRealtime(Mathf.Max(d, v) + 0.2f);
            yield return Acertou(rt);
        }

        public override void RepetirAudio() => Sinalizar();
    }
}
