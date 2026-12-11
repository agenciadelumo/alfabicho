using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace JogoDasSilabas
{
    /// <summary>
    /// 3. Caça-som (consciência fonêmica): "Qual figura começa com este som?".
    /// 2 a 4 figuras (o motor ajusta); os distratores vêm dos pares de confusão da criança.
    /// </summary>
    public class AtividadeCacaSom : AtividadeBase
    {
        public override Atividade Tipo => Atividade.CacaSom;
        protected override string FalaInstrucao => "instr_caca_som";
        List<Palavra> corretas;

        protected override void Preparar()
        {
            var ps = letra.Palavras();
            corretas = new List<Palavra>();
            while (corretas.Count < Rodadas)
            {
                var lote = Sorteio.Alguns(ps, ps.Count);
                // letra com poucas palavras: não repetir a mesma figura em duas rodadas seguidas
                if (lote.Count > 1 && corretas.Count > 0 && lote[0] == corretas[corretas.Count - 1]) (lote[0], lote[1]) = (lote[1], lote[0]);
                corretas.AddRange(lote.Take(Rodadas - corretas.Count));
            }
        }

        /// <summary>Primeiro som da palavra (C×K×Q, J×GI, X×CH, I×HI×Y, U×W soam igual).</summary>
        static string SomInicial(Palavra p)
        {
            var s = SomSilaba(p.silabas.Length > 0 ? p.silabas[0] : p.texto);
            return s.Length > 0 ? s.Substring(0, 1) : s;
        }

        protected override IEnumerator Rodada(int indice)
        {
            int n = Dominio.Opcoes;
            var alvo = corretas[indice];
            var opcoes = new List<Palavra> { alvo };
            string somAlvo = SomInicial(alvo);
            foreach (var l in Dominio.Distratoras(letra, 6))
            {
                if (opcoes.Count >= n) break;
                // distrator que começa com o mesmo som também estaria certo (ex.: J e "girafa", X e "chave")
                var cand = Alfabeto.ComecamCom(l.C).Where(p => Banco.Imagem(p) != null && SomInicial(p) != somAlvo).ToList();
                if (cand.Count > 0) opcoes.Add(Sorteio.Um(cand));
            }
            Sorteio.Embaralhar(opcoes);

            float tam = opcoes.Count >= 4 ? 300 : 360;
            var pos = PosicoesEmLinha(opcoes.Select(_ => tam).ToList(), 60);
            var cartas = new Dictionary<Palavra, RectTransform>();
            bool certo = false;
            for (int i = 0; i < opcoes.Count; i++)
            {
                var p = opcoes[i];
                var toque = FiguraTocavel(p, area, new Vector2(pos[i], -40), tam, rt =>
                {
                    if (certo) return;
                    if (p == alvo)
                    {
                        certo = true;
                        Responder(Dominio.Som(letra), true, opcoes.Count);
                        Anim.Rodar(this, "comemorar", Sequencia(rt, p));
                    }
                    else
                    {
                        Responder(Dominio.Som(letra), false, opcoes.Count, Alfabeto.Inicial(p).ToString());
                        // versões em Libras: o nome escrito da figura tocada ensina a palavra (e a letra com que começa)
                        if (Libras.Ativo && rt.Find("Nome") == null)
                        {
                            var nome = UIKit.Texto(rt, Destacar(p.texto, Alfabeto.Get(Alfabeto.Inicial(p)) ?? letra), 50, Cores.Contorno);
                            nome.name = "Nome";
                            nome.rectTransform.Posicionar(new Vector2(0.5f, 0f), new Vector2(420, 70), new Vector2(0, -44));
                        }
                        if (Errou(rt)) Anim.Pulsar(cartas[alvo], 0.06f, 5f);
                    }
                });
                cartas[p] = (RectTransform)toque.transform;
                Anim.Pop(toque.transform, 0.35f, i * 0.08f);
            }

            // o bichinho da letra fica no alto, como "dica" visual
            var bicho = Bicho(area, letra, new Vector2(0.5f, 0.86f), 200);
            bicho.aoTocar = () => Som.I.Falar(letra.audioSom, letra.som);
            // criança surda: o "som" vira a letra escrita e a mão do alfabeto manual, sempre à vista
            if (Libras.Surdo)
            {
                var tile = Tile(area, letra.letra + letra.minuscula, letra.ordem, 150);
                tile.Posicionar(new Vector2(0.5f, 0.86f), tile.sizeDelta, new Vector2(-260, -40));
                var mao = Libras.Mao(letra.C);
                if (mao != null)
                {
                    var img = UIKit.Imagem(area, "Mao", mao, Color.white);
                    img.rectTransform.Posicionar(new Vector2(0.5f, 0.86f), new Vector2(170, 170), new Vector2(260, -40));
                    img.raycastTarget = false;
                }
            }
            if (indice > 0) yield return FalarSom();
            while (!certo) yield return null;
            while (Anim.Ocupado(this, "comemorar")) yield return null;
        }

        IEnumerator Sequencia(RectTransform rt, Palavra p)
        {
            Anim.PararPulsar(rt);
            var rotulo = UIKit.Texto(rt, Destacar(p.texto, letra), 56, Cores.Contorno);
            rotulo.rectTransform.Posicionar(new Vector2(0.5f, 0f), new Vector2(420, 80), new Vector2(0, -50));
            yield return Acertou(rt);
            yield return Som.I.FalarEEsperar(p.audio, p.texto);
        }

        public override void RepetirAudio() => StartCoroutine(FalarSom());
    }
}
