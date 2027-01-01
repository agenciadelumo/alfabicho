using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace JogoDasSilabas.Testes
{
    /// <summary>Roda todos os testes do núcleo. Sai com código 1 se algum falhar (e a publicação para).</summary>
    public static class Program
    {
        static int certos;
        static readonly List<string> erros = new List<string>();

        static void Conferir(bool ok, string o_que)
        {
            if (ok) certos++;
            else erros.Add(o_que);
        }

        static void Perto(float valor, float esperado, string o_que) =>
            Conferir(Math.Abs(valor - esperado) < 0.006f, $"{o_que}: esperava {esperado:0.00}, veio {valor:0.000}");

        public static int Main(string[] args)
        {
            string raiz = Directory.GetCurrentDirectory();
            while (raiz != null && !File.Exists(Path.Combine(raiz, "Assets/_Project/Resources/Data/palavras.json"))) raiz = Path.GetDirectoryName(raiz);
            if (raiz == null) { Console.Error.WriteLine("Rode dentro da pasta do projeto."); return 2; }
            Dados.Ler(raiz);
            bool rapido = args.Contains("rapido");

            TestarDados();
            TestarSons();
            TestarMotor();
            TestarRegra();
            TestarMissao();
            As26Letras.Percorrer(rapido ? 20 : 200);
            foreach (var f in As26Letras.Falhas.GroupBy(x => x.Key.Split(" | ")[0]).OrderByDescending(g => g.Sum(x => x.Value)))
                erros.Add($"{f.Key}: {f.Sum(x => x.Value)} vezes\n      " + string.Join("\n      ", f.OrderBy(x => x.Key.Length).Take(3).Select(x => x.Key.Split(" | ")[1])));
            Conferir(As26Letras.Rodadas > 1000, "26 letras: rodadas conferidas");

            var tudo = As26Letras.Simular(1, 300);
            var oitenta = As26Letras.Simular(0.8, 300);
            Conferir(tudo.lidas >= 47, $"Quem acerta tudo lê sem ajuda em {tudo.lidas:0} de 104 rodadas (o plano prevê perto de 52)");
            Conferir(oitenta.lidas >= 28, $"Quem acerta 80% lê sem ajuda em {oitenta.lidas:0} de 104 rodadas (o plano prevê perto de 33)");

            Console.WriteLine($"Rodadas conferidas: {As26Letras.Rodadas:N0}");
            Console.WriteLine($"Leituras sem ajuda, de A a Z: acerta tudo {tudo.lidas:0.0} de 104 (grupos 2 e 3 abrem para {tudo.abriu:P0}, letras firmes {tudo.firmes:0.0}); " +
                              $"acerta 80% {oitenta.lidas:0.0} de 104 ({oitenta.abriu:P0}, {oitenta.firmes:0.0})");
            if (args.Contains("tabela"))
                foreach (double a in new[] { 1, 0.8 })
                {
                    Console.WriteLine($"\nPor letra, acerta {a:P0} (média por criança): leitura sem ajuda | com voz | jogos com a letra do dia | jogos com modelo");
                    foreach (var x in As26Letras.Tabela(a, 200).OrderBy(x => x.Key))
                        Console.WriteLine($"  {x.Key}  {x.Value[0] / 200.0:0.0}  {x.Value[1] / 200.0:0.0}  {x.Value[3] / 200.0:0.0} de {x.Value[4] / 200.0:0.0}  {x.Value[2] / 200.0:0.0}");
                }
            if (args.Contains("mostrar")) Mostrar(args.Last());

            if (erros.Count == 0) { Console.WriteLine($"TUDO CERTO ({certos} conferências)"); return 0; }
            Console.WriteLine($"\n{erros.Count} FALHAS ({certos} conferências certas)");
            foreach (var e in erros) Console.WriteLine("  ✗ " + e);
            return 1;
        }

        static void TestarDados()
        {
            Conferir(Dados.Palavras.Length == 120, "120 palavras");
            Conferir(Dados.Letras.Length == 26, "26 letras");
            var n = new[] { 1, 2, 3, 4 }.Select(g => Dados.Palavras.Count(p => p.grupo == g)).ToArray();
            Conferir(n.SequenceEqual(new[] { 31, 15, 37, 37 }), "Palavras por grupo: 31, 15, 37 e 37. Veio " + string.Join(", ", n));
            Conferir(Dados.Palavras.Sum(p => p.silabas.Length) == 290, "290 sílabas");
            foreach (var p in Dados.Palavras)
            {
                Conferir(string.Concat(p.silabas) == p.texto, p.id + ": as sílabas formam a palavra");
                for (int i = 0; i < p.silabas.Length; i++)
                    Conferir(p.especial[i] == Verdade.Especial(p.silabas, i), $"{p.id}: sílaba {p.silabas[i]} especial? dados dizem {p.especial[i]}");
                bool simples = p.silabas.All(s => { var t = Verdade.Limpo(s); return t.Length == 1 ? "aeiou".Contains(t) : t.Length == 2 && !"aeiou".Contains(t[0]) && "aeiou".Contains(t[1]); });
                if (p.grupo <= 2) Conferir(simples && !p.especial.Any(x => x) && p.silabas.Length == p.grupo + 1, p.id + ": grupo " + p.grupo);
            }
            foreach (var l in Dados.Letras)
            {
                Conferir((l.pergunta == "letra") == "HKWY".Contains(l.letra), l.letra + ": pergunta pela letra só em H, K, W e Y");
                Conferir(l.peca == (l.letra == "Q" ? "qu" : l.minuscula), l.letra + ": peça do Junta-junta");
                Conferir(l.somPulado == (l.letra == "K"), l.letra + ": som pulado só no K");
            }
        }

        static void TestarSons()
        {
            foreach (var (a, b) in new[] { ("ca", "ka"), ("ti", "chi"), ("di", "ji"), ("te", "ti"), ("de", "di"), ("go", "gu"), ("po", "pu"), ("xi", "chi"), ("gi", "ji"), ("lá", "la"), ("que", "ke"), ("lo", "lu"), ("ce", "se") })
                Conferir(Texto.SoamIguais(a, b) && Verdade.SoamIguais(a, b), $"{a} e {b} soam iguais em alguma região");
            foreach (var (a, b) in new[] { ("ba", "da"), ("ma", "na"), ("go", "ga"), ("fa", "va"), ("sa", "za"), ("ta", "da"), ("qua", "ga"), ("bo", "po"), ("ma", "me") })
                Conferir(!Texto.SoamIguais(a, b) && !Verdade.SoamIguais(a, b), $"{a} e {b} soam diferente");
            Conferir(Texto.Normalizar("Leão") == "leao" && Texto.Normalizar("ÍMÃ") == "ima" && Texto.Normalizar("Ioiô") == "ioio" && Texto.Normalizar("Açúcar") == "acucar", "tirar acento de LEÃO, ÍMÃ, IOIÔ e AÇÚCAR");
            Conferir(new string(Texto.Letras("leão")) == "LEAO", "LEÃO tem L, E, A e O");
            foreach (var s in Dados.Palavras.SelectMany(p => p.silabas).Distinct())
                foreach (var x in Dados.Conteudo.SilabasSimples)
                    if (Verdade.SoamIguais(s, x)) Conferir(Texto.SoamIguais(s, x), $"{s} e {x} soam iguais, e o jogo acha que não");
        }

        static void TestarMotor()
        {
            float p = Motor.Inicial;
            p = Motor.Atualizar(p, true, 2); Perto(p, 0.36f, "1º acerto com 2 opções");
            p = Motor.Atualizar(p, true, 2); Perto(p, 0.57f, "2º acerto com 2 opções");
            p = Motor.Atualizar(p, true, 2); Perto(p, 0.75f, "3º acerto com 2 opções");
            p = Motor.Atualizar(Motor.Inicial, true, 4); Perto(p, 0.48f, "1º acerto com 4 opções");
            p = Motor.Atualizar(p, true, 4); Perto(p, 0.80f, "2º acerto com 4 opções");
            Perto(Motor.Atualizar(Motor.Teto, true, 2), 0.77f, "do teto, um acerto");
            Conferir(Motor.Atualizar(0.9f, false, 2) < 0.9f, "errar desce");
            var a = new Ajuste();
            for (int i = 0; i < 6; i++) a.Registrar(true);
            Conferir(a.Opcoes == 3, "6 acertos sobem uma opção");
            for (int i = 0; i < 6; i++) a.Registrar(i % 2 == 0);
            Conferir(a.Opcoes == 2, "metade de erros desce uma opção");
            for (int i = 0; i < 40; i++) a.Registrar(true);
            Conferir(a.Opcoes == 4, "no máximo 4 opções");
        }

        class Ficha : IEstado
        {
            public string vistas = "", firmes = "";
            public bool grupos, livre, surda;
            public bool Vista(char c) => vistas.IndexOf(c) >= 0;
            public bool Amiga(char c) => Vista(c);
            public bool JaDitou(char c) => false;
            public float P(string h) => firmes.IndexOf(h[h.Length - 1]) >= 0 ? 0.8f : 0.5f;
            public bool Surda => surda;
            public bool Livre => livre;
            public bool Grupos23 => grupos;
            public bool LeuSozinha(string p) => false;
            public int Opcoes(string t) => 2;
            public int Trocas(char a, char b) => 0;
            public int Usos(string p) => 0;
            public void Usar(string p) { }
        }

        static Regra R(string vistas, string firmes, char dia = '\0', bool grupos = false) =>
            new Regra(Dados.Conteudo, new Ficha { vistas = vistas, firmes = firmes, grupos = grupos }, dia);

        static void TestarRegra()
        {
            var P = (Func<string, Palavra>)Dados.P;
            Conferir(R("BOLA", "BOLA").Pronta(P("bola")), "BOLA pronta com B, O, L e A firmes");
            Conferir(!R("BOLA", "BOA").Pronta(P("bola")), "BOLA não está pronta com o L só apresentado");
            Conferir(!R("BOA", "BOLA").Pronta(P("bola")), "BOLA não está pronta se ela nunca viu o L");
            Conferir(R("BOLA", "").PodePedir(P("bola"), 0), "BO de BOLA pode ser pedida com B e O vistos");
            Conferir(!R("BOL", "").PodePedir(P("bola"), 1), "LA não pode ser pedida sem o A");
            Conferir(R("BOL", "", 'A').PodePedir(P("bola"), 1), "a letra do dia conta como vista");
            const string az = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            var bici = P("bicicleta");
            Conferir(!R(az, az, '\0', true).PodePedir(bici, Array.IndexOf(bici.silabas, "ci")), "CI de BICICLETA nunca é pedida");
            Conferir(!R(az, az, '\0', true).PodePedir(P("casa"), 1), "SA de CASA nunca é pedida");
            Conferir(!R(az, az, '\0', true).Pronta(P("casa")), "CASA nunca fica pronta na volta 1");
            Conferir(P("quati").grupo == 3, "QUATI no grupo 3");
            Conferir(!R(az, az).Pronta(P("tapete")) && R(az, az, '\0', true).Pronta(P("tapete")), "TAPETE só depois de abrir o grupo 2");
            Conferir(R(az, az, '\0', true).Pronta(P("leao")) && !R("LEA", "LEA", '\0', true).Pronta(P("leao")), "LEÃO pede o O");
            Conferir(R("BD", "B").LetraFraca() == 'D' && R("BD", "BD").LetraFraca() == '\0', "letra fraca: a vista que não está firme");
            var caca = new Plano(Dados.Conteudo, new Ficha { vistas = "ABCDEFGH", firmes = "" }, 'B', new Random(1)).CacaSom();
            Conferir(caca.All(r => r.palavrasErradas.All(p => r.letra != 'B' || (p.Inicial != 'D' && p.Inicial != 'P'))), "no começo, B nunca aparece contra D nem P");
        }

        static void TestarMissao()
        {
            var casos = new (string nome, string vistas, string firmes, char atual)[]
            {
                ("começou agora", "", "", 'A'), ("no meio do D", "ABC", "AB", 'D'), ("no meio do H", "ABCDEFG", "ABCD", 'H'), ("terminou", "ABCDEFGHIJKLMNOPQRSTUVWXYZ", "ABCDEFGHIJKLM", 'Z'),
            };
            var todas = Enum.GetValues(typeof(Atividade)).Cast<Atividade>().Where(a => a < Atividade.Sinal).ToList();
            var rng = new Random(3);
            foreach (var (nome, vistas, firmes, atual) in casos)
                for (int i = 0; i < 1000; i++)
                {
                    var e = new Ficha { vistas = vistas, firmes = firmes };
                    // o jogo antigo criava "som:X" de letra nunca vista; "tra" não é da família do T
                    var vencidas = new[] { "som:X", "silaba:tra", "silaba:ba", "forma:B", "palavra:mapa", "ouvida:bola", "som:" }.OrderBy(_ => rng.Next()).ToList();
                    var m = Missao.Montar(Dados.Conteudo, e, atual, c => todas.Where(a => a != Atividade.Junta || "KWY".IndexOf(c) < 0).ToList(), a => rng.Next(4), vencidas, _ => true, rng);
                    Conferir(m.Count == Missao.Itens, $"Missão ({nome}): 6 itens");
                    Conferir(m.All(x => x.letra == atual || vistas.IndexOf(x.letra) >= 0), $"Missão ({nome}): pede letra que ela não viu");
                    Conferir(m.Skip(4).All(x => x.letra == atual || (x.atividade != Atividade.Ditado) || firmes.IndexOf(x.letra) >= 0), $"Missão ({nome}): Ditado de letra que não está firme");
                }
            // o som guardado de antes não prende a Missão quando a letra agora é perguntada pela forma
            for (int i = 0; i < 200; i++)
            {
                var so = new List<string> { "som:A", "som:B", "som:H" };
                List<(char letra, Atividade atividade)> M(bool surda, List<string> venc) => Missao.Montar(Dados.Conteudo, new Ficha { vistas = "ABCDEFGH", firmes = "", surda = surda }, 'I', _ => todas, _ => 0, venc, _ => true, rng);
                Conferir(M(false, so).Contains(('A', Atividade.CacaSom)), "Missão: ouvinte revisa o som do A");
                int vezes = Enumerable.Range(0, 8).Count(_ => { var m = M(true, so); return m.Contains(('A', Atividade.CacaSom)) && m.Contains(('B', Atividade.CacaSom)); });
                Conferir(vezes < 8, "Missão: surda com a regra nova presa no som do A e do B");
            }
        }

        /// <summary>dotnet run ... mostrar D: as rodadas de uma letra, para ler com os professores.</summary>
        static void Mostrar(string letra)
        {
            char dia = char.ToUpperInvariant(letra[0]);
            var c = new CriancaSimulada(new Random(11), 1);
            c.Abertura();
            foreach (char x in "ABCDEFGHIJKLMNOPQRSTUVWXYZ".TakeWhile(x => x < dia))
            {
                Plano n() => new Plano(Dados.Conteudo, c, x, c.rng);
                c.Tracar(x); c.CacaSom(n().CacaSom()); c.Estoura(n().Estoura());
                if (Dados.Conteudo.Letra(x).familia.Length > 0) c.Junta(n().Junta());
                c.Leitura(n().Leitura()); c.Ditado(n().Ditado()); c.Silabas(n().Roleta().rodadas); c.Silabas(n().Montar()); c.Silabas(n().Completar()); c.Silabas(n().PegaSilaba());
                c.vistas.Add(x); c.Concluir(x);
            }
            Plano N() => new Plano(Dados.Conteudo, c, dia, c.rng);
            string F(IEnumerable<Palavra> ps) => string.Join(", ", ps.Select(p => p.texto));
            Console.WriteLine($"\nLetra {dia}, de A a Z, acertando tudo");
            foreach (var r in N().CacaSom()) Console.WriteLine($"  Caça-som {r.letra}: {r.palavra.texto} contra {F(r.palavrasErradas)}");
            foreach (var r in N().Estoura()) Console.WriteLine($"  Estoura {r.letra} contra {string.Join(", ", r.erradas)}");
            if (Dados.Conteudo.Letra(dia).familia.Length > 0)
                foreach (var r in N().Junta()) Console.WriteLine($"  Junta {Dados.Conteudo.Letra(r.letra).familia[r.item]}: {r.certa} contra {string.Join(", ", r.erradas)} {(r.pedeConsoante ? "(põe a consoante)" : "")} {r.ajuda}");
            foreach (var r in N().Leitura()) Console.WriteLine($"  Leitura {r.palavra.texto} ({(r.ajuda == Ajuda.Nenhuma ? "sem ajuda" : "ouve e acha")}) contra {F(r.palavrasErradas)}");
            foreach (var r in N().Ditado()) Console.WriteLine($"  Ditado {r.degrau}: {r.palavra.texto} falta {r.certa}{(r.degrau == Degrau.Letra ? $" na posição {r.item + 1}" : "")} contra {string.Join(", ", r.erradas)}");
            Console.WriteLine($"  Memória: {F(N().Memoria(4))}");
            var rol = N().Roleta();
            Console.WriteLine($"  Roleta: {string.Join(", ", rol.fatias)}");
            foreach (var r in rol.rodadas) Console.WriteLine($"    {r.certa}: {r.palavra.texto} contra {F(r.palavrasErradas)}");
            foreach (var (nome, rs) in new[] { ("Monte", N().Montar()), ("Complete", N().Completar()), ("Pega", N().PegaSilaba()) })
                foreach (var r in rs) Console.WriteLine($"  {nome}: {string.Join("-", r.palavra.silabas.Select((s, k) => r.prontas[k] ? s : k == r.item ? "[" + s + "]" : "_" + s + "_"))} contra {string.Join(", ", r.erradas)} {(r.ajuda == Ajuda.Modelo ? "(modelo)" : "")}");
        }
    }
}
