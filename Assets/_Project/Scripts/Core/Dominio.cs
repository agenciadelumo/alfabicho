using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace JogoDasSilabas
{
    /// <summary>
    /// Motor adaptativo (GDD v2, seção 4) ligado ao perfil da criança. As contas ficam em <see cref="Motor"/>, o que
    /// pode ser pedido em <see cref="Regra"/> e as rodadas em <see cref="Plano"/> (os três sem Unity, com teste automático):
    ///  • domínio por habilidade (som:M, forma:M, silaba:ma, palavra:mapa), movido só pela primeira tentativa;
    ///  • revisão espaçada em caixas de Leitner (1, 2, 4, 8, 16 dias);
    ///  • dificuldade separada por tipo de habilidade (2 a 4 alternativas);
    ///  • trocas mais frequentes, que viram opção errada quando a criança já vai bem;
    ///  • só se cobra o que já foi ensinado, e a Missão do Dia.
    /// </summary>
    public static class Dominio
    {
        public const float Dominada = Motor.Dominada;
        static readonly int[] IntervaloLeitner = { 0, 1, 2, 4, 8, 16 };

        static Crianca C => Perfis.Atual;

        // ------------------------------------------------------------------ habilidades

        public static Habilidade Hab(string id)
        {
            var h = C.habilidades.FirstOrDefault(x => x.id == id);
            if (h == null)
            {
                h = new Habilidade { id = id, p = Motor.Inicial };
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
        /// Registra uma resposta. Só a primeira tentativa de cada pergunta move o domínio, a revisão e a dificuldade;
        /// as seguintes só alimentam as trocas. Responder devagar não conta contra.
        /// opcoes = nº de alternativas (define a chance de chute); tipo = de qual dificuldade (Motor.Som, Motor.Escrita...).
        /// </summary>
        public static void Registrar(string habilidade, bool certo, int opcoes, bool primeira = true, string escolhido = null, string tipo = null)
        {
            if (primeira)
            {
                Mover(habilidade, certo, opcoes);
                AjusteDe(C, tipo ?? Motor.TipoDe(habilidade)).Registrar(certo);
            }
            if (!certo) Troca(habilidade, escolhido);
        }

        /// <summary>Move o domínio e a caixa de revisão, sem mexer na dificuldade.</summary>
        static void Mover(string habilidade, bool certo, int opcoes)
        {
            var h = Hab(habilidade);
            h.p = Motor.Atualizar(h.p, certo, opcoes);
            int hoje = Perfis.Hoje;
            if (certo)
            {
                h.acertos++;
                h.primeiras++;
                if (h.p >= Motor.Firme) h.caixa = Mathf.Min(h.caixa + 1, 5);
                else h.caixa = Mathf.Max(h.caixa, 1);
                h.proxima = hoje + IntervaloLeitner[h.caixa];
            }
            else
            {
                h.erros++;
                h.caixa = 1;
                h.proxima = hoje; // volta logo para revisão
            }
        }

        /// <summary>
        /// A habilidade de uma pergunta sobre a letra: pelo som; em H, K, W e Y, pela forma. Criança surda na regra nova:
        /// sempre pela forma (ver <see cref="Regra.PelaForma"/>).
        /// </summary>
        public static string SomOuForma(Letra l) => l.pergunta == "letra" || (EhSurda(C) && C.regraSurda) ? Forma(l) : Som(l);

        /// <summary>
        /// Junta-junta: acertou de primeira a vogal que faltava, e isso também prova o som dela.
        /// Não mexe na dificuldade do Caça-som. Criança surda: nada a provar por som.
        /// </summary>
        public static void ProvaDeSom(Letra vogal, int opcoes)
        {
            if (vogal != null && !EhSurda(C)) Mover(Som(vogal), true, opcoes);
        }

        // ------------------------------------------------------------------ o que não é troca de letra

        /// <summary>
        /// Traçado, num registro só dele: traço torto é da mão, não é "não conhece a letra".
        /// Traço firme também conta a favor da forma da letra (quem chama registra com Responder).
        /// </summary>
        public static void Traco(Letra l, bool firme)
        {
            var h = Hab("traco:" + l.letra);
            h.p = Motor.Atualizar(h.p, firme, 3);
            if (firme) h.acertos++;
            else h.erros++;
        }

        /// <summary>Painel: o traçado desta letra ainda precisa de apoio?</summary>
        public static bool TracadoPedeApoio(Crianca c, Letra l)
        {
            var h = c.habilidades.FirstOrDefault(x => x.id == "traco:" + l.letra);
            return h != null && h.erros > 0 && h.p < Motor.Firme;
        }

        /// <summary>Ditado, palavra inteira: pôs a vogal do pedacinho da vez antes da hora. Não é troca de letra.</summary>
        public static void AdiantouVogal() => C.adiantou++;

        /// <summary>Ditado, palavra inteira: montou a palavra com as peças, sem erro.</summary>
        public static void Montou(Palavra p)
        {
            if (!C.montadas.Contains(p.id)) C.montadas.Add(p.id);
        }

        /// <summary>Anota que a criança trocou a certa por esta outra ("Trocas mais frequentes" do Painel). Não mexe no domínio.</summary>
        public static void Troca(string habilidade, string escolhido)
        {
            if (string.IsNullOrEmpty(escolhido)) return;
            string alvo = habilidade.Substring(habilidade.IndexOf(':') + 1);
            var cf = C.confusoes.FirstOrDefault(x => x.alvo == alvo && x.escolhido == escolhido);
            if (cf == null) C.confusoes.Add(cf = new Confusao { alvo = alvo, escolhido = escolhido });
            cf.vezes++;
        }

        /// <summary>A dificuldade deste tipo de habilidade (cada um tem a sua).</summary>
        public static Ajuste AjusteDe(Crianca c, string tipo)
        {
            var a = c.ajustes.FirstOrDefault(x => x.tipo == tipo);
            if (a == null) c.ajustes.Add(a = new Ajuste { tipo = tipo });
            return a;
        }

        /// <summary>Quantas alternativas mostrar agora neste tipo de habilidade (2..4).</summary>
        public static int OpcoesDe(string tipo) => C.ajustes.FirstOrDefault(x => x.tipo == tipo)?.Opcoes ?? Ajuste.Minimo;

        // ------------------------------------------------------------------ o que já foi ensinado

        static Conteudo conteudo;
        /// <summary>As palavras (com figura) e as letras, no formato do núcleo da regra.</summary>
        static Conteudo Conteudo => conteudo ??= new Conteudo(Banco.Palavras.Where(p => Banco.Imagem(p) != null), Alfabeto.Letras.Select(l => l.Dados()));

        static readonly System.Random sorteio = new System.Random();
        static readonly Dictionary<string, int> usos = new Dictionary<string, int>(); // palavras já mostradas nesta sessão
        static string usosDe;

        /// <summary>A letra já foi apresentada a esta criança? (Conhecer feito, amiga, abertura das vogais ou "Já conhece")</summary>
        public static bool Vista(Crianca c, char letra)
        {
            foreach (var e in c.letras) if (e.letra[0] == letra) return Vista(e);
            return false;
        }

        static bool Vista(EstadoLetra e) => e.amiga || e.trilha || e.apresentada || e.jaConhece || e.estrelas[(int)Atividade.Conhecer] > 0;

        /// <summary>Com 6 palavras simples lidas sem ajuda (ou a marca do adulto), entram as palavras dos grupos 2 e 3.</summary>
        public const int LeiturasParaAbrir = 6;

        public static int LidasDoGrupo1(Crianca c) => c.lidasSozinho.Count(id => Banco.Palavra(id)?.grupo == 1);

        public static bool Grupos23(Crianca c) => c.jaLe || LidasDoGrupo1(c) >= LeiturasParaAbrir;

        static bool EhSurda(Crianca c) => c.lingua == (int)Lingua.Surdo;

        /// <summary>O retrato da criança para a regra, tirado no começo de cada brincadeira.</summary>
        sealed class Retrato : IEstado
        {
            readonly Crianca c;
            readonly Dictionary<string, float> p = new Dictionary<string, float>();
            readonly HashSet<char> vistas = new HashSet<char>(), amigas = new HashSet<char>(), ditadas = new HashSet<char>();
            readonly HashSet<string> lidas;

            public Retrato(Crianca c)
            {
                this.c = c;
                foreach (var h in c.habilidades) p[h.id] = h.p;
                foreach (var e in c.letras)
                {
                    if (Dominio.Vista(e)) vistas.Add(e.letra[0]);
                    if (e.amiga) amigas.Add(e.letra[0]);
                    if (e.estrelas[(int)Atividade.Ditado] > 0) ditadas.Add(e.letra[0]);
                }
                lidas = new HashSet<string>(c.lidasSozinho);
                Grupos23 = Dominio.Grupos23(c);
                if (usosDe == c.id) return;
                usosDe = c.id;
                usos.Clear();
            }

            public bool Vista(char letra) => vistas.Contains(letra);
            public bool Amiga(char letra) => amigas.Contains(letra);
            public bool JaDitou(char letra) => ditadas.Contains(letra);
            public float P(string habilidade) => p.TryGetValue(habilidade, out var v) ? v : 0f;
            public bool Surda => EhSurda(c) && c.regraSurda;
            public bool Livre => EhSurda(c) && !c.regraSurda;
            public bool Grupos23 { get; }
            public bool LeuSozinha(string palavra) => lidas.Contains(palavra);
            public int Opcoes(string tipo) => c.ajustes.FirstOrDefault(x => x.tipo == tipo)?.Opcoes ?? Ajuste.Minimo;
            public int Trocas(char certa, char escolhida) =>
                c.confusoes.FirstOrDefault(x => x.alvo.Length == 1 && x.alvo[0] == certa && x.escolhido.Length == 1 && x.escolhido[0] == escolhida)?.vezes ?? 0;
            public int Usos(string palavra) => usos.TryGetValue(palavra, out var n) ? n : 0;
            public void Usar(string palavra) => usos[palavra] = Usos(palavra) + 1;
        }

        /// <summary>O plano das rodadas de hoje para a criança que está jogando, na casa desta letra.</summary>
        public static Plano PlanoDe(Letra l) => new Plano(Conteudo, new Retrato(C), l.C, sorteio);

        /// <summary>A regra vista pelo Painel do professor (sem letra do dia).</summary>
        public static Regra RegraDe(Crianca c) => new Regra(Conteudo, new Retrato(c), '\0');

        /// <summary>A criança acertou uma palavra de primeira na Leitura. Sozinha = sem voz e sem tocar na placa.</summary>
        public static void Leu(Palavra p, bool sozinha)
        {
            C.palavrasLidas++;
            if (sozinha && !C.lidasSozinho.Contains(p.id)) C.lidasSozinho.Add(p.id);
        }

        static readonly char[] Vogais = { 'A', 'E', 'I', 'O', 'U' };

        /// <summary>Falta a abertura "As cinco vogais"? Aparece uma vez só, antes da primeira letra ou da Missão.</summary>
        public static bool PrecisaVogais(Crianca c)
        {
            if (c.vogais != 0 || (EhSurda(c) && !c.regraSurda)) return false;
            return !Vogais.All(v => c.letras.Any(e => e.letra[0] == v && e.jaConhece));
        }

        /// <summary>Já viu as cinco vogais: na abertura, faz só as perguntas.</summary>
        public static bool JaViuAsVogais(Crianca c) => Vogais.All(v => Vista(c, v));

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

        /// <summary>
        /// Passo feito é passo com estrela: o que a criança fez continua feito mesmo quando a letra ganha uma
        /// brincadeira nova ou a Libras liga e desliga. Letra que já terminou a etapa tem todos os passos feitos.
        /// </summary>
        public static bool PassoFeito(EstadoLetra e, Passo p)
        {
            if (e == null) return false;
            if (e.trilha) return true;
            return p.jogo ? e.jogos != null && (int)p.modo < e.jogos.Length && e.jogos[(int)p.modo] > 0
                          : (int)p.atividade < e.estrelas.Length && e.estrelas[(int)p.atividade] > 0;
        }

        /// <summary>O próximo passo da etapa: o primeiro que ainda não foi feito (ou o total, se não falta nenhum).</summary>
        public static int ProximoPasso(EstadoLetra e, List<Passo> passos)
        {
            int i = passos.FindIndex(p => !PassoFeito(e, p));
            return i < 0 ? passos.Count : i;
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
        public static float DominioLetra(Letra l) => DominioLetra(C, l);

        public static bool Disponivel(Letra l, Atividade a)
        {
            switch (a)
            {
                case Atividade.Tracar: return l.tracos != null && l.tracos.Length > 0;
                case Atividade.Junta: return l.TemFamilia;
                case Atividade.Ditado: return l.Palavras().Count > 0;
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

        /// <summary>Missão do Dia: 6 brincadeiras, só com letras que ela já viu (ver <see cref="JogoDasSilabas.Missao"/>).</summary>
        public static List<(Letra letra, Atividade atividade)> Missao()
        {
            var atual = LetraAtual();
            var e = Estado(atual);
            return JogoDasSilabas.Missao.Montar(Conteudo, new Retrato(C), atual.C,
                    c => Atividades(Alfabeto.Get(c)), a => e.estrelas[(int)a],
                    Vencidas().Select(h => h.id), c => Liberada(Alfabeto.Get(c)), sorteio)
                .Select(x => (Alfabeto.Get(x.letra), x.atividade)).ToList();
        }

        // ------------------------------------------------------------------ painel do professor

        /// <summary>
        /// A letra está firme? É a conta da própria regra. Criança surda no jeito de antes da regra: ali toda letra
        /// vista vale como firme, então o Painel mede pela forma e pela mão.
        /// </summary>
        public static bool Conhece(Crianca c, Regra regra, Letra l) =>
            regra.Livre ? Vista(c, l.C) && HabilidadesDaLetra(c, l).All(id => HabDe(c, id)?.p >= Motor.Firme) : regra.Firme(l.C);

        static Habilidade HabDe(Crianca c, string id) => c.habilidades.FirstOrDefault(x => x.id == id);

        /// <summary>O que deixa a letra firme para esta criança: forma e som; surda, forma e mão; H, K, W e Y, só a forma.</summary>
        static List<string> HabilidadesDaLetra(Crianca c, Letra l)
        {
            var ids = new List<string> { Forma(l) };
            if (EhSurda(c)) ids.Add("mao:" + l.letra);
            else if (l.pergunta != "letra") ids.Add(Som(l));
            return ids;
        }

        public static bool JaConhece(Crianca c, Letra l) => c.letras.Any(e => e.letra == l.letra && e.jaConhece);

        /// <summary>
        /// "Já conhece" (Painel e Sondagem): a letra passa a valer como vista e firme. Não dá estrela, semente nem amizade.
        /// O que havia antes fica guardado para a marca poder ser desfeita. Recebe a criança porque o Painel pode mostrar
        /// outra, e não a que está jogando. Quem chama salva o perfil.
        /// </summary>
        public static void MarcarConhecida(Crianca c, Letra l)
        {
            var e = c.letras.FirstOrDefault(x => x.letra == l.letra);
            if (e == null) c.letras.Add(e = new EstadoLetra { letra = l.letra });
            if (!e.jaConhece) e.antesDeMarcar = "";
            e.jaConhece = true;
            // forma, som e mão: se o adulto corrigir a língua do perfil depois, a marca continua valendo
            var daLingua = HabilidadesDaLetra(c, l);
            var ids = new List<string> { Forma(l), "mao:" + l.letra };
            if (l.pergunta != "letra") ids.Add(Som(l)); // H, K, W e Y não são perguntados pelo som
            foreach (var id in ids)
            {
                var h = HabDe(c, id);
                // marcar de novo (a Sondagem numa letra já marcada) não troca o que foi guardado na primeira vez
                if (!e.antesDeMarcar.Split(';').Any(x => x.Split('|')[0] == id))
                    e.antesDeMarcar += (e.antesDeMarcar == "" ? "" : ";") + (h == null ? id : string.Join("|", id, h.p.ToString("R", Invariante), h.caixa, h.proxima));
                if (h == null) c.habilidades.Add(h = new Habilidade { id = id });
                h.p = Mathf.Max(h.p, Motor.JaConhece);
                // a caixa de quem acabou de firmar a letra: a revisão vem daqui a 2 dias, e não hoje
                if (h.caixa >= 2 || !daLingua.Contains(id)) continue; // a que esta criança não treina não entra na revisão
                h.caixa = 2;
                h.proxima = Perfis.Hoje + IntervaloLeitner[2];
            }
        }

        /// <summary>
        /// Desfaz a marca: cada habilidade volta ao valor guardado. A que não existia some; se a criança jogou com ela
        /// depois da marca, fica o que ela fez, no máximo no teto. Quem chama salva o perfil.
        /// </summary>
        public static void DesmarcarConhecida(Crianca c, Letra l)
        {
            var e = c.letras.FirstOrDefault(x => x.letra == l.letra);
            if (e == null || !e.jaConhece) return;
            e.jaConhece = false;
            foreach (var guardada in e.antesDeMarcar.Split(';'))
            {
                var v = guardada.Split('|');
                var h = HabDe(c, v[0]);
                if (h == null) continue;
                if (v.Length == 4)
                {
                    h.p = float.Parse(v[1], Invariante);
                    h.caixa = int.Parse(v[2], Invariante);
                    h.proxima = int.Parse(v[3], Invariante);
                }
                else if (h.acertos + h.erros == 0) c.habilidades.Remove(h);
                else
                {
                    h.p = Mathf.Min(h.p, Motor.Teto);
                    if (h.caixa <= 1) continue;
                    h.caixa = 1; // abaixo de firme, a caixa é a primeira
                    h.proxima = Mathf.Min(h.proxima, Perfis.Hoje + IntervaloLeitner[1]);
                }
            }
            e.antesDeMarcar = "";
        }

        static readonly System.Globalization.CultureInfo Invariante = System.Globalization.CultureInfo.InvariantCulture;

        /// <summary>As trocas de letra e de sílaba mais frequentes. Palavra trocada por palavra (Mãos, Sinal) não entra.</summary>
        public static List<Confusao> PrincipaisConfusoes(Crianca c, int n = 3) =>
            c.confusoes.Where(x => Banco.Palavra(x.escolhido) == null && Banco.Palavra(x.alvo) == null).OrderByDescending(x => x.vezes).Take(n).ToList();

        public static float DominioLetra(Crianca c, Letra l)
        {
            var e = c.letras.FirstOrDefault(x => x.letra == l.letra);
            if (e == null) return 0f;
            // as brincadeiras na língua desta criança, e não na de quem está jogando
            var previa = Libras.Previa;
            int quantas;
            Libras.Previa = (Lingua)c.lingua;
            try { quantas = Atividades(l).Count; }
            finally { Libras.Previa = previa; }
            float est = Mathf.Min(1f, e.estrelas.Sum() / (3f * quantas)); // letras sem Junta-junta (K, W, Y) também chegam a 100%
            // as provas de cada letra: forma e som; surda, forma e mão; H, K, W e Y, só a forma
            float prova = HabilidadesDaLetra(c, l).Average(id => HabDe(c, id)?.p ?? 0f);
            // o adulto marcou "Já conhece": as estrelas ainda não dizem nada sobre ela
            float v = e.jaConhece ? Mathf.Max(prova, (est + prova) / 2f) : (est + prova) / 2f;
            return Mathf.Clamp01(e.amiga ? Mathf.Max(0.5f, v) : v);
        }

        public static bool Comecou(Crianca c, Letra l) => c.letras.Any(x => x.letra == l.letra && x.estrelas.Sum() > 0);
    }
}
