using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace JogoDasSilabas.Testes
{
    /// <summary>Lê os mesmos JSON que o jogo lê (Assets/_Project/Resources/Data).</summary>
    public static class Dados
    {
        class ArqPalavras { public int versao; public Palavra[] palavras; }
        class ArqLetras { public int versao; public LetraJson[] letras; }

        public class LetraJson
        {
            public string letra, minuscula, pergunta, peca, parecidasSom, parecidasForma;
            public bool vogal, visitante, somPulado;
            public string[] familia, palavras;
            public object[] tracos;
        }

        public static Palavra[] Palavras;
        public static LetraJson[] Letras;
        public static Conteudo Conteudo;

        public static void Ler(string raiz)
        {
            var op = new JsonSerializerOptions { IncludeFields = true };
            string pasta = Path.Combine(raiz, "Assets/_Project/Resources/Data");
            Palavras = JsonSerializer.Deserialize<ArqPalavras>(File.ReadAllText(Path.Combine(pasta, "palavras.json")), op).palavras;
            Letras = JsonSerializer.Deserialize<ArqLetras>(File.ReadAllText(Path.Combine(pasta, "letras.json")), op).letras;
            Conteudo = new Conteudo(Palavras, Letras.Select(l => new LetraDados
            {
                letra = l.letra[0], vogal = l.vogal, familia = l.familia ?? new string[0], perguntaPelaLetra = l.pergunta == "letra",
                visitante = l.visitante, peca = l.peca, parecidasSom = l.parecidasSom ?? "", parecidasForma = l.parecidasForma ?? "",
            }));
        }

        public static Palavra P(string id) => Palavras.First(p => p.id == id);
    }

    /// <summary>
    /// A verdade do teste: a noção dele do que foi ensinado, escrita à parte. Não usa Regra, Texto nem o campo
    /// "especial", senão o teste aprovaria o próprio erro do jogo.
    /// </summary>
    public static class Verdade
    {
        const string De = "áàâãéêíóôõúüç", Para = "aaaaeeiooouuc";

        public static string Limpo(string t) => new string(t.ToLowerInvariant().Select(c => De.IndexOf(c) >= 0 ? Para[De.IndexOf(c)] : c).ToArray());

        public static HashSet<char> Letras(string t) => new HashSet<char>(Limpo(t).ToUpperInvariant());

        static bool Vogal(char c) => "aeiou".IndexOf(c) >= 0;

        /// <summary>Grafia que só a volta 3 ensina: Ç, LH, NH, CH, CE, CI, GE, GI, RR, SS, S ou R entre vogais, Z e X fora do som comum.</summary>
        public static bool Especial(string[] silabas, int i)
        {
            string crua = silabas[i].ToLowerInvariant(), s = Limpo(crua);
            if (crua.Contains('ç')) return true;
            foreach (var d in new[] { "lh", "nh", "ch", "ce", "ci", "ge", "gi" }) if (s.Contains(d)) return true;
            string antes = i > 0 ? Limpo(silabas[i - 1]) : "", depois = i + 1 < silabas.Length ? Limpo(silabas[i + 1]) : "";
            if (depois != "" && s[s.Length - 1] == depois[0] && "rs".IndexOf(depois[0]) >= 0) return true; // gor-ro, 1ª parte
            if (antes != "" && antes[antes.Length - 1] == s[0] && "rs".IndexOf(s[0]) >= 0) return true;    // gor-ro, 2ª parte
            return antes != "" && Vogal(antes[antes.Length - 1]) && "rs".IndexOf(s[0]) >= 0 && s.Length > 1 && Vogal(s[1]); // ca-sa, co-ru-ja
        }

        /// <summary>BO e PO, DA e BA, NA e MA: muda só a consoante, para uma vizinha no som.</summary>
        public static bool Vizinhas(string a, string b)
        {
            a = Limpo(a); b = Limpo(b);
            return a.Length == 2 && a[0] != b[0] && a[1] == b.FirstOrDefault(Vogal)
                && new[] { "pb", "db", "gc", "nm", "td", "vf" }.Any(par => par.IndexOf(a[0]) >= 0 && par.IndexOf(b[0]) >= 0);
        }

        /// <summary>Pares que soam iguais em alguma região, escritos à mão.</summary>
        static readonly string[][] Iguais =
        {
            new[] { "ti", "chi", "te", "xi", "tchi", "xe" }, new[] { "di", "ji", "de", "gi", "je" }, new[] { "ca", "ka", "qua" },
            new[] { "co", "ko", "cu", "ku" }, new[] { "qui", "ki", "que", "ke" }, new[] { "ge", "je", "gi", "ji" }, new[] { "ce", "se", "ci", "si" },
            new[] { "xi", "chi" }, new[] { "xa", "cha" }, new[] { "xo", "cho", "xu", "chu" }, new[] { "xe", "che", "xi" },
        };

        public static bool SoamIguais(string a, string b)
        {
            a = Limpo(a.ToLowerInvariant().Replace('ç', 's')); b = Limpo(b.ToLowerInvariant().Replace('ç', 's')); // ÇO soa SO
            if (a == b) return true;
            // vogal do fim: E com I e O com U
            if (a.Length == b.Length && a.Length > 0 && a.Substring(0, a.Length - 1) == b.Substring(0, b.Length - 1))
            {
                string v = string.Concat(new[] { a[a.Length - 1], b[b.Length - 1] }.OrderBy(x => x));
                if (v == "ei" || v == "ou") return true;
            }
            if (a == "qua" || b == "qua") return false; // em QUA o U é falado
            return Iguais.Any(g => g.Contains(a) && g.Contains(b) && !(a[0] == 't' && b == "xe") && !(b[0] == 't' && a == "xe"));
        }
    }
}
