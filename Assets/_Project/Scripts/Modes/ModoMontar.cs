using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace JogoDasSilabas
{
    /// <summary>
    /// Modo 2 — Monte a palavra: as sílabas vêm embaralhadas; a criança coloca na ordem
    /// (arrastando ou tocando — a peça vai para a próxima vaga). A partir do nível 2 há uma sílaba "intrusa".
    /// </summary>
    public class ModoMontar : ModoBase
    {
        const float Tam = 170f;
        List<Palavra> palavras;
        Palavra atual;
        int proxima;
        bool resolvido, ocupado;
        readonly List<RectTransform> vagas = new List<RectTransform>();
        readonly List<Arrastavel> pecas = new List<Arrastavel>();

        protected override string FalaInstrucao => "instr_montar";

        protected override void Preparar() => palavras = Sortear(Rodadas, 2);

        protected override IEnumerator Rodada(int indice)
        {
            atual = palavras[indice];
            proxima = 0;
            resolvido = ocupado = false;
            vagas.Clear();
            pecas.Clear();

            var fig = Figura(atual, area, new Vector2(0.5f, 0.75f), 340);
            var bFig = fig.gameObject.AddComponent<Botao>();
            bFig.somAoTocar = false;
            bFig.aoTocar = () => StartCoroutine(DizerPalavra(atual));
            Anim.Pop(fig.transform, 0.4f);

            var linha = UIKit.Novo("Vagas", area);
            linha.Posicionar(new Vector2(0.5f, 0.42f), new Vector2(10, Tam));
            var larg = new List<float>();
            foreach (var s in atual.silabas) larg.Add(LarguraCartao(s, Tam));
            var xs = PosicoesEmLinha(larg, 18f);
            for (int i = 0; i < atual.Quantas; i++) vagas.Add(Vaga(linha, new Vector2(larg[i], Tam), new Vector2(xs[i], 0), false));

            // peças embaralhadas (+1 intrusa a partir do nível 2)
            var textos = new List<(string txt, int pos)>();
            for (int i = 0; i < atual.Quantas; i++) textos.Add((atual.silabas[i], i));
            if (nivel >= 2)
                foreach (var d in DistratoresSilaba(atual.silabas[0], 1, atual.silabas)) textos.Add((d, -1));
            int tentativas = 0;
            do Sorteio.Embaralhar(textos); while (textos.Count > 1 && EstaEmOrdem(textos, atual.silabas) && ++tentativas < 30);

            var lp = new List<float>();
            foreach (var t in textos) lp.Add(LarguraCartao(t.txt, Tam));
            var xp = PosicoesEmLinha(lp, 50f);
            var linhaP = UIKit.Novo("Pecas", area);
            linhaP.Posicionar(new Vector2(0.5f, 0.1f), new Vector2(10, Tam));
            for (int i = 0; i < textos.Count; i++)
            {
                // nível 1: a cor da posição ajuda (andaime); depois, todas iguais
                int pos = textos[i].pos;
                var cor = nivel == 1 && pos >= 0 ? Cores.DaSilaba(pos) : Cores.Azul;
                var c = UIKit.CartaoSilaba(linhaP, textos[i].txt, cor, Tam);
                c.Posicionar(new Vector2(0.5f, 0.5f), c.sizeDelta, new Vector2(xp[i], 0));
                var a = c.gameObject.AddComponent<Arrastavel>();
                a.dado = textos[i].txt;
                a.aoTocar = Tentar;
                a.aoSoltar = (peca, ponto) =>
                {
                    if (Perto(linha, ponto, 1.0f) || (proxima < vagas.Count && Perto(vagas[proxima], ponto, 1.6f))) Tentar(peca);
                    else peca.Voltar();
                };
                pecas.Add(a);
                Anim.Pop(c, 0.35f, 0.25f + 0.08f * i);
            }
            // a largura da linha de vagas precisa existir para o "Perto"
            linha.sizeDelta = new Vector2(xs.Count > 0 ? (xs[xs.Count - 1] - xs[0]) + larg[0] / 2 + larg[larg.Count - 1] / 2 : Tam, Tam);

            yield return Soletrar(atual);
            yield return new WaitUntil(() => resolvido);
        }

        /// <summary>Já aparece na ordem? Compara o texto: em "ca-ne-ca" trocar os dois "ca" continua em ordem.</summary>
        static bool EstaEmOrdem(List<(string txt, int pos)> l, string[] silabas)
        {
            int esperado = 0;
            foreach (var t in l)
            {
                if (t.pos < 0) continue;
                if (t.txt != silabas[esperado]) return false;
                esperado++;
            }
            return true;
        }

        void Tentar(Arrastavel a)
        {
            if (resolvido || ocupado || proxima >= atual.Quantas)
            {
                a.Voltar(); // solta durante o encaixe de outra peça: não pode ficar largada fora do lugar
                return;
            }
            var rt = (RectTransform)a.transform;
            if ((string)a.dado == atual.silabas[proxima])
            {
                ocupado = true;
                StartCoroutine(Certo(a, rt));
            }
            else
            {
                a.Voltar();
                if (Errou(rt)) Dica();
            }
        }

        IEnumerator Certo(Arrastavel a, RectTransform rt)
        {
            foreach (var p in pecas) Anim.PararPulsar(p.transform);
            pecas.Remove(a);
            int i = proxima;
            yield return Encaixar(rt, vagas[i]);
            yield return Som.I.FalarEEsperar(atual.audioSilabas[i], atual.silabas[i], 0.05f);
            proxima++;
            errosNaRodada = 0;
            ocupado = false;
            if (proxima >= atual.Quantas)
            {
                ocupado = true;
                // some a intrusa (calmo: encolhe devagar e sem sumir de repente no fim)
                bool suave = global::JogoDasSilabas.Calmo.MenosMovimento;
                foreach (var p in pecas)
                {
                    if (suave) Anim.Escala(p.transform, Vector3.zero, 0.6f, Ease.InOutSine);
                    else Anim.Escala(p.transform, Vector3.zero, 0.25f, Ease.InCubic);
                }
                yield return Acertou(rt);
                yield return Soletrar(atual);
                resolvido = true;
            }
        }

        void Dica()
        {
            foreach (var p in pecas)
                if ((string)p.dado == atual.silabas[proxima])
                {
                    Anim.Pulsar(p.transform, 0.1f, 6f);
                    break;
                }
            StartCoroutine(DicaFala());
        }

        IEnumerator DicaFala()
        {
            yield return new WaitForSecondsRealtime(1.6f);
            if (!resolvido && !ocupado && proxima < atual.Quantas) Som.I.Falar(atual.audioSilabas[proxima], atual.silabas[proxima]);
        }

        public override void RepetirAudio()
        {
            if (atual != null && !ocupado) StartCoroutine(Soletrar(atual));
        }
    }
}
