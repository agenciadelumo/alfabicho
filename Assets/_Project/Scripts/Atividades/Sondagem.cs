using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace JogoDasSilabas
{
    /// <summary>
    /// Sondagem (opcional, ~2 min, aberta pelo adulto na tela "Já conhece"): as 5 vogais, 3 consoantes, 1 sílaba e 1 palavra.
    /// Sem "erro": qualquer resposta recebe um retorno neutro e segue.
    /// Não grava nada: no fim o adulto vê o que a criança reconheceu e decide se usa.
    /// </summary>
    public class Sondagem : ModoBase
    {
        protected override string FalaInstrucao => "sondagem";
        protected override int Rodadas => questoes.Count;

        class Questao
        {
            public int grupo;          // 0 vogal, 1 consoante, 2 sílaba, 3 palavra
            public Letra letra;        // a letra perguntada (vogal e consoante)
            public string audio, texto;
            public List<string> opcoes;
            public string certa;
            public Palavra palavra;
            public List<Palavra> figuras;
        }

        readonly List<Questao> questoes = new List<Questao>();
        readonly int[] acertos = new int[4];
        readonly List<Letra> certas = new List<Letra>();
        string resposta;
        Questao atual;

        public void Montar(Jogo jogo, RectTransform area, BarraProgresso barra, System.Action<int> aoTerminar)
        {
            CriarQuestoes();
            Comecar(jogo, area, barra, aoTerminar);
        }

        void CriarQuestoes()
        {
            foreach (var v in Sorteio.Alguns("AEIOU", 5))
            {
                var l = Alfabeto.Get(v);
                if (l == null) continue;
                var op = new List<string> { l.letra };
                op.AddRange(Sorteio.Alguns("AEIOU".Where(c => c != v).Select(c => c.ToString()), 2));
                questoes.Add(new Questao { grupo = 0, letra = l, audio = l.audioSom, texto = l.som, opcoes = op, certa = l.letra });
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
                questoes.Add(new Questao { grupo = 1, letra = l, audio = l.audioSom, texto = l.som, opcoes = op, certa = l.letra });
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
            var curtas = Banco.Palavras.Where(p => p.grupo == 1 && p.Quantas == 2 && p.texto.Length == 4 && Banco.Imagem(p) != null).ToList();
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
                var ouvir = UIKit.Botao(area, "Ouvir", new Vector2(170, 170), Cores.Azul, () => Som.I.Falar(q.audio, q.texto, false), null, Pele.IcSom, Formas.Circulo);
                ((RectTransform)ouvir.transform).Posicionar(new Vector2(0.5f, 0.85f), new Vector2(170, 170));
                // sem o intérprete: a mão e a legenda mostrariam a resposta
                yield return Som.I.FalarEEsperar(q.audio, q.texto, sinalizar: false);
                while (resposta == null) yield return null;
                if (resposta == q.certa)
                {
                    acertos[q.grupo]++;
                    if (q.letra != null) certas.Add(q.letra);
                }
            }
            Som.I.Efeito("encaixe", 0f);
            Pipoca.Comemorar();
            yield return new WaitForSecondsRealtime(0.4f);
        }

        public override void RepetirAudio()
        {
            if (atual != null && atual.audio != null) Som.I.Falar(atual.audio, atual.texto, false);
        }

        // ---------------- resultado, para o adulto

        /// <summary>As letras que a criança reconheceu (só o botão "Usar" marca estas como conhecidas).</summary>
        public List<Letra> Certas => certas;

        /// <summary>O que ela fez, em palavras: "Reconheceu 5 vogais e 2 de 3 consoantes. Reconheceu a sílaba. Leu a palavra."</summary>
        public string Resultado()
        {
            int Total(int grupo) => questoes.Count(q => q.grupo == grupo);
            string Quantas(int grupo, string nome) => acertos[grupo] == Total(grupo) ? $"{Total(grupo)} {nome}" : $"{acertos[grupo]} de {Total(grupo)} {nome}";
            string Fez(int grupo, string sim, string nao) => Total(grupo) == 0 ? "" : " " + (acertos[grupo] > 0 ? sim : nao);
            return $"Reconheceu {Quantas(0, "vogais")} e {Quantas(1, "consoantes")}." 
                + Fez(2, "Reconheceu a sílaba.", "Ainda não reconheceu a sílaba.") // ela ouviu e achou: não é leitura
                + Fez(3, "Leu a palavra.", "Ainda não leu a palavra.");
        }

        // ---------------- a criança da sondagem pode não ser a que está jogando

        bool emprestada, deOutra;
        Lingua? linguaAntes;
        bool? calmoAntes;

        /// <summary>
        /// A tela usa a língua e o Modo Calmo desta criança, pelo mesmo "experimentar" da criação de perfil, que não grava nada.
        /// Perfis.Atual não muda: escolher outra criança mexeria nos dias seguidos e no tempo de uso das duas.
        /// </summary>
        public void UsarCrianca(Crianca c)
        {
            linguaAntes = Libras.Previa;
            calmoAntes = global::JogoDasSilabas.Calmo.Previa;
            emprestada = true;
            deOutra = c != Perfis.AtualSeHouver;
            Libras.Experimentar(deOutra ? (Lingua?)c.lingua : null);
            global::JogoDasSilabas.Calmo.Experimentar(deOutra ? (bool?)c.calmo : null);
        }

        /// <summary>Volta a língua e o Modo Calmo de antes. Chamado ao sair; pode repetir sem efeito.</summary>
        public void DevolverCrianca()
        {
            if (!emprestada) return;
            emprestada = false;
            Libras.Previa = linguaAntes;
            global::JogoDasSilabas.Calmo.Previa = calmoAntes;
            if (Interprete.I != null) Interprete.I.Atualizar();
            global::JogoDasSilabas.Calmo.Avisar();
            if (deOutra) Perfis.RecomecarContagem(); // este tempo não é de uso da criança que está jogando
        }

        // qualquer saída desta tela devolve
        protected override void OnDestroy()
        {
            base.OnDestroy();
            DevolverCrianca();
        }
    }
}
