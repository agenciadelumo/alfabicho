using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

namespace JogoDasSilabas
{
    /// <summary>
    /// 8. Qual é o sinal? (só nas versões em Libras). O avatar faz o sinal de uma palavra da letra.
    ///  • Criança surda: escolhe a palavra ESCRITA (Libras L1 → português escrito L2; os distratores
    ///    começam com a mesma letra, para obrigar a ler a palavra toda). Ao acertar aparece a figura.
    ///  • Criança ouvinte aprendendo Libras: escolhe a FIGURA; ao acertar ouve e vê a palavra escrita.
    /// </summary>
    public class AtividadeSinal : AtividadeBase
    {
        public override Atividade Tipo => Atividade.Sinal;
        protected override string FalaInstrucao => "instr_sinal";
        protected override int Rodadas => 4;
        List<Palavra> palavras;
        Palavra atual;
        PainelSinal tela;

        protected override IEnumerator Instrucao()
        {
            yield return Pipoca.Dizer(FalaInstrucao, Pipoca.Apontando);
        }

        static bool TemSinal(Palavra p) => Libras.Tem(Libras.IdPalavra(p)) && Banco.Imagem(p) != null;

        protected override void Preparar()
        {
            var pool = letra.Palavras().Where(TemSinal).ToList();
            if (pool.Count == 0) pool = Banco.Palavras.Where(TemSinal).ToList();
            palavras = new List<Palavra>();
            while (palavras.Count < Rodadas && pool.Count > 0)
            {
                var lote = Sorteio.Alguns(pool, pool.Count);
                if (lote.Count > 1 && palavras.Count > 0 && lote[0] == palavras[palavras.Count - 1]) (lote[0], lote[1]) = (lote[1], lote[0]);
                palavras.AddRange(lote.Take(Rodadas - palavras.Count));
            }
        }

        protected override IEnumerator Rodada(int indice)
        {
            if (palavras.Count == 0) yield break;
            atual = palavras[indice % palavras.Count];
            int n = Dominio.Opcoes;
            bool escrita = Libras.Surdo;

            tela = PainelSinal.Criar(area, "Sinal", 360);
            ((RectTransform)tela.transform).Posicionar(new Vector2(0.5f, 0.74f), new Vector2(360, 360));
            tela.gameObject.AddComponent<Toque>().acao = Sinalizar;
            var alvoToque = tela.gameObject.AddComponent<UnityEngine.UI.Image>();
            alvoToque.color = new Color(1, 1, 1, 0);
            Anim.Pop(tela.transform, 0.4f);

            // opções: a certa + parecidas (mesma inicial primeiro, depois tamanho parecido)
            var candidatas = Banco.Palavras.Where(p => p != atual && Banco.Imagem(p) != null && p.imagem != atual.imagem && p.texto != atual.texto)
                .OrderByDescending(p => (Alfabeto.Inicial(p) == Alfabeto.Inicial(atual) ? 3 : 0)
                                        + (Mathf.Abs(p.texto.Length - atual.texto.Length) <= 1 ? 1 : 0)
                                        + Random.Range(0f, 2.5f))
                .Take(n - 1).ToList();
            var opcoes = new List<Palavra>(candidatas) { atual };
            Sorteio.Embaralhar(opcoes);

            bool certo = false;
            RectTransform cartaCerta = null;
            float tam = escrita ? 0f : (opcoes.Count >= 4 ? 260 : 300);
            var larguras = opcoes.Select(p => escrita ? Mathf.Max(260f, 90f + p.texto.Length * 46f) : tam).ToList();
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
                        Responder("sinal:" + atual.id, errosNaRodada == 0, opcoes.Count);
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

        RectTransform CartaPalavra(Palavra p, Vector2 pos, float largura, System.Action<RectTransform> tocar)
        {
            var placa = Pele.Painel(area, "Palavra_" + p.id, new Vector2(largura, 150), false);
            var rt = placa.rectTransform;
            rt.Posicionar(new Vector2(0.5f, 0.5f), rt.sizeDelta, pos);
            var t = UIKit.Texto(rt, p.texto.ToUpperInvariant(), 72, Color.white, TextAlignmentOptions.Center, 0.18f);
            t.enableAutoSizing = true;
            t.fontSizeMin = 36;
            t.fontSizeMax = 72;
            t.characterSpacing = 4;
            placa.gameObject.AddComponent<Toque>().acao = () => tocar(rt);
            return rt;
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
                var rotulo = UIKit.Texto(rt, Destacar(atual.texto, letra), 56, Cores.Contorno);
                rotulo.rectTransform.Posicionar(new Vector2(0.5f, 0f), new Vector2(420, 80), new Vector2(0, -50));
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
