using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace JogoDasSilabas
{
    /// <summary>Um traço da letra bastão: pontos normalizados (0..1, y para cima) [x0,y0,x1,y1…].</summary>
    [Serializable]
    public class Traco
    {
        public float[] p;
        public int Pontos => p.Length / 2;
        public Vector2 Ponto(int i) => new Vector2(p[i * 2], p[i * 2 + 1]);
    }

    /// <summary>Uma letra da Vila: o bichinho, o som, a família silábica, as palavras e o traçado.</summary>
    [Serializable]
    public class Letra
    {
        public string letra;
        public string minuscula;
        public int ordem;
        public string regiao;
        public string animal;
        public string nome;
        public string artigo;
        public string cor;
        public bool vogal;
        public bool estrangeira;
        public string imagem;
        public string apresentacao;
        public string som;
        public string audioApresentacao;
        public string audioSom;
        public string audioNome;
        public string[] sonsExtras;      // "A! Aaaa, de asa!": outras palavras para o som da letra
        public string[] audioSonsExtras;
        [NonSerialized] int ultimoSom = -1;
        public string[] familia;
        public string[] audioFamilia;
        public string[] palavras;
        public Traco[] tracos;
        // regra da volta 1 (Regra, Plano)
        public string pergunta = "som";  // "letra" em H, K, W e Y: a pergunta é pela letra, não pelo som
        public bool visitante;           // K, W e Y: letras que vieram de longe, com poucas palavras
        public string peca;              // peça pronta do Junta-junta ("qu" no Q)
        public bool somPulado;           // a fala do som não serve: toca o nome da letra e a palavra do bicho (K)
        public string parecidasSom;      // letras de som vizinho: só entram como opção errada com 4 opções
        public string parecidasForma;    // letras de desenho vizinho: idem

        public char C => letra[0];
        public Color Cor => Cores.Hex(cor);
        public Sprite Sprite => string.IsNullOrEmpty(imagem) ? null : Arte.Carregar(imagem);
        public bool TemFamilia => familia != null && familia.Length > 0;

        /// <summary>
        /// Som da letra para falar agora. Varia a palavra de exemplo ("de abelha", "de asa", "de abacaxi"...),
        /// sem repetir a da vez anterior. No Modo Calmo fica sempre a frase do bicho (previsível).
        /// A sondagem usa <see cref="audioSom"/> direto, para medir sempre do mesmo jeito.
        /// </summary>
        public (string audio, string texto) SomDaVez()
        {
            int n = audioSonsExtras == null || sonsExtras == null ? 0 : Mathf.Min(audioSonsExtras.Length, sonsExtras.Length);
            if (n == 0 || Calmo.Ativo) return (audioSom, som);
            int i;
            do i = UnityEngine.Random.Range(-1, n); while (i == ultimoSom);
            ultimoSom = i;
            return i < 0 ? (audioSom, som) : (audioSonsExtras[i], sonsExtras[i]);
        }

        /// <summary>Palavras da letra (inclui o próprio bicho).</summary>
        public List<Palavra> Palavras()
        {
            var l = new List<Palavra>();
            var bicho = Banco.Palavra(animal);
            if (bicho != null) l.Add(bicho);
            foreach (var id in palavras ?? new string[0])
            {
                var p = Banco.Palavra(id);
                if (p != null && !l.Contains(p)) l.Add(p);
            }
            return l;
        }

        /// <summary>O que o núcleo da regra precisa saber desta letra (sem nada do Unity).</summary>
        public LetraDados Dados() => new LetraDados
        {
            letra = C, vogal = vogal, familia = familia ?? new string[0], perguntaPelaLetra = pergunta == "letra",
            visitante = visitante, peca = string.IsNullOrEmpty(peca) ? minuscula : peca,
            parecidasSom = parecidasSom ?? "", parecidasForma = parecidasForma ?? "",
        };

        /// <summary>"o Miro, o macaco" / "a Aninha, a abelha".</summary>
        public string NomeCompleto
        {
            get
            {
                var bicho = Banco.Palavra(animal);
                return $"{nome}, {(artigo == "a" ? "a" : "o")} {(bicho != null ? bicho.texto : animal)}";
            }
        }
    }

    [Serializable]
    public class Regiao
    {
        public string id;
        public string nome;
        public string[] letras;
        public string cenario;
        public float[] mapa;

        public Vector2 PosicaoMapa => mapa != null && mapa.Length == 2 ? new Vector2(mapa[0], mapa[1]) : new Vector2(0.5f, 0.5f);
    }

    [Serializable]
    class LetrasJson
    {
        public int versao;
        public Regiao[] regioes;
        public Regiao ilha;
        public Letra[] letras;
    }

    /// <summary>A Vila das Letras (mundo do Alfabicho): lida de Resources/Data/letras.json (gerado por Tools/gerar_letras.py).</summary>
    public static class Alfabeto
    {
        static LetrasJson dados;
        static Dictionary<char, Letra> porLetra;

        static LetrasJson D
        {
            get
            {
                if (dados != null) return dados;
                var txt = Resources.Load<TextAsset>("Data/letras");
                if (txt == null)
                {
                    Debug.LogError("Alfabeto: Resources/Data/letras.json não encontrado.");
                    dados = new LetrasJson { regioes = new Regiao[0], letras = new Letra[0], ilha = new Regiao() };
                }
                else dados = JsonUtility.FromJson<LetrasJson>(txt.text);
                dados.letras = dados.letras.OrderBy(l => l.ordem).ToArray();
                porLetra = dados.letras.ToDictionary(l => l.C);
                return dados;
            }
        }

        /// <summary>Letras na ordem de ensino (vogais, depois consoantes contínuas…).</summary>
        public static IReadOnlyList<Letra> Letras => D.letras;
        public static IReadOnlyList<Regiao> Regioes => D.regioes;
        public static Regiao Ilha => D.ilha;

        public static Letra Get(char c)
        {
            _ = D;
            return porLetra.TryGetValue(char.ToUpperInvariant(c), out var l) ? l : null;
        }

        public static Regiao Regiao(string id) => D.regioes.FirstOrDefault(r => r.id == id);

        public static List<Letra> DaRegiao(Regiao r) => r.letras.Select(s => Get(s[0])).Where(l => l != null).ToList();

        /// <summary>Tira acentos e cedilha e põe em minúsculas: "Pão" → "pao".</summary>
        public static string Normalizar(string t) => Texto.Normalizar(t);

        /// <summary>Letras (sem acento) usadas numa palavra.</summary>
        public static HashSet<char> LetrasDe(Palavra p) => new HashSet<char>(p.Letras);

        /// <summary>A primeira letra (sem acento) da palavra.</summary>
        public static char Inicial(Palavra p) => p.Inicial;

        /// <summary>Todas as palavras que começam com a letra.</summary>
        public static List<Palavra> ComecamCom(char c) => Banco.Palavras.Where(p => Inicial(p) == char.ToUpperInvariant(c)).ToList();
    }
}
