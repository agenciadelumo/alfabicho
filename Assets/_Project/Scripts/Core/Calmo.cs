using System;
using System.Collections.Generic;
using UnityEngine;

namespace JogoDasSilabas
{
    /// <summary>
    /// Ajustes finos do Modo Calmo de cada criança. Todos começam ligados (menos os que mexem em
    /// "quando" a ajuda aparece, que ficam para o adulto decidir no Painel do professor).
    /// O autismo é diverso (há crianças que se incomodam com estímulos e outras que os procuram),
    /// por isso cada item pode ser ligado ou desligado separadamente.
    /// </summary>
    [Serializable]
    public class ConfigCalmo
    {
        public bool menosMovimento = true;    // animações suaves, nada pulsa sem parar, fundo parado
        public bool sonsSuaves = true;        // sem som de erro, sem sustos, efeitos mais baixos e sempre iguais
        public bool musicaDeFundo = false;    // música de fundo começa desligada (as canções continuam por escolha)
        public bool comemoracaoSimples = true; // sem confete nem vinheta; elogio curto e sempre igual
        public bool avisarVideos = true;      // vídeos não tocam sozinhos: a criança escolhe "Assistir"
        public bool semPressa = true;         // mais tempo em tudo; alvos ficam na tela
        public bool dicaNoPrimeiroErro = false; // mostra a dica já no 1º erro (o motor registra igual)
        public bool agendaVisual = true;      // antes de cada passo da trilha: "Agora → Depois" e a fileira dos passos
        public bool cantinho = true;          // botão do Cantinho da Calma (respirar, almofada, estrelinhas)
    }

    /// <summary>
    /// Modo Calmo (pensado para crianças autistas — TEA — e para quem prefere um jogo mais tranquilo).
    /// É um conjunto de ajustes de APRESENTAÇÃO do mesmo jogo: menos movimento, sons suaves,
    /// sem pressa, sem sustos e com tudo previsível. A pedagogia, a ordem das letras, as atividades
    /// e o motor adaptativo continuam iguais. Combina com qualquer versão de língua (Português,
    /// Libras, Aprender Libras). Fica salvo por criança, só no aparelho; guardamos apenas
    /// "calmo = sim/não", nunca diagnóstico (LGPD).
    /// Referências: WCAG 2.2 (2.2.2, 2.3.1, 2.3.3), Game Accessibility Guidelines, Xbox XAG 117,
    /// W3C COGA e as práticas do relatório NCAEP 2020 (suportes visuais, dicas, reforço).
    /// </summary>
    public static class Calmo
    {
        static readonly ConfigCalmo padraoCfg = new ConfigCalmo();

        /// <summary>Escolha feita na tela inicial ou na criação do perfil, antes de a criança ser escolhida.</summary>
        public static bool? Previa;

        /// <summary>Avisa quem precisa se ajustar na hora (música, cenário, intérprete).</summary>
        public static event Action AoMudar;

        /// <summary>
        /// Último estado usado no aparelho (vale na abertura, antes de escolher a criança). Começa ligado:
        /// desde 20/12/2026 o Modo Calmo (TEA) vem ligado (pedido da Delumo; chave nova, para valer também
        /// nos aparelhos que já tinham jogado).
        /// </summary>
        public static bool Padrao
        {
            get => PlayerPrefs.GetInt("calmo_ligado", 1) == 1;
            set { PlayerPrefs.SetInt("calmo_ligado", value ? 1 : 0); PlayerPrefs.Save(); }
        }

        public static bool Ativo
        {
            get
            {
                if (Previa.HasValue) return Previa.Value;
                var c = Perfis.AtualSeHouver;
                return c != null ? c.calmo : Padrao;
            }
        }

        public static ConfigCalmo Cfg
        {
            get
            {
                var c = Previa.HasValue ? null : Perfis.AtualSeHouver;
                if (c == null) return padraoCfg;
                c.cfgCalmo ??= new ConfigCalmo();
                return c.cfgCalmo;
            }
        }

        public static bool MenosMovimento => Ativo && Cfg.menosMovimento;
        public static bool SonsSuaves => Ativo && Cfg.sonsSuaves;
        public static bool ComemoracaoSimples => Ativo && Cfg.comemoracaoSimples;
        public static bool AvisarVideos => Ativo && Cfg.avisarVideos;
        public static bool DicaNoPrimeiroErro => Ativo && Cfg.dicaNoPrimeiroErro;
        public static bool MusicaDeFundo => !Ativo || Cfg.musicaDeFundo;
        public static bool AgendaVisual => Ativo && Cfg.agendaVisual;
        public static bool Cantinho => Ativo && Cfg.cantinho;

        /// <summary>Sem pressa: o Modo Calmo, ou a antiga chave "sem pressa" do aparelho.</summary>
        public static bool SemPressa => (Ativo && Cfg.semPressa) || Progresso.ModoCalmo;

        /// <summary>Experimenta (true/false) ou volta ao da criança atual (null). Não grava nada.</summary>
        public static void Experimentar(bool? v)
        {
            Previa = v;
            Avisar();
        }

        /// <summary>Liga ou desliga para uma criança (Opções e Painel do professor).</summary>
        public static void Definir(Crianca c, bool v)
        {
            if (c == null) { Padrao = v; Avisar(); return; }
            c.calmo = v;
            c.cfgCalmo ??= new ConfigCalmo();
            if (c == Perfis.AtualSeHouver) { Padrao = v; Previa = null; }
            Perfis.Salvar(c);
            Avisar();
        }

        public static void Avisar() => AoMudar?.Invoke();

        // ---------------------------------------------------------------- utilitários para as telas

        /// <summary>Duração de animação (mais lenta no calmo).</summary>
        public static float Dur(float d) => MenosMovimento ? d * 1.4f : d;

        /// <summary>Força de pulos, tremidas e pulsações (bem menor no calmo).</summary>
        public static float Forca(float f) => MenosMovimento ? f * 0.35f : f;

        /// <summary>Troca curvas que passam do ponto e quicam por curvas suaves.</summary>
        public static Func<float, float> Suave(Func<float, float> e)
        {
            if (!MenosMovimento || e == null) return e;
            if (e == Ease.OutBack || e == Ease.OutBounce || e == Ease.OutElastic) return Ease.OutCubic;
            return e;
        }

        /// <summary>Tempo para pensar ou agir: maior no calmo (2,5×) e na chave "sem pressa" (1,6×).</summary>
        public static float Tempo(float segundos)
        {
            if (Ativo && Cfg.semPressa) return segundos * 2.5f;
            return Progresso.ModoCalmo ? segundos * 1.6f : segundos;
        }

        /// <summary>Quantidade de enfeites (confete, brilhos) no calmo.</summary>
        public static int Qtd(int n, int maxCalmo) => MenosMovimento ? Mathf.Min(n, maxCalmo) : n;

        // sons que assustam ou chamam demais a atenção: no calmo não tocam
        static readonly HashSet<string> sonsBloqueados = new HashSet<string>
        {
            "erro", "confete", "roleta_girando", "pipoca_risada", "pipoca_pulo", "nivel_liberado",
            "transicao", "silaba_sai_buraco",
        };

        public static bool PodeSom(string nome) => !SonsSuaves || !sonsBloqueados.Contains(nome);
    }
}
