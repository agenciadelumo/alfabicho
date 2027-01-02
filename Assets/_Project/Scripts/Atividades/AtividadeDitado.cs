using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

namespace JogoDasSilabas
{
    /// <summary>
    /// 7. Ditado (codificação), em degraus que o Plano escolhe: a letra que falta, a sílaba que falta e, com as
    /// letras firmes, a palavra inteira, letra por letra. O que não é pedido já vem escrito.
    /// A figura e a voz aparecem sempre. Errou? A Pipoca repete.
    /// </summary>
    public class AtividadeDitado : AtividadeBase
    {
        public override Atividade Tipo => Atividade.Ditado;
        protected override string FalaInstrucao => rodada.degrau switch
        {
            Degrau.Letra => "instr_ditado_letra",
            Degrau.Silaba => "instr_completar",
            _ => "instr_ditado", // a criança surda recebe a versão "_surdo" (Banco.Fala)
        };
        protected override int Rodadas => rodadas?.Count ?? 3;
        const float Tam = 150f, Espaco = 18f, EspacoPecas = 26f;

        List<RodadaPlano> rodadas;
        RodadaPlano rodada;
        Palavra atual;
        string dita;           // última fala de formato: só fala de novo quando o degrau muda
        List<string> pedacos;  // a palavra escrita em pedaços: letras, ou sílabas no degrau da sílaba
        int proxima, opcoes;
        bool resolvido = true; // true também enquanto não há pergunta na tela
        bool ocupado, semErro;
        readonly List<RectTransform> vagas = new List<RectTransform>();
        readonly List<int> lugares = new List<int>(); // de cada vaga: qual pedaço da palavra falta ali
        readonly List<Arrastavel> pecas = new List<Arrastavel>();

        /// <summary>A instrução muda com o degrau: quem fala é a própria Rodada.</summary>
        protected override IEnumerator Instrucao() { yield break; }

        protected override void Preparar() => rodadas = Plano.Ditado();

        protected override IEnumerator Rodada(int indice)
        {
            rodada = rodadas[indice];
            atual = rodada.palavra;
            if (FalaInstrucao != dita)
            {
                dita = FalaInstrucao;
                yield return Pipoca.Dizer(dita, Pipoca.Apontando);
            }

            proxima = 0;
            resolvido = ocupado = false;
            semErro = true;
            vagas.Clear();
            lugares.Clear();
            pecas.Clear();

            var fig = Figura(atual, area, new Vector2(0.5f, 0.8f), 230);
            fig.gameObject.AddComponent<Toque>().acao = RepetirAudio;
            Anim.Pop(fig.transform, 0.35f);

            // a palavra: uma vaga em cada pedaço que falta; o resto já vem escrito, no lugar
            bool porSilaba = rodada.degrau == Degrau.Silaba;
            pedacos = (porSilaba ? atual.silabas : atual.texto.Select(c => c.ToString())).Select(t => t.ToUpperInvariant()).ToList();
            float tv = TamanhoQueCabe(pedacos, Tam, Espaco, 40f);
            var larguras = pedacos.Select(t => LarguraTile(t, tv)).ToList();
            var xs = PosicoesEmLinha(larguras, Espaco);
            for (int i = 0; i < pedacos.Count; i++)
            {
                var pos = new Vector2(xs[i], 20);
                if (Falta(i))
                {
                    vagas.Add(Vaga(area, new Vector2(larguras[i], tv), pos, rodada.degrau != Degrau.Palavra));
                    lugares.Add(i);
                    continue;
                }
                var pronta = Tile(area, pedacos[i], porSilaba ? i : Plano.SilabaDaPosicao(atual, i, out _), tv);
                pronta.Posicionar(new Vector2(0.5f, 0.5f), pronta.sizeDelta, pos);
                Anim.Pop(pronta, 0.3f, i * 0.04f);
            }

            // peças: o que falta + as erradas do plano. Nunca maiores que a vaga, para não cobrir as vizinhas
            var textos = lugares.Select(i => pedacos[i]).Concat(rodada.erradas.Select(t => t.ToUpperInvariant())).ToList();
            Sorteio.Embaralhar(textos);
            opcoes = textos.Count;
            float tp = TamanhoQueCabe(textos, tv, EspacoPecas, 120f);
            var xp = PosicoesEmLinha(textos.Select(t => LarguraTile(t, tp)).ToList(), EspacoPecas);
            for (int i = 0; i < textos.Count; i++)
            {
                var c = Tile(area, textos[i], i, tp);
                c.Posicionar(new Vector2(0.5f, 0.12f), c.sizeDelta, new Vector2(xp[i], 0));
                var a = c.gameObject.AddComponent<Arrastavel>();
                a.dado = textos[i];
                a.aoTocar = Tentar;
                a.aoSoltar = (peca, ponto) =>
                {
                    if (proxima < vagas.Count && Perto(vagas[proxima], ponto, 1.8f)) Tentar(peca);
                    else peca.Voltar();
                };
                pecas.Add(a);
                Anim.Pop(c, 0.3f, 0.3f + i * 0.06f);
            }

            yield return Som.I.PerguntarEEsperar(atual.audio, atual.texto);
            while (!resolvido && vagas.Count > 0) yield return null;
        }

        /// <summary>Este pedaço da palavra é pedido? (na palavra inteira, o acento pode já vir posto)</summary>
        bool Falta(int i) => rodada.degrau == Degrau.Palavra ? rodada.prontas == null || !rodada.prontas[i] : i == rodada.item;

        /// <summary>O tamanho das peças para a fileira caber na área, que encolhe com o intérprete de Libras ligado.</summary>
        float TamanhoQueCabe(List<string> textos, float maximo, float espaco, float margem)
        {
            float cabe = (area.rect.width > 400f ? area.rect.width : 1500f) - margem - espaco * (textos.Count - 1);
            return Mathf.Min(maximo, cabe / textos.Sum(t => LarguraTile(t, 1f)));
        }

        string Esperada => pedacos[lugares[proxima]];

        /// <summary>A peça serve nesta vaga? Peça sem acento também serve no lugar da letra com acento.</summary>
        static bool Serve(string peca, string vaga) =>
            peca == vaga || (!peca.Any(Texto.TemAcento) && Texto.Normalizar(peca) == Texto.Normalizar(vaga));

        void Tentar(Arrastavel a)
        {
            if (resolvido || ocupado || proxima >= vagas.Count)
            {
                a.Voltar(); // solta durante o encaixe de outra peça: não pode ficar largada fora do lugar
                return;
            }
            var rt = (RectTransform)a.transform;
            string esperada = Esperada, posta = (string)a.dado;
            if (Serve(posta, esperada))
            {
                ocupado = true;
                if (posta != esperada) PorAcento(a, esperada);
                if (rodada.degrau != Degrau.Palavra) Anotar(true);
                StartCoroutine(Certo(a, rt));
                return;
            }
            if (rodada.degrau == Degrau.Palavra)
            {
                // adiantar a vogal do pedacinho não é erro da palavra
                if (!SoAdiantou(posta, esperada))
                {
                    semErro = false;
                    Anotar(false); // só o primeiro erro da palavra conta
                }
            }
            else Anotar(false, rodada.degrau == Degrau.Silaba ? posta.ToLowerInvariant() : posta);
            a.Voltar();
            if (Errou(rt)) Dica(esperada);
        }

        /// <summary>Registra a resposta. Letra e sílaba: cada tentativa. Palavra inteira: um registro só, da palavra.</summary>
        void Anotar(bool certo, string escolhida = null)
        {
            if (!rodada.conta) return;
            string hab = rodada.degrau switch
            {
                Degrau.Letra => Dominio.SomOuForma(Alfabeto.Get(rodada.letra) ?? letra),
                Degrau.Silaba => Dominio.Silaba(rodada.certa),
                _ => Dominio.PalavraId(atual),
            };
            Responder(hab, certo, opcoes, escolhida, "", Motor.Escrita);
        }

        /// <summary>
        /// Palavra inteira: nem todo erro é troca de letra. Pôr o O antes do B, em BOLA, é adiantar a vogal do
        /// pedacinho. Troca é a letra parecida com a certa (N no lugar do M, em MENINA) ou uma que não é da palavra.
        /// Anota o que foi e devolve verdadeiro se só adiantou a vogal.
        /// </summary>
        bool SoAdiantou(string posta, string esperada)
        {
            char p = Texto.Simples(posta[0]), certa = Texto.Simples(esperada[0]);
            if (!rodada.conta || p == certa) return false; // à com a: só o acento
            int s = Plano.SilabaDaPosicao(atual, lugares[proxima], out int naSilaba);
            if (Texto.Vogal(p) && atual.silabas[s].Skip(naSilaba + 1).Any(c => Texto.Simples(c) == p))
            {
                Dominio.AdiantouVogal();
                return true;
            }
            var l = Alfabeto.Get(certa);
            bool parecida = l != null && ((l.parecidasSom ?? "") + (l.parecidasForma ?? "")).IndexOf(p) >= 0;
            if (parecida || !atual.Tem(p)) Dominio.Troca("som:" + certa, p.ToString());
            return false;
        }

        /// <summary>
        /// Pôs o A no lugar do Á: a peça ganha o acento, e a peça que tinha o acento fica com o A. Sem a troca,
        /// a palavra sairia errada e sobraria uma peça que não serve em nenhuma vaga.
        /// </summary>
        void PorAcento(Arrastavel a, string esperada)
        {
            var outra = pecas.FirstOrDefault(p => p != a && (string)p.dado == esperada);
            if (outra != null) Escrever(outra, (string)a.dado);
            Escrever(a, esperada);
        }

        static void Escrever(Arrastavel a, string texto)
        {
            a.dado = texto;
            var t = a.GetComponentInChildren<TextMeshProUGUI>();
            if (t != null) t.text = texto;
        }

        /// <summary>Hora da dica: a certa se destaca e a Pipoca repete (na palavra inteira, só o pedacinho da vez).</summary>
        void Dica(string esperada)
        {
            var certa = pecas.FirstOrDefault(p => (string)p.dado == esperada);
            if (certa != null) Anim.Pulsar(certa.transform, 0.08f, 5f);
            if (Libras.Ativo)
            {
                // ponte Libras → português: o intérprete mostra a mão da letra que falta
                Som.I.Falar(atual.audio, atual.texto, false);
                Interprete.I?.Soletrar(esperada);
                return;
            }
            if (rodada.degrau == Degrau.Palavra)
            {
                int s = Plano.SilabaDaPosicao(atual, lugares[proxima], out _);
                if (atual.audioSilabas != null && s < atual.audioSilabas.Length)
                {
                    Som.I.Falar(atual.audioSilabas[s], atual.silabas[s]);
                    return;
                }
            }
            Som.I.Falar(atual.audio, atual.texto);
        }

        IEnumerator Certo(Arrastavel a, RectTransform rt)
        {
            foreach (var p in pecas) Anim.PararPulsar(p.transform);
            pecas.Remove(a);
            yield return Encaixar(rt, vagas[proxima]);
            proxima++;
            errosNaRodada = 0;
            if (proxima < vagas.Count)
            {
                ocupado = false;
                yield break;
            }

            if (rodada.degrau == Degrau.Palavra && semErro)
            {
                Anotar(true);
                Dominio.Montou(atual);
            }
            yield return Som.I.FalarEEsperar(atual.audio, atual.texto);
            yield return Acertou();
            resolvido = true;
        }

        public override void RepetirAudio()
        {
            if (!resolvido && !ocupado) Som.I.Perguntar(atual.audio, atual.texto);
        }
    }
}
