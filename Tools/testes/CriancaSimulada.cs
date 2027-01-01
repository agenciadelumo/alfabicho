using System;
using System.Collections.Generic;
using System.Linq;

namespace JogoDasSilabas.Testes
{
    /// <summary>
    /// Uma criança de mentira: joga a letra inteira, acerta com a chance dada e guarda o domínio como o jogo guarda
    /// (só a primeira tentativa de cada pergunta conta). O que cada brincadeira registra está escrito aqui como nas telas.
    /// </summary>
    public class CriancaSimulada : IEstado
    {
        public readonly Random rng;
        readonly double acerto; // 0..1; menor que zero = só chute
        public readonly Dictionary<string, float> dominio = new Dictionary<string, float>();
        readonly Dictionary<string, Ajuste> ajustes = new Dictionary<string, Ajuste>();
        readonly Dictionary<string, int> usos = new Dictionary<string, int>();
        readonly Dictionary<(char, char), int> trocas = new Dictionary<(char, char), int>();
        public readonly HashSet<char> vistas = new HashSet<char>(), amigas = new HashSet<char>();
        public readonly HashSet<string> lidas = new HashSet<string>();
        public bool jaLe;

        public CriancaSimulada(Random rng, double acerto) { this.rng = rng; this.acerto = acerto; }

        public bool Surda { get; set; }
        public bool Livre { get; set; }
        public bool Vista(char c) => vistas.Contains(c);
        public bool Amiga(char c) => amigas.Contains(c);
        public bool JaDitou(char c) => ditadas.Contains(c);
        public readonly HashSet<char> ditadas = new HashSet<char>();
        public float P(string h) => dominio.TryGetValue(h, out var p) ? p : 0f;
        public bool Grupos23 => jaLe || lidas.Count(id => Dados.P(id).grupo == 1) >= 6;
        public bool LeuSozinha(string p) => lidas.Contains(p);
        public int Opcoes(string tipo) => ajustes.TryGetValue(tipo, out var a) ? a.Opcoes : 2;
        public int Trocas(char a, char b) => trocas.TryGetValue((a, b), out var n) ? n : 0;
        public int Usos(string p) => usos.TryGetValue(p, out var n) ? n : 0;
        public void Usar(string p) => usos[p] = Usos(p) + 1;

        public bool Responder(string hab, int opcoes, string tipo = null)
        {
            bool certo = rng.NextDouble() < (acerto < 0 ? 1.0 / opcoes : acerto);
            dominio[hab] = Motor.Atualizar(dominio.TryGetValue(hab, out var p) ? p : Motor.Inicial, certo, opcoes);
            tipo ??= Motor.TipoDe(hab);
            if (!ajustes.TryGetValue(tipo, out var a)) ajustes[tipo] = a = new Ajuste { tipo = tipo };
            a.Registrar(certo);
            return certo;
        }

        void Trocou(char certa, List<string> erradas)
        {
            if (erradas.Count == 0 || erradas[0].Length != 1) return;
            var k = (certa, erradas[rng.Next(erradas.Count)][0]);
            trocas[k] = Trocas(k.Item1, k.Item2) + 1;
        }

        /// <summary>H, K, W e Y; e, na criança surda com a regra nova, todas as letras.</summary>
        bool PelaForma(char c) => "HKWY".IndexOf(c) >= 0 || (Surda && !Livre);

        // --- o que cada brincadeira registra ---

        public void Abertura()
        {
            foreach (char v in "AEIOU") vistas.Add(v);
            foreach (char v in "AEIOU")
            {
                // uma resposta só, que vale para a forma e para o som (ou a mão, na criança surda)
                bool certo = rng.NextDouble() < (acerto < 0 ? 0.5 : acerto);
                foreach (var h in new[] { "forma:" + v, (Surda ? "mao:" : "som:") + v })
                    dominio[h] = Motor.Atualizar(dominio.TryGetValue(h, out var p) ? p : Motor.Inicial, certo, 2);
            }
        }

        public void Tracar(char c)
        {
            for (int i = 0; i < 2; i++) // traço torto não conta contra a letra
                if (acerto < 0 || rng.NextDouble() < acerto) dominio["forma:" + c] = Motor.Atualizar(dominio.TryGetValue("forma:" + c, out var p) ? p : Motor.Inicial, true, 3);
        }

        public void CacaSom(List<RodadaPlano> rs)
        {
            foreach (var r in rs)
                if (!Responder((PelaForma(r.letra) ? "forma:" : "som:") + r.letra, r.palavrasErradas.Count + 1))
                    Trocou(r.letra, r.palavrasErradas.Select(p => p.Inicial.ToString()).ToList());
        }

        public void Estoura(List<RodadaPlano> rs)
        {
            foreach (var r in rs) if (!Responder("forma:" + r.letra, 4)) Trocou(r.letra, r.erradas);
        }

        public void Junta(List<RodadaPlano> rs)
        {
            foreach (var r in rs.Where(r => r.conta))
            {
                int n = r.erradas.Count + 1;
                if (r.pedeConsoante) { Responder((PelaForma(r.letra) ? "forma:" : "som:") + r.letra, n); continue; }
                string silaba = Dados.Conteudo.Letra(r.letra).familia[r.item];
                if (Responder("silaba:" + silaba, n)) SomDaVogal(Texto.Simples(r.certa[0]), n);
            }
        }

        void SomDaVogal(char v, int n) { if (!Surda) dominio["som:" + v] = Motor.Atualizar(dominio.TryGetValue("som:" + v, out var p) ? p : Motor.Inicial, true, n); }

        public void Leitura(List<RodadaPlano> rs)
        {
            foreach (var r in rs)
            {
                bool so = r.ajuda == Ajuda.Nenhuma;
                if (Responder((so ? "palavra:" : "ouvida:") + r.palavra.id, r.palavrasErradas.Count + 1, Motor.Palavra) && so) lidas.Add(r.palavra.id);
            }
        }

        public void Ditado(List<RodadaPlano> rs)
        {
            foreach (var r in rs)
            {
                int n = r.erradas.Count + 1;
                if (r.degrau == Degrau.Letra) Responder((PelaForma(r.letra) ? "forma:" : "som:") + r.letra, n, Motor.Escrita);
                else if (r.degrau == Degrau.Silaba) Responder("silaba:" + Texto.Normalizar(r.certa), n, Motor.Escrita);
                else Responder("palavra:" + r.palavra.id, r.palavra.texto.Length + r.erradas.Count, Motor.Escrita);
            }
        }

        public void Silabas(List<RodadaPlano> rs)
        {
            foreach (var r in rs.Where(r => r.conta)) Responder("silaba:" + Texto.Normalizar(r.certa), r.erradas.Count + 1);
        }

        public void Maos(char c) { for (int i = 0; i < 4; i++) Responder("mao:" + c, Opcoes(Motor.Mao)); }

        public void Concluir(char c) => amigas.Add(c);
    }
}
