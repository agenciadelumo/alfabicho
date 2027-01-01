using System;
using System.Collections.Generic;

namespace JogoDasSilabas
{
    /// <summary>
    /// As contas do motor adaptativo, num lugar só e sem nada do Unity (entram no teste automático, Tools/testes):
    ///  • domínio de cada habilidade (Bayesian Knowledge Tracing), movido só pela primeira tentativa;
    ///  • dificuldade por tipo de habilidade: 2 a 4 opções para manter perto de 80% de acerto.
    /// Responder devagar não conta contra a criança. O Modo Calmo não muda nada aqui.
    /// </summary>
    public static class Motor
    {
        public const float Inicial = 0.15f, Aprende = 0.15f, Descuido = 0.1f;
        public const float Dominada = 0.85f;   // "domina" no Painel
        public const float Firme = 0.70f;      // mínimo para a letra ser cobrada sem ajuda (cerca de 3 acertos)
        public const float Teto = 0.60f;       // quem já jogava recomeça no máximo aqui: um acerto novo leva a 0,77
        public const float JaConhece = 0.80f;  // letra que o adulto marcou como conhecida

        // tipos de habilidade: cada um tem a sua dificuldade
        public const string Som = "som", Forma = "forma", Silaba = "silaba", Palavra = "palavra",
                            Escrita = "escrita", Sinal = "sinal", Mao = "mao";
        public static readonly string[] Tipos = { Som, Forma, Silaba, Palavra, Escrita, Sinal, Mao };

        /// <summary>O domínio depois de uma resposta. opcoes = quantas alternativas havia (define a chance de chute).</summary>
        public static float Atualizar(float p, bool certo, int opcoes)
        {
            float chute = opcoes > 1 ? 1f / opcoes : 0.05f;
            float depois = certo
                ? p * (1 - Descuido) / (p * (1 - Descuido) + (1 - p) * chute)
                : p * Descuido / (p * Descuido + (1 - p) * (1 - chute));
            float novo = depois + (1 - depois) * Aprende;
            return Math.Max(0.01f, Math.Min(0.99f, novo));
        }

        /// <summary>"som:M" → "som".</summary>
        public static string TipoDe(string habilidade)
        {
            int i = habilidade.IndexOf(':');
            return i < 0 ? habilidade : habilidade.Substring(0, i);
        }
    }

    /// <summary>A dificuldade de um tipo de habilidade. Ir bem no Estoura-letra não deixa a Leitura mais difícil.</summary>
    [Serializable]
    public class Ajuste
    {
        public const int Minimo = 2, Maximo = 4;
        public string tipo;
        public int opcoes = Minimo;                  // alternativas por pergunta (2 a 4)
        public List<int> recentes = new List<int>(); // últimos acertos (1) e erros (0), só de primeira tentativa

        public int Opcoes => Math.Max(Minimo, Math.Min(Maximo, opcoes));

        public void Registrar(bool certo)
        {
            recentes.Add(certo ? 1 : 0);
            if (recentes.Count > 12) recentes.RemoveAt(0);
            if (recentes.Count < 6) return;
            int certos = 0;
            foreach (var r in recentes) certos += r;
            float taxa = (float)certos / recentes.Count;
            if (taxa > 0.88f && opcoes < Maximo) { opcoes++; recentes.Clear(); }
            else if (taxa < 0.65f && opcoes > Minimo) { opcoes--; recentes.Clear(); }
        }
    }
}
