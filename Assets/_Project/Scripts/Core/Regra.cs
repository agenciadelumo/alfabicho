using System;
using System.Collections.Generic;
using System.Linq;

namespace JogoDasSilabas
{
    /// <summary>O que a regra precisa saber de cada letra (preenchido por Letra.Dados, a partir de letras.json).</summary>
    public class LetraDados
    {
        public char letra;
        public bool vogal;
        public string[] familia = new string[0];
        public bool perguntaPelaLetra; // H, K, W e Y
        public bool visitante;         // K, W e Y
        public string peca;            // "m", "qu"
        public string parecidasSom = "", parecidasForma = "";

        /// <summary>O pedaço da sílaba da família que vem depois da peça: "ma" → "a", "qua" → "a", "ai" → "i".</summary>
        public string Resto(int i) => familia[i].Substring(Math.Min(peca.Length, familia[i].Length - 1));
    }

    /// <summary>As palavras e as letras do jogo, prontas para o plano das rodadas.</summary>
    public class Conteudo
    {
        public readonly IReadOnlyList<Palavra> Palavras;
        public readonly IReadOnlyList<LetraDados> Letras;
        /// <summary>Sílabas de uma consoante e uma vogal, ou só vogal, que podem servir de peça errada.</summary>
        public readonly IReadOnlyList<string> SilabasSimples;
        readonly Dictionary<char, LetraDados> porLetra;

        public Conteudo(IEnumerable<Palavra> palavras, IEnumerable<LetraDados> letras)
        {
            Palavras = palavras.ToList();
            Letras = letras.ToList();
            porLetra = Letras.ToDictionary(l => l.letra);
            SilabasSimples = Palavras.SelectMany(p => p.silabas).Concat(Letras.Where(l => !l.vogal && !l.perguntaPelaLetra).SelectMany(l => l.familia))
                .Select(Texto.Normalizar).Where(Simples).Distinct().OrderBy(s => s, StringComparer.Ordinal).ToList();
        }

        static bool Simples(string s) =>
            !Texto.GrafiaEspecial(s) && ((s.Length == 1 && Texto.Vogal(s[0]))
                                         || (s.Length == 2 && !Texto.Vogal(s[0]) && Texto.Vogal(s[1]) && "hkwyq".IndexOf(s[0]) < 0));

        public LetraDados Letra(char c) => porLetra.TryGetValue(c, out var l) ? l : null;
    }

    /// <summary>O que a criança já fez. No jogo: Dominio.EstadoAtual. No teste: uma criança simulada.</summary>
    public interface IEstado
    {
        /// <summary>A letra já foi apresentada? (sem contar a letra do dia)</summary>
        bool Vista(char letra);
        /// <summary>Já é amiga: a criança está voltando a esta letra.</summary>
        bool Amiga(char letra);
        /// <summary>Já terminou o Ditado desta letra alguma vez (a amizade vem antes do primeiro Ditado).</summary>
        bool JaDitou(char letra);
        /// <summary>Domínio de uma habilidade: "som:M", "forma:M", "mao:M", "silaba:ma", "palavra:mapa".</summary>
        float P(string habilidade);
        /// <summary>Criança surda com a regra nova ligada: o sinal e a mão entram no lugar da voz.</summary>
        bool Surda { get; }
        /// <summary>Criança surda sem a regra nova (até uma pessoa surda fluente aprovar): o jogo pede como antes da regra.</summary>
        bool Livre { get; }
        /// <summary>Os grupos 2 e 3 já abriram (6 palavras do grupo 1 lidas sem ajuda, ou o adulto marcou "Já lê").</summary>
        bool Grupos23 { get; }
        bool LeuSozinha(string palavra);
        /// <summary>Alternativas por pergunta neste tipo de habilidade (2 a 4).</summary>
        int Opcoes(string tipo);
        /// <summary>Quantas vezes trocou a letra certa por esta outra.</summary>
        int Trocas(char certa, char escolhida);
        /// <summary>Quantas vezes a palavra já apareceu nesta sessão (para variar).</summary>
        int Usos(string palavra);
        void Usar(string palavra);
    }

    /// <summary>
    /// A regra da volta 1: só se cobra o que já foi ensinado.
    ///  • Sílaba ou letra só é pedida se todas as letras dela já foram apresentadas.
    ///  • Palavra inteira só é pedida sem ajuda se todas as letras estão firmes e o grupo dela está aberto.
    ///  • CE, CI, GE, GI, LH, NH, CH, RR, SS e S ou R entre vogais nunca são pedidos: aparecem prontos.
    /// Sem nada do Unity: entra no teste automático (Tools/testes).
    /// </summary>
    public sealed class Regra
    {
        readonly Conteudo dados;
        readonly IEstado e;
        /// <summary>A letra do dia. Conta como apresentada: a criança está na casa dela.</summary>
        public readonly char Dia;
        /// <summary>Jeito de antes da regra: qualquer sílaba pode ser pedida, e a palavra só precisa de letras vistas.</summary>
        public bool Livre => e.Livre;

        public Regra(Conteudo dados, IEstado estado, char dia)
        {
            this.dados = dados;
            e = estado;
            Dia = dia;
        }

        public bool Apresentada(char c) => Livre || Conhecida(c);

        bool Conhecida(char c) => c == Dia || e.Vista(c);

        /// <summary>H não tem som; K, W e Y são visitantes: nelas só se cobra reconhecer a letra.</summary>
        public bool SoForma(char c) => dados.Letra(c)?.perguntaPelaLetra ?? false;

        /// <summary>
        /// A resposta prova a forma da letra, não o som: letras perguntadas pela forma e, na regra nova,
        /// a criança surda em todas as letras (ela não tem prova por som).
        /// </summary>
        public bool PelaForma(char c) => SoForma(c) || (e.Surda && !Livre);

        /// <summary>O menor domínio que a letra precisa ter: forma e som (ou forma e mão, na criança surda).</summary>
        public float Dominio(char c)
        {
            float forma = e.P("forma:" + c);
            if (e.Surda) return Math.Min(forma, e.P("mao:" + c));
            return SoForma(c) ? forma : Math.Min(forma, e.P("som:" + c));
        }

        /// <summary>Firme = apresentada, e a criança reconhece a forma e o som em mais de uma brincadeira.</summary>
        public bool Firme(char c) => Conhecida(c) && (Livre || Dominio(c) >= Motor.Firme);

        public bool GrupoAberto(int g) => Livre || g == 1 || (g <= 3 && e.Grupos23);

        /// <summary>A sílaba pode ser pedida: só letras já apresentadas e sem grafia da volta 3.</summary>
        public bool PodePedir(Palavra p, int silaba) =>
            (Livre || !p.Especial(silaba)) && p.LetrasDaSilaba(silaba).All(Apresentada);

        /// <summary>A sílaba pode aparecer como peça errada.</summary>
        public bool PodeMostrarComoErrada(string silaba) => Texto.Letras(silaba).All(Apresentada);

        /// <summary>A palavra inteira pode ser pedida sem voz e sem modelo.</summary>
        public bool Pronta(Palavra p) => GrupoAberto(p.grupo) && p.Letras.All(Firme);

        /// <summary>A letra apresentada mais fraca que ainda não está firme, fora a letra do dia (ou '\0').</summary>
        public char LetraFraca(Func<char, bool> serve = null)
        {
            char pior = '\0';
            float menor = float.MaxValue;
            foreach (var l in dados.Letras)
            {
                if (l.letra == Dia || !e.Vista(l.letra) || Firme(l.letra) || (serve != null && !serve(l.letra))) continue;
                float p = Dominio(l.letra);
                if (p < menor) { menor = p; pior = l.letra; }
            }
            return pior;
        }
    }
}
