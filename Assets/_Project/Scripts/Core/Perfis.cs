using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace JogoDasSilabas
{
    [Serializable]
    public class Habilidade
    {
        public string id;      // "som:M", "forma:M", "silaba:ma", "palavra:mapa"
        public float p;        // P(domina) — Bayesian Knowledge Tracing
        public int caixa;      // caixa de Leitner (0 = nunca vista, 1..5)
        public int proxima;    // dia da próxima revisão
        public int acertos;
        public int erros;
        public int primeiras;  // acertos de primeira desde a regra nova (Painel do professor)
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
        // regra da volta 1: só se cobra o que já foi ensinado (Regra)
        public bool apresentada;         // vogal vista na abertura "As cinco vogais"
        public bool jaConhece;           // o adulto marcou no Painel que a criança já conhece
        public string antesDeMarcar = ""; // os valores de antes da marca, para desmarcar devolver exatamente o que era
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
        public int opcoes = 2;            // até a versão 1 da trilha: dificuldade única. Sem uso; fica para poder voltar atrás
        public string sondagem = "";      // nível de escrita da sondagem antiga. Sem uso; fica para poder voltar atrás
        public int lingua;                // Lingua: 0 português, 1 criança surda (Libras + português escrito), 2 aprender Libras
        public bool calmo;                // Modo Calmo (só "sim/não": nunca guardamos diagnóstico)
        public ConfigCalmo cfgCalmo = new ConfigCalmo(); // ajustes finos do Modo Calmo (Painel do professor)
        public List<int> recentes = new List<int>(); // idem (hoje cada tipo de habilidade tem o seu, em ajustes)
        public List<string> medalhas = new List<string>();
        public List<Habilidade> habilidades = new List<Habilidade>();
        public List<Confusao> confusoes = new List<Confusao>();
        public List<EstadoLetra> letras = new List<EstadoLetra>();
        // Trilha: "uma letra por aula" faz a próxima letra esperar o adulto liberar (Painel do professor)
        public bool umaPorAula;
        public int aulaAte;               // índice (na ordem da trilha) da última letra liberada pelo adulto
        public int versaoTrilha;          // ver Perfis.Converter: 1 = ordem alfabética; 2 = regra "só se cobra o que já foi ensinado"
        public int versaoCalmo;           // 1 = perfil já passou pelo Modo Calmo ligado por padrão (20/12/2026)
        // regra da volta 1
        public int vogais;                // abertura "As cinco vogais": 0 não viu, 1 viu, 2 pulou
        public List<string> lidasSozinho = new List<string>(); // palavras diferentes lidas sem ajuda, de primeira
        public bool jaLe;                 // o adulto marcou "Já lê palavras simples": abre os grupos 2 e 3
        public List<Ajuste> ajustes = new List<Ajuste>();      // dificuldade de cada tipo de habilidade
        public List<string> montadas = new List<string>();     // palavras montadas com peças no Ditado
        public int adiantou;              // vezes em que pôs a vogal do pedacinho antes da hora, no Ditado
        public bool regraSurda;           // criança surda: regra nova ligada pelo adulto (desligada até a aprovação de uma pessoa surda)
        public bool avisoRegra;           // o adulto já leu o aviso "o jeito de medir mudou"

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
            if (c.versaoTrilha < VersaoTrilhaAtual && !PlayerPrefs.HasKey(ChaveAntiga(id)))
            {
                // guarda o perfil como estava: se a versão nova precisar voltar, o progresso volta junto
                PlayerPrefs.SetString(ChaveAntiga(id), json);
                Converter(c);
                Salvar(c);
            }
            else Converter(c);
            cache[id] = c;
            return c;
        }

        public const int VersaoTrilhaAtual = 2;

        static string ChaveAntiga(string id) => "crianca_" + id + "_v1";

        /// <summary>
        /// Traz um perfil salvo por uma versão anterior para a de hoje. Estrelas, passos, sementes, medalhas,
        /// amizades e caixas de revisão nunca mudam aqui. Converter duas vezes dá o mesmo resultado.
        /// </summary>
        public static void Converter(Crianca c)
        {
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
            if (c.versaoTrilha < 2)
            {
                // o jeito de medir mudou (só a primeira tentativa conta): ninguém começa acima do teto,
                // e um acerto novo já leva a letra de volta para firme
                foreach (var h in c.habilidades) h.p = Mathf.Min(h.p, Motor.Teto);
                c.versaoTrilha = 2;
            }
            if (c.versaoCalmo < 1)
            {
                // Modo Calmo (TEA) ligado por padrão desde 20/12/2026: liga uma vez nas crianças que já existiam
                // (depois, quem desligar em Opções ou no Painel do professor fica desligado)
                c.calmo = true;
                c.cfgCalmo ??= new ConfigCalmo();
                c.versaoCalmo = 1;
            }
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
                versaoTrilha = VersaoTrilhaAtual,
                versaoCalmo = 1,
                avisoRegra = true, // criança nova: nada mudou para ela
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
            PlayerPrefs.DeleteKey(ChaveAntiga(c.id));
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
