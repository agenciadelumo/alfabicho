using System;
using System.Collections.Generic;
using System.Linq;

namespace JogoDasSilabas
{
    /// <summary>Quanta ajuda a rodada dá.</summary>
    public enum Ajuda
    {
        Nenhuma, // lê sozinha
        Voz,     // a Pipoca fala (ou o intérprete sinaliza)
        Modelo,  // a resposta aparece clarinha na vaga e a criança põe a peça igual; não conta no motor
    }

    /// <summary>Os degraus do Ditado.</summary>
    public enum Degrau { Letra, Silaba, Palavra }

    /// <summary>Uma rodada já decidida. A brincadeira só desenha.</summary>
    public class RodadaPlano
    {
        public char letra;               // a letra que a rodada trabalha (a do dia, uma letra fraca ou de revisão)
        public bool revisao;             // não é da letra do dia
        public Palavra palavra;
        public Ajuda ajuda = Ajuda.Voz;
        public bool conta = true;        // a resposta entra no motor
        public int item = -1;            // sílaba pedida, posição da letra no Ditado ou índice na família do Junta-junta
        public Degrau degrau;
        public bool pedeConsoante;       // Junta-junta: a vogal vem pronta e a criança põe a consoante
        public bool[] prontas;           // por sílaba (ou por letra, no Ditado da palavra): já vem no lugar
        public string certa;             // o texto da peça certa
        public List<string> erradas = new List<string>();               // letras ou sílabas
        public List<Palavra> palavrasErradas = new List<Palavra>();     // figuras ou palavras escritas
    }

    /// <summary>A Roleta também precisa das sílabas da roda.</summary>
    public class PlanoRoleta
    {
        public List<RodadaPlano> rodadas = new List<RodadaPlano>();
        public List<string> fatias = new List<string>();
    }

    /// <summary>
    /// Decide as rodadas de cada brincadeira pela <see cref="Regra"/>: qual palavra, o que se pede, quanta ajuda,
    /// o que já vem no lugar e quais são as opções erradas. Nenhuma brincadeira escolhe palavra sozinha.
    ///  • 4 de 5 rodadas têm a letra do dia (3 de 4 na Leitura); o resto é revisão do que ela já viu.
    ///  • Opção errada: começa bem diferente; com 3 opções entra a da mesma inicial; com 4, a parecida.
    ///  • Nunca entra como errada uma opção que soa igual à certa em alguma região.
    /// Sem nada do Unity: entra no teste automático (Tools/testes).
    /// </summary>
    public sealed class Plano
    {
        const int MaxLetrasNoDitado = 6;

        readonly Conteudo dados;
        readonly IEstado e;
        readonly Random rng;
        readonly char dia;
        readonly LetraDados letra;
        public readonly Regra Regra;

        public Plano(Conteudo dados, IEstado estado, char dia, Random rng)
        {
            this.dados = dados;
            e = estado;
            this.dia = dia;
            this.rng = rng;
            letra = dados.Letra(dia);
            Regra = new Regra(dados, estado, dia);
        }

        // ------------------------------------------------------------------ Caça-som

        /// <summary>
        /// 5 rodadas da letra do dia e mais 1 com uma letra que ficou fraca. H, K, W e Y: 4 rodadas,
        /// 2 no máximo com a letra (a pergunta é "qual começa com esta letra?") e o resto de revisão.
        /// </summary>
        public List<RodadaPlano> CacaSom()
        {
            var res = new List<RodadaPlano>();
            bool pelaLetra = letra.perguntaPelaLetra;
            var proprias = Proprias(dia);
            if (Regra.Livre) return Ciclo(proprias, 5).Select(p => RodadaSom(dia, p)).ToList(); // jeito de antes: só a letra do dia
            int total = pelaLetra ? 4 : 5;
            int daLetra = pelaLetra ? Math.Min(2, proprias.Count) : Math.Min(total, proprias.Count * 2);
            foreach (var p in Ciclo(proprias, daLetra)) res.Add(RodadaSom(dia, p));
            var revisao = Fracas().Where(c => !Regra.SoForma(c)).ToList();
            foreach (var c in revisao.Take(total - res.Count).ToList()) AdicionarSom(res, c);
            // ainda não viu outras letras: repete as figuras da própria letra
            foreach (var p in Ciclo(proprias, Math.Max(0, (pelaLetra ? 3 : total) - res.Count), res.Count > 0 ? res[res.Count - 1].palavra : null))
                res.Add(RodadaSom(dia, p));
            if (!pelaLetra)
            {
                char fraca = Regra.LetraFraca(c => !Regra.SoForma(c) && res.All(r => r.letra != c)
                    && e.P((Regra.PelaForma(c) ? "forma:" : "som:") + c) < Motor.Firme); // só a que esta brincadeira pode firmar
                if (fraca != '\0') AdicionarSom(res, fraca);
            }
            return res;
        }

        void AdicionarSom(List<RodadaPlano> res, char c)
        {
            var ps = Proprias(c);
            if (ps.Count > 0) res.Add(RodadaSom(c, ps[0]));
        }

        RodadaPlano RodadaSom(char c, Palavra p)
        {
            e.Usar(p.id);
            return new RodadaPlano
            {
                letra = c, revisao = c != dia, palavra = p, certa = c.ToString(),
                palavrasErradas = FigurasErradas(c, p, e.Opcoes(Regra.PelaForma(c) ? Motor.Forma : Motor.Som) - 1),
            };
        }

        /// <summary>
        /// Palavras que começam com a letra no som mais comum dela (GIRAFA não serve para o G, CHAVE não serve para o C),
        /// as de figura clara primeiro. As de figura ambígua só entram se houver menos de duas claras.
        /// </summary>
        List<Palavra> Proprias(char c)
        {
            var todas = PorPreferencia(dados.Palavras.Where(p => p.Inicial == c && !p.Especial(0))).ToList();
            var claras = todas.Where(p => !p.ambigua).ToList();
            return claras.Count >= 2 ? claras : claras.Concat(todas.Where(p => p.ambigua)).ToList();
        }

        /// <summary>Figuras que não começam com a letra nem com o mesmo som (em nenhuma região).</summary>
        List<Palavra> FigurasErradas(char c, Palavra alvo, int quantas)
        {
            var dadosLetra = dados.Letra(c);
            var sons = Texto.SonsIniciais(alvo);
            bool Serve(Palavra p) => p != alvo && p.Inicial != c && !p.ambigua && p.imagem != alvo.imagem && !Texto.SonsIniciais(p).Overlaps(sons);
            bool Parecida(Palavra p) => dadosLetra.parecidasSom.IndexOf(p.Inicial) >= 0 || e.Trocas(c, p.Inicial) > 0;
            var servem = Embaralhar(dados.Palavras.Where(Serve)).ToList();
            var diferentes = servem.Where(p => !Parecida(p) && !(dadosLetra.vogal && Texto.Vogal(p.Inicial)))
                .OrderBy(p => p.grupo <= 2 ? 0 : 1).ToList();
            var res = new List<Palavra>();
            if (quantas >= Ajuste.Maximo - 1)
                Juntar(res, servem.Where(Parecida).OrderByDescending(p => e.Trocas(c, p.Inicial)), 1, p => p.Inicial);
            Juntar(res, diferentes, quantas, p => p.Inicial);
            Juntar(res, servem.Where(p => !Parecida(p)), quantas, p => p.Inicial);
            // quem troca quase tudo não pode ficar sem opção: entram as que ela troca, menos as parecidas
            Juntar(res, servem.Where(p => dadosLetra.parecidasSom.IndexOf(p.Inicial) < 0).OrderBy(p => e.Trocas(c, p.Inicial)), quantas, p => p.Inicial);
            return Embaralhar(res).ToList();
        }

        // ------------------------------------------------------------------ Estoura-letra

        /// <summary>3 rodadas da letra do dia e mais 1 com uma letra que ficou fraca. As erradas mudam a cada rodada.</summary>
        public List<RodadaPlano> Estoura()
        {
            var letras = new List<char> { dia, dia, dia };
            char fraca = Regra.LetraFraca(c => e.P("forma:" + c) < Motor.Firme); // a fraca só no som ou na mão não melhora aqui
            if (fraca != '\0') letras.Add(fraca);
            return letras.Select(c =>
            {
                // I maiúsculo e l minúsculo são iguais: nunca no mesmo céu, nem os dois como errados
                char fora = c == 'I' ? 'L' : c == 'L' ? 'I' : "IL"[rng.Next(2)];
                return new RodadaPlano
                {
                    letra = c, revisao = c != dia, certa = c.ToString(),
                    erradas = LetrasErradas(c, Math.Max(2, e.Opcoes(Motor.Forma) - 1), dados.Letra(c).parecidasForma,
                        e.Opcoes(Motor.Forma) >= Ajuste.Maximo, x => x == fora),
                };
            }).ToList();
        }

        /// <summary>
        /// Letras erradas: primeiro as já apresentadas e bem diferentes. As parecidas e as que a criança troca
        /// só entram (uma) quando ela já vai bem. <paramref name="proibida"/>: nunca entra.
        /// </summary>
        List<string> LetrasErradas(char c, int quantas, string parecidas, bool comParecida, Func<char, bool> proibida = null, bool soApresentadas = false)
        {
            bool Parecida(char x) => parecidas.IndexOf(x) >= 0 || e.Trocas(c, x) > 0;
            var servem = Embaralhar(dados.Letras.Select(l => l.letra)
                .Where(x => x != c && (proibida == null || !proibida(x)) && (!soApresentadas || Regra.Apresentada(x)))).ToList();
            var res = new List<char>();
            if (comParecida)
                Juntar(res, servem.Where(Parecida).OrderByDescending(x => Regra.Apresentada(x) ? 1 : 0).ThenByDescending(x => e.Trocas(c, x)), 1, x => x);
            Juntar(res, servem.Where(x => !Parecida(x) && Regra.Apresentada(x)), quantas, x => x);
            Juntar(res, servem.Where(x => !Parecida(x)), quantas, x => x);
            // quem troca quase tudo não pode ficar sem opção: entram as que ela troca, menos as parecidas
            Juntar(res, servem.Where(x => parecidas.IndexOf(x) < 0).OrderBy(x => e.Trocas(c, x)), quantas, x => x);
            return Embaralhar(res).Select(x => x.ToString()).ToList();
        }

        // ------------------------------------------------------------------ Junta-junta

        /// <summary>
        /// Até 4 rodadas. Pede a vogal quando ela já foi apresentada; senão a vogal vem pronta e a criança põe a letra.
        /// Uma das rodadas pede a consoante, quando já há outra para comparar. O H não tem som: revisa outras sílabas.
        /// </summary>
        public List<RodadaPlano> Junta()
        {
            var res = new List<RodadaPlano>();
            var falta = new List<RodadaPlano>();
            const int total = 4;
            // jeito de antes: só a família da letra, e quem falta é sempre a vogal
            if (Regra.Livre)
                return Embaralhar(Enumerable.Range(0, letra.familia.Length)).Take(total).Select(i => PedirVogal(letra, i)).ToList();
            if (!letra.perguntaPelaLetra)
                foreach (int i in Embaralhar(Enumerable.Range(0, letra.familia.Length)))
                    (PodePedirVogal(letra, i) ? res : falta).Add(PodePedirVogal(letra, i) ? PedirVogal(letra, i) : PedirConsoante(letra, i));
            if (res.Count > total) res = res.Take(total).ToList();
            res.AddRange(falta.Take(total - res.Count));

            // uma rodada pede a consoante (só quando a outra consoante já foi apresentada)
            if (!letra.vogal && res.Count > 1 && !res.Any(r => r.pedeConsoante))
            {
                int k = res.Count - 1;
                var troca = PedirConsoante(letra, res[k].item);
                if (troca.conta) res[k] = troca;
            }

            // vogal do dia e H: completa com sílabas de consoantes que ela já viu
            if (letra.vogal || letra.perguntaPelaLetra)
            {
                var rev = new List<(LetraDados l, int i)>();
                foreach (var l in Embaralhar(dados.Letras.Where(l => !l.vogal && !l.perguntaPelaLetra && l.letra != dia && Regra.Apresentada(l.letra))))
                {
                    var is_ = Enumerable.Range(0, l.familia.Length).Where(i => PodePedirVogal(l, i)
                        && (!letra.vogal || Texto.Simples(l.Resto(i)[0]) == dia)).ToList();
                    if (is_.Count > 0) rev.Add((l, is_[rng.Next(is_.Count)]));
                }
                foreach (var (l, i) in rev.Take(total - res.Count)) res.Add(PedirVogal(l, i));
            }
            // H antes de qualquer consoante: encontros das vogais já vistas; em último caso, a própria família com modelo
            if (res.Count < 2 && !letra.vogal)
                foreach (var l in Embaralhar(dados.Letras.Where(l => l.vogal && Regra.Apresentada(l.letra))))
                    for (int i = 0; i < l.familia.Length && res.Count < total; i++)
                        if (PodePedirVogal(l, i)) res.Add(PedirVogal(l, i));
            if (res.Count < 2)
                foreach (int i in Embaralhar(Enumerable.Range(0, letra.familia.Length)))
                    if (res.Count < 3) res.Add(PedirConsoante(letra, i, true));
            return Embaralhar(res).ToList();
        }

        bool PodePedirVogal(LetraDados l, int i) =>
            Regra.Apresentada(Texto.Simples(l.Resto(i)[0])) && VogaisErradas(l, i, 1).Count > 0;

        List<string> VogaisErradas(LetraDados l, int i, int quantas)
        {
            char certa = Texto.Simples(l.Resto(i)[0]);
            // no Q só existem QUA, QUE e QUI
            var possiveis = l.letra == 'Q' ? Enumerable.Range(0, l.familia.Length).Select(k => Texto.Simples(l.Resto(k)[0])) : "AEIOU";
            var servem = Embaralhar(possiveis.Where(v => v != certa && v != l.letra && Regra.Apresentada(v))).ToList();
            bool Vizinha(char v) => ("EI".IndexOf(v) >= 0 && "EI".IndexOf(certa) >= 0) || ("OU".IndexOf(v) >= 0 && "OU".IndexOf(certa) >= 0);
            return servem.OrderBy(v => Vizinha(v) ? 1 : 0).Take(quantas).Select(v => v.ToString()).ToList();
        }

        RodadaPlano PedirVogal(LetraDados l, int i) => new RodadaPlano
        {
            letra = l.letra, revisao = l.letra != dia, item = i, certa = l.Resto(i).ToUpperInvariant(),
            erradas = VogaisErradas(l, i, e.Opcoes(Motor.Silaba)),
        };

        RodadaPlano PedirConsoante(LetraDados l, int i, bool modelo = false)
        {
            string silaba = l.familia[i];
            string resto = l.Resto(i);
            bool Igual(char x)
            {
                if (Regra.SoForma(x)) return true; // H, K, W e Y não entram em pergunta de som
                if ("CKQ".IndexOf(x) >= 0 && "CKQ".IndexOf(l.letra) >= 0) return true;
                return Texto.SoamIguais(dados.Letra(x).peca + resto, silaba);
            }
            int opcoes = e.Opcoes(Regra.PelaForma(l.letra) ? Motor.Forma : Motor.Som);
            bool quatro = opcoes >= Ajuste.Maximo;
            var erradas = LetrasErradas(l.letra, opcoes - 1, l.parecidasSom, quatro, x => Igual(x) || (!l.vogal && Texto.Vogal(x)), true);
            bool conta = erradas.Count > 0 && !modelo && !l.vogal;
            // ainda não viu outra consoante: uma peça qualquer, bem diferente, e a resposta não conta
            if (erradas.Count == 0) erradas = LetrasErradas(l.letra, 1, l.parecidasSom, false, x => Igual(x) || Texto.Vogal(x));
            return new RodadaPlano
            {
                letra = l.letra, revisao = l.letra != dia, item = i, pedeConsoante = true, conta = conta,
                ajuda = conta ? Ajuda.Voz : Ajuda.Modelo,
                certa = l.peca.ToUpperInvariant(),
                erradas = erradas.Select(x => dados.Letra(x[0]).peca.ToUpperInvariant()).ToList(),
            };
        }

        // ------------------------------------------------------------------ Leitura mágica

        /// <summary>
        /// 4 rodadas: 1) ouve e acha uma palavra que começa com a letra; 2 e 3) palavras com a letra, sem ajuda se
        /// estiverem prontas; 4) revisão, sem ajuda se houver palavra pronta.
        /// </summary>
        public List<RodadaPlano> Leitura()
        {
            const int total = 4;
            var res = new List<RodadaPlano>();
            var usadas = new HashSet<Palavra>();
            if (Regra.Livre)
            {
                // jeito de antes: lê 4 palavras, de preferência só com letras que ela já viu; se faltar, as que começam com a
                // letra, repetindo quando são poucas (o Y só tem YAK)
                foreach (var p in Ciclo(PorPreferencia(dados.Palavras.Where(p => p.Inicial == dia || Regra.Pronta(p)))
                             .OrderBy(p => Regra.Pronta(p) ? (p.Tem(dia) ? 0 : 1) : 2).Take(total).ToList(), total))
                {
                    e.Usar(p.id);
                    res.Add(new RodadaPlano { letra = dia, palavra = p, ajuda = Ajuda.Nenhuma, palavrasErradas = PalavrasErradas(p, dia, e.Opcoes(Motor.Palavra) - 1) });
                }
                return Embaralhar(res).ToList();
            }
            // letra visitante: no máximo 2 palavras dela
            int comLetra = letra.visitante ? 2 : 3;
            var com = PorPreferencia(dados.Palavras.Where(p => TemNoSomComum(p, dia))).ToList();
            var prontas = PorPreferencia(dados.Palavras.Where(Regra.Pronta)).ToList();

            void Por(Palavra p, bool comVoz)
            {
                usadas.Add(p);
                e.Usar(p.id);
                bool lê = !comVoz && Regra.Pronta(p);
                res.Add(new RodadaPlano
                {
                    letra = p.Tem(dia) ? dia : p.Inicial, revisao = !p.Tem(dia), palavra = p,
                    ajuda = lê ? Ajuda.Nenhuma : Ajuda.Voz,
                    palavrasErradas = PalavrasErradas(p, p.Tem(dia) ? dia : p.Inicial, e.Opcoes(Motor.Palavra) - 1),
                });
            }

            // a 1ª guarda para a leitura sozinha as palavras que já estão prontas
            var primeira = com.Where(p => p.Inicial == dia).OrderBy(p => Regra.Pronta(p) ? 1 : 0).FirstOrDefault() ?? com.FirstOrDefault();
            if (primeira != null) Por(primeira, true);
            while (res.Count < comLetra)
            {
                var p = com.Where(x => !usadas.Contains(x)).OrderBy(x => Regra.Pronta(x) ? 0 : 1).FirstOrDefault();
                if (p == null) break;
                Por(p, false);
            }
            while (res.Count < total)
            {
                var p = prontas.FirstOrDefault(x => !usadas.Contains(x) && !x.Tem(dia)) ?? prontas.FirstOrDefault(x => !usadas.Contains(x))
                    ?? com.FirstOrDefault(x => !usadas.Contains(x) && !letra.visitante)
                    ?? PorPreferencia(dados.Palavras.Where(x => !usadas.Contains(x) && e.Vista(x.Inicial) && !x.Especial(0))).FirstOrDefault()
                    ?? PorPreferencia(dados.Palavras.Where(x => !usadas.Contains(x))).First();
                Por(p, false);
            }
            return res;
        }

        /// <summary>A letra aparece na palavra com o som mais comum dela (fora das sílabas da volta 3).</summary>
        static bool TemNoSomComum(Palavra p, char c)
        {
            for (int i = 0; i < p.Quantas; i++)
                if (!p.Especial(i) && Array.IndexOf(p.LetrasDaSilaba(i), c) >= 0) return true;
            return false;
        }

        /// <summary>
        /// Outras palavras (figuras ou escritas): com 2 opções, uma sem a letra; com 3, entra uma com a mesma inicial
        /// e outra sílaba; com 4, entra uma parecida, do mesmo tamanho.
        /// </summary>
        public List<Palavra> PalavrasErradas(Palavra alvo, char foco, int quantas)
        {
            var servem = Embaralhar(dados.Palavras.Where(p => p != alvo && p.texto != alvo.texto && p.imagem != alvo.imagem && !p.ambigua)).ToList();
            var faceis = servem.Where(p => !p.Tem(foco) && p.Inicial != alvo.Inicial && !Texto.SonsIniciais(p).Overlaps(Texto.SonsIniciais(alvo)))
                .OrderBy(p => p.grupo <= 2 ? 0 : 1).ToList();
            var res = new List<Palavra>();
            Juntar(res, faceis, 1, p => p);
            if (quantas >= 2)
                Juntar(res, servem.Where(p => p.Inicial == alvo.Inicial && !Texto.SoamIguais(p.silabas[0], alvo.silabas[0])), 2, p => p);
            if (quantas >= 3)
                Juntar(res, servem.Where(p => p.Inicial == alvo.Inicial || Parecenca(p, alvo) >= 2).OrderByDescending(p => Parecenca(p, alvo) + rng.NextDouble()), 3, p => p);
            Juntar(res, faceis, quantas, p => p);
            return Embaralhar(res).ToList();
        }

        /// <summary>Letras iguais na mesma posição, com um ponto a mais se têm o mesmo tamanho (GATO e PATO).</summary>
        static int Parecenca(Palavra a, Palavra b)
        {
            int n = a.texto.Length == b.texto.Length ? 1 : 0;
            for (int i = 0; i < Math.Min(a.texto.Length, b.texto.Length); i++) if (a.texto[i] == b.texto[i]) n++;
            return n;
        }

        // ------------------------------------------------------------------ Ditado

        /// <summary>
        /// 3 rodadas em degraus: a letra que falta, a sílaba que falta e a palavra inteira (se já estiver pronta).
        /// Quando a criança volta a uma letra amiga, a vaga da letra passa para o meio da palavra.
        /// </summary>
        public List<RodadaPlano> Ditado()
        {
            var res = new List<RodadaPlano>();
            var usadas = new HashSet<Palavra>();
            void Por(RodadaPlano r)
            {
                if (r == null) return;
                usadas.Add(r.palavra);
                e.Usar(r.palavra.id);
                res.Add(r);
            }
            if (Regra.Livre)
            {
                // jeito de antes: monta 3 palavras inteiras de até 6 letras
                foreach (var p in PorPreferencia(dados.Palavras.Where(p => p.Tem(dia) && p.texto.Length <= MaxLetrasNoDitado))
                             .OrderBy(p => Regra.Pronta(p) ? 0 : p.Inicial == dia ? 1 : 2).Take(3)) Por(MontarPalavra(p));
                while (res.Count > 0 && res.Count < 3) Por(MontarPalavra(res[res.Count - 1].palavra)); // W e Y têm poucas: repete
                return res;
            }
            Por(DitadoLetra(usadas));
            Por(DitadoSilaba(usadas, true) ?? DitadoLetra(usadas) ?? DitadoSilaba(usadas, false));
            Por(DitadoPalavra(usadas, true) ?? DitadoSilaba(usadas, true) ?? DitadoPalavra(usadas, false)
                ?? DitadoSilaba(usadas, false) ?? DitadoLetra(usadas));
            // letra com uma palavra só, sem nada mais visto: repete a letra
            while (res.Count < 3)
            {
                var r = DitadoLetra(new HashSet<Palavra>());
                if (r == null) break;
                res.Add(r);
            }
            return res;
        }

        RodadaPlano DitadoLetra(HashSet<Palavra> usadas)
        {
            bool volta = e.JaDitou(dia);
            Palavra melhor = null;
            int pos = -1, nota = int.MaxValue;
            foreach (var p in PorPreferencia(dados.Palavras.Where(p => !usadas.Contains(p) && p.Tem(dia))))
            {
                int i = 0;
                for (int s = 0; s < p.Quantas; s++)
                    foreach (var ch in p.silabas[s])
                    {
                        int k = i++;
                        if (p.Especial(s) || Texto.Simples(ch) != dia || Texto.TemAcento(ch)) continue;
                        bool inicio = k == 0, fim = k == p.texto.Length - 1;
                        int n = inicio ? (volta || dia == 'E' ? 2 : 0) : fim ? (dia == 'E' || dia == 'O' ? 4 : 2) : (volta || dia == 'E' ? 0 : 1);
                        if (p.texto.Length > MaxLetrasNoDitado) n += 3; // palavra curta primeiro
                        if (n < nota) { nota = n; melhor = p; pos = k; }
                    }
            }
            if (melhor == null) return null;
            int silaba = SilabaDaPosicao(melhor, pos, out int naSilaba);
            string texto = melhor.silabas[silaba];
            bool Igual(char x) => Texto.TrocaSoaIgual(texto, naSilaba, x) || ("CKQ".IndexOf(x) >= 0 && "CKQ".IndexOf(dia) >= 0)
                                  || ("UVW".IndexOf(x) >= 0 && dia == 'W') || (x == 'W' && "UV".IndexOf(dia) >= 0) || (x == 'Y' && dia == 'I') || (x == 'I' && dia == 'Y');
            int opcoes = e.Opcoes(Motor.Escrita);
            var erradas = LetrasErradas(dia, opcoes - 1, letra.parecidasSom, opcoes >= Ajuste.Maximo, Igual, true);
            if (erradas.Count == 0) erradas = LetrasErradas(dia, 1, letra.parecidasSom, false, Igual);
            return new RodadaPlano
            {
                letra = dia, palavra = melhor, degrau = Degrau.Letra, item = pos,
                certa = melhor.texto.Substring(pos, 1).ToUpperInvariant(), erradas = erradas,
            };
        }

        RodadaPlano DitadoSilaba(HashSet<Palavra> usadas, bool comALetra)
        {
            if (comALetra && letra.perguntaPelaLetra) return null; // H, K, W e Y: a sílaba é de revisão
            foreach (var p in PorPreferencia(dados.Palavras.Where(p => !usadas.Contains(p) && p.Quantas >= 2)).OrderBy(p => p.texto.Length > 7 ? 1 : 0))
            {
                int i = SilabaPedida(p, comALetra);
                if (i < 0 || Repete(p, i)) continue;
                var erradas = SilabasErradas(p, i, e.Opcoes(Motor.Escrita) - 1, ultimo: e.Opcoes(Motor.Escrita) >= Ajuste.Maximo);
                if (erradas.Count == 0) continue;
                return new RodadaPlano
                {
                    letra = comALetra ? dia : p.LetrasDaSilaba(i)[0], revisao = !comALetra, palavra = p, degrau = Degrau.Silaba, item = i,
                    certa = p.silabas[i], erradas = erradas,
                };
            }
            return null;
        }

        RodadaPlano DitadoPalavra(HashSet<Palavra> usadas, bool comALetra)
        {
            var p = PorPreferencia(dados.Palavras.Where(x => !usadas.Contains(x) && x.Tem(dia) == comALetra
                && x.texto.Length <= MaxLetrasNoDitado && Regra.Pronta(x))).FirstOrDefault();
            return p == null ? null : MontarPalavra(p);
        }

        RodadaPlano MontarPalavra(Palavra p)
        {
            int opcoes = e.Opcoes(Motor.Escrita);
            char primeira = p.Inicial;
            return new RodadaPlano
            {
                letra = p.Tem(dia) ? dia : primeira, revisao = !p.Tem(dia), palavra = p, degrau = Degrau.Palavra, ajuda = Ajuda.Nenhuma,
                certa = p.texto.ToUpperInvariant(),
                // o acento vem posto enquanto o grupo 3 não abre
                prontas = p.texto.Select(ch => Texto.TemAcento(ch) && !e.Grupos23).ToArray(),
                // peça sobrando: nunca uma letra da palavra, nem com o mesmo som de uma delas
                erradas = LetrasErradas(primeira, opcoes - 1, dados.Letra(primeira).parecidasSom, opcoes >= Ajuste.Maximo,
                    x => p.Tem(x) || SoaComoAlgumaLetra(p, x), true),
            };
        }

        static bool SoaComoAlgumaLetra(Palavra p, char x)
        {
            for (int s = 0; s < p.Quantas; s++)
                for (int k = 0; k < p.silabas[s].Length; k++)
                    if (Texto.TrocaSoaIgual(p.silabas[s], k, x)) return true;
            return "KQ".IndexOf(x) >= 0 && p.Tem('C') || x == 'C' && (p.Tem('K') || p.Tem('Q'));
        }

        /// <summary>Em que sílaba cai a posição da letra, e a posição dentro dela.</summary>
        public static int SilabaDaPosicao(Palavra p, int posicao, out int naSilaba)
        {
            naSilaba = posicao;
            for (int s = 0; s < p.Quantas; s++)
            {
                if (naSilaba < p.silabas[s].Length) return s;
                naSilaba -= p.silabas[s].Length;
            }
            naSilaba = 0;
            return p.Quantas - 1;
        }

        // ------------------------------------------------------------------ jogos de sílabas

        /// <summary>Complete a palavra: uma sílaba falta, e é uma que pode ser pedida.</summary>
        public List<RodadaPlano> Completar() => JogoDeSilabas(Modo.Completar);

        /// <summary>Monte a palavra: as sílabas que não podem ser pedidas já estão no lugar.</summary>
        public List<RodadaPlano> Montar() => JogoDeSilabas(Modo.Montar);

        /// <summary>Pega-sílaba: idem. "erradas" são as sílabas que saem dos buracos junto com as certas.</summary>
        public List<RodadaPlano> PegaSilaba() => JogoDeSilabas(Modo.PegaSilaba);

        List<RodadaPlano> JogoDeSilabas(Modo modo)
        {
            var res = new List<RodadaPlano>();
            foreach (var (p, i) in EscolherSilabas(false, modo == Modo.Completar, modo == Modo.PegaSilaba))
            {
                var r = NovaRodada(p, i);
                // as sílabas que a criança ainda não estudou já vêm no lugar (e as iguais andam juntas: CA-NE-CA)
                for (int k = 0; k < p.Quantas; k++) r.prontas[k] = !Regra.PodePedir(p, k);
                int faltam = r.prontas.Count(x => !x), opcoes = e.Opcoes(Motor.Silaba);
                int quantas = modo == Modo.Completar ? opcoes - 1
                    : modo == Modo.Montar ? (faltam <= 1 ? opcoes - 1 : opcoes - 2)
                    : opcoes; // Pega-sílaba: mais variedade nos buracos
                r.erradas = SilabasErradas(p, i, quantas, ultimo: opcoes >= Ajuste.Maximo);
                // sem nenhuma peça errada permitida, a criança põe a peça igual ao modelo
                if (r.erradas.Count == 0 && quantas > 0) res.Add(ComModelo(p, i));
                else res.Add(r);
            }
            if (res.Count < 2) foreach (var (p, i) in SilabasComModelo(false, res)) res.Add(ComModelo(p, i));
            return res;
        }

        RodadaPlano NovaRodada(Palavra p, int i)
        {
            bool daLetra = Array.IndexOf(p.LetrasDaSilaba(i), dia) >= 0;
            return new RodadaPlano
            {
                letra = daLetra ? dia : p.LetrasDaSilaba(i)[0], revisao = !daLetra, palavra = p, item = i, certa = p.silabas[i],
                prontas = new bool[p.Quantas],
            };
        }

        /// <summary>Abertura das vogais pulada e nenhuma vogal vista: a sílaba aparece clarinha na vaga. Não conta no motor.</summary>
        RodadaPlano ComModelo(Palavra p, int i)
        {
            var r = NovaRodada(p, i);
            r.ajuda = Ajuda.Modelo;
            r.conta = false;
            for (int k = 0; k < p.Quantas; k++) r.prontas[k] = p.silabas[k] != p.silabas[i];
            r.erradas = SilabasErradas(p, i, 1, true);
            return r;
        }

        List<(Palavra p, int i)> SilabasComModelo(bool soPrimeira, List<RodadaPlano> feitas)
        {
            var lista = new List<(Palavra p, int i)>();
            bool Livre(Palavra p) => p.Quantas >= 2 && feitas.All(r => r.palavra != p);
            foreach (var p in PorPreferencia(dados.Palavras.Where(Livre)))
                for (int i = 0; i < (soPrimeira ? 1 : p.Quantas); i++)
                    if (!p.Especial(i) && Array.IndexOf(p.LetrasDaSilaba(i), dia) >= 0) { lista.Add((p, i)); break; }
            int falta = 3 - feitas.Count;
            if (lista.Count + feitas.Count < 2)
                lista.AddRange(PorPreferencia(dados.Palavras.Where(p => Livre(p) && p.grupo == 1 && lista.All(x => x.p != p))).Take(falta - lista.Count).Select(p => (p, 0)));
            foreach (var (p, _) in lista.Take(falta)) e.Usar(p.id);
            return lista.Take(falta).ToList();
        }

        /// <summary>
        /// 5 palavras com uma sílaba que pode ser pedida: 4 com a letra do dia e o resto de revisão.
        /// H, K, W e Y: 3 palavras (o H e o Y só de revisão). No jeito de antes, as da letra primeiro em todas.
        /// <paramref name="umBuraco"/>: as outras sílabas ficam escritas na tela. <paramref name="umaServe"/>: no jeito de
        /// antes, a Roleta e o Pega-sílaba aceitam palavra de uma sílaba (YAK é a única do Y).
        /// </summary>
        List<(Palavra p, int i)> EscolherSilabas(bool soPrimeira, bool umBuraco = false, bool umaServe = false)
        {
            int total = letra.perguntaPelaLetra && !Regra.Livre ? 3 : 5;
            int daLetra = Regra.Livre ? total : dia == 'H' || dia == 'Y' ? 0 : letra.visitante ? 1 : 4;
            var res = new List<(Palavra p, int i)>();
            var usadas = new HashSet<Palavra>();
            var sons = new HashSet<string>();
            int minimo = umaServe && Regra.Livre ? 1 : 2;
            var todas = PorPreferencia(dados.Palavras.Where(p => p.Quantas >= minimo)).ToList();

            void Colher(int ate, bool comALetra, bool repetirSom)
            {
                foreach (var p in todas)
                {
                    if (res.Count >= ate) return;
                    if (usadas.Contains(p)) continue;
                    int i = soPrimeira ? (Regra.PodePedir(p, 0) && Contem(p, 0, dia) == comALetra ? 0 : -1) : SilabaPedida(p, comALetra);
                    if (i < 0 || (umBuraco && Repete(p, i)) || (soPrimeira && p.ambigua && !repetirSom)) continue;
                    if (soPrimeira && !repetirSom && sons.Contains(Texto.Som(p.silabas[i]))) continue;
                    usadas.Add(p);
                    sons.Add(Texto.Som(p.silabas[i]));
                    res.Add((p, i));
                }
            }
            if (daLetra > 0) Colher(daLetra, true, false);
            Colher(total, false, false);
            if (Regra.Livre || (dia != 'H' && dia != 'Y')) Colher(total, true, false);
            if (soPrimeira) { Colher(total, true, true); Colher(total, false, true); }
            // pouca coisa vista: repete palavra (nunca duas vezes seguidas)
            int n = res.Count;
            for (int k = 0; n > 1 && res.Count < Math.Min(total, n * 2); k++) res.Add(res[k]);
            foreach (var (p, _) in res) e.Usar(p.id);
            return res;
        }

        static bool Contem(Palavra p, int silaba, char c) => Array.IndexOf(p.LetrasDaSilaba(silaba), c) >= 0;

        /// <summary>CA-NE-CA, BA-NA-NA: com a outra igual escrita na tela, a criança só copiaria.</summary>
        static bool Repete(Palavra p, int i) => p.silabas.Count(s => s == p.silabas[i]) > 1;

        /// <summary>A sílaba a pedir nesta palavra: com (ou sem) a letra do dia, de preferência sem repetir na palavra.</summary>
        int SilabaPedida(Palavra p, bool comALetra)
        {
            int melhor = -1, nota = int.MaxValue;
            for (int i = 0; i < p.Quantas; i++)
            {
                if (!Regra.PodePedir(p, i) || Contem(p, i, dia) != comALetra) continue;
                int n = (Repete(p, i) ? 4 : 0)     // BA-NA-NA: o NA à vista entregaria a resposta
                        + (p.silabas[i].Length > 2 ? 2 : p.silabas[i].Length < 2 ? 1 : 0);
                if (n < nota) { nota = n; melhor = i; }
            }
            return melhor;
        }

        /// <summary>Consoantes vizinhas no som: no último nível, a peça vizinha tem a mesma vogal da certa (BO contra PO).</summary>
        static readonly string[] Vizinhas = { "PB", "DB", "GC", "NM", "TD", "VF" };

        /// <summary>
        /// Peças erradas de sílaba, num lugar só. 2 opções: outra consoante e outra vogal. 3: entra a mesma consoante com
        /// outra vogal. 4 (<paramref name="ultimo"/> nível): entra a consoante vizinha com a mesma vogal. Só letras já
        /// apresentadas, e nunca uma sílaba que soe como a certa ou como outra da palavra.
        /// </summary>
        public List<string> SilabasErradas(Palavra p, int i, int quantas, bool modelo = false, bool ultimo = false)
        {
            if (quantas <= 0) return new List<string>();
            string certa = Texto.Normalizar(p.silabas[i]);
            bool Serve(string s) => (modelo || Regra.PodeMostrarComoErrada(s)) && !p.silabas.Any(x => Texto.SoamIguais(s, x));
            var servem = Embaralhar(dados.SilabasSimples.Where(Serve)).ToList();
            char c = certa[0], v = certa.FirstOrDefault(Texto.Vogal);
            bool Vizinha(string s) => s.Length == 2 && s[1] == v && Vizinhas.Any(par => par.IndexOf(char.ToUpperInvariant(s[0])) >= 0
                && par.IndexOf(char.ToUpperInvariant(c)) >= 0) && s[0] != c;
            bool MesmaConsoante(string s) => !Texto.Vogal(c) && s[0] == c;
            bool Parecida(string s) => s.Length == 2 && !Texto.Vogal(c)
                && (dados.Letra(char.ToUpperInvariant(c))?.parecidasSom ?? "").IndexOf(char.ToUpperInvariant(s[0])) >= 0;
            var res = new List<string>();
            void Mais(IEnumerable<string> fonte, int ate) => Juntar(res, fonte, Math.Min(ate, quantas), s => Texto.Som(s));
            if (quantas >= 3 && ultimo)
            {
                Mais(servem.Where(Vizinha), 1);
                Mais(servem.Where(MesmaConsoante), 3);
            }
            else if (quantas >= 2) Mais(servem.Where(MesmaConsoante), 1);
            var longe = servem.Where(s => s[0] != c && !Parecida(s)).ToList();
            Mais(longe.Where(s => s[s.Length - 1] != v && s.Length == Math.Min(2, certa.Length)), quantas);
            Mais(longe, quantas);
            Mais(servem.Where(MesmaConsoante), quantas);
            Mais(servem.Where(s => !Parecida(s)), quantas);
            return Embaralhar(res).ToList();
        }

        /// <summary>Roleta: palavras cuja primeira sílaba pode ser pedida, e de 4 a 6 sílabas na roda.</summary>
        public PlanoRoleta Roleta()
        {
            var plano = new PlanoRoleta();
            bool modelo = false;
            void Por(Palavra p, int i, bool comModelo)
            {
                var r = NovaRodada(p, i);
                if (comModelo) { r.ajuda = Ajuda.Modelo; r.conta = false; modelo = true; }
                // figura que começa com o mesmo som também estaria certa ("ca" e KARATÊ, "la" e LÁPIS, "so" e SORVETE)
                string som = Texto.Som(p.silabas[0]);
                var outras = Embaralhar(dados.Palavras.Where(x => x != p && !x.ambigua && !Texto.SoamIguais(x.silabas[0], p.silabas[0])
                    && !Texto.Som(x.silabas[0]).StartsWith(som, StringComparison.Ordinal)
                    && !som.StartsWith(Texto.Som(x.silabas[0]), StringComparison.Ordinal))).ToList();
                bool facil = e.Opcoes(Motor.Silaba) < Ajuste.Maximo;
                Juntar(r.palavrasErradas, outras.Where(x => !facil || x.Inicial != p.Inicial), 2, x => x.Inicial);
                Juntar(r.palavrasErradas, outras, 2, x => x);
                plano.rodadas.Add(r);
                if (!plano.fatias.Contains(p.silabas[i])) plano.fatias.Add(p.silabas[i]);
            }
            foreach (var (p, i) in EscolherSilabas(true, umaServe: true)) Por(p, i, false);
            if (plano.rodadas.Count < 2) foreach (var (p, i) in SilabasComModelo(true, plano.rodadas)) Por(p, i, true);
            foreach (var s in Embaralhar(dados.SilabasSimples.Where(x => modelo ? x.Length == 2 : Regra.PodeMostrarComoErrada(x))))
                if (plano.fatias.Count < 6 && plano.fatias.All(f => Texto.Som(f) != Texto.Som(s))) plano.fatias.Add(s);
            for (int k = 0; plano.fatias.Count < 4; k++) plano.fatias.Add(plano.fatias[k]);
            plano.fatias = Embaralhar(plano.fatias).ToList();
            return plano;
        }

        /// <summary>Memória: pares de figura e palavra com a letra do dia; se faltar, palavras de letras já vistas. Não conta no motor.</summary>
        public List<Palavra> Memoria(int pares)
        {
            var res = new List<Palavra>();
            // no fim da trilha as palavras ainda não usadas são as difíceis (UMBIGO, XAMPU): aqui vale repetir as que ela já lê
            var com = PorPreferencia(dados.Palavras.Where(p => p.Tem(dia))).OrderBy(p => TemNoSomComum(p, dia) ? 0 : 1)
                .ThenBy(p => Regra.Pronta(p) ? 0 : 1).ThenBy(p => p.grupo <= 2 ? 0 : 1).ToList();
            Juntar(res, com, pares, p => p.imagem);
            Juntar(res, PorPreferencia(dados.Palavras.Where(p => e.Vista(p.Inicial))), pares, p => p.imagem);
            Juntar(res, PorPreferencia(dados.Palavras), pares, p => p.imagem);
            foreach (var p in res) e.Usar(p.id);
            return res;
        }

        // ------------------------------------------------------------------ Libras

        /// <summary>Qual é o sinal?: palavras da letra que têm sinal, sem repetir duas seguidas.</summary>
        public List<RodadaPlano> Sinal(Func<Palavra, bool> temSinal)
        {
            var proprias = PorPreferencia(dados.Palavras.Where(p => p.Inicial == dia && temSinal(p))).ToList();
            if (proprias.Count == 0) proprias = PorPreferencia(dados.Palavras.Where(p => p.Tem(dia) && temSinal(p))).ToList();
            return Ciclo(proprias, 4).Select(p => new RodadaPlano
            {
                letra = dia, palavra = p, palavrasErradas = PalavrasErradas(p, dia, e.Opcoes(Motor.Sinal) - 1),
            }).ToList();
        }

        /// <summary>Mãos que falam: até 2 palavras para as mãos soletrarem, só com letras já apresentadas.</summary>
        public List<RodadaPlano> MaosSoletram(Func<Palavra, bool> temMaos)
        {
            return PorPreferencia(dados.Palavras.Where(p => (Regra.Livre ? p.Inicial == dia : p.Tem(dia)) && p.texto.Length <= 7 && temMaos(p) && p.Letras.All(Regra.Apresentada)))
                .Take(2).Select(p => new RodadaPlano
                {
                    letra = dia, palavra = p, palavrasErradas = PalavrasErradas(p, dia, e.Opcoes(Motor.Mao) - 1),
                }).ToList();
        }

        /// <summary>Mãos erradas: letras já apresentadas; as de mão parecida só com 4 opções.</summary>
        public List<string> MaosErradas(string parecidas, Func<char, bool> temMao)
        {
            int opcoes = e.Opcoes(Motor.Mao);
            return LetrasErradas(dia, opcoes - 1, parecidas, opcoes >= Ajuste.Maximo, x => !temMao(x));
        }

        // ------------------------------------------------------------------ utilidades

        /// <summary>Ordem de escolha: ainda não lida sem ajuda, menos usada nesta sessão, grupo menor, mais curta, sorteio.</summary>
        IEnumerable<Palavra> PorPreferencia(IEnumerable<Palavra> ps) =>
            ps.Select(p => (p, k: p.texto.Length + 3 * rng.NextDouble()))
                .OrderBy(x => e.LeuSozinha(x.p.id) ? 1 : 0).ThenBy(x => e.Usos(x.p.id)).ThenBy(x => x.p.grupo).ThenBy(x => x.k)
                .Select(x => x.p);

        /// <summary>Letras já apresentadas, fora a do dia, das mais fracas para as mais firmes.</summary>
        IEnumerable<char> Fracas() =>
            Embaralhar(dados.Letras.Select(l => l.letra).Where(c => c != dia && e.Vista(c)))
                .OrderBy(c => Regra.Firme(c) ? 1 : 0).ThenBy(c => Regra.Firme(c) ? 0f : Regra.Dominio(c));

        /// <summary>n palavras dando voltas na lista, sem repetir duas seguidas (a não ser que só haja uma).</summary>
        List<Palavra> Ciclo(List<Palavra> lista, int n, Palavra anterior = null)
        {
            var res = new List<Palavra>();
            if (lista.Count == 0) return res;
            while (res.Count < n)
            {
                var volta = res.Count == 0 && anterior == null ? lista.ToList() : Embaralhar(lista).ToList();
                var ultima = res.Count > 0 ? res[res.Count - 1] : anterior;
                if (volta.Count > 1 && volta[0] == ultima) (volta[0], volta[1]) = (volta[1], volta[0]);
                res.AddRange(volta.Take(n - res.Count));
            }
            return res;
        }

        List<T> Embaralhar<T>(IEnumerable<T> fonte)
        {
            var l = fonte.ToList();
            for (int i = l.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                (l[i], l[j]) = (l[j], l[i]);
            }
            return l;
        }

        /// <summary>Acrescenta itens até o total, sem repetir o item nem a chave.</summary>
        static void Juntar<T, K>(List<T> res, IEnumerable<T> fonte, int ate, Func<T, K> chave)
        {
            foreach (var x in fonte)
            {
                if (res.Count >= ate) return;
                if (!res.Contains(x) && !res.Any(y => EqualityComparer<K>.Default.Equals(chave(y), chave(x)))) res.Add(x);
            }
        }
    }
}
