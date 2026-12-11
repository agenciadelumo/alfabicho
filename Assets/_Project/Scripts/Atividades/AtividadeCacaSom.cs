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
            while (corretas.Count < Rodadas) corretas.AddRange(Sorteio.Alguns(ps, Mathf.Min(ps.Count, Rodadas - corretas.Count)));
        }

        protected override IEnumerator Rodada(int indice)
        {
            int n = Dominio.Opcoes;
            var alvo = corretas[indice];
            var opcoes = new List<Palavra> { alvo };
            foreach (var l in Dominio.Distratoras(letra, 6))
            {
                if (opcoes.Count >= n) break;
                var cand = Alfabeto.ComecamCom(l.C).Where(p => Banco.Imagem(p) != null).ToList();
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
                        if (Errou(rt)) Anim.Pulsar(cartas[alvo], 0.06f, 5f);
                    }
                });
                cartas[p] = (RectTransform)toque.transform;
                Anim.Pop(toque.transform, 0.35f, i * 0.08f);
            }

            // o bichinho da letra fica no alto, como "dica" visual
            var bicho = Bicho(area, letra, new Vector2(0.5f, 0.86f), 200);
            bicho.aoTocar = () => Som.I.Falar(letra.audioSom, letra.som);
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
