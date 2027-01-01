using System.Linq;
using UnityEngine;

namespace JogoDasSilabas
{
    /// <summary>
    /// Crianças de exemplo para quem testa o jogo, com apelidos inventados. Só existem no endereço de teste
    /// (e no Editor): em alfabicho.com.br os botões do Painel não aparecem.
    /// </summary>
    public static class PerfisDeExemplo
    {
        public static bool Ligado => Application.isEditor || (Application.absoluteURL ?? "").Contains("alfabicho-teste");

        static readonly string[] Nomes = { "Teste novo", "Teste A a L", "Teste antigo", "Teste surda" };

        /// <summary>Quantos dos exemplos não existem neste aparelho.</summary>
        public static int Faltam => Nomes.Count(n => Perfis.Lista().All(c => c.apelido != n));

        /// <summary>Cria as que couberem (até 6 crianças por aparelho). Devolve quantas criou.</summary>
        public static int Criar()
        {
            int n = 0;
            if (Novo(Nomes[0], "B") != null) n++;

            // fez de A a L e acerta tudo: a casa do M já cobra palavras inteiras
            var c = Novo(Nomes[1], "L");
            if (c != null)
            {
                n++;
                foreach (var l in Dominio.Trilha.Where(l => l.C <= 'L')) Feita(c, l, 0.95f);
                c.vogais = 1;
                // o O e o U vieram da abertura das vogais: vistos e firmes, sem estrela nem amizade
                foreach (var v in new[] { "O", "U" })
                {
                    c.letras.Add(new EstadoLetra { letra = v, apresentada = true });
                    Saber(c, "forma:" + v, 0.95f);
                    Saber(c, "som:" + v, 0.95f);
                }
                c.lidasSozinho.AddRange(new[] { "bola", "dado", "dedo", "faca", "fada", "foca", "fogo", "gato" });
                foreach (var t in Motor.Tipos) c.ajustes.Add(new Ajuste { tipo = t, opcoes = Ajuste.Maximo });
                Ganhos(c, 12);
                Perfis.Salvar(c);
            }

            // já jogava antes da regra nova: passa pela mesma conversão dos perfis antigos
            c = Novo(Nomes[2], "D");
            if (c != null)
            {
                n++;
                foreach (var l in Dominio.Trilha.Where(l => l.C <= 'C')) Feita(c, l, 0.95f);
                Ganhos(c, 3);
                c.avisoRegra = false;
                c.versaoTrilha = 1;
                Perfis.Converter(c);
                Perfis.Salvar(c);
            }

            c = Novo(Nomes[3], "C");
            if (c != null)
            {
                n++;
                c.lingua = (int)Lingua.Surdo;
                Feita(c, Dominio.Trilha[0], 0.9f);
                Ganhos(c, 1);
                Perfis.Salvar(c);
            }
            return n;
        }

        /// <summary>Todas as letras feitas, para a conferência dos perfis antigos (menu Alfabicho, no Editor).</summary>
        public static Crianca DeAaZ()
        {
            var c = Novo("Teste A a Z", "Z");
            if (c == null) return null;
            foreach (var l in Dominio.Trilha) Feita(c, l, 0.95f);
            Ganhos(c, 26);
            // como um perfil da versão anterior: é a conversão dele que se confere
            c.avisoRegra = false;
            c.versaoTrilha = 1;
            Perfis.Salvar(c);
            return c;
        }

        static Crianca Novo(string apelido, string avatar)
        {
            var lista = Perfis.Lista();
            return lista.Count >= Perfis.Maximo || lista.Any(x => x.apelido == apelido) ? null : Perfis.Criar(apelido, avatar);
        }

        static void Feita(Crianca c, Letra l, float p)
        {
            bool surda = c.lingua == (int)Lingua.Surdo;
            var e = new EstadoLetra { letra = l.letra, amiga = true, trilha = true, apresentada = true };
            for (int i = 0; i < EstadoLetra.Total; i++)
                if (i < (int)Atividade.Sinal || surda) e.estrelas[i] = 3;
            if (!l.TemFamilia) e.estrelas[(int)Atividade.Junta] = 0;
            for (int i = 0; i < e.jogos.Length; i++) e.jogos[i] = 3;
            e.passo = 12;
            c.letras.Add(e);
            Saber(c, "forma:" + l.letra, p);
            Saber(c, (surda ? "mao:" : "som:") + l.letra, p);
            if (l.familia != null) foreach (var s in l.familia) Saber(c, Dominio.Silaba(s), p);
        }

        static void Saber(Crianca c, string id, float p)
        {
            if (c.habilidades.Any(h => h.id == id)) return;
            // parte já vence hoje: a Missão do Dia tem o que revisar
            c.habilidades.Add(new Habilidade { id = id, p = p, caixa = 3, proxima = Perfis.Hoje + c.habilidades.Count % 5, acertos = 6, primeiras = 6 });
        }

        static void Ganhos(Crianca c, int letras)
        {
            c.sementes = letras * 50;
            c.tracados = letras * 3;
            c.palavrasLidas = letras * 2;
        }

        /// <summary>Para testar a Missão outra vez sem esperar o dia seguinte.</summary>
        public static void AbrirMissaoDeNovo(Crianca c)
        {
            c.missaoDia = -1;
            Perfis.Salvar(c);
        }
    }
}
