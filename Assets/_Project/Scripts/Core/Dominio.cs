using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace JogoDasSilabas
{
    /// <summary>
    /// Motor adaptativo (GDD v2, seção 4):
    ///  • Bayesian Knowledge Tracing por habilidade (som:M, forma:M, silaba:ma, palavra:mapa);
    ///  • revisão espaçada em caixas de Leitner (1, 2, 4, 8, 16 dias);
    ///  • dificuldade dinâmica: 2 a 4 alternativas para manter ~80% de acerto;
    ///  • pares de confusão (b×d, p×b, f×v, m×n…) viram distratores e revisões;
    ///  • palavras decodificáveis (só com letras conhecidas) e a Missão do Dia.
    /// </summary>
    public static class Dominio
    {
        // parâmetros do BKT
        const float PInicial = 0.15f, PAprende = 0.15f, PDescuido = 0.1f;
        public const float Dominada = 0.85f;
        static readonly int[] IntervaloLeitner = { 0, 1, 2, 4, 8, 16 };

        /// <summary>Pares clássicos de confusão visual ou sonora no português.</summary>
        static readonly string[] ParesClassicos = { "BD", "PB", "PQ", "DT", "FV", "MN", "SZ", "CG", "JG", "XC", "UV", "EA", "OU", "LR" };

        static Crianca C => Perfis.Atual;

        // ------------------------------------------------------------------ habilidades

        public static Habilidade Hab(string id)
        {
            var h = C.habilidades.FirstOrDefault(x => x.id == id);
            if (h == null)
            {
                h = new Habilidade { id = id, p = PInicial };
                C.habilidades.Add(h);
            }
            return h;
        }

        public static float P(string id) => C.habilidades.FirstOrDefault(x => x.id == id)?.p ?? 0f;

        public static string Som(Letra l) => "som:" + l.letra;
        public static string Forma(Letra l) => "forma:" + l.letra;
        public static string Silaba(string s) => "silaba:" + s.ToLowerInvariant();
        public static string PalavraId(Palavra p) => "palavra:" + p.id;

        /// <summary>
        /// Registra uma resposta. opcoes = nº de alternativas (define a chance de chute);
        /// resposta certa mas muito lenta conta menos; "escolhido" alimenta os pares de confusão.
        /// </summary>
        public static void Registrar(string habilidade, bool certo, int opcoes, float segundos, string escolhido = null)
        {
            var h = Hab(habilidade);
            float chute = opcoes > 1 ? 1f / opcoes : 0.05f;
            float p = h.p;
            float post = certo
                ? p * (1 - PDescuido) / (p * (1 - PDescuido) + (1 - p) * chute)
                : p * PDescuido / (p * PDescuido + (1 - p) * (1 - chute));
            float novo = post + (1 - post) * PAprende;
            if (certo && segundos > 10f) novo = Mathf.Lerp(p, novo, 0.5f); // acerto demorado: evidência mais fraca
            h.p = Mathf.Clamp(novo, 0.01f, 0.99f);

            int hoje = Perfis.Hoje;
            if (certo)
            {
                h.acertos++;
                if (h.p >= 0.7f) h.caixa = Mathf.Min(h.caixa + 1, 5);
                else h.caixa = Mathf.Max(h.caixa, 1);
                h.proxima = hoje + IntervaloLeitner[h.caixa];
            }
            else
            {
                h.erros++;
                h.caixa = 1;
                h.proxima = hoje; // volta logo para revisão
                if (!string.IsNullOrEmpty(escolhido))
                {
                    string alvo = habilidade.Substring(habilidade.IndexOf(':') + 1);
                    var cf = C.confusoes.FirstOrDefault(x => x.alvo == alvo && x.escolhido == escolhido);
                    if (cf == null) C.confusoes.Add(cf = new Confusao { alvo = alvo, escolhido = escolhido });
                    cf.vezes++;
                }
            }

            // janela de acertos recentes → dificuldade dinâmica
            C.recentes.Add(certo ? 1 : 0);
            if (C.recentes.Count > 12) C.recentes.RemoveAt(0);
            if (C.recentes.Count >= 6)
            {
                float taxa = (float)C.recentes.Sum() / C.recentes.Count;
                if (taxa > 0.88f && C.opcoes < 4) { C.opcoes++; C.recentes.Clear(); }
                else if (taxa < 0.65f && C.opcoes > 2) { C.opcoes--; C.recentes.Clear(); }
            }
        }

        /// <summary>Quantas alternativas mostrar agora (2..4).</summary>
        public static int Opcoes => Mathf.Clamp(C.opcoes, 2, 4);

        /// <summary>Habilidades com revisão vencida (caixas de Leitner), as mais fracas primeiro.</summary>
        public static List<Habilidade> Vencidas() =>
            C.habilidades.Where(h => h.caixa > 0 && h.proxima <= Perfis.Hoje).OrderBy(h => h.p).ToList();

        // ------------------------------------------------------------------ letras

        public static EstadoLetra Estado(Letra l)
        {
            var e = C.letras.FirstOrDefault(x => x.letra == l.letra);
            if (e == null)
            {
                e = new EstadoLetra { letra = l.letra };
                C.letras.Add(e);
            }
            return e;
        }

        public static bool Amiga(Letra l) => C.letras.FirstOrDefault(x => x.letra == l.letra)?.amiga ?? false;

        // ------------------------------------------------------------------ trilha da Pipoca (A → Z)
        // Decidido pela Delumo em 15/12/2026: a Pipoca conduz a criança pelas letras em ordem alfabética,
        // uma etapa por letra, com todas as brincadeiras da letra e depois os jogos de sílabas.

        static List<Letra> trilha;
        static List<Letra> ListaTrilha => trilha ??= Alfabeto.Letras.OrderBy(x => x.letra, System.StringComparer.Ordinal).ToList();

        /// <summary>As 26 letras na ordem da trilha (alfabética).</summary>
        public static IReadOnlyList<Letra> Trilha => ListaTrilha;

        public static int IndiceTrilha(Letra l) => ListaTrilha.IndexOf(l);

        /// <summary>Jogos de sílabas que entram no fim de cada etapa, nesta ordem.</summary>
        public static readonly Modo[] JogosDaTrilha = { Modo.Memoria, Modo.Roleta, Modo.Montar, Modo.Completar, Modo.PegaSilaba };

        /// <summary>Um passo da etapa: uma brincadeira da casa da letra ou um jogo de sílabas.</summary>
        public struct Passo
        {
            public bool jogo;
            public Atividade atividade;
            public Modo modo;
        }

        /// <summary>Os passos da etapa da letra: todas as brincadeiras disponíveis e depois os 5 jogos de sílabas.</summary>
        public static List<Passo> Passos(Letra l)
        {
            var lista = Atividades(l).Select(a => new Passo { atividade = a }).ToList();
            lista.AddRange(JogosDaTrilha.Select(m => new Passo { jogo = true, modo = m }));
            return lista;
        }

        public static bool TrilhaFeita(Letra l) => TrilhaFeita(C, l);

        public static bool TrilhaFeita(Crianca c, Letra l) => c.letras.FirstOrDefault(x => x.letra == l.letra)?.trilha ?? false;

        /// <summary>A etapa anterior terminou, mas a letra espera o adulto liberar ("uma letra por aula").</summary>
        public static bool EsperandoAula(Letra l)
        {
            int i = IndiceTrilha(l);
            // "uma letra por aula" é escolha do adulto para esta criança: vale mesmo com todas as letras abertas
            if (i <= 0 || !C.umaPorAula || i <= C.aulaAte) return false;
            var e = C.letras.FirstOrDefault(x => x.letra == l.letra);
            if (e != null && (e.liberada || e.trilha)) return false;
            return TrilhaFeita(Trilha[i - 1]);
        }

        /// <summary>Libera a próxima letra da trilha (botão do Painel do professor). Devolve a letra liberada.</summary>
        public static Letra LiberarProximaAula(Crianca c)
        {
            int i = ListaTrilha.FindIndex(l => !TrilhaFeita(c, l));
            if (i < 0) return null;
            c.aulaAte = Mathf.Max(c.aulaAte, i);
            Perfis.Salvar(c);
            return Trilha[i];
        }

        /// <summary>A letra em que a criança está na trilha (painel do professor e cartão do perfil).</summary>
        public static Letra LetraDaTrilha(Crianca c) => Trilha.FirstOrDefault(l => !TrilhaFeita(c, l)) ?? Trilha.Last();

        public static bool Liberada(Letra l)
        {
            int i = IndiceTrilha(l);
            if (i <= 0) return true;
            var e = C.letras.FirstOrDefault(x => x.letra == l.letra);
            if (e != null && (e.liberada || e.trilha)) return true;
            // com "uma letra por aula" (Painel do professor) a criança segue a ordem e espera o adulto liberar
            if (C.umaPorAula) return TrilhaFeita(Trilha[i - 1]) && i <= C.aulaAte;
            // todas as letras abertas (padrão desde 20/12/2026): entra em qualquer uma; a Pipoca sugere A → Z
            if (Progresso.TodosLiberados) return true;
            return TrilhaFeita(Trilha[i - 1]);
        }

        public static bool RegiaoLiberada(Regiao r) => Alfabeto.DaRegiao(r).Any(Liberada);
        public static bool RegiaoCompleta(Regiao r) => Alfabeto.DaRegiao(r).All(Amiga);
        public static int AmigasNaRegiao(Regiao r) => Alfabeto.DaRegiao(r).Count(Amiga);
        public static int TotalAmigas => Alfabeto.Letras.Count(Amiga);

        /// <summary>Domínio médio da letra (0..1) para o anel em volta do bichinho e o mapa de calor.</summary>
        public static float DominioLetra(Letra l)
        {
            var e = C.letras.FirstOrDefault(x => x.letra == l.letra);
            if (e == null) return 0f;
            float est = e.estrelas.Sum() / (3f * Atividades(l).Count); // letras sem Junta-junta (K, W, Y) também chegam a 100%
            float bkt = (P(Som(l)) + P(Forma(l))) / 2f;
            return Mathf.Clamp01(e.amiga ? Mathf.Max(0.5f, (est + bkt) / 2f) : (est + bkt) / 2f);
        }

        public static bool Disponivel(Letra l, Atividade a)
        {
            switch (a)
            {
                case Atividade.Tracar: return l.tracos != null && l.tracos.Length > 0;
                case Atividade.Junta: return l.TemFamilia;
                case Atividade.Ditado: return l.Palavras().Any(p => p.texto.Length <= 6);
                case Atividade.Sinal: return Libras.Ativo && l.Palavras().Count(p => Libras.Tem(Libras.IdPalavra(p))) >= 1;
                case Atividade.Maos: return Libras.Ativo && Libras.Mao(l.C) != null;
                default: return true;
            }
        }

        public static List<Atividade> Atividades(Letra l) =>
            System.Enum.GetValues(typeof(Atividade)).Cast<Atividade>().Where(a => Disponivel(l, a)).ToList();

        public class Retorno
        {
            public bool novaAmizade;
            public bool regiaoCompleta;
            public int sementes;
            public List<Medalha> medalhas = new List<Medalha>();
        }

        /// <summary>
        /// Guarda as estrelas de uma atividade. Amizade = Conhecer + Traçar + 2 outras com ≥1 estrela
        /// (letras sem traçado precisam de 3 outras). A amizade libera a figurinha e a próxima letra.
        /// </summary>
        public static Retorno Concluir(Letra l, Atividade a, int estrelas)
        {
            var r = new Retorno();
            var e = Estado(l);
            e.estrelas[(int)a] = Mathf.Max(e.estrelas[(int)a], estrelas);
            r.sementes = estrelas * 5;
            C.sementes += r.sementes;
            if (a == Atividade.Tracar) C.tracados++;

            if (!e.amiga)
            {
                bool conhecer = e.estrelas[(int)Atividade.Conhecer] > 0;
                bool tracar = !Disponivel(l, Atividade.Tracar) || e.estrelas[(int)Atividade.Tracar] > 0;
                int outras = Enumerable.Range(2, e.estrelas.Length - 2).Count(i => e.estrelas[i] > 0);
                int precisa = Disponivel(l, Atividade.Tracar) ? 2 : 3;
                // nas versões em Libras, a amizade também pede uma brincadeira de Libras
                bool libras = !(Disponivel(l, Atividade.Sinal) || Disponivel(l, Atividade.Maos))
                              || e.estrelas[(int)Atividade.Sinal] > 0 || e.estrelas[(int)Atividade.Maos] > 0;
                if (conhecer && tracar && outras >= precisa && libras)
                {
                    e.amiga = true;
                    r.novaAmizade = true;
                    C.sementes += 20;
                    r.sementes += 20;
                    var reg = Alfabeto.Regiao(l.regiao);
                    r.regiaoCompleta = reg != null && RegiaoCompleta(reg);
                }
            }
            r.medalhas = Conquistas.Verificar();
            Perfis.Salvar();
            return r;
        }

        // ------------------------------------------------------------------ escolhas inteligentes

        /// <summary>Letra em que a criança está na trilha (a primeira liberada cuja etapa ainda não terminou).</summary>
        public static Letra LetraAtual() =>
            Trilha.FirstOrDefault(l => Liberada(l) && !TrilhaFeita(l))
            ?? Trilha.LastOrDefault(TrilhaFeita) ?? Trilha[0];

        /// <summary>Guarda as estrelas de um jogo de sílabas feito na trilha.</summary>
        public static int ConcluirJogo(Letra l, Modo m, int estrelas)
        {
            var e = Estado(l);
            if (e.jogos == null || e.jogos.Length < 5) System.Array.Resize(ref e.jogos, 5);
            e.jogos[(int)m] = Mathf.Max(e.jogos[(int)m], estrelas);
            int sementes = estrelas * 5;
            C.sementes += sementes;
            Perfis.Salvar();
            return sementes;
        }

        /// <summary>Letras conhecidas: amigas ou já apresentadas (Conhecer feito).</summary>
        public static HashSet<char> Conhecidas()
        {
            var s = new HashSet<char>();
            foreach (var e in C.letras)
                if (e.amiga || e.estrelas[(int)Atividade.Conhecer] > 0) s.Add(e.letra[0]);
            return s;
        }

        /// <summary>Palavras que dá para ler só com letras conhecidas (+ a letra de agora). Cresce a cada amizade.</summary>
        public static List<Palavra> Decodificaveis(Letra contendo = null, int maxLetras = 99)
        {
            var conhecidas = Conhecidas();
            if (contendo != null) conhecidas.Add(contendo.C);
            return Banco.Palavras.Where(p =>
            {
                var ls = Alfabeto.LetrasDe(p);
                return p.texto.Length <= maxLetras && ls.All(conhecidas.Contains) && (contendo == null || ls.Contains(contendo.C));
            }).ToList();
        }

        /// <summary>
        /// Letras para servir de distrator: primeiro as que a criança já confundiu com esta,
        /// depois os pares clássicos, depois letras conhecidas e por fim quaisquer.
        /// </summary>
        public static List<Letra> Distratoras(Letra alvo, int quantas)
        {
            var res = new List<Letra>();
            void Add(char c)
            {
                var l = Alfabeto.Get(c);
                if (l != null && l != alvo && !res.Contains(l) && res.Count < quantas) res.Add(l);
            }
            foreach (var cf in C.confusoes.Where(x => x.alvo == alvo.letra).OrderByDescending(x => x.vezes))
                if (cf.escolhido.Length == 1) Add(cf.escolhido[0]);
            foreach (var par in ParesClassicos)
            {
                if (par[0] == alvo.C) Add(par[1]);
                else if (par[1] == alvo.C) Add(par[0]);
            }
            var conhecidas = Conhecidas().ToList();
            Sorteio.Embaralhar(conhecidas);
            foreach (var c in conhecidas) Add(c);
            var todas = Alfabeto.Letras.Select(l => l.C).ToList();
            Sorteio.Embaralhar(todas);
            foreach (var c in todas) Add(c);
            // não deixa sempre o mesmo par na frente
            if (res.Count > 1 && Random.value < 0.3f) Sorteio.Embaralhar(res);
            return res.Take(quantas).ToList();
        }

        /// <summary>
        /// Missão do Dia: 6 atividades. ~60% da letra atual, ~30% revisões vencidas, ~10% desafio.
        /// </summary>
        public static List<(Letra letra, Atividade atividade)> Missao()
        {
            var lista = new List<(Letra, Atividade)>();
            var atual = LetraAtual();
            var e = Estado(atual);

            // letra atual: primeiro o que falta para a amizade, na ordem do ciclo
            foreach (var a in Atividades(atual))
            {
                if (lista.Count >= 4) break;
                if (e.estrelas[(int)a] < 2) lista.Add((atual, a));
            }
            while (lista.Count < 4)
                lista.Add((atual, Sorteio.Um(Atividades(atual).Where(a => a != Atividade.Conhecer).ToList())));

            // revisões vencidas
            foreach (var h in Vencidas())
            {
                if (lista.Count >= 6) break;
                var rev = RevisaoDe(h);
                // só revisões que dá para jogar (ex.: "silaba:" de letra sem família não vira Junta-junta)
                if (rev.letra != null && rev.letra != atual && !lista.Contains(rev)
                    && Liberada(rev.letra) && Disponivel(rev.letra, rev.atividade)) lista.Add(rev);
            }

            // desafio misturado
            var amigas = Alfabeto.Letras.Where(Amiga).ToList();
            while (lista.Count < 6)
            {
                if (amigas.Count == 0)
                {
                    lista.Add((atual, Sorteio.Um(new[] { Atividade.CacaSom, Atividade.Estoura })));
                    continue;
                }
                var l = Sorteio.Um(amigas);
                var desafios = new[] { Atividade.Leitura, Atividade.Ditado, Atividade.CacaSom }.Where(a => Disponivel(l, a)).ToList();
                lista.Add((l, desafios.Count > 0 ? Sorteio.Um(desafios) : Atividade.Leitura));
            }
            return lista;
        }

        static (Letra letra, Atividade atividade) RevisaoDe(Habilidade h)
        {
            var partes = h.id.Split(':');
            if (partes.Length != 2 || partes[1].Length == 0) return (null, Atividade.Conhecer);
            switch (partes[0])
            {
                case "som": return (Alfabeto.Get(partes[1][0]), Atividade.CacaSom);
                case "forma": return (Alfabeto.Get(partes[1][0]), Atividade.Estoura);
                case "silaba": return (Alfabeto.Get(partes[1][0]), Atividade.Junta);
                case "palavra":
                    var p = Banco.Palavra(partes[1]);
                    return (p != null ? Alfabeto.Get(Alfabeto.Inicial(p)) : null, Atividade.Leitura);
            }
            return (null, Atividade.Conhecer);
        }

        // ------------------------------------------------------------------ painel do professor

        /// <summary>Nível de escrita estimado (Ferreiro &amp; Teberosky) a partir do domínio.</summary>
        public static string NivelEscrita(Crianca c)
        {
            float Media(string prefixo)
            {
                var hs = c.habilidades.Where(h => h.id.StartsWith(prefixo)).ToList();
                return hs.Count == 0 ? 0f : hs.Average(h => h.p);
            }
            int palavrasDominadas = c.habilidades.Count(h => h.id.StartsWith("palavra:") && h.p >= Dominada);
            int silabasDominadas = c.habilidades.Count(h => h.id.StartsWith("silaba:") && h.p >= Dominada);
            int sonsDominados = c.habilidades.Count(h => h.id.StartsWith("som:") && h.p >= Dominada);
            string estimado;
            if (palavrasDominadas >= 8 && Media("palavra:") >= 0.7f) estimado = "Alfabético";
            else if (silabasDominadas >= 6 || palavrasDominadas >= 3) estimado = "Silábico-alfabético";
            else if (sonsDominados >= 5) estimado = "Silábico";
            else estimado = "Pré-silábico";
            return string.IsNullOrEmpty(c.sondagem) || c.habilidades.Count > 30 ? estimado : c.sondagem;
        }

        public static List<Confusao> PrincipaisConfusoes(Crianca c, int n = 3) =>
            c.confusoes.OrderByDescending(x => x.vezes).Take(n).ToList();

        public static float DominioLetra(Crianca c, Letra l)
        {
            var antes = Perfis.Atual;
            if (antes == c) return DominioLetra(l);
            var e = c.letras.FirstOrDefault(x => x.letra == l.letra);
            if (e == null) return 0f;
            float est = e.estrelas.Sum() / (3f * Atividades(l).Count); // letras sem Junta-junta (K, W, Y) também chegam a 100%
            float Pc(string id) => c.habilidades.FirstOrDefault(x => x.id == id)?.p ?? 0f;
            float bkt = (Pc(Som(l)) + Pc(Forma(l))) / 2f;
            return Mathf.Clamp01(e.amiga ? Mathf.Max(0.5f, (est + bkt) / 2f) : (est + bkt) / 2f);
        }

        public static bool Comecou(Crianca c, Letra l) => c.letras.Any(x => x.letra == l.letra && x.estrelas.Sum() > 0);
    }
}
