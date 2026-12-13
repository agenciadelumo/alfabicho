using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

namespace JogoDasSilabas
{
    /// <summary>
    /// 5. Junta-junta (síntese): M + A = MA. A criança ouve a sílaba e escolhe o pedaço que falta
    /// (vogal ou "UA/UE/UI" do Q). Nas vogais, são encontros: A + I = AI.
    /// </summary>
    public class AtividadeJunta : AtividadeBase
    {
        public override Atividade Tipo => Atividade.Junta;
        protected override string FalaInstrucao => "instr_junta";
        protected override int Rodadas => Mathf.Clamp(letra.familia.Length, 2, 4);
        const float Tam = 210f;

        List<int> ordem;
        int atualIdx;
        bool resolvido, ocupado;
        RectTransform vaga, resultado;
        readonly List<Arrastavel> pecas = new List<Arrastavel>();

        protected override IEnumerator Instrucao()
        {
            yield return Pipoca.Dizer(FalaInstrucao, Pipoca.Apontando);
        }

        protected override void Preparar()
        {
            ordem = Enumerable.Range(0, letra.familia.Length).ToList();
            Sorteio.Embaralhar(ordem);
        }

        string Silaba => letra.familia[atualIdx];
        string Audio => letra.audioFamilia != null && atualIdx < letra.audioFamilia.Length ? letra.audioFamilia[atualIdx] : null;

        protected override IEnumerator Rodada(int indice)
        {
            atualIdx = ordem[indice % ordem.Count];
            resolvido = ocupado = false;
            pecas.Clear();
            string s = Silaba.ToUpperInvariant();
            string primeiro = s.Substring(0, 1);
            string resto = s.Substring(1);

            // linha: [M] + [ ? ] = [ ?? ]
            var linha = UIKit.Novo("Linha", area);
            linha.Posicionar(new Vector2(0.5f, 0.62f), new Vector2(1200, Tam));
            var t1 = Tile(linha, primeiro, letra.ordem, Tam);
            t1.Posicionar(new Vector2(0.5f, 0.5f), t1.sizeDelta, new Vector2(-420, 0));
            Bicho(linha, letra, new Vector2(0.5f, 0.5f), 150, new Vector2(-420, 190));
            Sinal(linha, "+", -230);
            vaga = Vaga(linha, new Vector2(Tam * 1.1f, Tam), new Vector2(-30, 0));
            Sinal(linha, "=", 170);
            resultado = Tile(linha, "?", 5, Tam);
            resultado.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(Tam * 1.5f, Tam), new Vector2(400, 0));
            resultado.GetComponentInChildren<TextMeshProUGUI>().color = new Color(Cores.Contorno.r, Cores.Contorno.g, Cores.Contorno.b, 0.35f);
            Anim.Pop(linha, 0.35f);

            // opções embaixo
            var candidatas = new List<string> { resto };
            var outras = letra.vogal ? new[] { "A", "E", "I", "O", "U" }.ToList() : new[] { "A", "E", "I", "O", "U" }.ToList();
            if (resto.Length > 1) outras = letra.familia.Select(f => f.Substring(1).ToUpperInvariant()).ToList();
            Sorteio.Embaralhar(outras);
            foreach (var o in outras)
            {
                if (candidatas.Count >= Dominio.Opcoes + 1) break;
                if (!candidatas.Contains(o) && o != primeiro) candidatas.Add(o);
            }
            Sorteio.Embaralhar(candidatas);
            var xs = PosicoesEmLinha(candidatas.Select(_ => Tam).ToList(), 70);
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

            yield return Som.I.FalarEEsperar(Audio, Silaba);
            while (!resolvido) yield return null;
        }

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
            int n = pecas.Count;
            string resto = Silaba.Substring(1).ToUpperInvariant();
            if ((string)a.dado == resto)
            {
                ocupado = true;
                Responder(Dominio.Silaba(Silaba), true, n);
                StartCoroutine(Certo(rt));
            }
            else
            {
                Responder(Dominio.Silaba(Silaba), false, n, ((string)a.dado).ToLowerInvariant());
                a.Voltar();
                if (Errou(rt))
                {
                    var certa = pecas.FirstOrDefault(p => (string)p.dado == resto);
                    if (certa != null) Anim.Pulsar(certa.transform, 0.08f, 5f);
                    Som.I.Falar(Audio, Silaba);
                }
            }
        }

        IEnumerator Certo(RectTransform rt)
        {
            foreach (var p in pecas) Anim.PararPulsar(p.transform);
            yield return Encaixar(rt, vaga);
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

        public override void RepetirAudio() => Som.I.Falar(Audio, Silaba);
    }
}
