using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace JogoDasSilabas
{
    /// <summary>
    /// Painel do Professor (só para adultos: Opções → segurar 3 s → Painel).
    /// Mapa de calor do domínio por letra e por criança; o que cada uma já fez, em fatos (letras vistas e firmes,
    /// palavras lidas sem ajuda), sem rótulo de nível de escrita; "Já conhece", Sondagem, Modo Calmo e trilha.
    /// Tudo calculado no aparelho; nada é enviado para fora (LGPD).
    /// </summary>
    public partial class Jogo
    {
        public void MostrarPainelProfessor() => MostrarPainelProfessor(null);

        void MostrarPainelProfessor(Crianca selecionada)
        {
            Perfis.AcumularTempo();
            Perfis.Salvar();
            Cenario.I?.Definir(null, 0.5f);
            var criancas = Perfis.Lista();
            selecionada ??= criancas.FirstOrDefault();
            TrocarTela(tela =>
            {
                PosicionarPipoca(new Vector2(0.05f, 0f), 0.4f, true, false);
                BotaoVoltar(tela, MostrarOpcoes);

                var painel = PainelDoAdulto(tela, new Vector2(1780, 960), 90f, 130f);
                var titulo = UIKit.Texto(tela, "Painel do professor", 64, Color.white, TextAlignmentOptions.Center, 0.2f);
                titulo.rectTransform.Posicionar(new Vector2(0.52f, 1f), new Vector2(1000, 100), new Vector2(-Interprete.Reserva / 2f, -80));

                var letras = Dominio.Trilha; // na ordem da trilha (alfabética)
                const float cel = 50f, nomeLarg = 250f;
                float x0 = -painel.sizeDelta.x / 2f + 50f;
                float y = painel.sizeDelta.y / 2f - 70f;

                // cabeçalho: as letras na ordem da trilha
                for (int j = 0; j < letras.Count; j++)
                {
                    var t = UIKit.Texto(painel, letras[j].letra, 38, Cores.Contorno);
                    t.rectTransform.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(cel, cel), new Vector2(x0 + nomeLarg + j * (cel + 4) + cel / 2f, y));
                }

                if (criancas.Count == 0)
                {
                    var vazio = UIKit.Texto(painel, "Nenhuma criança cadastrada ainda.", 44, Cores.Contorno);
                    vazio.rectTransform.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(1200, 100));
                }

                for (int i = 0; i < criancas.Count; i++)
                {
                    var c = criancas[i];
                    float yy = y - 70f - i * (cel + 10f);
                    bool sel = c == selecionada;
                    var nome = UIKit.Botao(painel, "Linha_" + c.id, new Vector2(nomeLarg - 20, cel), sel ? Cores.Amarelo : Cores.Creme,
                        () => MostrarPainelProfessor(c), c.apelido);
                    ((RectTransform)nome.transform).Posicionar(new Vector2(0.5f, 0.5f), new Vector2(nomeLarg - 20, cel), new Vector2(x0 + (nomeLarg - 20) / 2f, yy));
                    foreach (var t in nome.GetComponentsInChildren<TMP_Text>()) // linha baixa: o nome usa a altura toda, para dar para ler no celular
                    {
                        t.rectTransform.offsetMin = new Vector2(14, 2);
                        t.rectTransform.offsetMax = new Vector2(-14, -2);
                        t.textWrappingMode = TextWrappingModes.NoWrap;
                        t.fontSizeMax = 32;
                    }
                    for (int j = 0; j < letras.Count; j++)
                    {
                        var l = letras[j];
                        bool comecou = Dominio.Comecou(c, l) || Dominio.Vista(c, l.C); // a da abertura das vogais e a marcada pelo adulto também já contam
                        float v = Dominio.DominioLetra(c, l);
                        var cor = !comecou ? new Color(0.6f, 0.6f, 0.6f, 0.25f) : CorDominio(v);
                        var q = UIKit.Imagem(painel, "C", Formas.Arredondado, cor, true);
                        q.preserveAspect = false;
                        q.rectTransform.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(cel, cel), new Vector2(x0 + nomeLarg + j * (cel + 4) + cel / 2f, yy));
                        q.raycastTarget = false;
                        if (c.letras.Any(e => e.letra == l.letra && e.amiga))
                        {
                            var ok = UIKit.Imagem(q.transform, "Amiga", Pele.IcCoracao, Color.white);
                            ok.rectTransform.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(26, 24));
                            ok.raycastTarget = false;
                        }
                    }
                }

                // legenda
                float yl = y - 70f - Mathf.Max(1, criancas.Count) * (cel + 10f) - 20f;
                string[] rot = { "não começou", "começando", "aprendendo", "dominou" };
                Color[] cores = { new Color(0.6f, 0.6f, 0.6f, 0.25f), CorDominio(0.1f), CorDominio(0.5f), CorDominio(0.95f) };
                for (int k = 0; k < 4; k++)
                {
                    var q = UIKit.Imagem(painel, "Leg", Formas.Arredondado, cores[k], true);
                    q.preserveAspect = false;
                    q.rectTransform.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(40, 40), new Vector2(x0 + 20 + k * 300, yl));
                    var t = UIKit.Texto(painel, rot[k], 30, Cores.Contorno, TextAlignmentOptions.Left);
                    t.rectTransform.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(240, 50), new Vector2(x0 + 170 + k * 300, yl));
                }

                if (PerfisDeExemplo.Ligado) BotoesDeTeste(tela, selecionada);
                if (selecionada == null) return;
                Detalhes(painel, selecionada, yl - 60f);
                if (!selecionada.avisoRegra) AvisoRegra(tela, selecionada);
            });
        }

        int faltaramExemplos;

        /// <summary>Só no endereço de teste e no Editor: atalhos para quem confere o jogo.</summary>
        void BotoesDeTeste(RectTransform tela, Crianca c)
        {
            var tam = new Vector2(400, 56);
            void Por(int linha, string nome, string rotulo, Action acao)
            {
                var b = UIKit.Botao(tela, nome, tam, Cores.Creme, acao, rotulo);
                ((RectTransform)b.transform).Posicionar(new Vector2(1f, 1f), tam, new Vector2(-230 - Interprete.Reserva, -36 - linha * 62));
            }
            Por(0, "CriarExemplos", faltaramExemplos > 0 && Perfis.Lista().Count >= Perfis.Maximo ? $"Não couberam {faltaramExemplos}: o limite é 6 crianças" : "Teste: criar perfis de exemplo", () =>
            {
                PerfisDeExemplo.Criar();
                faltaramExemplos = PerfisDeExemplo.Faltam;
                MostrarPainelProfessor(null);
            });
            if (c != null) Por(1, "MissaoDeNovo", "Teste: abrir a Missão de novo", () =>
            {
                PerfisDeExemplo.AbrirMissaoDeNovo(c);
                MostrarPainelProfessor(c);
            });
        }

        /// <summary>
        /// Painel das telas do adulto: encolhe para caber (celular deitado, tablet 4:3) entre a margem da esquerda, a de
        /// cima e o canto do intérprete de Libras, se ele estiver na tela.
        /// </summary>
        static RectTransform PainelDoAdulto(RectTransform tela, Vector2 tamanho, float esquerda, float topo)
        {
            const float borda = 30f, embaixo = 20f;
            float direita = borda + Interprete.Reserva;
            var painel = Pele.Painel(tela, "Painel", tamanho, false).rectTransform;
            painel.Posicionar(new Vector2(0.5f, 0.5f), tamanho, new Vector2((esquerda - direita) / 2f, (embaixo - topo) / 2f));
            var area = tela.rect.size;
            if (area.x > 0f && area.y > 0f)
                painel.localScale = Vector3.one * Mathf.Min(1f, (area.x - esquerda - direita) / tamanho.x, (area.y - topo - embaixo) / tamanho.y);
            return painel;
        }

        /// <summary>Uma vez por criança que já jogava: os números caíram porque a conta mudou, e não porque ela desaprendeu.</summary>
        void AvisoRegra(RectTransform tela, Crianca c)
        {
            var veu = UIKit.Imagem(tela, "AvisoRegra", null, new Color(0f, 0f, 0f, 0.5f));
            veu.rectTransform.Esticar(-400f); // passa da área segura; segura os toques no que está atrás
            var cartao = Pele.Painel(veu.transform, "Cartao", new Vector2(1180, 600), false).rectTransform;
            cartao.Posicionar(new Vector2(0.5f, 0.5f), cartao.sizeDelta, new Vector2(-Interprete.Reserva / 2f, 0));
            var nome = UIKit.Texto(cartao, c.apelido, 56, Cores.Contorno);
            nome.rectTransform.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(1060, 80), new Vector2(0, 220));
            var t = UIKit.Texto(cartao, "O jeito de medir mudou. Os números podem cair. Estrelas e amigos continuam. " +
                "Se a criança já conhece letras, marque em Já conhece.", 46, Cores.Contorno);
            t.rectTransform.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(1060, 300), new Vector2(0, 25));
            CaberTexto(t, 30, 46);
            BotaoEm(cartao, "Entendi", new Vector2(0, -205), new Vector2(360, 120), Cores.Acerto, () =>
            {
                c.avisoRegra = true;
                Perfis.Salvar(c);
                Destroy(veu.gameObject);
            }, "Entendi");
        }

        static Botao BotaoEm(Transform pai, string nome, Vector2 pos, Vector2 tamanho, Color cor, Action acao, string rotulo)
        {
            var b = UIKit.Botao(pai, nome, tamanho, cor, acao, rotulo);
            ((RectTransform)b.transform).Posicionar(new Vector2(0.5f, 0.5f), tamanho, pos);
            return b;
        }

        static void CaberTexto(TextMeshProUGUI t, float min, float max)
        {
            t.enableAutoSizing = true;
            t.fontSizeMin = min;
            t.fontSizeMax = max;
        }

        /// <summary>Ajustes do Modo Calmo de uma criança (só adultos chegam aqui).</summary>
        void MostrarAjustesCalmo(Crianca c)
        {
            c.cfgCalmo ??= new ConfigCalmo();
            var cfg = c.cfgCalmo;
            Cenario.I?.Definir(null, 0.5f);
            TrocarTela(tela =>
            {
                PosicionarPipoca(new Vector2(0.05f, 0f), 0.4f, true, false);
                BotaoVoltar(tela, () => MostrarPainelProfessor(c));
                var painel = Pele.Painel(tela, "Painel", new Vector2(1300, 980), false).rectTransform;
                painel.Posicionar(new Vector2(0.54f, 0.47f), painel.sizeDelta);
                var area = tela.rect.size;
                if (area.x > 0f && area.y > 0f)
                    painel.localScale = Vector3.one * Mathf.Min(1f, (area.x - 60f) / painel.sizeDelta.x, (area.y - 60f) / painel.sizeDelta.y);
                var titulo = UIKit.Texto(painel, $"Modo calmo de {c.apelido}", 60, Cores.Contorno);
                titulo.rectTransform.Posicionar(new Vector2(0.5f, 0.94f), new Vector2(1100, 90));

                void Mudou() { Perfis.Salvar(c); Calmo.Avisar(); }
                Chave(painel, "Modo calmo ligado", 0.86f, () => c.calmo, v => Calmo.Definir(c, v));
                // os ajustes em duas colunas (são 9; uma coluna não cabia)
                const float letraChave = 36f; // todos do mesmo tamanho: o rótulo comprido vai em duas linhas
                ChaveMeia(painel, "Menos movimento", 0.25f, 0.74f, () => cfg.menosMovimento, v => { cfg.menosMovimento = v; Mudou(); }, letraChave);
                ChaveMeia(painel, "Sons suaves (sem som de erro)", 0.72f, 0.74f, () => cfg.sonsSuaves, v => { cfg.sonsSuaves = v; Mudou(); }, letraChave);
                ChaveMeia(painel, "Música de fundo", 0.25f, 0.62f, () => cfg.musicaDeFundo, v => { cfg.musicaDeFundo = v; Mudou(); }, letraChave);
                ChaveMeia(painel, "Comemoração simples", 0.72f, 0.62f, () => cfg.comemoracaoSimples, v => { cfg.comemoracaoSimples = v; Mudou(); }, letraChave);
                ChaveMeia(painel, "Perguntar antes dos vídeos", 0.25f, 0.50f, () => cfg.avisarVideos, v => { cfg.avisarVideos = v; Mudou(); }, letraChave);
                ChaveMeia(painel, "Sem pressa (mais tempo)", 0.72f, 0.50f, () => cfg.semPressa, v => { cfg.semPressa = v; Mudou(); }, letraChave);
                ChaveMeia(painel, "Dica já no 1º erro", 0.25f, 0.38f, () => cfg.dicaNoPrimeiroErro, v => { cfg.dicaNoPrimeiroErro = v; Mudou(); }, letraChave);
                ChaveMeia(painel, "Agenda visual (agora e depois)", 0.72f, 0.38f, () => cfg.agendaVisual, v => { cfg.agendaVisual = v; Mudou(); }, letraChave);
                ChaveMeia(painel, "Cantinho da Calma", 0.25f, 0.26f, () => cfg.cantinho, v => { cfg.cantinho = v; Mudou(); }, letraChave);

                var nota = UIKit.Texto(painel,
                    "Ajustes de conforto e acessibilidade, não são tratamento. Combine com a família e a equipe que acompanha a criança. " +
                    "As letras, as atividades e o jeito de o jogo medir o aprendizado não mudam.",
                    28, Cores.Contorno, TextAlignmentOptions.Center);
                nota.rectTransform.Posicionar(new Vector2(0.5f, 0.1f), new Vector2(1150, 110));
                nota.enableAutoSizing = true;
                nota.fontSizeMin = 20;
                nota.fontSizeMax = 28;
            });
        }

        // ------------------------------------------------------------------ Já conhece
        const string SoMudaAjuda = "Não dá estrelas. Só muda o que o jogo pede sem ajuda.";

        /// <summary>O adulto marca o que a criança já sabe, para ela não recomeçar do zero. Vale para qualquer criança do aparelho.</summary>
        void MostrarJaConhece(Crianca c)
        {
            Som.I.TocarMusica("tema_menu"); // quem volta da Sondagem vem com a música das brincadeiras
            Cenario.I?.Definir(null, 0.5f);
            bool surda = c.lingua == (int)Lingua.Surdo;
            TrocarTela(tela =>
            {
                PosicionarPipoca(new Vector2(0.05f, 0f), 0.4f, true, false);
                BotaoVoltar(tela, () => MostrarPainelProfessor(c));
                var painel = PainelDoAdulto(tela, new Vector2(1500, 980), 180f, 40f);
                var titulo = UIKit.Texto(painel, $"O que {c.apelido} já conhece", 60, Cores.Contorno);
                titulo.rectTransform.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(1380, 90), new Vector2(0, 428));
                var aviso = UIKit.Texto(painel, SoMudaAjuda, 34, Cores.Contorno);
                aviso.rectTransform.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(1380, 56), new Vector2(0, 362));

                // as 26 letras: a marcada muda de cor e ganha o desenho de certo (cor nunca vem sozinha)
                var letras = Dominio.Trilha;
                var pintar = new List<Action>();
                var doToque = new List<Letra>(); // as que o botão "Marcar todas" acabou de marcar
                bool Todas() => letras.All(l => Dominio.JaConhece(c, l));
                void Mudou()
                {
                    Perfis.Salvar(c);
                    foreach (var p in pintar) p();
                }
                var tam = new Vector2(142, 120);
                const int porLinha = 9;
                for (int i = 0; i < letras.Count; i++)
                {
                    var l = letras[i];
                    var pos = new Vector2((i % porLinha - (porLinha - 1) / 2f) * 154f, 262f - i / porLinha * 132f);
                    var b = BotaoEm(painel, "Letra_" + l.letra, pos, tam, Cores.Creme, () =>
                    {
                        if (Dominio.JaConhece(c, l)) Dominio.DesmarcarConhecida(c, l);
                        else Dominio.MarcarConhecida(c, l);
                        doToque.Clear();
                        Mudou();
                    }, l.letra);
                    var certo = UIKit.Imagem(b.Conteudo, "Certo", Pele.IcCerto, Color.white);
                    certo.rectTransform.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(44, 44), new Vector2(46, 30));
                    certo.raycastTarget = false;
                    pintar.Add(() =>
                    {
                        bool marcada = Dominio.JaConhece(c, l);
                        b.Pintar(marcada ? Cores.Amarelo : Cores.Creme);
                        certo.gameObject.SetActive(marcada);
                    });
                }

                // o segundo toque desfaz só o que o primeiro marcou: um toque sem querer não apaga as que já estavam
                var todas = BotaoEm(painel, "MarcarTodas", new Vector2(-400, -140), new Vector2(420, 96), Cores.Azul, () =>
                {
                    if (Todas())
                    {
                        foreach (var l in doToque.Count > 0 ? doToque : letras) Dominio.DesmarcarConhecida(c, l);
                        doToque.Clear();
                    }
                    else
                    {
                        doToque = letras.Where(l => !Dominio.JaConhece(c, l)).ToList();
                        foreach (var l in doToque) Dominio.MarcarConhecida(c, l);
                    }
                    Mudou();
                }, "Marcar todas");
                pintar.Add(() => todas.face.GetComponentInChildren<TextMeshProUGUI>().text = !Todas() ? "Marcar todas" : doToque.Count > 0 ? "Desfazer" : "Desmarcar todas");
                ChaveMeia(painel, "Já lê palavras simples", 0.7f, 0.357f, () => c.jaLe, v => { c.jaLe = v; Perfis.Salvar(c); });
                foreach (var p in pintar) p();

                // a sondagem é por som: para a criança surda o lugar é da chave da regra nova
                if (surda) Chave(painel, "Regra nova para criança surda", 0.24f, () => c.regraSurda, v => { c.regraSurda = v; Perfis.Salvar(c); });
                else BotaoEm(painel, "Sondagem", new Vector2(0, -255), new Vector2(760, 96), Cores.Roxo, () => IniciarSondagem(c), "Fazer a sondagem com a criança");
                var nota = UIKit.Texto(painel, surda
                    ? "Deixe desligada até uma pessoa surda fluente aprovar."
                    : "Opcional, perto de 2 minutos: 5 vogais, 3 consoantes, 1 sílaba e 1 palavra. No fim você vê o resultado e decide se usa.", 32, Cores.Contorno);
                nota.rectTransform.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(1320, 110), new Vector2(0, -372));
                CaberTexto(nota, 26, 32);
            });
        }

        /// <summary>O que a criança fez na Sondagem, para o adulto decidir. Só "Usar" grava; "Não usar" e Voltar não mudam nada.</summary>
        void MostrarResultadoSondagem(Crianca c, Sondagem s)
        {
            var certas = s.Certas;
            string resultado = s.Resultado();
            s.DevolverCrianca();
            Som.I.TocarMusica("tema_menu");
            Cenario.I?.Definir(null, 0.5f);
            TrocarTela(tela =>
            {
                PosicionarPipoca(new Vector2(0.05f, 0f), 0.4f, true, false);
                BotaoVoltar(tela, () => MostrarJaConhece(c));
                var painel = PainelDoAdulto(tela, new Vector2(1300, 820), 180f, 40f);
                var titulo = UIKit.Texto(painel, $"Sondagem de {c.apelido}", 60, Cores.Contorno);
                titulo.rectTransform.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(1180, 90), new Vector2(0, 335));
                var texto = UIKit.Texto(painel, resultado, 48, Cores.Contorno);
                texto.rectTransform.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(1160, 230), new Vector2(0, 165));
                CaberTexto(texto, 32, 48);
                var uso = UIKit.Texto(painel, certas.Count == 0
                    ? "Nenhuma letra para marcar desta vez."
                    : $"Se usar, estas letras ficam marcadas em Já conhece: {string.Join(", ", certas.Select(l => l.letra).OrderBy(x => x, StringComparer.Ordinal))}.\n{SoMudaAjuda}", 36, Cores.Contorno);
                uso.rectTransform.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(1160, 190), new Vector2(0, -65));
                CaberTexto(uso, 28, 36);
                if (certas.Count == 0)
                {
                    BotaoEm(painel, "Entendi", new Vector2(0, -275), new Vector2(380, 130), Cores.Acerto, () => MostrarJaConhece(c), "Entendi");
                    return;
                }
                BotaoEm(painel, "NaoUsar", new Vector2(-240, -275), new Vector2(380, 130), Cores.Cinza, () => MostrarJaConhece(c), "Não usar");
                BotaoEm(painel, "Usar", new Vector2(240, -275), new Vector2(380, 130), Cores.Acerto, () =>
                {
                    foreach (var l in certas) Dominio.MarcarConhecida(c, l);
                    Perfis.Salvar(c);
                    MostrarJaConhece(c);
                }, "Usar");
            });
        }

        // ------------------------------------------------------------------ números da criança

        /// <summary>Tudo o que o jogo anotou desta criança, em fatos. Nenhuma linha diz se ela está ou não alfabetizada.</summary>
        void MostrarNumeros(Crianca c)
        {
            Cenario.I?.Definir(null, 0.5f);
            TrocarTela(tela =>
            {
                PosicionarPipoca(new Vector2(0.05f, 0f), 0.4f, true, false);
                BotaoVoltar(tela, () => MostrarPainelProfessor(c));
                var painel = PainelDoAdulto(tela, new Vector2(1640, 980), 180f, 40f);
                var titulo = UIKit.Texto(painel, $"Números de {c.apelido}", 56, Cores.Contorno);
                titulo.rectTransform.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(1500, 84), new Vector2(0, 430));

                var regra = Dominio.RegraDe(c);
                var trocas = Dominio.PrincipaisConfusoes(c);
                string grupos = regra.GrupoAberto(2)
                    ? "<b>Também palavras maiores</b>"
                    : $"<b>Palavras de sílabas simples</b> ({Dominio.LidasDoGrupo1(c)} de {Dominio.LeiturasParaAbrir} lidas para abrir as maiores)";
                var linhas = new List<string>
                {
                    LinhaDasLetras(c, regra),
                    $"Palavras lidas sem ajuda: <b>{c.lidasSozinho.Count}</b>   ·   Certas de primeira: <b>{c.palavrasLidas}</b>",
                    $"Para ler sem ajuda: {grupos}",
                    $"Palavras montadas com peças: <b>{c.montadas.Count}</b>   ·   Vezes que traçou: <b>{c.tracados}</b>",
                };
                if (c.adiantou > 0) linhas.Add($"Adiantou a vogal: <b>{c.adiantou} {(c.adiantou == 1 ? "vez" : "vezes")}</b>");
                linhas.Add("Trocas mais frequentes: <b>" + (trocas.Count == 0 ? "nenhuma ainda"
                    : string.Join(", ", trocas.Select(x => $"{x.alvo.ToUpperInvariant()} × {x.escolhido.ToUpperInvariant()} ({x.vezes}x)"))) + "</b>");
                linhas.Add($"Tempo de uso: <b>{Mathf.RoundToInt(c.segundosUso / 60f)} min</b>   ·   Dias seguidos: <b>{c.diasSeguidos}</b>");
                linhas.Add($"Missões: <b>{c.missoes}</b>   ·   Medalhas: <b>{c.medalhas.Count}</b>");
                linhas.Add($"Trilha: <b>{TextoTrilha(c)}</b>");
                BlocoDeTexto(painel, string.Join("\n", linhas), new Vector2(-770, 380), new Vector2(930, 530));

                // cada tipo de habilidade tem a sua dificuldade: uma linha para cada
                BlocoDeTexto(painel, "Opções por pergunta agora\n(o jogo ajusta sozinho, de 2 a 4)\n" + string.Join("\n",
                    Motor.Tipos.Where(t => MostraTipo(c, t)).Select(t => $"{NomeDoTipo(t)}: <b>{c.ajustes.FirstOrDefault(a => a.tipo == t)?.Opcoes ?? Ajuste.Minimo}</b>")),
                    new Vector2(230, 380), new Vector2(540, 530));

                // por letra: o desenho de certo e a mão dizem o mesmo que a legenda embaixo
                var letras = Dominio.Trilha;
                const int porLinha = 13;
                for (int i = 0; i < letras.Count; i++)
                {
                    var l = letras[i];
                    var q = UIKit.Imagem(painel, "Letra_" + l.letra, Formas.Arredondado, Color.white, true);
                    q.preserveAspect = false;
                    q.raycastTarget = false;
                    q.rectTransform.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(112, 100), new Vector2((i % porLinha - (porLinha - 1) / 2f) * 118f, -215f - i / porLinha * 108f));
                    var t = UIKit.Texto(q.transform, l.letra, 42, Cores.Contorno);
                    t.rectTransform.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(100, 56), new Vector2(0, 20));
                    if (Dominio.Conhece(c, regra, l)) Desenho(q.transform, Pele.IcCerto, new Vector2(-24, -25));
                    if (Dominio.TracadoPedeApoio(c, l)) Desenho(q.transform, Pele.IcMao, new Vector2(24, -25));
                }
                Desenho(painel, Pele.IcCerto, new Vector2(-620, -420));
                Desenho(painel, Pele.IcMao, new Vector2(-60, -420));
                Legenda(painel, "Conhece a letra", new Vector2(-350, -420));
                Legenda(painel, "Traçado: precisa de apoio", new Vector2(250, -420));
            });
        }

        static void Desenho(Transform pai, Sprite desenho, Vector2 pos)
        {
            var m = UIKit.Imagem(pai, "Desenho", desenho, Color.white);
            m.rectTransform.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(40, 40), pos);
            m.raycastTarget = false;
        }

        static void Legenda(Transform pai, string texto, Vector2 pos)
        {
            var t = UIKit.Texto(pai, texto, 32, Cores.Contorno, TextAlignmentOptions.Left);
            t.rectTransform.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(480, 56), pos);
        }

        /// <summary>Linhas de texto a partir do canto de cima à esquerda, na posição dada a partir do centro do painel.</summary>
        static void BlocoDeTexto(RectTransform painel, string texto, Vector2 canto, Vector2 tamanho)
        {
            var t = UIKit.Texto(painel, texto, 32, Cores.Contorno, TextAlignmentOptions.TopLeft);
            t.rectTransform.anchorMin = t.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            t.rectTransform.pivot = new Vector2(0f, 1f);
            t.rectTransform.sizeDelta = tamanho;
            t.rectTransform.anchoredPosition = canto;
            t.lineSpacing = 8;
            CaberTexto(t, 24, 32);
        }

        static string LinhaDasLetras(Crianca c, Regra regra) =>
            $"Letras vistas: <b>{Dominio.Trilha.Count(l => Dominio.Vista(c, l.C))}/26</b>   ·   firmes: <b>{Dominio.Trilha.Count(l => Dominio.Conhece(c, regra, l))}/26</b>" +
            $"   ·   amigas: <b>{c.letras.Count(e => e.amiga)}/26</b>";

        static string NomeDoTipo(string tipo) => tipo switch
        {
            Motor.Som => "Som das letras",
            Motor.Forma => "Forma das letras",
            Motor.Silaba => "Sílabas",
            Motor.Palavra => "Leitura de palavras",
            Motor.Escrita => "Ditado",
            Motor.Sinal => "Sinais em Libras",
            _ => "Letras com as mãos",
        };

        /// <summary>Só os tipos que existem na versão desta criança (ou em que ela já jogou).</summary>
        static bool MostraTipo(Crianca c, string tipo)
        {
            if (c.ajustes.Any(a => a.tipo == tipo)) return true;
            if (tipo == Motor.Sinal || tipo == Motor.Mao) return c.lingua != (int)Lingua.Portugues;
            return tipo != Motor.Som || c.lingua != (int)Lingua.Surdo;
        }

        /// <summary>Onde a criança está na trilha, para o adulto.</summary>
        static string TextoTrilha(Crianca c)
        {
            int feitas = Dominio.Trilha.Count(l => Dominio.TrilhaFeita(c, l));
            if (feitas >= Dominio.Trilha.Count) return "completa, de A a Z";
            var l0 = Dominio.LetraDaTrilha(c);
            var e = c.letras.FirstOrDefault(x => x.letra == l0.letra);
            var passos = PassosDe(c, l0);
            int proximo = Dominio.ProximoPasso(e, passos);
            string passo = proximo > 0 ? $", passo {Mathf.Min(proximo + 1, passos.Count)} de {passos.Count}" : "";
            string espera = c.umaPorAula && Dominio.IndiceTrilha(l0) > c.aulaAte ? " (esperando liberar)" : "";
            return $"letra {l0.letra}{passo}{espera} · {feitas}/26 letras feitas";
        }

        /// <summary>Os passos da etapa na versão desta criança: as brincadeiras de Libras não dependem de quem está jogando agora.</summary>
        static List<Dominio.Passo> PassosDe(Crianca c, Letra l)
        {
            var antes = Libras.Previa;
            Libras.Previa = (Lingua)c.lingua;
            try { return Dominio.Passos(l); }
            finally { Libras.Previa = antes; }
        }

        /// <summary>Há uma letra esperando o adulto liberar?</summary>
        static bool PodeLiberar(Crianca c, out Letra proxima)
        {
            proxima = Dominio.LetraDaTrilha(c);
            return !Dominio.TrilhaFeita(c, proxima) && Dominio.IndiceTrilha(proxima) > c.aulaAte;
        }

        static Color CorDominio(float v) =>
            v < 0.5f ? Color.Lerp(Cores.Coral, Cores.Amarelo, v * 2f) : Color.Lerp(Cores.Amarelo, Cores.Acerto, (v - 0.5f) * 2f);

        /// <summary>Resumo e botões da criança escolhida. Cabe embaixo do mapa mesmo com 6 crianças; o resto fica em "Todos os números".</summary>
        void Detalhes(RectTransform painel, Crianca c, float yTopo)
        {
            string texto =
                $"<b>{c.apelido}</b>   ·   <b>{Libras.NomeCurto((Lingua)c.lingua)}</b>   ·   Modo calmo: <b>{(c.calmo ? "Sim" : "Não")}</b>\n" +
                LinhaDasLetras(c, Dominio.RegraDe(c)) + "\n" +
                $"Palavras lidas sem ajuda: <b>{c.lidasSozinho.Count}</b>   ·   Certas de primeira: <b>{c.palavrasLidas}</b>\n" +
                $"Palavras montadas com peças: <b>{c.montadas.Count}</b>\n" +
                $"Trilha: <b>{TextoTrilha(c)}</b>\n" +
                $"Tempo de uso: <b>{Mathf.RoundToInt(c.segundosUso / 60f)} min</b>   ·   Dias seguidos: <b>{c.diasSeguidos}</b>";
            BlocoDeTexto(painel, texto, new Vector2(-painel.sizeDelta.x / 2f + 60f, yTopo), new Vector2(1030, 345));

            // duas colunas de três botões (uma coluna só não cabia mais)
            var tam = new Vector2(300, 100);
            Botao Por(int coluna, int linha, string nome, Color cor, Action acao, string rotulo) =>
                BotaoEm(painel, nome, new Vector2(painel.sizeDelta.x / 2f - 200f - (1 - coluna) * 314f, yTopo - 50f - linha * 114f), tam, cor, acao, rotulo);

            Por(0, 0, "JaConhece", Cores.Acerto, () => MostrarJaConhece(c), "Já conhece…");
            Por(1, 0, "Numeros", Cores.Azul, () => MostrarNumeros(c), "Todos os números…");

            // Modo Calmo da criança: ligar/desligar e ajustar cada item (o autismo é diverso)
            Por(0, 1, "AjustesCalmo", Cores.Azul, () => MostrarAjustesCalmo(c), "Modo calmo…");

            // Trilha: "uma letra por aula" faz a próxima letra esperar o adulto liberar
            Por(1, 1, "UmaPorAula", c.umaPorAula ? Cores.Acerto : Cores.Cinza, () =>
            {
                c.umaPorAula = !c.umaPorAula;
                // ao ligar, a letra em que a criança está continua liberada
                if (c.umaPorAula) c.aulaAte = Mathf.Max(c.aulaAte, Dominio.IndiceTrilha(Dominio.LetraDaTrilha(c)));
                Perfis.Salvar(c);
                MostrarPainelProfessor(c);
            }, c.umaPorAula ? "Uma letra por aula: sim" : "Uma letra por aula: não");
            if (c.umaPorAula && PodeLiberar(c, out var proxima))
                Por(0, 2, "LiberarLetra", Cores.Amarelo, () =>
                {
                    Dominio.LiberarProximaAula(c);
                    Som.I.Efeito("nivel_liberado");
                    MostrarPainelProfessor(c);
                }, $"Liberar a letra {proxima.letra}");

            var apagar = Por(1, 2, "ApagarPerfil", Cores.Coral, null, "Apagar perfil (segure)");
            var seg = apagar.gameObject.AddComponent<Segurar>();
            seg.aoCompletar = () =>
            {
                Perfis.Apagar(c);
                Som.I.Efeito("erro");
                MostrarPainelProfessor(null);
            };
        }
    }
}
