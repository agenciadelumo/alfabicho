using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace JogoDasSilabas
{
    /// <summary>
    /// 3. Caça-som (consciência fonêmica): "Qual figura começa com este som?". As rodadas vêm do <see cref="Plano"/>:
    /// a letra da casa e, no fim, uma que ficou fraca; 2 a 4 figuras (o motor ajusta).
    /// H, K, W e Y: a pergunta é "Qual figura começa com esta letra?", com a letra e os nomes escritos à vista.
    /// </summary>
    public class AtividadeCacaSom : AtividadeBase
    {
        public override Atividade Tipo => Atividade.CacaSom;
        protected override string FalaInstrucao => Pergunta(daRodada);
        protected override int Rodadas => rodadas.Count;
        List<RodadaPlano> rodadas = new List<RodadaPlano>();
        Letra daRodada; // a letra da rodada: a da casa ou uma de revisão

        protected override void Preparar()
        {
            rodadas = Plano.CacaSom();
            daRodada = rodadas.Count > 0 ? Alfabeto.Get(rodadas[0].letra) : letra;
        }

        static bool PelaLetra(Letra l) => l.pergunta == "letra";

        /// <summary>"Qual figura começa com esta letra?" em H, K, W e Y; "com este som?" nas outras.</summary>
        static string Pergunta(Letra l) => PelaLetra(l) ? "instr_caca_som_surdo" : "instr_caca_som";

        protected override IEnumerator Instrucao()
        {
            if (rodadas.Count == 0) yield break; // faltaram as figuras: não há o que perguntar
            yield return Pipoca.Dizer(FalaInstrucao, Pipoca.Apontando);
            if (daRodada == letra) yield return FalarSom(); // senão, a própria rodada apresenta a letra
        }

        protected override IEnumerator Rodada(int indice)
        {
            var r = rodadas[indice];
            var anterior = daRodada;
            var l = daRodada = Alfabeto.Get(r.letra);
            Cabecalho(l);
            // a pergunta mudou de letra para som (ou o contrário). Para a criança surda é sempre a mesma fala
            if (Banco.Fala(Pergunta(l)) != Banco.Fala(Pergunta(anterior))) yield return Pipoca.Dizer(Pergunta(l), Pipoca.Apontando);

            var alvo = r.palavra;
            string habilidade = Dominio.SomOuForma(l);
            var opcoes = new List<Palavra>(r.palavrasErradas) { alvo };
            Sorteio.Embaralhar(opcoes);
            // pergunta pela letra: sem o nome escrito não dá para saber com que letra a figura começa
            // (criança surda sem a regra nova: continua como antes)
            bool nomes = (PelaLetra(l) || Libras.Surdo) && !Plano.Regra.Livre;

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
                        Responder(habilidade, true, opcoes.Count);
                        Anim.Rodar(this, "comemorar", Sequencia(rt, p, l));
                    }
                    else
                    {
                        Responder(habilidade, false, opcoes.Count, p.Inicial.ToString());
                        // versões em Libras: o nome escrito da figura tocada ensina a palavra (e a letra com que começa)
                        if (Libras.Ativo && rt.Find("Nome") == null)
                        {
                            RotuloPalavra(rt, p.texto, Alfabeto.Get(p.Inicial) ?? l, 48, new Vector2(0, -46), "Nome");
                        }
                        if (Errou(rt)) Anim.Pulsar(cartas[alvo], 0.06f, 5f);
                    }
                });
                cartas[p] = (RectTransform)toque.transform;
                // sem marca-texto durante a pergunta: ele entregaria a resposta. Com 4 figuras, letra menor: o nome comprido não encosta no do lado
                if (nomes) RotuloPalavra(cartas[p], p.texto, null, opcoes.Count >= 4 ? 40 : 48, new Vector2(0, -46), "Nome");
                Anim.Pop(toque.transform, 0.35f, i * 0.08f);
            }

            if (indice > 0 || l != letra) yield return Som.I.FalarSomDaLetraEEsperar(l);
            while (!certo) yield return null;
            while (Anim.Ocupado(this, "comemorar")) yield return null;
        }

        /// <summary>O bichinho da letra da rodada fica no alto, como "dica" visual.</summary>
        void Cabecalho(Letra l)
        {
            var bicho = Bicho(area, l, new Vector2(0.5f, 0.86f), 200);
            bicho.aoTocar = () => Som.I.FalarSomDaLetra(l);
            // a letra escrita fica à vista quando a pergunta é por ela, para a criança surda (o "som" vira letra
            // e mão) e em E e O, que têm mais de um som
            if (Libras.Surdo || PelaLetra(l) || l.C == 'E' || l.C == 'O')
            {
                var tile = Tile(area, l.letra + l.minuscula, l.ordem, 150);
                tile.Posicionar(new Vector2(0.5f, 0.86f), tile.sizeDelta, new Vector2(-260, -40));
            }
            var mao = Libras.Surdo ? Libras.Mao(l.C) : null;
            if (mao == null) return;
            var img = UIKit.Imagem(area, "Mao", mao, Color.white);
            img.rectTransform.Posicionar(new Vector2(0.5f, 0.86f), new Vector2(170, 170), new Vector2(260, -40));
            img.raycastTarget = false;
        }

        IEnumerator Sequencia(RectTransform rt, Palavra p, Letra l)
        {
            Anim.PararPulsar(rt);
            var nome = rt.Find("Nome");
            if (nome == null) RotuloPalavra(rt, p.texto, l, 54, new Vector2(0, -54));
            else MarcaLetra.Escrever(nome.GetComponentInChildren<TMPro.TextMeshProUGUI>(), p.texto, l);
            yield return Acertou(rt);
            yield return Som.I.FalarEEsperar(p.audio, p.texto);
        }

        public override void RepetirAudio() => StartCoroutine(Som.I.FalarSomDaLetraEEsperar(daRodada ?? letra));
    }
}
