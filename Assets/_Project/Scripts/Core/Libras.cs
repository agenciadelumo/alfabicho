using System;
using System.Collections.Generic;
using UnityEngine;

namespace JogoDasSilabas
{
    /// <summary>
    /// As três versões do Alfabicho, escolhidas por criança:
    ///  • Português: alfabetização em português (voz e Pipoca), como sempre foi;
    ///  • Surdo: criança surda — Libras é a primeira língua (L1) e o português escrito a segunda (L2).
    ///    Tudo é sinalizado pelo intérprete, os retornos são visuais e as brincadeiras de "som"
    ///    viram brincadeiras de letra, mão e sinal;
    ///  • AprendeLibras: criança ouvinte que se alfabetiza em português e aprende Libras junto
    ///    (voz + intérprete + brincadeiras de sinal e de alfabeto manual).
    /// </summary>
    public enum Lingua
    {
        Portugues = 0,
        Surdo = 1,
        AprendeLibras = 2,
    }

    [Serializable]
    public class ClipeLibras
    {
        public string id;     // mesmo nome do áudio de voz: palavra_baleia, fala_ola, letra_a_ola, letra_a (datilologia)
        public string texto;  // português que foi sinalizado
        public string glosa;  // glosa do VLibras (ex.: "OI [EXCLAMAÇÃO] EU PIPOCA")
        public float seg;     // duração do vídeo
    }

    [Serializable]
    class ManifestoLibras
    {
        public int versao;
        public string avatar;
        public string origem;
        public ClipeLibras[] clipes = new ClipeLibras[0];
    }

    /// <summary>
    /// Sinais em Libras gravados com o avatar do VLibras (Suíte VLibras, LGPL-3.0, UFPB/Governo Federal)
    /// e guardados como vídeo em StreamingAssets/Libras/&lt;id&gt;.mp4 — funcionam sem internet, em todas
    /// as plataformas. O manifesto Resources/Data/libras.json diz quais existem e quanto duram
    /// (em WebGL/Android não dá para testar se um arquivo existe antes de tocar).
    /// As mãos do alfabeto manual (datilologia) ficam em Resources/Libras/Maos/&lt;LETRA&gt;.png.
    /// </summary>
    public static class Libras
    {
        static Dictionary<string, ClipeLibras> clipes;
        static readonly Dictionary<char, Sprite> maos = new Dictionary<char, Sprite>();
        public static string Avatar { get; private set; } = "";

        // ---------------------------------------------------------------- língua de cada criança

        /// <summary>Língua sendo experimentada na tela de criar perfil (antes de a criança existir).</summary>
        public static Lingua? Previa;

        /// <summary>Língua da criança escolhida; antes de escolher alguém, a última usada no aparelho.</summary>
        public static Lingua Atual
        {
            get
            {
                if (Previa.HasValue) return Previa.Value;
                var c = Perfis.AtualSeHouver;
                return c != null ? (Lingua)c.lingua : Padrao;
            }
        }

        /// <summary>
        /// Experimenta uma língua na tela inicial ou de criar perfil (null = volta à da criança atual).
        /// Não grava nada: quem desiste e volta não muda a língua do aparelho.
        /// </summary>
        public static void Experimentar(Lingua? l)
        {
            Previa = l;
            Interprete.I?.Atualizar();
        }

        /// <summary>Última língua escolhida no aparelho (abertura e tela de perfis antes de escolher a criança).</summary>
        public static Lingua Padrao
        {
            get => (Lingua)Mathf.Clamp(PlayerPrefs.GetInt("lingua_padrao", 0), 0, 2);
            set { PlayerPrefs.SetInt("lingua_padrao", (int)value); PlayerPrefs.Save(); }
        }

        public static bool Ativo => Atual != Lingua.Portugues;
        public static bool Surdo => Atual == Lingua.Surdo;
        public static bool AprendeLibras => Atual == Lingua.AprendeLibras;

        public static string Nome(Lingua l) => l switch
        {
            Lingua.Surdo => "Libras e português escrito",
            Lingua.AprendeLibras => "Português e aprender Libras",
            _ => "Português",
        };

        /// <summary>Nome curto (botões de escolha).</summary>
        public static string NomeCurto(Lingua l) => l switch
        {
            Lingua.Surdo => "Libras",
            Lingua.AprendeLibras => "Aprender Libras",
            _ => "Português",
        };

        public static string Descricao(Lingua l) => l switch
        {
            Lingua.Surdo => "Para crianças surdas: tudo em Libras, com o português escrito.",
            Lingua.AprendeLibras => "Para crianças ouvintes: aprende a ler e aprende Libras.",
            _ => "Alfabetização em português, com a voz da Pipoca.",
        };

        public static void Definir(Crianca c, Lingua l)
        {
            if (c == null) return;
            c.lingua = (int)l;
            Padrao = l;
            Previa = null;
            Perfis.Salvar(c);
            Interprete.I?.Atualizar();
        }

        // ---------------------------------------------------------------- vídeos dos sinais

        static void Carregar()
        {
            if (clipes != null) return;
            clipes = new Dictionary<string, ClipeLibras>();
            var txt = Resources.Load<TextAsset>("Data/libras");
            if (txt == null) return;
            try
            {
                var m = JsonUtility.FromJson<ManifestoLibras>(txt.text);
                Avatar = m?.avatar ?? "";
                if (m?.clipes != null)
                    foreach (var c in m.clipes)
                        if (c != null && !string.IsNullOrEmpty(c.id)) clipes[c.id] = c;
            }
            catch (Exception e) { Debug.LogWarning("Libras: manifesto ilegível: " + e.Message); }
        }

        public static int Quantos { get { Carregar(); return clipes.Count; } }

        public static bool Tem(string id)
        {
            Carregar();
            return !string.IsNullOrEmpty(id) && clipes.ContainsKey(id);
        }

        public static ClipeLibras Clipe(string id)
        {
            Carregar();
            return id != null && clipes.TryGetValue(id, out var c) ? c : null;
        }

        public static float Duracao(string id) => Clipe(id)?.seg ?? 0f;

        public static string Url(string id) => Application.streamingAssetsPath + "/Libras/" + id + ".mp4";

        /// <summary>
        /// Qual sinal corresponde a um áudio de voz ("Voz/palavra_bola" → "palavra_bola").
        /// Nome e som da letra (e as variações "letra_b_som_2"...) viram a letra em datilologia ("letra_b"); a soletração vira o sinal
        /// da palavra. Sílabas não têm sinal: o intérprete mostra as mãos de cada letra.
        /// </summary>
        public static string IdDaVoz(string caminho)
        {
            if (string.IsNullOrEmpty(caminho)) return null;
            string n = caminho.StartsWith("Voz/") ? caminho.Substring(4) : caminho;
            if (n.StartsWith("letra_") && (n.EndsWith("_nome") || n.EndsWith("_som") || n.Contains("_som_")))
                return n.Substring(0, "letra_".Length + 1);
            if (n.StartsWith("soletrar_")) return "palavra_" + n.Substring("soletrar_".Length);
            if (n.StartsWith("silaba_") || n.StartsWith("familia_") || n.StartsWith("sil_")) return null;
            return n;
        }

        public static string IdPalavra(Palavra p) => p == null ? null : "palavra_" + p.id;
        public static string IdLetra(char c) => "letra_" + char.ToLowerInvariant(c);

        // ---------------------------------------------------------------- alfabeto manual

        /// <summary>Mão da letra no alfabeto manual (ou null se a imagem não existir).</summary>
        public static Sprite Mao(char c)
        {
            c = char.ToUpperInvariant(Alfabeto.Normalizar(c.ToString())[0]);
            if (maos.TryGetValue(c, out var s)) return s;
            s = Resources.Load<Sprite>("Libras/Maos/" + c);
            maos[c] = s;
            return s;
        }

        /// <summary>Só as letras (sem acento, sem espaço) de um texto, para soletrar com as mãos.</summary>
        public static List<char> Letras(string texto)
        {
            var l = new List<char>();
            if (string.IsNullOrEmpty(texto)) return l;
            foreach (var ch in texto)
            {
                if (!char.IsLetter(ch)) continue;
                l.Add(char.ToUpperInvariant(Alfabeto.Normalizar(ch.ToString())[0]));
            }
            return l;
        }

        public const string Creditos = "Sinais em Libras: avatar da Suíte VLibras (UFPB / Governo Federal, LGPL-3.0)";
    }
}
