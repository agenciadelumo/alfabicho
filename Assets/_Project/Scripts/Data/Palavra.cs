using System;

namespace JogoDasSilabas
{
    /// <summary>
    /// Uma palavra do banco (Resources/Data/palavras.json, gerado por Tools/gerar_dados.py).
    /// Sem nada do Unity: este arquivo também entra no teste automático (Tools/testes).
    /// </summary>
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
        public int grupo = 4;         // 1 a 4, do mais simples ao mais difícil (ver Regra)
        public bool[] especial;       // por sílaba: grafia que a volta 1 nunca pede (CE, GI, LH, RR, S e R entre vogais...)
        public bool ambigua;          // a figura lembra outra coisa (unha = mão): não é resposta se houver outra

        public int Quantas => silabas.Length;

        public bool Especial(int silaba) => especial != null && silaba < especial.Length && especial[silaba];

        // letras (sem acento, maiúsculas) já calculadas: o plano das rodadas consulta muitas vezes
        char[] letras;
        char[][] letrasDaSilaba;

        /// <summary>As letras da palavra, sem acento e sem repetir.</summary>
        public char[] Letras => letras ??= Texto.Letras(texto);

        public char[] LetrasDaSilaba(int i)
        {
            letrasDaSilaba ??= new char[silabas.Length][];
            return letrasDaSilaba[i] ??= Texto.Letras(silabas[i]);
        }

        public char Inicial => Letras[0];

        public bool Tem(char letra) => Array.IndexOf(Letras, letra) >= 0;
    }
}
