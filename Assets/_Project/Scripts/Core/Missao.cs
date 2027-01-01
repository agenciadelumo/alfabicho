using System;
using System.Collections.Generic;
using System.Linq;

namespace JogoDasSilabas
{
    /// <summary>
    /// Missão do Dia: 6 brincadeiras. 4 da letra atual, até 2 revisões vencidas e o resto é desafio com letras amigas.
    /// Nunca chama uma letra que a criança ainda não viu, e Leitura e Ditado de desafio só com letra firme.
    /// Sem nada do Unity: entra no teste automático (Tools/testes).
    /// </summary>
    public static class Missao
    {
        public const int Itens = 6;
        const int DaLetra = 4;

        public static List<(char letra, Atividade atividade)> Montar(
            Conteudo dados, IEstado estado, char atual,
            Func<char, IReadOnlyList<Atividade>> brincadeiras, // as que a letra tem (muda com a Libras)
            Func<Atividade, int> estrelas,                     // estrelas da letra atual
            IEnumerable<string> vencidas,                      // habilidades com revisão vencida, as mais fracas primeiro
            Func<char, bool> liberada, Random rng)
        {
            var regra = new Regra(dados, estado, atual);
            var lista = new List<(char, Atividade)>();
            var daLetra = brincadeiras(atual);

            // letra atual: primeiro o que falta, na ordem do ciclo
            foreach (var a in daLetra)
                if (lista.Count < DaLetra && estrelas(a) < 2) lista.Add((atual, a));
            var outras = daLetra.Where(a => a != Atividade.Conhecer).ToList();
            while (lista.Count < DaLetra) lista.Add((atual, outras[rng.Next(outras.Count)]));

            // revisões vencidas: só de letra que ela já viu
            foreach (var h in vencidas)
            {
                if (lista.Count >= Itens) break;
                if (!RevisaoDe(dados, h, out var letra, out var atividade) || letra == atual) continue;
                // o som guardado de uma letra que hoje é perguntada pela forma: a brincadeira não mexe nele e ele venceria sempre
                if (h.StartsWith("som:", StringComparison.Ordinal) && regra.PelaForma(letra)) continue;
                if (!estado.Vista(letra) || !liberada(letra) || !brincadeiras(letra).Contains(atividade)) continue;
                if (!lista.Contains((letra, atividade))) lista.Add((letra, atividade));
            }

            // desafio misturado
            var amigas = dados.Letras.Select(l => l.letra).Where(c => c != atual && estado.Amiga(c) && liberada(c)).ToList();
            while (lista.Count < Itens)
            {
                char c = amigas.Count > 0 ? amigas[rng.Next(amigas.Count)] : atual;
                var desafios = brincadeiras(c).Where(a => a == Atividade.CacaSom || a == Atividade.Estoura
                    || ((a == Atividade.Leitura || a == Atividade.Ditado) && c != atual && regra.Firme(c))).ToList();
                lista.Add((c, desafios[rng.Next(desafios.Count)]));
            }
            return lista;
        }

        /// <summary>A brincadeira que revisa a habilidade. Falso se nenhuma serve (ex.: sílaba que não é da família da letra).</summary>
        static bool RevisaoDe(Conteudo dados, string habilidade, out char letra, out Atividade atividade)
        {
            letra = '\0';
            atividade = Atividade.Conhecer;
            int i = habilidade.IndexOf(':');
            if (i < 0 || i + 1 >= habilidade.Length) return false;
            string item = habilidade.Substring(i + 1);
            switch (habilidade.Substring(0, i))
            {
                case Motor.Som: atividade = Atividade.CacaSom; break;
                case Motor.Forma: atividade = Atividade.Estoura; break;
                case Motor.Mao: atividade = Atividade.Maos; break;
                case Motor.Silaba:
                    letra = char.ToUpperInvariant(item[0]);
                    atividade = Atividade.Junta;
                    var l = dados.Letra(letra);
                    return l != null && Array.IndexOf(l.familia, item) >= 0;
                case Motor.Palavra:
                    var p = dados.Palavras.FirstOrDefault(x => x.id == item);
                    if (p == null) return false;
                    letra = p.Inicial;
                    atividade = Atividade.Leitura;
                    return true;
                default: return false;
            }
            letra = item[0];
            return dados.Letra(letra) != null;
        }
    }
}
