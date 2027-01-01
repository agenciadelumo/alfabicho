using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JogoDasSilabas.Testes
{
    /// <summary>
    /// A garantia da fase 1: uma criança de mentira percorre as 26 letras, e nenhuma rodada cobra o que ainda não foi
    /// ensinado. Ordens: A a Z, Z a A, cada letra como primeira e várias sorteadas. Acertos: 100%, 80%, 50% e só chute.
    /// Abertura das vogais feita e pulada. Ouvinte, surda e perfil convertido.
    /// </summary>
    public static class As26Letras
    {
        const string AZ = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        public static readonly ConcurrentDictionary<string, int> Falhas = new ConcurrentDictionary<string, int>();
        public static long Rodadas;

        class Conta { public int semAjuda, comVoz, modelo, daLetra, total; }

        static void Falha(string regra, string caso) =>
            Falhas.AddOrUpdate(regra + " | ex.: " + caso, 1, (_, n) => n + 1);

        // uma falha por regra e letra basta para o relatório
        static void Exigir(bool ok, string regra, Func<string> caso)
        {
            if (!ok) Falha(regra, caso());
        }

        public static void Percorrer(int sementes)
        {
            var ordens = new List<string> { AZ, new string(AZ.Reverse().ToArray()) };
            ordens.AddRange(AZ.Select(c => c + AZ.Replace(c.ToString(), "")));
            var r0 = new Random(7);
            for (int i = 0; i < sementes; i++) ordens.Add(new string(AZ.OrderBy(_ => r0.Next()).ToArray()));
            var casos = new List<(string ordem, double acerto, bool abertura, int tipo, int semente)>();
            int n = 0;
            for (int i = 0; i < ordens.Count; i++)
                foreach (var acerto in new[] { 1.0, 0.8, 0.5, -1 })
                    foreach (var abertura in new[] { true, false })
                        for (int tipo = 0; tipo < 4; tipo++) // 0 ouvinte, 1 surda com a regra, 2 perfil convertido, 3 surda no jeito de antes
                            if (i < 28 || (i + tipo + (abertura ? 1 : 0)) % 4 == 0) casos.Add((ordens[i], acerto, abertura, tipo, ++n));
            Parallel.ForEach(casos, c => Jogar(c.ordem, c.acerto, c.abertura, c.tipo, c.semente, null));
        }

        public static Dictionary<string, int[]> Tabela(double acerto, int criancas)
        {
            var tab = new ConcurrentDictionary<char, Conta>();
            Parallel.For(0, criancas, i => Jogar(AZ, acerto, true, 0, 1000 + i, tab));
            return tab.ToDictionary(x => x.Key.ToString(), x => new[] { x.Value.semAjuda, x.Value.comVoz, x.Value.modelo, x.Value.daLetra, x.Value.total });
        }

        /// <summary>Leituras sem ajuda por criança (em 104) e quantas crianças abriram os grupos 2 e 3.</summary>
        public static (double lidas, double abriu, double firmes) Simular(double acerto, int criancas, string ordem = AZ)
        {
            var tab = new ConcurrentDictionary<char, Conta>();
            int abriu = 0, firmes = 0;
            Parallel.For(0, criancas, i =>
            {
                var c = Jogar(ordem, acerto, true, 0, 5000 + i, tab);
                if (c.Grupos23) System.Threading.Interlocked.Increment(ref abriu);
                System.Threading.Interlocked.Add(ref firmes, AZ.Count(x => Firme(c, x, '\0')));
            });
            return (tab.Values.Sum(t => t.semAjuda) / (double)criancas, abriu / (double)criancas, firmes / (double)criancas);
        }

        // ------------------------------------------------------------ a noção do teste

        static bool Vista(CriancaSimulada c, char l, char dia) => l == dia || c.vistas.Contains(l);

        static bool Firme(CriancaSimulada c, char l, char dia)
        {
            if (!Vista(c, l, dia) || c.P("forma:" + l) < 0.7f) return false;
            if (c.Surda) return c.P("mao:" + l) >= 0.7f;
            return "HKWY".IndexOf(l) >= 0 || c.P("som:" + l) >= 0.7f;
        }

        static CriancaSimulada Jogar(string ordem, double acerto, bool abertura, int tipo, int semente, ConcurrentDictionary<char, Conta> tab)
        {
            var c = new CriancaSimulada(new Random(semente), acerto) { Surda = tipo == 1, Livre = tipo == 3 };
            if (tipo == 2)
            {
                // já jogava: viu e é amiga das 6 primeiras letras, com o domínio no teto
                foreach (char l in ordem.Take(6))
                {
                    c.vistas.Add(l); c.amigas.Add(l);
                    c.dominio["som:" + l] = c.dominio["forma:" + l] = 0.60f;
                }
            }
            if (abertura && tipo != 3) c.Abertura();
            foreach (char dia in ordem)
            {
                string onde(string q) => $"{dia} ({q}; ordem {ordem.Substring(0, ordem.IndexOf(dia) + 1)}, acerta {acerto}, abertura {abertura}, tipo {tipo})";
                Plano Novo() => new Plano(Dados.Conteudo, c, dia, c.rng);
                var conta = tab?.GetOrAdd(dia, _ => new Conta());
                // a casa começa por Conhecer: a letra do dia conta como vista
                c.Tracar(dia);
                var caca = Novo().CacaSom(); ConferirCaca(c, dia, caca, onde); c.CacaSom(caca);
                var est = Novo().Estoura(); ConferirEstoura(c, dia, est, onde); c.Estoura(est);
                if (!c.Surda && !c.Livre) c.Concluir(dia); // como no jogo: a amizade chega na quarta brincadeira, antes do Ditado
                if (Dados.Conteudo.Letra(dia).familia.Length > 0) { var j = Novo().Junta(); ConferirJunta(c, dia, j, onde); c.Junta(j); }
                var lei = Novo().Leitura(); ConferirLeitura(c, dia, lei, onde); c.Leitura(lei);
                var dit = Novo().Ditado(); ConferirDitado(c, dia, dit, onde); c.Ditado(dit); c.ditadas.Add(dia);
                if (c.Surda || c.Livre) c.Maos(dia);
                if (c.Livre) Exigir(Novo().MaosSoletram(_ => true).All(r => r.palavra.Inicial == dia), "Mãos: mudou o jeito de antes", () => onde(""));
                ConferirMemoria(dia, Novo().Memoria(4), onde);
                var rol = Novo().Roleta(); ConferirSilabas(c, dia, rol.rodadas, "Roleta", onde, rol.fatias); c.Silabas(rol.rodadas);
                var mon = Novo().Montar(); ConferirSilabas(c, dia, mon, "Monte", onde); c.Silabas(mon);
                var com = Novo().Completar(); ConferirSilabas(c, dia, com, "Complete", onde); c.Silabas(com);
                var peg = Novo().PegaSilaba(); ConferirSilabas(c, dia, peg, "Pega-sílaba", onde); c.Silabas(peg);
                c.vistas.Add(dia);
                c.Concluir(dia);
                System.Threading.Interlocked.Add(ref Rodadas, caca.Count + est.Count + lei.Count + dit.Count + rol.rodadas.Count + mon.Count + com.Count + peg.Count);
                if (conta == null) continue;
                lock (conta)
                {
                    conta.semAjuda += lei.Count(r => r.ajuda == Ajuda.Nenhuma);
                    conta.comVoz += lei.Count(r => r.ajuda == Ajuda.Voz);
                    conta.modelo += mon.Concat(com).Concat(peg).Concat(rol.rodadas).Count(r => r.ajuda == Ajuda.Modelo);
                    var jogos = mon.Concat(com).Concat(peg).Concat(rol.rodadas).ToList();
                    conta.daLetra += jogos.Count(r => r.letra == dia);
                    conta.total += jogos.Count;
                }
            }
            return c;
        }

        // ------------------------------------------------------------ conferências

        static void ConferirCaca(CriancaSimulada c, char dia, List<RodadaPlano> rs, Func<string, string> onde)
        {
            Exigir(rs.Count >= 3 && rs.Count <= 6, "Caça-som: de 3 a 6 rodadas", () => onde(rs.Count.ToString()));
            for (int i = 0; i < rs.Count; i++)
            {
                var r = rs[i];
                string q() => onde($"{r.letra} de {r.palavra.id} contra {string.Join(",", r.palavrasErradas.Select(p => p.id))}");
                Exigir(Vista(c, r.letra, dia), "Caça-som: letra que ela não viu", q);
                Exigir(!c.Livre || (r.letra == dia && rs.Count == 5), "Caça-som: mudou o jeito de antes", q);
                Exigir(r.palavra.Inicial == r.letra, "Caça-som: a figura certa não começa com a letra", q);
                Exigir(!Verdade.Especial(r.palavra.silabas, 0), "Caça-som: figura certa com outro som (CH, CE, GI...)", q);
                Exigir(r.palavrasErradas.Count >= 1, "Caça-som: sem opção errada", q);
                Exigir(r.palavrasErradas.All(p => p.Inicial != r.letra && p.imagem != r.palavra.imagem), "Caça-som: opção errada também certa", q);
                Exigir(r.letra != 'E' || r.palavrasErradas.All(p => p.Inicial != 'I'), "Caça-som: I contra E", q);
                Exigir(r.letra != 'I' || r.palavrasErradas.All(p => p.Inicial != 'E'), "Caça-som: E contra I", q);
                Exigir(r.letra != 'D' || r.palavrasErradas.All(p => p.Inicial != 'J' || p.id != "jipe" || r.palavra.id != "dinossauro"), "Caça-som: DI contra JI", q);
                Exigir("CKQ".IndexOf(r.letra) < 0 || r.palavrasErradas.All(p => "CKQ".IndexOf(p.Inicial) < 0 || p.id == "chave" || p.id == "chinelo"), "Caça-som: C, K e Q juntos", q);
                if (r.palavrasErradas.Count < 3)
                    Exigir(r.palavrasErradas.All(p => Dados.Conteudo.Letra(r.letra).parecidasSom.IndexOf(p.Inicial) < 0), "Caça-som: letra parecida cedo demais", q);
                if (i > 0 && dia != 'Y' && dia != 'W') Exigir(rs[i - 1].palavra != r.palavra, "Caça-som: mesma figura duas vezes seguidas", q);
                if (i == 5) Exigir(c.P((c.Surda ? "forma:" : "som:") + r.letra) < 0.7f, "Caça-som: rodada a mais com letra que já está firme", q);
                Exigir(!"HKWY".Contains(r.letra) || !r.revisao, "Caça-som: revisão de som com H, K, W ou Y", q);
            }
        }

        static void ConferirEstoura(CriancaSimulada c, char dia, List<RodadaPlano> rs, Func<string, string> onde)
        {
            Exigir(rs.Count == 3 || rs.Count == 4, "Estoura: 3 ou 4 rodadas", () => onde(rs.Count.ToString()));
            foreach (var r in rs)
            {
                string q() => onde($"{r.letra} contra {string.Join(",", r.erradas)}");
                Exigir(Vista(c, r.letra, dia), "Estoura: letra que ela não viu", q);
                Exigir(r.erradas.Count >= 2 && !r.erradas.Contains(r.letra.ToString()), "Estoura: opções erradas", q);
                Exigir(r.erradas.Concat(new[] { r.letra.ToString() }).Count(x => x == "I" || x == "L") < 2, "Estoura: I com L", q);
                Exigir(!r.revisao || c.P("forma:" + r.letra) < 0.7f, "Estoura: revisa uma letra que já está firme pela forma", q);
                if (c.Opcoes(Motor.Forma) < 4)
                    Exigir(r.erradas.All(x => Dados.Conteudo.Letra(r.letra).parecidasForma.IndexOf(x[0]) < 0), "Estoura: letra parecida cedo demais", q);
            }
        }

        static void ConferirJunta(CriancaSimulada c, char dia, List<RodadaPlano> rs, Func<string, string> onde)
        {
            Exigir(rs.Count >= 2 && rs.Count <= 4, "Junta-junta: de 2 a 4 rodadas", () => onde(rs.Count.ToString()));
            foreach (var r in rs)
            {
                var l = Dados.Conteudo.Letra(r.letra);
                string silaba = l.familia[r.item];
                string q() => onde($"{silaba}: {r.certa} contra {string.Join(",", r.erradas)}{(r.pedeConsoante ? " (consoante)" : "")}{(r.conta ? "" : " (modelo)")}");
                Exigir(r.erradas.Count >= 1 && !r.erradas.Contains(r.certa), "Junta-junta: opção errada", q);
                Exigir(r.erradas.Distinct().Count() == r.erradas.Count, "Junta-junta: opção repetida", q);
                if (!r.conta) { Exigir(r.ajuda == Ajuda.Modelo, "Junta-junta: sem contar e sem modelo", q); continue; }
                if (c.Livre)
                {
                    Exigir(!r.pedeConsoante && r.letra == dia, "Junta-junta: mudou o jeito de antes", q);
                    continue;
                }
                Exigir(r.letra != 'H', "Junta-junta: pergunta o som do H", q);
                if (r.pedeConsoante)
                {
                    Exigir(r.erradas.All(x => Vista(c, x[0], dia)), "Junta-junta: consoante errada que ela não viu", q);
                    string resto = silaba.Substring(r.certa.Length);
                    Exigir(r.erradas.All(x => !Verdade.SoamIguais(x.ToLowerInvariant() + resto, silaba) || (x == "QU" && r.letra == 'C')), "Junta-junta: consoante que soa igual", q);
                    Exigir(r.erradas.All(x => !(("CKQ".IndexOf(x[0]) >= 0) && "CKQ".IndexOf(r.letra) >= 0)), "Junta-junta: C, K e Q juntos", q);
                }
                else
                    Exigir(Vista(c, r.certa[0], dia) && r.erradas.All(x => Vista(c, x[0], dia)), "Junta-junta: vogal que ela não viu", q);
            }
        }

        static void ConferirLeitura(CriancaSimulada c, char dia, List<RodadaPlano> rs, Func<string, string> onde)
        {
            Exigir(rs.Count == 4, "Leitura: 4 rodadas", () => onde(rs.Count.ToString()));
            foreach (var r in rs)
            {
                var p = r.palavra;
                string q() => onde($"{p.id} ({r.ajuda}) contra {string.Join(",", r.palavrasErradas.Select(x => x.id))}");
                Exigir(r.palavrasErradas.Count >= 1 && !r.palavrasErradas.Contains(p), "Leitura: opção errada", q);
                Exigir(r.palavrasErradas.Count == c.Opcoes(Motor.Palavra) - 1, "Leitura: número de opções", q);
                if (r.palavrasErradas.Count == 1 && r.letra == dia)
                    Exigir(!Verdade.Letras(r.palavrasErradas[0].texto).Contains(dia), "Leitura: com 2 opções, a errada tem a letra do dia", q);
                if (c.Livre)
                    Exigir(Verdade.Limpo(p.texto).ToUpperInvariant()[0] == dia || Verdade.Letras(p.texto).All(l => Vista(c, l, dia)), "Leitura: mudou o jeito de antes", q);
                if (r.ajuda != Ajuda.Nenhuma || c.Livre) continue;
                Exigir(p.grupo == 1 || (p.grupo <= 3 && c.Grupos23), "Leitura sem ajuda: grupo fechado", q);
                Exigir(Verdade.Letras(p.texto).All(l => Firme(c, l, dia)), "Leitura sem ajuda: letra que não está firme", q);
                Exigir(Enumerable.Range(0, p.silabas.Length).All(i => !Verdade.Especial(p.silabas, i)), "Leitura sem ajuda: grafia da volta 3", q);
            }
            if ("HKWY".IndexOf(dia) < 0 && !c.Livre)
                Exigir(rs.Take(3).All(r => Verdade.Letras(r.palavra.texto).Contains(dia)) || "ZX".IndexOf(dia) >= 0, "Leitura: 3 das 4 rodadas com a letra do dia", () => onde(string.Join(",", rs.Select(r => r.palavra.id))));
            Exigir(c.Livre || rs.Select(r => r.palavra).Distinct().Count() == rs.Count, "Leitura: palavra repetida", () => onde(string.Join(",", rs.Select(r => r.palavra.id))));
        }

        static void ConferirDitado(CriancaSimulada c, char dia, List<RodadaPlano> rs, Func<string, string> onde)
        {
            Exigir(rs.Count == 3, "Ditado: 3 rodadas", () => onde(rs.Count.ToString()));
            foreach (var r in rs)
            {
                var p = r.palavra;
                string q() => onde($"{r.degrau} {p.id} [{r.item}] {r.certa} contra {string.Join(",", r.erradas)}");
                Exigir(!c.Livre || (r.degrau == Degrau.Palavra && ("EHKWZ".IndexOf(dia) >= 0 || p.Inicial == dia || Verdade.Letras(p.texto).All(l => Vista(c, l, dia)))), "Ditado: mudou o jeito de antes", q);
                // primeira vez no Ditado desta letra: a vaga é no começo da palavra, se houver palavra curta que comece com ela
                if (r == rs[0] && r.degrau == Degrau.Letra && dia != 'E' && !c.ditadas.Contains(dia)
                    && Dados.Conteudo.Palavras.Any(x => x.texto.Length <= 6 && Verdade.Limpo(x.texto).ToUpperInvariant()[0] == dia && !Verdade.Especial(x.silabas, 0) && x.texto[0] < 128))
                    Exigir(r.item == 0, "Ditado: na primeira vez a vaga não está no começo", q);
                if (r.degrau == Degrau.Letra)
                {
                    Exigir(Verdade.Limpo(p.texto.Substring(r.item, 1)).ToUpperInvariant()[0] == dia, "Ditado: a vaga não é da letra do dia", q);
                    Exigir(r.certa.Length == 1 && r.certa[0] < 128, "Ditado: a letra que falta tem acento", q);
                    Exigir(r.erradas.Count >= 1 && !r.erradas.Contains(r.certa), "Ditado: letra errada", q);
                }
                else if (r.degrau == Degrau.Silaba)
                {
                    Exigir(p.silabas[r.item] == r.certa, "Ditado: sílaba certa", q);
                    Exigir(p.silabas.Count(s => s == r.certa) == 1, "Ditado: a sílaba pedida está escrita ao lado", q);
                    if (c.Opcoes(Motor.Escrita) < 4) Exigir(!r.erradas.Any(x => Verdade.Vizinhas(x, r.certa)), "Ditado: consoante vizinha cedo demais", q);
                    Exigir(Verdade.Letras(r.certa).All(l => Vista(c, l, dia)) && !Verdade.Especial(p.silabas, r.item), "Ditado: sílaba que ela não viu", q);
                    ConferirPecas(c, dia, r, q, "Ditado");
                }
                else if (!c.Livre)
                {
                    Exigir(Verdade.Letras(p.texto).All(l => Firme(c, l, dia)) && (p.grupo == 1 || c.Grupos23) && p.grupo <= 3, "Ditado: palavra inteira sem estar pronta", q);
                    Exigir(r.erradas.All(x => !Verdade.Letras(p.texto).Contains(x[0])), "Ditado: peça sobrando que é da palavra", q);
                    Exigir(p.texto.Length <= 6, "Ditado: palavra comprida", q);
                }
            }
        }

        static void ConferirPecas(CriancaSimulada c, char dia, RodadaPlano r, Func<string> q, string nome)
        {
            bool modelo = r.ajuda == Ajuda.Modelo;
            Exigir(r.erradas.Distinct().Count() == r.erradas.Count, nome + ": peça errada repetida", q);
            Exigir(r.erradas.All(x => r.palavra.silabas.All(s => !Verdade.SoamIguais(x, s))), nome + ": peça errada que soa igual a uma da palavra", q);
            if (!modelo && !c.Livre)
                Exigir(r.erradas.All(x => Verdade.Letras(x).All(l => Vista(c, l, dia))), nome + ": peça errada com letra que ela não viu", q);
        }

        static void ConferirMemoria(char dia, List<Palavra> ps, Func<string, string> onde)
        {
            Exigir(ps.Count == 4 && ps.Distinct().Count() == 4, "Memória: 4 pares", () => onde(string.Join(",", ps.Select(p => p.id))));
            Exigir(ps.Any(p => Verdade.Letras(p.texto).Contains(dia)), "Memória: sem palavra da letra", () => onde(string.Join(",", ps.Select(p => p.id))));
        }

        static void ConferirSilabas(CriancaSimulada c, char dia, List<RodadaPlano> rs, string nome, Func<string, string> onde, List<string> fatias = null)
        {
            Exigir(rs.Count >= 2 && rs.Count <= 5, nome + ": de 2 a 5 rodadas", () => onde(rs.Count.ToString()));
            if (c.Livre)
                Exigir(rs.Count == 5 && ((dia == 'Y' && (nome == "Monte" || nome == "Complete")) || rs.Any(r => Verdade.Letras(r.palavra.texto).Contains(dia))),
                    nome + ": mudou o jeito de antes", () => onde(string.Join(",", rs.Select(r => r.palavra.id))));
            for (int i = 0; i < rs.Count; i++)
            {
                var r = rs[i];
                string q() => onde($"{string.Join("-", r.palavra.silabas)} [{r.item}] contra {string.Join(",", r.erradas)} prontas {string.Join("", r.prontas.Select(x => x ? 1 : 0))} {r.ajuda}");
                Exigir(r.certa == r.palavra.silabas[r.item] && !r.prontas[r.item], nome + ": a sílaba pedida", q);
                Exigir(r.palavra.Quantas >= 2 || (c.Livre && (nome == "Roleta" || nome == "Pega-sílaba")), nome + ": palavra de uma sílaba", q);
                if (i > 0) Exigir(rs[i - 1].palavra != r.palavra, nome + ": mesma palavra duas vezes seguidas", q);
                if (nome == "Complete" && r.conta) Exigir(r.palavra.silabas.Count(s => s == r.certa) == 1, nome + ": a sílaba pedida está escrita ao lado", q);
                if (r.conta && c.Opcoes(Motor.Silaba) < 4) Exigir(!r.erradas.Any(x => Verdade.Vizinhas(x, r.certa)), nome + ": consoante vizinha cedo demais", q);
                if (r.ajuda == Ajuda.Modelo) Exigir(!r.conta, nome + ": modelo que conta no motor", q);
                else if (!c.Livre)
                    for (int k = 0; k < r.palavra.Quantas; k++)
                    {
                        if (fatias != null && k != r.item) continue;
                        bool podePedir = Verdade.Letras(r.palavra.silabas[k]).All(l => Vista(c, l, dia)) && !Verdade.Especial(r.palavra.silabas, k);
                        if (!r.prontas[k]) Exigir(podePedir, nome + ": pede sílaba que ela não viu", q);
                    }
                if (fatias != null)
                {
                    Exigir(r.item == 0, nome + ": não é a primeira sílaba", q);
                    Exigir(fatias.Contains(r.certa), nome + ": a sílaba não está na roda", q);
                    Exigir(r.palavrasErradas.Count == 2 && r.palavrasErradas.All(p => !Verdade.SoamIguais(p.silabas[0], r.certa)), nome + ": figura errada", q);
                }
                else
                {
                    bool umaVaga = r.prontas.Count(x => !x) == 1;
                    if (nome != "Monte" || umaVaga || r.erradas.Count > 0) ConferirPecas(c, dia, r, q, nome);
                    if (nome != "Monte" || umaVaga) Exigir(r.erradas.Count >= 1, nome + ": sem opção errada", q);
                }
            }
            if (fatias != null)
            {
                Exigir(fatias.Count >= 4 && fatias.Count <= 6, nome + ": de 4 a 6 fatias", () => onde(string.Join(",", fatias)));
                if (!c.Livre && rs.All(r => r.conta))
                    Exigir(fatias.All(f => Verdade.Letras(f).All(l => Vista(c, l, dia))), nome + ": fatia com letra que ela não viu", () => onde(string.Join(",", fatias)));
            }
        }
    }
}
