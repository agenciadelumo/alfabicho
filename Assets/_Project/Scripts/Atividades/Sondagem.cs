using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace JogoDasSilabas
{
    /// <summary>
    /// Sondagem inicial (opcional, ~2 min): 3 vogais, 3 consoantes, 1 sílaba e 1 palavra.
    /// Estima o nível de escrita (Ferreiro &amp; Teberosky) e libera direto o que a criança já sabe.
    /// Sem "erro": qualquer resposta recebe um retorno neutro e segue.
    /// </summary>
    public class Sondagem : ModoBase
    {
        protected override string FalaInstrucao => "sondagem";
        protected override int Rodadas => questoes.Count;

        class Questao
        {
            public int grupo;          // 0 vogal, 1 consoante, 2 sílaba, 3 palavra
            public string audio, texto;
            public List<string> opcoes;
            public string certa;
            public Palavra palavra;
            public List<Palavra> figuras;
        }

        readonly List<Questao> questoes = new List<Questao>();
        readonly int[] acertos = new int[4];
        string resposta;
        Questao atual;

        public void Montar(Jogo jogo, RectTransform area, BarraProgresso barra, System.Action<int> aoTerminar)
        {
            CriarQuestoes();
            Comecar(jogo, area, barra, aoTerminar);
        }

        void CriarQuestoes()
        {
            var vogais = Sorteio.Alguns(new[] { 'A', 'E', 'I', 'O', 'U' }, 3);
            foreach (var v in vogais)
            {
                var l = Alfabeto.Get(v);
                var op = new List<string> { l.letra };
                op.AddRange(Sorteio.Alguns("AEIOU".Where(c => c != v).Select(c => c.ToString()), 2));
                questoes.Add(new Questao { grupo = 0, audio = l.audioSom, texto = l.som, opcoes = op, certa = l.letra });
            }
            foreach (var c in Sorteio.Alguns(new[] { 'M', 'P', 'B', 'L', 'T', 'F', 'S' }, 3))
            {
                var l = Alfabeto.Get(c);
                if (l == null) continue;
                var op = new List<string> { l.letra };
                foreach (var d in new[] { "BD", "PB", "MN", "FV", "TD", "SZ", "LR" })
                    if (d.Contains(c)) op.Add(d.Replace(c.ToString(), ""));
                foreach (var x in Sorteio.Alguns("MPBLTFSDNV".Where(x => !op.Contains(x.ToString())), 2)) if (op.Count < 3) op.Add(x.ToString());
                op = op.Take(3).ToList();
                questoes.Add(new Questao { grupo = 1, audio = l.audioSom, texto = l.som, opcoes = op, certa = l.letra });
            }
            var m = Alfabeto.Get(Sorteio.Um(new[] { 'M', 'P', 'B' }));
            if (m != null && m.TemFamilia)
            {
                int i = Sorteio.Entre(0, m.familia.Length);
                string s = m.familia[i];
                var op = new List<string> { s.ToUpperInvariant() };
                foreach (var outra in new[] { "M", "P", "B", "D", "T" }.Where(x => x != m.letra).Take(2)) op.Add((outra + s.Substring(1)).ToUpperInvariant());
                questoes.Add(new Questao { grupo = 2, audio = m.audioFamilia[i], texto = s, opcoes = op, certa = s.ToUpperInvariant() });
            }
            var curtas = Banco.Palavras.Where(p => p.Quantas == 2 && p.texto.Length == 4 && Banco.Imagem(p) != null).ToList();
            if (curtas.Count >= 3)
            {
                var p = Sorteio.Um(curtas);
                var figs = new List<Palavra> { p };
                figs.AddRange(Sorteio.Alguns(curtas.Where(x => x != p && x.imagem != p.imagem), 2));
                Sorteio.Embaralhar(figs);
                questoes.Add(new Questao { grupo = 3, audio = null, texto = p.texto, palavra = p, figuras = figs });
            }
            foreach (var q in questoes) if (q.opcoes != null) Sorteio.Embaralhar(q.opcoes);
        }

        protected override int CalcularEstrelas() => 3;

        protected override IEnumerator Rodada(int indice)
        {
            var q = questoes[indice];
            atual = q;
            resposta = null;
            if (q.grupo == 3)
            {
                var placa = Pele.Painel(area, "Placa", new Vector2(560, 220), false);
                placa.rectTransform.Posicionar(new Vector2(0.5f, 0.78f), placa.rectTransform.sizeDelta);
                UIKit.Texto(placa.transform, q.palavra.texto.ToUpperInvariant(), 130, Cores.Contorno);
                var xs = PosicoesEmLinha(new float[] { 320, 320, 320 }, 60);
                for (int i = 0; i < q.figuras.Count; i++)
                {
                    var p = q.figuras[i];
                    var img = Figura(p, area, new Vector2(0.5f, 0.5f), 320, new Vector2(xs[i], -170));
                    img.gameObject.AddComponent<Toque>().acao = () => resposta ??= p.id;
                    Anim.Pop(img.transform, 0.3f, i * 0.08f);
                }
                while (resposta == null) yield return null;
                if (resposta == q.palavra.id) acertos[3]++;
            }
            else
            {
                float tam = 240;
                var xs = PosicoesEmLinha(q.opcoes.Select(o => AtividadeBase.LarguraTile(o, tam)).ToList(), 70);
                for (int i = 0; i < q.opcoes.Count; i++)
                {
                    var o = q.opcoes[i];
                    var t = AtividadeBase.Tile(area, o, i, tam);
                    t.Posicionar(new Vector2(0.5f, 0.5f), t.sizeDelta, new Vector2(xs[i], 0));
                    t.gameObject.AddComponent<Toque>().acao = () => resposta ??= o;
                    Anim.Pop(t, 0.3f, i * 0.08f);
                }
                var ouvir = UIKit.Botao(area, "Ouvir", new Vector2(170, 170), Cores.Azul, () => Som.I.Falar(q.audio, q.texto), null, Pele.IcSom, Formas.Circulo);
                ((RectTransform)ouvir.transform).Posicionar(new Vector2(0.5f, 0.85f), new Vector2(170, 170));
                yield return Som.I.FalarEEsperar(q.audio, q.texto);
                while (resposta == null) yield return null;
                if (resposta == q.certa) acertos[q.grupo]++;
            }
            Som.I.Efeito("encaixe", 0f);
            Pipoca.Comemorar();
            yield return new WaitForSecondsRealtime(0.4f);
        }

        public override void RepetirAudio()
        {
            if (atual != null && atual.audio != null) Som.I.Falar(atual.audio, atual.texto);
        }

        /// <summary>Grava o nível estimado e libera o que a criança já domina.</summary>
        public string Aplicar()
        {
            var c = Perfis.Atual;
            bool vogais = acertos[0] >= 3;
            bool consoantes = acertos[1] >= 2;
            bool silaba = acertos[2] >= 1;
            bool palavra = acertos[3] >= 1;
            string nivel = !vogais ? "Pré-silábico"
                : !consoantes ? "Silábico"
                : !(silaba && palavra) ? "Silábico-alfabético"
                : "Alfabético";
            c.sondagem = nivel;

            if (vogais)
            {
                foreach (var l in Alfabeto.Letras.Where(x => x.vogal))
                {
                    var e = Dominio.Estado(l);
                    e.liberada = e.amiga = true;
                    e.estrelas[(int)Atividade.Conhecer] = Mathf.Max(e.estrelas[(int)Atividade.Conhecer], 1);
                    Dominio.Hab(Dominio.Som(l)).p = 0.9f;
                    Dominio.Hab(Dominio.Forma(l)).p = 0.9f;
                }
            }
            if (vogais && consoantes)
                foreach (var l in Alfabeto.Letras.Where(x => x.regiao == "bosque" || x.regiao == "rio")) Dominio.Estado(l).liberada = true;
            if (vogais && consoantes && silaba && palavra)
                foreach (var l in Alfabeto.Letras) Dominio.Estado(l).liberada = true;
            Perfis.Salvar();
            return nivel;
        }
    }
}
