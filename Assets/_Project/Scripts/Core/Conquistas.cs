using System;
using System.Collections.Generic;
using System.Linq;

namespace JogoDasSilabas
{
    public class Medalha
    {
        public string id;
        public string nome;
        public string descricao;
        public string icone; // ícone do kit (Icones/…)
        public Func<Crianca, bool> conquistou;
    }

    /// <summary>Medalhas (GDD v2, seção 5). Nada de punição: só celebrações.</summary>
    public static class Conquistas
    {
        static List<Medalha> todas;

        public static IReadOnlyList<Medalha> Todas
        {
            get
            {
                if (todas != null) return todas;
                todas = new List<Medalha>
                {
                    new Medalha { id = "primeira_amizade", nome = "Primeira amizade", descricao = "Fez amizade com a primeira letra", icone = "coracao",
                        conquistou = c => c.letras.Any(l => l.amiga) },
                    new Medalha { id = "primeira_palavra", nome = "Primeira palavra", descricao = "Leu a primeira palavra sozinho", icone = "album",
                        conquistou = c => c.lidasSozinho.Count >= 1 }, // sem voz e sem modelo
                    new Medalha { id = "dez_palavras", nome = "Leitor", descricao = "Leu 10 palavras", icone = "album",
                        conquistou = c => c.palavrasLidas >= 10 },
                    new Medalha { id = "cinquenta_palavras", nome = "Super leitor", descricao = "Leu 50 palavras", icone = "trofeu",
                        conquistou = c => c.palavrasLidas >= 50 },
                    new Medalha { id = "tracador", nome = "Mão de artista", descricao = "Traçou letras 10 vezes", icone = "mao",
                        conquistou = c => c.tracados >= 10 },
                    new Medalha { id = "missao", nome = "Missão cumprida", descricao = "Completou uma Missão do Dia", icone = "mapa",
                        conquistou = c => c.missoes >= 1 },
                    new Medalha { id = "tres_dias", nome = "Volta sempre", descricao = "Brincou 3 dias seguidos", icone = "semente",
                        conquistou = c => c.diasSeguidos >= 3 },
                    new Medalha { id = "cem_sementes", nome = "Jardineiro", descricao = "Juntou 100 sementes", icone = "semente",
                        conquistou = c => c.sementes >= 100 },
                };
                foreach (var r in Alfabeto.Regioes)
                {
                    var reg = r;
                    // "da Praça das Vogais" / "do Bosque Cantante" (não "de Praça…")
                    string de = !string.IsNullOrEmpty(reg.nome) && reg.nome.Split(' ')[0].EndsWith("a") ? "da " : "do ";
                    todas.Add(new Medalha
                    {
                        id = "regiao_" + reg.id, nome = reg.nome, descricao = "Fez amizade com todos " + de + reg.nome, icone = "medalha",
                        conquistou = c => reg.letras.All(L => c.letras.Any(e => e.letra == L && e.amiga)),
                    });
                }
                todas.Add(new Medalha { id = "alfabeto", nome = "Amigo do alfabeto", descricao = "Fez amizade com as 26 letras", icone = "trofeu",
                    conquistou = c => c.letras.Count(l => l.amiga) >= 26 });
                return todas;
            }
        }

        /// <summary>Confere as medalhas da criança atual e devolve as que acabou de ganhar.</summary>
        public static List<Medalha> Verificar()
        {
            var c = Perfis.Atual;
            var novas = new List<Medalha>();
            foreach (var m in Todas)
            {
                if (c.medalhas.Contains(m.id) || !m.conquistou(c)) continue;
                c.medalhas.Add(m.id);
                novas.Add(m);
            }
            return novas;
        }

        public static bool Tem(Crianca c, Medalha m) => c.medalhas.Contains(m.id);
    }
}
