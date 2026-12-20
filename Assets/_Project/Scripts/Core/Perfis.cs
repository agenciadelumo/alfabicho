using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace JogoDasSilabas
{
    /// <summary>As brincadeiras da casa de cada letra (GDD v2, seção 3): 7 de português + 2 de Libras.</summary>
    public enum Atividade
    {
        Conhecer = 0,
        Tracar = 1,
        CacaSom = 2,
        Estoura = 3,
        Junta = 4,
        Leitura = 5,
        Ditado = 6,
        // versões em Libras (só aparecem para crianças com Lingua Surdo ou AprendeLibras)
        Sinal = 7,   // "Qual é o sinal?": vê o sinal do intérprete e acha a palavra/figura
        Maos = 8,    // "Mãos que soletram": alfabeto manual (datilologia) ↔ letras e palavras
    }

    [Serializable]
    public class Habilidade
    {
        public string id;      // "som:M", "forma:M", "silaba:ma", "palavra:mapa"
        public float p;        // P(domina) — Bayesian Knowledge Tracing
        public int caixa;      // caixa de Leitner (0 = nunca vista, 1..5)
        public int proxima;    // dia da próxima revisão
        public int acertos;
        public int erros;
    }

    [Serializable]
    public class Confusao
    {
        public string alvo;
        public string escolhido;
        public int vezes;
    }

    [Serializable]
    public class EstadoLetra
    {
        public string letra;
        public static int Total => Enum.GetValues(typeof(Atividade)).Length;
        public int[] estrelas = new int[Total];
        public bool amiga;
        public bool liberada;
        // Trilha da Pipoca (A → Z): cada letra passa por todas as brincadeiras e pelos jogos de sílabas
        public bool trilha;              // terminou a etapa desta letra na trilha
        public int passo;                // próximo passo da etapa (para continuar de onde parou)
        public int[] jogos = new int[5]; // estrelas dos jogos de sílabas desta letra (índice = Modo)
    }

    /// <summary>Tudo de uma criança. Fica só no aparelho (PlayerPrefs), nunca sai dele (LGPD).</summary>
    [Serializable]
    public class Crianca
    {
        public string id;
        public string apelido;
        public string avatar = "A";
        public int criadoDia;
        public int ultimoDia;
        public int diasSeguidos;
        public int segundosUso;
        public int sementes;
        public int palavrasLidas;
        public int tracados;
        public int missoes;
        public int missaoDia = -1;
        public int opcoes = 2;            // nº de alternativas (2..4), ajustado pelo motor
        public string sondagem = "";      // nível de escrita estimado na sondagem inicial
        public int lingua;                // Lingua: 0 português, 1 criança surda (Libras + português escrito), 2 aprender Libras
        public bool calmo;                // Modo Calmo (só "sim/não": nunca guardamos diagnóstico)
        public ConfigCalmo cfgCalmo = new ConfigCalmo(); // ajustes finos do Modo Calmo (Painel do professor)
        public List<int> recentes = new List<int>(); // últimos acertos (1) e erros (0)
        public List<string> medalhas = new List<string>();
        public List<Habilidade> habilidades = new List<Habilidade>();
        public List<Confusao> confusoes = new List<Confusao>();
        public List<EstadoLetra> letras = new List<EstadoLetra>();
        // Trilha: "uma letra por aula" faz a próxima letra esperar o adulto liberar (Painel do professor)
        public bool umaPorAula;
        public int aulaAte;               // índice (na ordem da trilha) da última letra liberada pelo adulto
        public int versaoTrilha;          // 1 = perfil já convertido para a trilha em ordem alfabética
        public int versaoCalmo;           // 1 = perfil já passou pelo Modo Calmo ligado por padrão (20/12/2026)

        /// <summary>
        /// Bichinho que representa a criança no cartão e na barra de cima: o que ela escolheu ao criar o perfil
        /// (ou trocou tocando no selo do canto). Só muda a figura: a trilha segue de A a Z para todos.
        /// Sem escolha válida, fica o bichinho da letra em que ela está na trilha.
        /// </summary>
        public Letra Avatar
        {
            get
            {
                if (Alfabeto.Letras.Count == 0) return null;
                if (!string.IsNullOrEmpty(avatar))
                    foreach (var l in Alfabeto.Letras)
                        if (l.letra == avatar) return l;
                return Dominio.LetraDaTrilha(this);
            }
        }
    }

    /// <summary>Até 6 crianças por aparelho, cada uma com um bichinho de avatar e um apelido.</summary>
    public static class Perfis
    {
        public const int Maximo = 6;
        static readonly Dictionary<string, Crianca> cache = new Dictionary<string, Crianca>();
        static Crianca atual;
        static float inicioSessao;

        public static int Hoje => (int)(DateTime.Now.Date - new DateTime(2024, 1, 1)).TotalDays;

        static List<string> Ids =>
            PlayerPrefs.GetString("perfis", "").Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).ToList();

        public static List<Crianca> Lista() => Ids.Select(Carregar).Where(c => c != null).ToList();

        public static Crianca Atual
        {
            get
            {
                if (atual != null) return atual;
                var id = PlayerPrefs.GetString("perfil_atual", "");
                atual = string.IsNullOrEmpty(id) ? null : Carregar(id);
                if (atual == null)
                {
                    // sem perfil escolhido: usa (ou cria) um perfil "Convidado", para nada quebrar
                    var l = Lista();
                    atual = l.Count > 0 ? l[0] : Criar("Amigo", "A");
                }
                return atual;
            }
        }

        public static string AtualId => Atual.id;

        /// <summary>A criança escolhida, sem criar um perfil "Amigo" se ainda não houver nenhuma.</summary>
        public static Crianca AtualSeHouver
        {
            get
            {
                if (atual != null) return atual;
                var id = PlayerPrefs.GetString("perfil_atual", "");
                return string.IsNullOrEmpty(id) ? null : (atual = Carregar(id));
            }
        }

        static Crianca Carregar(string id)
        {
            if (cache.TryGetValue(id, out var c)) return c;
            var json = PlayerPrefs.GetString("crianca_" + id, "");
            if (string.IsNullOrEmpty(json)) return null;
            try { c = JsonUtility.FromJson<Crianca>(json); }
            catch (Exception e)
            {
                // perfil corrompido não pode impedir o jogo de abrir
                Debug.LogWarning($"Perfis: não consegui ler o perfil {id}: {e.Message}");
                return null;
            }
            if (c == null) return null;
            foreach (var e in c.letras)
            {
                if (e.estrelas == null || e.estrelas.Length < EstadoLetra.Total) Array.Resize(ref e.estrelas, EstadoLetra.Total);
                if (e.jogos == null || e.jogos.Length < 5) Array.Resize(ref e.jogos, 5);
            }
            if (c.versaoTrilha < 1)
            {
                // perfis de antes da trilha: as letras amigas contam como etapas feitas (dá para jogar de novo)
                foreach (var e in c.letras) if (e.amiga) e.trilha = true;
                c.versaoTrilha = 1;
            }
            if (c.versaoCalmo < 1)
            {
                // Modo Calmo (TEA) ligado por padrão desde 20/12/2026: liga uma vez nas crianças que já existiam
                // (depois, quem desligar em Opções ou no Painel do professor fica desligado)
                c.calmo = true;
                c.cfgCalmo ??= new ConfigCalmo();
                c.versaoCalmo = 1;
            }
            cache[id] = c;
            return c;
        }

        public static Crianca Criar(string apelido, string avatar)
        {
            var ids = Ids;
            var c = new Crianca
            {
                id = Guid.NewGuid().ToString("N").Substring(0, 8),
                apelido = string.IsNullOrWhiteSpace(apelido) ? "Amigo" : apelido.Trim(),
                avatar = avatar,
                lingua = (int)(Libras.Previa ?? Libras.Padrao), // escolhida na tela de criar perfil
                calmo = Calmo.Previa ?? Calmo.Padrao,
                criadoDia = Hoje,
                ultimoDia = -1,
                versaoTrilha = 1,
                versaoCalmo = 1,
            };
            ids.Add(c.id);
            PlayerPrefs.SetString("perfis", string.Join(",", ids));
            cache[c.id] = c;
            Salvar(c);
            return c;
        }

        /// <summary>Escolhe a criança. Devolve true se ela voltou num dia novo (a Pipoca comemora).</summary>
        public static bool Selecionar(Crianca c)
        {
            var anterior = atual;
            AcumularTempo();
            if (anterior != null && anterior != c) Salvar(anterior); // o tempo somado à criança anterior não se perde
            atual = c;
            PlayerPrefs.SetString("perfil_atual", c.id);
            int hoje = Hoje;
            bool diaNovo = c.ultimoDia >= 0 && c.ultimoDia != hoje;
            if (c.ultimoDia == hoje - 1) c.diasSeguidos++;
            else if (c.ultimoDia != hoje) c.diasSeguidos = 1; // sem castigo: só recomeça a contar
            c.ultimoDia = hoje;
            inicioSessao = Time.unscaledTime;
            Salvar(c);
            Libras.Previa = null;
            Libras.Padrao = (Lingua)c.lingua;
            Calmo.Previa = null;
            Calmo.Padrao = c.calmo;
            Interprete.I?.Atualizar(); // o intérprete de Libras aparece ou some conforme a criança
            Calmo.Avisar();            // música, cenário e animações se ajustam ao Modo Calmo da criança
            return diaNovo;
        }

        /// <summary>Soma o tempo de uso da sessão (para o painel do professor).</summary>
        public static void AcumularTempo()
        {
            if (atual == null) return;
            if (inicioSessao > 0f) atual.segundosUso += Mathf.RoundToInt(Time.unscaledTime - inicioSessao);
            inicioSessao = Time.unscaledTime;
        }

        /// <summary>Volta a contar a partir de agora (o app voltou do segundo plano: aquele tempo não conta).</summary>
        public static void RecomecarContagem()
        {
            if (inicioSessao > 0f) inicioSessao = Time.unscaledTime;
        }

        public static void Salvar(Crianca c = null)
        {
            c ??= atual;
            if (c == null) return;
            PlayerPrefs.SetString("crianca_" + c.id, JsonUtility.ToJson(c));
            PlayerPrefs.Save();
        }

        public static void Apagar(Crianca c)
        {
            var ids = Ids;
            ids.Remove(c.id);
            PlayerPrefs.SetString("perfis", string.Join(",", ids));
            PlayerPrefs.DeleteKey("crianca_" + c.id);
            // o resto que é guardado por criança: estrelas da Ilha das Sílabas e vídeos já vistos
            for (int m = 0; m < Progresso.ModosPorNivel; m++)
                for (int n = 1; n <= Banco.TotalNiveis; n++)
                    PlayerPrefs.DeleteKey($"{c.id}_estrelas_{m}_{n}");
            var videos = new List<string> { Cinema.Abertura, Cinema.Encerramento, Cinema.Fase("ilha") };
            foreach (var r in Alfabeto.Regioes) videos.Add(Cinema.Fase(r.id));
            foreach (var v in videos) PlayerPrefs.DeleteKey("video_" + c.id + "_" + v);
            cache.Remove(c.id);
            if (atual == c)
            {
                atual = null;
                PlayerPrefs.DeleteKey("perfil_atual");
            }
            PlayerPrefs.Save();
        }

        public static void EsquecerCache()
        {
            cache.Clear();
            atual = null;
        }
    }
}
