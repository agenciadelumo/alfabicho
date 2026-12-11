using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

namespace JogoDasSilabas
{
    /// <summary>
    /// 6. Leitura mágica (decodificação): lê uma palavra feita só de letras que já conhece
    /// e escolhe a figura. Os distratores começam com a mesma letra, para obrigar a ler a palavra toda.
    /// </summary>
    public class AtividadeLeitura : AtividadeBase
    {
        public override Atividade Tipo => Atividade.Leitura;
        protected override string FalaInstrucao => "instr_leitura";
        protected override int Rodadas => 4;
        List<Palavra> palavras;
        Palavra atual;
        Coroutine silabas; // sílaba por sílaba (dica): para ao acertar, senão corta a palavra e a comemoração

        protected override IEnumerator Instrucao()
        {
            yield return Pipoca.Dizer(FalaInstrucao, Pipoca.Apontando);
        }

        protected override void Preparar()
        {
            var pool = Dominio.Decodificaveis(letra).Where(TemImagem).ToList();
            if (pool.Count < Rodadas) pool.AddRange(Dominio.Decodificaveis().Where(TemImagem).Except(pool));
            if (pool.Count < Rodadas) pool.AddRange(letra.Palavras().Where(TemImagem).Except(pool));
            // palavras curtas primeiro, um pouco embaralhadas
            palavras = pool.OrderBy(p => p.texto.Length + Random.Range(0f, 3f)).Take(Rodadas).ToList();
            while (palavras.Count < Rodadas) palavras.Add(Sorteio.Um(letra.Palavras()));
            Sorteio.Embaralhar(palavras);
        }

        static bool TemImagem(Palavra p) => Banco.Imagem(p) != null;

        protected override IEnumerator Rodada(int indice)
        {
            atual = palavras[indice];
            int n = Dominio.Opcoes;

            // a palavra, com cada sílaba de uma cor (andaime visual)
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < atual.Quantas; i++)
                sb.Append($"<color=#{ColorUtility.ToHtmlStringRGB(Cores.DaSilaba(i))}>{atual.silabas[i].ToUpperInvariant()}</color>");
            var placa = Pele.Painel(area, "Placa", new Vector2(Mathf.Max(520, 120 + atual.texto.Length * 105), 220), false);
            placa.rectTransform.Posicionar(new Vector2(0.5f, 0.8f), placa.rectTransform.sizeDelta);
            var txt = UIKit.Texto(placa.transform, sb.ToString(), 130, Color.white, TextAlignmentOptions.Center, 0.18f);
            txt.characterSpacing = 6;
            Anim.Pop(placa.transform, 0.4f);
            placa.gameObject.AddComponent<Toque>().acao = FalarSilabas;

            // figuras: a certa + parecidas (mesma inicial, mesmo tamanho)
            var candidatas = Banco.Palavras.Where(p => p != atual && TemImagem(p) && p.imagem != atual.imagem)
                .OrderByDescending(p => (Alfabeto.Inicial(p) == Alfabeto.Inicial(atual) ? 3 : 0)
                                        + (p.silabas[0] == atual.silabas[0] ? 2 : 0)
                                        + (Mathf.Abs(p.texto.Length - atual.texto.Length) <= 1 ? 1 : 0)
                                        + Random.Range(0f, 2.5f))
                .Take(n - 1).ToList();
            var opcoes = new List<Palavra>(candidatas) { atual };
            Sorteio.Embaralhar(opcoes);
            float tam = opcoes.Count >= 4 ? 290 : 330;
            var xs = PosicoesEmLinha(opcoes.Select(_ => tam).ToList(), 60);
            bool certo = false;
            RectTransform cartaCerta = null;
            for (int i = 0; i < opcoes.Count; i++)
            {
                var p = opcoes[i];
                var toque = FiguraTocavel(p, area, new Vector2(xs[i], -170), tam, rt =>
                {
                    if (certo) return;
                    if (p == atual)
                    {
                        certo = true;
                        if (silabas != null) StopCoroutine(silabas);
                        Responder(Dominio.PalavraId(atual), errosNaRodada == 0, opcoes.Count);
                        if (errosNaRodada == 0) Perfis.Atual.palavrasLidas++;
                        Anim.Rodar(this, "comemorar", Comemorar(rt));
                    }
                    else
                    {
                        Responder(Dominio.PalavraId(atual), false, opcoes.Count, p.id);
                        if (Errou(rt))
                        {
                            Anim.Pulsar(cartaCerta, 0.06f, 5f);
                            FalarSilabas();
                        }
                    }
                });
                if (p == atual) cartaCerta = (RectTransform)toque.transform;
                Anim.Pop(toque.transform, 0.35f, 0.3f + i * 0.08f);
            }
            while (!certo) yield return null;
            while (Anim.Ocupado(this, "comemorar")) yield return null;
        }

        IEnumerator Comemorar(RectTransform rt)
        {
            Anim.PararPulsar(rt);
            yield return Som.I.FalarEEsperar(atual.audio, atual.texto);
            yield return Acertou(rt);
        }

        void FalarSilabas()
        {
            if (atual == null) return;
            if (silabas != null) StopCoroutine(silabas);
            silabas = StartCoroutine(Som.I.FalarSilabas(atual));
        }

        public override void RepetirAudio() => FalarSilabas();
    }
}
