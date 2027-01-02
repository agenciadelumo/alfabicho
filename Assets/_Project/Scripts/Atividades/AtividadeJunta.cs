using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

namespace JogoDasSilabas
{
    /// <summary>
    /// 5. Junta-junta (síntese): M + A = MA. A criança ouve a sílaba e escolhe o pedaço que falta: a vogal ou,
    /// na rodada invertida, a consoante (o Q vem sempre com o U: QU + A). Nas vogais, são encontros: A + I = AI.
    /// O plano decide as rodadas: a vogal só é pedida se já foi apresentada.
    /// </summary>
    public class AtividadeJunta : AtividadeBase
    {
        public override Atividade Tipo => Atividade.Junta;
        protected override string FalaInstrucao => "instr_junta";
        protected override int Rodadas => rodadas.Count;
        const float Tam = 210f;
        const float X1 = -420f, X2 = -30f; // lugar das duas peças na linha

        List<RodadaPlano> rodadas;
        RodadaPlano atual;
        Letra daRodada; // pode não ser a letra da casa: o H e as vogais revisam sílabas de outras letras
        bool resolvido, ocupado;
        RectTransform linha, vaga, resultado;
        readonly List<Arrastavel> pecas = new List<Arrastavel>();

        protected override IEnumerator Instrucao()
        {
            yield return Pipoca.Dizer(FalaInstrucao, Pipoca.Apontando);
        }

        protected override void Preparar()
        {
            rodadas = Plano.Junta();
            if (Libras.Surdo) Interprete.I?.Mostrar(); // não há figura: a sílaba pedida só aparece no sinal
        }

        string Silaba => daRodada.familia[atual.item];
        string Audio => daRodada.audioFamilia != null && atual.item < daRodada.audioFamilia.Length ? daRodada.audioFamilia[atual.item] : null;

        /// <summary>
        /// A consoante é a resposta e conta no motor: o bichinho só aparece depois do acerto, porque o broche dele mostra a letra.
        /// </summary>
        bool BichoDepois => atual.pedeConsoante && atual.ajuda != Ajuda.Modelo;

        protected override IEnumerator Rodada(int indice)
        {
            atual = rodadas[indice];
            daRodada = Alfabeto.Get(atual.letra);
            resolvido = ocupado = false;
            pecas.Clear();
            string s = Silaba.ToUpperInvariant();
            string resto = daRodada.Dados().Resto(atual.item).ToUpperInvariant();
            string primeiro = s.Substring(0, s.Length - resto.Length); // "QU" no Q

            // linha: [M] + [ ? ] = [ ?? ]; na rodada invertida, [ ? ] + [A] = [ ?? ]
            linha = UIKit.Novo("Linha", area);
            linha.Posicionar(new Vector2(0.5f, 0.62f), new Vector2(1200, Tam));
            bool inverte = atual.pedeConsoante;
            var pronta = inverte ? Tile(linha, resto, (Alfabeto.Get(resto[0]) ?? daRodada).ordem, Tam) : Tile(linha, primeiro, daRodada.ordem, Tam);
            pronta.Posicionar(new Vector2(0.5f, 0.5f), pronta.sizeDelta, new Vector2(inverte ? X2 : X1, 0));
            if (!BichoDepois) PorBicho();
            Sinal(linha, "+", -230);
            vaga = Vaga(linha, new Vector2(Tam * 1.1f, Tam), new Vector2(inverte ? X1 : X2, 0));
            if (atual.ajuda == Ajuda.Modelo) MostrarModelo(vaga, atual.certa);
            Sinal(linha, "=", 170);
            resultado = Tile(linha, "?", 5, Tam);
            resultado.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(Tam * 1.5f, Tam), new Vector2(400, 0));
            resultado.GetComponentInChildren<TextMeshProUGUI>().color = new Color(Cores.Contorno.r, Cores.Contorno.g, Cores.Contorno.b, 0.35f);
            Anim.Pop(linha, 0.35f);

            // opções embaixo (quem escolhe as erradas é o plano)
            var candidatas = atual.erradas.Append(atual.certa).ToList();
            Sorteio.Embaralhar(candidatas);
            var xs = PosicoesEmLinha(candidatas.Select(c => LarguraTile(c, Tam)).ToList(), 70);
            for (int i = 0; i < candidatas.Count; i++)
            {
                var c = Tile(area, candidatas[i], i + 1, Tam);
                c.Posicionar(new Vector2(0.5f, 0.2f), c.sizeDelta, new Vector2(xs[i], 0));
                var a = c.gameObject.AddComponent<Arrastavel>();
                a.dado = candidatas[i];
                a.aoTocar = Tentar;
                a.aoSoltar = (peca, ponto) =>
                {
                    if (Perto(vaga, ponto, 1.6f)) Tentar(peca);
                    else peca.Voltar();
                };
                pecas.Add(a);
                Anim.Pop(c, 0.35f, 0.2f + i * 0.08f);
            }

            yield return Som.I.PerguntarEEsperar(Audio, Silaba);
            while (!resolvido) yield return null;
        }

        /// <summary>O bichinho da letra da rodada, em cima do lugar da consoante.</summary>
        Vivo PorBicho() => Bicho(linha, daRodada, new Vector2(0.5f, 0.5f), 150, new Vector2(X1, 190));

        void Sinal(RectTransform pai, string s, float x)
        {
            var t = UIKit.Texto(pai, s, 120, Color.white, TextAlignmentOptions.Center, 0.25f);
            t.rectTransform.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(120, 160), new Vector2(x, 0));
        }

        void Tentar(Arrastavel a)
        {
            if (resolvido || ocupado)
            {
                a.Voltar(); // solta durante o encaixe de outra peça: não pode ficar largada fora do lugar
                return;
            }
            var rt = (RectTransform)a.transform;
            bool certo = (string)a.dado == atual.certa;
            Registrar(certo, (string)a.dado);
            if (certo)
            {
                ocupado = true;
                StartCoroutine(Certo(rt));
            }
            else
            {
                a.Voltar();
                if (Errou(rt))
                {
                    var certa = pecas.FirstOrDefault(p => (string)p.dado == atual.certa);
                    if (certa != null) Anim.Pulsar(certa.transform, 0.08f, 5f);
                    Som.I.Falar(Audio, Silaba);
                }
            }
        }

        /// <summary>
        /// Vogal pedida: conta para a sílaba e, certa de primeira, também prova o som da vogal.
        /// Consoante pedida: conta para o som dela, ou para a forma na criança surda (a peça QU vale pela letra Q). Com modelo, nada conta.
        /// </summary>
        void Registrar(bool certo, string peca)
        {
            if (!atual.conta) return;
            int n = pecas.Count;
            if (atual.pedeConsoante)
            {
                Responder(Dominio.SomOuForma(daRodada), certo, n, certo ? null : peca.Substring(0, 1));
                return;
            }
            bool primeira = !JaRespondeu;
            Responder(Dominio.Silaba(Silaba), certo, n, certo ? null : peca.ToLowerInvariant());
            if (certo && primeira) Dominio.ProvaDeSom(Alfabeto.Get(atual.certa[0]), n);
        }

        IEnumerator Certo(RectTransform rt)
        {
            foreach (var p in pecas) Anim.PararPulsar(p.transform);
            yield return Encaixar(rt, vaga);
            if (BichoDepois) Anim.Pop(PorBicho().transform, 0.35f);
            // as duas peças "se dão as mãos" e viram a sílaba
            var txt = resultado.GetComponentInChildren<TextMeshProUGUI>();
            txt.text = Silaba.ToUpperInvariant();
            txt.color = Cores.Contorno;
            Anim.Pop(resultado, 0.4f);
            if (!global::JogoDasSilabas.Calmo.ComemoracaoSimples) Efeitos.Brilho(resultado, 10); // calmo: sem estrelinhas voando
            yield return Som.I.FalarEEsperar(Audio, Silaba);
            yield return Acertou(resultado);
            resolvido = true;
        }

        public override void RepetirAudio()
        {
            if (atual == null) Pipoca.DizerSemEsperar(FalaInstrucao, Pipoca.Apontando); // ainda na instrução: não há sílaba da vez
            else if (resolvido || ocupado) Som.I.Falar(Audio, Silaba);
            else Som.I.Perguntar(Audio, Silaba);
        }
    }
}
