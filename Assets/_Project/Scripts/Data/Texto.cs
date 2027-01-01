using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace JogoDasSilabas
{
    /// <summary>
    /// Contas com letras e sons: tirar acento, letras de uma palavra e quais sílabas soam iguais.
    /// Sem nada do Unity: este arquivo também entra no teste automático (Tools/testes).
    /// </summary>
    public static class Texto
    {
        const string ComAcento = "áàâãäéèêëíìîïóòôõöúùûüçñ", SemAcento = "aaaaaeeeeiiiiooooouuuucn";

        /// <summary>A letra em minúscula e sem acento nem cedilha.</summary>
        static char Limpa(char c)
        {
            c = char.ToLowerInvariant(c);
            if (c < 128) return c;
            int i = ComAcento.IndexOf(c);
            return i >= 0 ? SemAcento[i] : c;
        }

        /// <summary>Tira acentos e cedilha e põe em minúsculas: "Pão" → "pao".</summary>
        public static string Normalizar(string t)
        {
            var sb = new StringBuilder(t.Length);
            foreach (var ch in t) sb.Append(Limpa(ch));
            return sb.ToString();
        }

        /// <summary>Letras usadas no texto, sem acento, em maiúsculas e sem repetir, na ordem em que aparecem.</summary>
        public static char[] Letras(string t) =>
            Normalizar(t).Where(char.IsLetter).Select(char.ToUpperInvariant).Distinct().ToArray();

        /// <summary>A letra sem acento, em maiúscula: 'ã' → 'A'.</summary>
        public static char Simples(char c) => char.ToUpperInvariant(Limpa(c));

        public static bool TemAcento(char c) => Limpa(c) != char.ToLowerInvariant(c);

        /// <summary>
        /// Chave do som da sílaba (sem acento; c/k/qu, ç/s, g/j, ch/x, h mudo, y/i, w/u). Duas sílabas com a mesma
        /// chave soam (quase) iguais: "ca"×"ka", "gi"×"ji", "po"×"pó", "la"×"lá".
        /// </summary>
        public static string Som(string s)
        {
            var t = Normalizar(s.Replace('ç', 's').Replace('Ç', 's'));
            var sb = new StringBuilder();
            for (int i = 0; i < t.Length; i++)
            {
                char c = t[i], d = i + 1 < t.Length ? t[i + 1] : ' ', e = i + 2 < t.Length ? t[i + 2] : ' ';
                bool antesEI = d == 'e' || d == 'i';
                if (c == 'h' && (i == 0 || (t[i - 1] != 'c' && t[i - 1] != 'l' && t[i - 1] != 'n'))) continue; // h mudo
                if (c == 'c' && d == 'h') { sb.Append('x'); i++; continue; }
                if ((c == 'q' || c == 'g') && d == 'u' && (e == 'e' || e == 'i')) { sb.Append(c == 'q' ? 'k' : 'g'); i++; continue; }
                if (c == 'c' || c == 'q') sb.Append(c == 'c' && antesEI ? 's' : 'k');
                else if (c == 'g' && antesEI) sb.Append('j');
                else if (c == 'y') sb.Append('i');
                else if (c == 'w') sb.Append('u');
                else if (c == 's' && d == 's') { sb.Append('s'); i++; }
                else sb.Append(c);
            }
            return sb.ToString();
        }

        /// <summary>
        /// Todos os jeitos de falar a sílaba pelo Brasil: no fim da palavra E soa I e O soa U ("tomati", "bolu"),
        /// TI pode soar "tchi", DI pode soar "dji", L no fim soa U, W soa U ou V.
        /// </summary>
        static HashSet<string> Sons(string silaba) => sons.GetOrAdd(silaba, CalcularSons);

        // as sílabas são poucas e a conta se repete muito (e o teste roda em várias linhas ao mesmo tempo)
        static readonly ConcurrentDictionary<string, HashSet<string>> sons = new ConcurrentDictionary<string, HashSet<string>>();

        static HashSet<string> CalcularSons(string silaba)
        {
            var res = new HashSet<string>();
            var bases = new List<string> { Som(silaba) };
            if (Normalizar(silaba).IndexOf('w') >= 0) bases.Add(Som(Normalizar(silaba).Replace('w', 'v')));
            foreach (var b in bases)
            {
                var k = b.Replace('e', 'i').Replace('o', 'u');
                if (k.Length > 1)
                {
                    char fim = k[k.Length - 1];
                    string corpo = k.Substring(0, k.Length - 1);
                    if (fim == 'l') k = corpo + 'u';
                    else if (fim == 'z') k = corpo + 's';
                    else if (fim == 'm') k = corpo + 'n';
                }
                res.Add(k);
                if (k.StartsWith("ti", StringComparison.Ordinal)) res.Add("x" + k.Substring(1));
                if (k.StartsWith("di", StringComparison.Ordinal)) res.Add("j" + k.Substring(1));
            }
            return res;
        }

        /// <summary>
        /// As duas sílabas podem soar iguais em alguma região, dentro de uma palavra? Então uma nunca é
        /// "opção errada" da outra: TI e CHI, DI e JI, TE e TI, GO e GU, C, K e Q, G e J antes de E e I, X e CH.
        /// </summary>
        public static bool SoamIguais(string a, string b) => Sons(a).Overlaps(Sons(b));

        /// <summary>Os sons com que a palavra pode começar (DINOSSAURO: D ou J, de "dji").</summary>
        public static HashSet<char> SonsIniciais(Palavra p) =>
            new HashSet<char>(Sons(p.silabas.Length > 0 ? p.silabas[0] : p.texto).Where(s => s.Length > 0).Select(s => s[0]));

        /// <summary>Trocar a letra da posição por outra deixaria a sílaba com o mesmo som? ("JI" com G continua "JI").</summary>
        public static bool TrocaSoaIgual(string silaba, int posicao, char outra)
        {
            var t = Normalizar(silaba);
            if (posicao < 0 || posicao >= t.Length) return false;
            var trocada = t.Substring(0, posicao) + char.ToLowerInvariant(outra) + t.Substring(posicao + 1);
            return trocada == t || SoamIguais(t, trocada);
        }

        /// <summary>Grafia que a volta 1 não ensina, olhando só a sílaba: CE, CI, GE, GI, Ç, LH, NH, CH.</summary>
        public static bool GrafiaEspecial(string silaba)
        {
            var t = Normalizar(silaba);
            if (silaba.IndexOf('ç') >= 0 || silaba.IndexOf('Ç') >= 0) return true;
            for (int i = 0; i + 1 < t.Length; i++)
            {
                char a = t[i], b = t[i + 1];
                if (b == 'h' && (a == 'l' || a == 'n' || a == 'c')) return true;
                if ((a == 'c' || a == 'g') && (b == 'e' || b == 'i')) return true;
            }
            return false;
        }

        public static bool Vogal(char c) => "AEIOU".IndexOf(char.ToUpperInvariant(c)) >= 0;
    }
}
