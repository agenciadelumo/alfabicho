using UnityEngine;

namespace JogoDasSilabas
{
    public enum Modo
    {
        Completar = 0,
        Montar = 1,
        PegaSilaba = 2,
        Memoria = 3,
        Roleta = 4,
    }

    /// <summary>
    /// Progresso e opções salvos só no aparelho (PlayerPrefs). Nenhum dado da criança sai do dispositivo (LGPD).
    /// </summary>
    public static class Progresso
    {
        public const int ModosPorNivel = 5;
        public const int EstrelasParaLiberar = 6; // de 15 possíveis no nível anterior

        static string K(Modo m, int nivel) => $"{Perfis.AtualId}_estrelas_{(int)m}_{nivel}"; // por criança

        public static int Estrelas(Modo m, int nivel) => PlayerPrefs.GetInt(K(m, nivel), 0);

        /// <summary>Guarda só se for recorde. Devolve true se um nível novo foi liberado agora.</summary>
        public static bool Registrar(Modo m, int nivel, int estrelas)
        {
            bool liberadoAntes = Liberado(nivel + 1);
            if (estrelas > Estrelas(m, nivel)) PlayerPrefs.SetInt(K(m, nivel), estrelas);
            PlayerPrefs.Save();
            return !liberadoAntes && nivel + 1 <= Banco.TotalNiveis && Liberado(nivel + 1);
        }

        public static int EstrelasDoNivel(int nivel)
        {
            int t = 0;
            for (int m = 0; m < ModosPorNivel; m++) t += Estrelas((Modo)m, nivel);
            return t;
        }

        public static bool Liberado(int nivel)
        {
            if (nivel <= 1 || TodosLiberados) return true;
            return EstrelasDoNivel(nivel - 1) >= EstrelasParaLiberar;
        }

        // ---- Opções ----
        public static float VolumeMusica { get => PlayerPrefs.GetFloat("vol_musica", 0.6f); set => PlayerPrefs.SetFloat("vol_musica", value); }
        public static float VolumeEfeitos { get => PlayerPrefs.GetFloat("vol_efeitos", 0.9f); set => PlayerPrefs.SetFloat("vol_efeitos", value); }
        public static float VolumeVoz { get => PlayerPrefs.GetFloat("vol_voz", 1f); set => PlayerPrefs.SetFloat("vol_voz", value); }

        /// <summary>Modo calmo: sem pressa, sílabas ficam mais tempo na tela.</summary>
        public static bool ModoCalmo { get => PlayerPrefs.GetInt("modo_calmo", 0) == 1; set => PlayerPrefs.SetInt("modo_calmo", value ? 1 : 0); }

        /// <summary>
        /// Todas as letras (e níveis) abertas: a criança entra em qualquer letra. Ligado por padrão desde 20/12/2026
        /// (pedido da Delumo; chave nova, para valer também nos aparelhos que já tinham jogado). Desliga na
        /// Área do professor, e "uma letra por aula" (Painel do professor) continua valendo mesmo ligado.
        /// </summary>
        public static bool TodosLiberados { get => PlayerPrefs.GetInt("letras_abertas", 1) == 1; set => PlayerPrefs.SetInt("letras_abertas", value ? 1 : 0); }

        public static void ApagarTudo()
        {
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
            Perfis.EsquecerCache();
        }
    }
}
