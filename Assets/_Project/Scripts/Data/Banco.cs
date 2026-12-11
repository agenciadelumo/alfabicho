using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace JogoDasSilabas
{
    [Serializable]
    public class NivelInfo
    {
        public int nivel;
        public string nome;
    }

    [Serializable]
    public class Palavra
    {
        public string id;
        public string texto;
        public string[] silabas;
        public int nivel;
        public string categoria;
        public string imagem;
        public string audio;          // palavra inteira
        public string audioSoletrar;  // "pi · pó · ca... Pipoca!"
        public string[] audioSilabas; // cada sílaba recortada, na pronúncia desta palavra
        public string[] falar;        // grafia fonética usada para gerar a voz

        public int Quantas => silabas.Length;
    }

    [Serializable]
    public class Fala
    {
        public string id;
        public string texto;
        public string audio;
    }

    [Serializable]
    class BancoJson
    {
        public int versao;
        public NivelInfo[] niveis;
        public Palavra[] palavras;
        public string[] silabas;
        public Fala[] falas;
    }

    /// <summary>Banco de palavras lido de Resources/Data/palavras.json (gerado por Tools/gerar_dados.py).</summary>
    public static class Banco
    {
        static BancoJson dados;
        static Dictionary<string, Fala> falas;
        static Dictionary<string, Palavra> porId;

        static BancoJson D
        {
            get
            {
                if (dados != null) return dados;
                var txt = Resources.Load<TextAsset>("Data/palavras");
                if (txt == null)
                {
                    Debug.LogError("Banco: Resources/Data/palavras.json não encontrado.");
                    dados = new BancoJson { niveis = new NivelInfo[0], palavras = new Palavra[0], silabas = new string[0], falas = new Fala[0] };
                }
                else dados = JsonUtility.FromJson<BancoJson>(txt.text);
                falas = dados.falas.ToDictionary(f => f.id);
                porId = dados.palavras.ToDictionary(p => p.id);
                return dados;
            }
        }

        public static IReadOnlyList<NivelInfo> Niveis => D.niveis;
        public static IReadOnlyList<Palavra> Palavras => D.palavras;
        public static IReadOnlyList<string> TodasSilabas => D.silabas;
        public static int TotalNiveis => D.niveis.Length;

        public static string NomeNivel(int nivel) =>
            D.niveis.FirstOrDefault(n => n.nivel == nivel)?.nome ?? $"Nível {nivel}";

        public static List<Palavra> DoNivel(int nivel, int minSilabas = 1) =>
            D.palavras.Where(p => p.nivel == nivel && p.Quantas >= minSilabas).ToList();

        public static Fala Fala(string id)
        {
            _ = D;
            if (id == null) return null;
            // criança surda: falas que pedem para "escutar" têm uma versão visual ("olhe", "veja o sinal")
            if (Libras.Surdo && falas.TryGetValue(id + "_surdo", out var fs)) return fs;
            return falas.TryGetValue(id, out var f) ? f : null;
        }

        public static Palavra Palavra(string id)
        {
            _ = D;
            return id != null && porId.TryGetValue(id, out var p) ? p : null;
        }

        public static Sprite Imagem(Palavra p) => string.IsNullOrEmpty(p?.imagem) ? null : Resources.Load<Sprite>(p.imagem);

        /// <summary>Sílabas parecidas com a correta (mesma consoante ou mesma vogal) para servirem de distrator.</summary>
        public static List<string> Distratores(string correta, int quantas, ICollection<string> evitar = null)
        {
            var candidatas = D.silabas.Where(s => s != correta && (evitar == null || !evitar.Contains(s))).ToList();
            char c0 = correta[0];
            char v = correta[correta.Length - 1];
            var parecidas = candidatas.Where(s => s[0] == c0 || s[s.Length - 1] == v).ToList();
            Sorteio.Embaralhar(parecidas);
            var res = parecidas.Take(quantas).ToList();
            if (res.Count < quantas)
            {
                var resto = candidatas.Except(res).ToList();
                Sorteio.Embaralhar(resto);
                res.AddRange(resto.Take(quantas - res.Count));
            }
            return res;
        }
    }

    public static class Sorteio
    {
        static readonly System.Random rng = new System.Random();

        public static void Embaralhar<T>(IList<T> lista)
        {
            for (int i = lista.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                (lista[i], lista[j]) = (lista[j], lista[i]);
            }
        }

        public static T Um<T>(IList<T> lista) => lista[rng.Next(lista.Count)];

        public static List<T> Alguns<T>(IEnumerable<T> fonte, int n)
        {
            var l = fonte.ToList();
            Embaralhar(l);
            return l.Take(n).ToList();
        }

        public static int Entre(int min, int maxExclusivo) => rng.Next(min, maxExclusivo);
    }
}
