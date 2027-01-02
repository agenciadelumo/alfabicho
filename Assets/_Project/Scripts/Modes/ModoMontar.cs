using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace JogoDasSilabas
{
    /// <summary>
    /// Modo 2 — Monte a palavra: as sílabas vêm embaralhadas; a criança coloca na ordem
    /// (arrastando ou tocando — a peça vai para a próxima vaga vazia). As sílabas que ela ainda não estudou já vêm
    /// no lugar. O Plano escolhe a palavra, as que vêm prontas e as "intrusas".
    /// </summary>
    public class ModoMontar : ModoBase
    {
        const float Tam = 170f;
        List<RodadaPlano> rodadas = new List<RodadaPlano>();
        RodadaPlano rodada;
        Palavra atual;
        int proxima; // a vaga da vez
        bool resolvido, ocupado;
        readonly List<RectTransform> vagas = new List<RectTransform>(); // null = a sílaba já veio no lugar
        readonly List<Arrastavel> pecas = new List<Arrastavel>();

        protected override string FalaInstrucao => "instr_montar";

        protected override int Rodadas => rodadas.Count;

        protected override void Preparar() => rodadas = Plano.Montar();

        protected override IEnumerator Rodada(int indice)
        {
            rodada = rodadas[indice];
            atual = rodada.palavra;
            proxima = ProximaVazia(0);
            resolvido = ocupado = false;
            vagas.Clear();
            pecas.Clear();

            var fig = Figura(atual, area, new Vector2(0.5f, 0.75f), 340);
            var bFig = fig.gameObject.AddComponent<Botao>();
            bFig.somAoTocar = false;
            bFig.aoTocar = () => StartCoroutine(DizerPalavra(atual, proxima < atual.Quantas)); // 'ocupado' vale para cada sílaba, não para a palavra pronta
            Anim.Pop(fig.transform, 0.4f);

            var linha = UIKit.Novo("Vagas", area);
            linha.Posicionar(new Vector2(0.5f, 0.42f), new Vector2(10, Tam));
            var larg = new List<float>();
            foreach (var s in atual.silabas) larg.Add(LarguraCartao(s, Tam));
            var xs = PosicoesEmLinha(larg, 18f);
            var textos = new List<(string txt, int pos)>();
            for (int i = 0; i < atual.Quantas; i++)
            {
                if (rodada.prontas[i])
                {
                    // já encaixada: entra parada, sem brilho, para não parecer que falta arrastar
                    var pronta = UIKit.CartaoSilaba(linha, atual.silabas[i], Cor(i), Tam);
                    pronta.Posicionar(new Vector2(0.5f, 0.5f), pronta.sizeDelta, new Vector2(xs[i], 0));
                    vagas.Add(null);
                    continue;
                }
                vagas.Add(Vaga(linha, new Vector2(larg[i], Tam), new Vector2(xs[i], 0), false));
                if (rodada.ajuda == Ajuda.Modelo) MostrarModelo(vagas[i], atual.silabas[i]);
                textos.Add((atual.silabas[i], i));
            }

            // peças embaralhadas: as que faltam e as intrusas (com uma peça certa só, não há ordem a desfazer)
            var faltam = textos.Select(t => t.txt).ToList();
            foreach (var d in rodada.erradas) textos.Add((d, -1));
            int tentativas = 0;
            do Sorteio.Embaralhar(textos); while (faltam.Count > 1 && EstaEmOrdem(textos, faltam) && ++tentativas < 30);

            var lp = new List<float>();
            foreach (var t in textos) lp.Add(LarguraCartao(t.txt, Tam));
            var xp = PosicoesEmLinha(lp, 50f);
            var linhaP = UIKit.Novo("Pecas", area);
            linhaP.Posicionar(new Vector2(0.5f, 0.1f), new Vector2(10, Tam));
            // palavra comprida com intrusas: a fileira encolhe inteira para caber (a peça volta ao tamanho normal na vaga)
            float largura = lp.Sum() + 50f * (lp.Count - 1), cabe = (area.rect.width > 400f ? area.rect.width : 1500f) - 40f;
            if (largura > cabe) linhaP.localScale = Vector3.one * (cabe / largura);
            for (int i = 0; i < textos.Count; i++)
            {
                // a intrusa tem a cor da sílaba pedida, para a cor não entregar a resposta
                int pos = textos[i].pos;
                var c = UIKit.CartaoSilaba(linhaP, textos[i].txt, Cor(pos >= 0 ? pos : rodada.item), Tam);
                c.Posicionar(new Vector2(0.5f, 0.5f), c.sizeDelta, new Vector2(xp[i], 0));
                var a = c.gameObject.AddComponent<Arrastavel>();
                a.dado = textos[i].txt;
                a.aoTocar = peca => Tentar(peca, false);
                a.aoSoltar = (peca, ponto) =>
                {
                    if (Perto(linha, ponto, 1.0f) || (proxima < vagas.Count && Perto(vagas[proxima], ponto, 1.6f))) Tentar(peca, Adiantou(peca, ponto));
                    else peca.Voltar();
                };
                pecas.Add(a);
                Anim.Pop(c, 0.35f, 0.25f + 0.08f * i);
            }
            // a largura da linha de vagas precisa existir para o "Perto"
            linha.sizeDelta = new Vector2(xs.Count > 0 ? (xs[xs.Count - 1] - xs[0]) + larg[0] / 2 + larg[larg.Count - 1] / 2 : Tam, Tam);

            yield return Soletrar(atual, true);
            yield return new WaitUntil(() => resolvido);
        }

        /// <summary>Nível 1: a cor da posição ajuda (andaime); depois, todas iguais.</summary>
        Color Cor(int pos) => nivel == 1 ? Cores.DaSilaba(pos) : Cores.Azul;

        /// <summary>A primeira vaga vazia a partir desta posição, pulando as sílabas que já vieram no lugar.</summary>
        int ProximaVazia(int i)
        {
            while (i < atual.Quantas && rodada.prontas[i]) i++;
            return i;
        }

        /// <summary>Já aparece na ordem? Compara o texto: em "ca-ne-ca" trocar os dois "ca" continua em ordem.</summary>
        static bool EstaEmOrdem(List<(string txt, int pos)> l, List<string> silabas)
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

        /// <summary>Soltou a peça na vaga dela, só que antes da vez. O jogo pede a ordem, mas isso não é trocar uma sílaba por outra.</summary>
        bool Adiantou(Arrastavel a, Vector2 ponto)
        {
            for (int i = proxima + 1; i < vagas.Count; i++)
                if (!rodada.prontas[i] && (string)a.dado == atual.silabas[i] && Perto(vagas[i], ponto, 1f)) return true;
            return false;
        }

        void Tentar(Arrastavel a, bool adiantou)
        {
            if (resolvido || ocupado || proxima >= atual.Quantas)
            {
                a.Voltar(); // solta durante o encaixe de outra peça: não pode ficar largada fora do lugar
                return;
            }
            var rt = (RectTransform)a.transform;
            bool certo = (string)a.dado == atual.silabas[proxima];
            // só a sílaba pedida vai para o motor; com uma peça só na mesa não há escolha, e acertar não prova nada
            if (rodada.conta && proxima == rodada.item && pecas.Count > 1 && (certo || !adiantou))
                Responder(Dominio.Silaba(rodada.certa), certo, pecas.Count, (string)a.dado);
            if (certo)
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
            proxima = ProximaVazia(i + 1);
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
            int i = proxima;
            yield return new WaitForSecondsRealtime(1.6f);
            // já acertou e está na vaga seguinte: não entrega a sílaba que ela ainda nem tentou
            if (!resolvido && !ocupado && proxima == i && i < atual.Quantas) Som.I.Falar(atual.audioSilabas[i], atual.silabas[i]);
        }

        public override void RepetirAudio()
        {
            if (atual != null && !ocupado) StartCoroutine(Soletrar(atual, true));
        }
    }
}
