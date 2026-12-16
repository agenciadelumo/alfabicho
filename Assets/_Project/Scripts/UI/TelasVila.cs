using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace JogoDasSilabas
{
    /// <summary>
    /// Telas do Alfabicho (GDD v2, seção 6). O mundo do jogo é a Vila das Letras:
    /// Abertura → Perfis → Vila (mapa) → Região → Casa da Letra → Atividade → Resultado.
    /// Também: Missão do Dia, Álbum (figurinhas e medalhas), Sondagem e a festa da região.
    /// </summary>
    public partial class Jogo
    {
        static readonly (Atividade a, string nome, string glifo, string icone, Color cor)[] InfoAtividades =
        {
            (Atividade.Conhecer, "Conhecer", "Aa", null, Cores.Coral),
            (Atividade.Tracar, "Traçar", null, "mao", Cores.Azul),
            (Atividade.CacaSom, "Caça-som", null, "som", Cores.Verde),
            (Atividade.Estoura, "Estoura-letra", null, "estrela", Cores.Roxo),
            (Atividade.Junta, "Junta-junta", "M+A", null, Cores.Amarelo),
            (Atividade.Leitura, "Leitura mágica", null, "album", Cores.Azul),
            (Atividade.Ditado, "Ditado", "ABC", null, Cores.Coral),
            (Atividade.Sinal, "Qual é o sinal?", null, "play", Cores.Roxo),
            (Atividade.Maos, "Mãos que falam", null, "mao", Cores.Verde),
        };

        static (Atividade a, string nome, string glifo, string icone, Color cor) Info(Atividade a)
        {
            var i = InfoAtividades.First(x => x.a == a);
            // para a criança surda o Caça-som é de letra (a pista é a letra escrita e a mão, não o som)
            if (a == Atividade.CacaSom && Libras.Surdo) i.nome = "Caça-letra";
            return i;
        }

        bool cumprimentouVila;
        List<(Letra letra, Atividade atividade)> missao;
        int missaoIndice = -1;
        bool EmMissao => missao != null && missaoIndice >= 0;

        // ================================================================== Abertura (tela inicial)
        // Escolha feita na tela inicial. O botão só LIGA (Libras ou Modo Calmo) para a criança que
        // entrar; desligar é coisa de adulto (Opções ou Painel do professor). Assim, num tablet da
        // escola, uma criança não desliga sem querer o modo do colega.
        Lingua? inicioLingua;
        bool inicioCalmo;
        static bool viuAbertura; // o vídeo de abertura toca no máximo uma vez por sessão
        static bool recusouAbertura; // Modo Calmo: a criança disse "Agora não" à abertura nesta sessão

        public void MostrarAbertura()
        {
            missaoIndice = -1;
            inicioLingua = null;
            inicioCalmo = false;
            Libras.Experimentar(null); // volta ao que está salvo (a última criança do aparelho)
            Calmo.Experimentar(null);
            Som.I.TocarMusica("tema_menu");
            Cenario.I?.Definir("Cenarios/praca", 0.1f);
            TrocarTela(tela =>
            {
                PosicionarPipoca(new Vector2(0.15f, 0.1f), 1.1f);
                Pipoca.Pose(Pipoca.Acenando);

                // logotipo do Alfabicho (sem a imagem, o nome cai em peças de letra)
                LogoAlfabicho(tela, new Vector2(0.6f, 0.8f), 860f);
                BotoesInicio(tela);

                var opcoes = UIKit.Botao(tela, "Opcoes", new Vector2(130, 130), Cores.Cinza, MostrarOpcoes, null, Pele.IcEngrenagem, Formas.Circulo);
                ((RectTransform)opcoes.transform).Posicionar(new Vector2(1f, 1f), new Vector2(130, 130), new Vector2(-95, -95));

                // desfile da bicharada lá embaixo (no Modo Calmo, nada passa correndo pela tela)
                if (!Calmo.MenosMovimento) StartCoroutine(Desfile(tela));
            });
        }

        /// <summary>Os três jeitos de começar: Iniciar, Iniciar Libras e Iniciar Modo Calmo (TEA).</summary>
        void BotoesInicio(RectTransform tela)
        {
            var caixa = UIKit.Novo("Inicio", tela);
            caixa.Posicionar(new Vector2(0.6f, 0.37f), new Vector2(760, 600));
            var tam = new Vector2(700, 140);
            var botoes = new List<Botao>();
            void Travar() { foreach (var b in botoes) b.interativo = false; }

            botoes.Add(BotaoInicio(caixa, "Iniciar", "Iniciar", Pele.IcPlay, Cores.Acerto, tam, new Vector2(0, 185), () =>
            {
                Travar();
                StartCoroutine(Comecar(tela));
            }));
            botoes.Add(BotaoInicio(caixa, "IniciarLibras", "Iniciar Libras", Pele.IcMao, Cores.Roxo, tam, new Vector2(0, 25), () =>
                EscolhaInicioLibras(tela, caixa)));
            botoes.Add(BotaoInicio(caixa, "IniciarCalmo", "Iniciar Modo Calmo (TEA)", Pele.Icone("calmo", Formas.Circulo), Cores.Azul, tam, new Vector2(0, -135), () =>
            {
                Travar();
                inicioCalmo = true;
                Calmo.Experimentar(true); // a tela já fica calma: sem desfile, música baixa, sem pulsar
                StartCoroutine(Comecar(tela));
            }));

            var sub = UIKit.Texto(caixa, "Modo Calmo: pensado para crianças com Transtorno do Espectro Autista (TEA). Menos sons, menos movimento e mais tempo.", 28, Color.white, TextAlignmentOptions.Center, 0.2f);
            sub.rectTransform.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(900, 56), new Vector2(0, -235));
            sub.enableAutoSizing = true;
            sub.fontSizeMin = 20;
            sub.fontSizeMax = 28;

            for (int i = 0; i < botoes.Count; i++)
            {
                if (Calmo.MenosMovimento) continue; // no calmo os botões já estão lá, sem estourar na tela
                Anim.Pop(botoes[i].transform, 0.45f, 0.9f + i * 0.15f);
            }
            if (!Calmo.MenosMovimento) StartCoroutine(PulsarDepois(botoes[0].transform, 1.9f));
        }

        /// <summary>Botão largo com ícone à esquerda e texto grande (alvo bem maior que 120 px).</summary>
        Botao BotaoInicio(RectTransform pai, string nome, string rotulo, Sprite icone, Color cor, Vector2 tam, Vector2 pos, Action acao)
        {
            var b = UIKit.Botao(pai, nome, tam, cor, acao, rotulo);
            ((RectTransform)b.transform).Posicionar(new Vector2(0.5f, 0.5f), tam, pos);
            var conteudo = b.Conteudo;
            var texto = conteudo.GetComponentInChildren<TextMeshProUGUI>();
            if (texto != null)
            {
                texto.rectTransform.offsetMin = new Vector2(tam.y + 10f, texto.rectTransform.offsetMin.y);
                texto.fontSizeMax = 54;
            }
            if (icone != null)
            {
                var ic = UIKit.Imagem(conteudo, "Icone", icone, Color.white);
                ic.raycastTarget = false;
                ic.preserveAspect = true;
                var rt = ic.rectTransform;
                rt.anchorMin = rt.anchorMax = new Vector2(0f, 0.5f);
                rt.sizeDelta = new Vector2(tam.y * 0.62f, tam.y * 0.62f);
                rt.anchoredPosition = new Vector2(tam.y * 0.62f, 0f);
            }
            return b;
        }

        /// <summary>"Iniciar Libras": a versão em Libras muda atividades e falas, então a escolha é explícita.</summary>
        void EscolhaInicioLibras(RectTransform tela, RectTransform botoes)
        {
            botoes.gameObject.SetActive(false);
            var caixa = UIKit.Novo("InicioLibras", tela);
            caixa.Posicionar(new Vector2(0.6f, 0.37f), new Vector2(760, 600));
            var titulo = UIKit.Texto(caixa, "Quem vai brincar com Libras?", 56, Color.white, TextAlignmentOptions.Center, 0.2f);
            titulo.rectTransform.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(900, 80), new Vector2(0, 235));
            var tam = new Vector2(700, 140);
            var lista = new List<Botao>();
            void Escolher(Lingua lg)
            {
                foreach (var b in lista) b.interativo = false;
                inicioLingua = lg;
                Libras.Experimentar(lg); // o intérprete aparece na hora
                StartCoroutine(Comecar(tela));
            }
            lista.Add(BotaoInicio(caixa, "Surdo", "Criança surda: Libras primeiro", Pele.IcMao, Cores.Roxo, tam, new Vector2(0, 105), () => Escolher(Lingua.Surdo)));
            lista.Add(BotaoInicio(caixa, "Aprender", "Criança ouvinte: aprender Libras", Pele.IcMao, Cores.Verde, tam, new Vector2(0, -55), () => Escolher(Lingua.AprendeLibras)));
            var voltar = UIKit.Botao(caixa, "Voltar", new Vector2(300, 100), Cores.Cinza, () =>
            {
                Libras.Experimentar(null);
                Destroy(caixa.gameObject);
                botoes.gameObject.SetActive(true);
            }, "Voltar");
            ((RectTransform)voltar.transform).Posicionar(new Vector2(0.5f, 0.5f), new Vector2(300, 100), new Vector2(0, -205));
            lista.Add(voltar);
            if (!Calmo.MenosMovimento)
                for (int i = 0; i < lista.Count; i++) Anim.Pop(lista[i].transform, 0.35f, i * 0.08f);
        }

        /// <summary>Depois da escolha: vídeo de abertura (1x por sessão; no Modo Calmo pergunta antes) e os perfis.</summary>
        IEnumerator Comecar(RectTransform tela)
        {
            if (!viuAbertura)
            {
                if (!Calmo.AvisarVideos)
                {
                    viuAbertura = true;
                    yield return Cinema.Tocar(Cinema.Abertura);
                }
                // Modo Calmo: pergunta uma vez por sessão; recusar não gasta a abertura de um início normal depois
                else if (!recusouAbertura)
                    yield return Cinema.TocarSePermitido(Cinema.Abertura, assistiu =>
                    {
                        if (assistiu) viuAbertura = true;
                        else recusouAbertura = true;
                    });
            }
            if (tela == null || tela != telaAtual) yield break;
            yield return AberturaParaPerfis(tela);
        }

        void TituloDeTiles(RectTransform tela, string texto, Vector2 ancora, float atraso)
        {
            const float tam = 150f, esp = 14f;
            var larg = texto.Select(c => c == ' ' ? tam * 0.4f : tam).ToList();
            var xs = ModoBaseUtil.Posicoes(larg, esp);
            // Modo Calmo: a letra só desliza um pouquinho de cima (sem cair do alto da tela nem ficar torta)
            bool calmo = Calmo.MenosMovimento;
            for (int i = 0; i < texto.Length; i++)
            {
                if (texto[i] == ' ') continue;
                var t = AtividadeBase.Tile(tela, texto[i].ToString(), i + texto.Length, tam);
                var alvo = new Vector2(xs[i], 0);
                t.Posicionar(ancora, t.sizeDelta, alvo + new Vector2(0, calmo ? 40 : 900));
                if (!calmo) t.localEulerAngles = new Vector3(0, 0, UnityEngine.Random.Range(-8f, 8f));
                Anim.Rodar(t, "entrada", EntradaTile(t, alvo, atraso + i * 0.08f));
            }
        }

        static IEnumerator EntradaTile(RectTransform t, Vector2 alvo, float atraso)
        {
            if (Calmo.MenosMovimento)
            {
                // Modo Calmo: aparece devagar (fade) enquanto desliza até o lugar, sem quicar
                if (!t.TryGetComponent(out CanvasGroup cg)) cg = t.gameObject.AddComponent<CanvasGroup>();
                cg.alpha = 0f;
                yield return new WaitForSecondsRealtime(atraso);
                if (t == null) yield break;
                Anim.Fade(cg, 1f, 0.6f);
                yield return Anim.Mover(t, alvo, 0.6f, Ease.OutCubic);
                if (t != null) yield return Flutuar(t, 7f, 1.6f);
                yield break;
            }
            yield return new WaitForSecondsRealtime(atraso);
            if (t == null) yield break;
            Som.I.Efeito("pipoca_pulo", 0.25f);
            yield return Anim.Mover(t, alvo, 0.7f, Ease.OutBounce);
            yield return new WaitForSecondsRealtime(UnityEngine.Random.Range(0f, 0.8f));
            if (t != null) yield return Flutuar(t, 7f, 1.6f);
        }

        IEnumerator Desfile(RectTransform tela)
        {
            yield return new WaitForSecondsRealtime(1.5f);
            int i = 0;
            var letras = Alfabeto.Letras.ToList();
            if (letras.Count == 0) yield break;
            Sorteio.Embaralhar(letras);
            while (tela != null)
            {
                var l = letras[i++ % letras.Count];
                var img = UIKit.Imagem(tela, "Desfile_" + l.letra, l.Sprite);
                img.raycastTarget = false;
                img.transform.SetAsFirstSibling(); // passa por trás dos botões
                var rt = img.rectTransform;
                rt.anchorMin = rt.anchorMax = new Vector2(1f, 0f);
                rt.pivot = new Vector2(0.5f, 0f);
                rt.sizeDelta = new Vector2(190, 190);
                rt.anchoredPosition = new Vector2(150, 10);
                Anim.Rodar(rt, "andar", Andar(rt, -Jogo.LarguraTela - 300f, 170f));
                yield return new WaitForSecondsRealtime(1.9f);
            }
        }

        /// <summary>Bichinho andando aos pulinhos até um x (âncora à direita ou esquerda).</summary>
        static IEnumerator Andar(RectTransform rt, float xFinal, float vel)
        {
            float t = 0f, y0 = rt.anchoredPosition.y;
            float dir = Mathf.Sign(xFinal - rt.anchoredPosition.x);
            if (dir > 0) rt.localScale = new Vector3(-1, 1, 1); // as artes olham para a esquerda/frente
            while (rt != null && (dir < 0 ? rt.anchoredPosition.x > xFinal : rt.anchoredPosition.x < xFinal))
            {
                t += Time.unscaledDeltaTime;
                var p = rt.anchoredPosition;
                p.x += dir * vel * Time.unscaledDeltaTime;
                p.y = y0 + Mathf.Abs(Mathf.Sin(t * 6f)) * 38f;
                rt.anchoredPosition = p;
                rt.localEulerAngles = new Vector3(0, 0, Mathf.Sin(t * 6f) * 6f);
                yield return null;
            }
            if (rt != null) Destroy(rt.gameObject);
        }

        IEnumerator AberturaParaPerfis(RectTransform tela)
        {
            if (!jaCumprimentou)
            {
                jaCumprimentou = true;
                Pipoca.Comemorar();
                yield return Pipoca.Dizer("ola_vila");
            }
            // durante a fala a criança pode ter ido às Opções: não arrasta ela de lá para os perfis
            if (tela == null || tela != telaAtual) yield break;
            MostrarPerfis();
        }

        // ================================================================== Perfis
        public void MostrarPerfis()
        {
            missaoIndice = -1;
            Perfis.AcumularTempo();
            var lista = Perfis.Lista();
            if (lista.Count == 0)
            {
                MostrarCriarPerfil();
                return;
            }
            Cenario.I?.Definir("Cenarios/praca", 0.3f);
            TrocarTela(tela =>
            {
                PosicionarPipoca(new Vector2(0.1f, 0.04f), 0.85f);
                Pipoca.Pose(Pipoca.Acenando);
                BotaoVoltar(tela, MostrarAbertura);

                var titulo = UIKit.Texto(tela, "Quem vai brincar?", 90, Color.white, TextAlignmentOptions.Center, 0.22f);
                titulo.rectTransform.Posicionar(new Vector2(0.55f, 0.88f), new Vector2(1300, 130));

                int total = lista.Count + (lista.Count < Perfis.Maximo ? 1 : 0);
                int porLinha = Mathf.Min(4, total);
                for (int i = 0; i < total; i++)
                {
                    int linha = i / porLinha, col = i % porLinha;
                    int naLinha = Mathf.Min(porLinha, total - linha * porLinha);
                    float x = (col - (naLinha - 1) / 2f) * 330f;
                    float y = total > porLinha ? (linha == 0 ? 170f : -230f) : -20f;
                    RectTransform card;
                    if (i < lista.Count) card = CartaoPerfil(tela, lista[i]);
                    else
                    {
                        var mais = UIKit.Botao(tela, "Novo", new Vector2(280, 340), Cores.Creme, MostrarCriarPerfil, "+");
                        card = (RectTransform)mais.transform;
                        var t = mais.GetComponentInChildren<TextMeshProUGUI>();
                        t.fontSizeMax = 150;
                        t.fontSize = 150;
                    }
                    card.Posicionar(new Vector2(0.55f, 0.47f), card.sizeDelta, new Vector2(x, y));
                    Anim.Pop(card, 0.35f, 0.1f + i * 0.07f);
                }
                StartCoroutine(Pipoca.Dizer("quem_joga"));
            });
        }

        RectTransform CartaoPerfil(RectTransform tela, Crianca c)
        {
            var b = UIKit.Botao(tela, "Perfil_" + c.id, new Vector2(280, 340), Cores.Creme, () => EntrarComo(c));
            var conteudo = b.Conteudo;
            var bicho = UIKit.Imagem(conteudo, "Avatar", c.Avatar.Sprite);
            bicho.rectTransform.Posicionar(new Vector2(0.5f, 0.6f), new Vector2(210, 210));
            bicho.raycastTarget = false;
            var nome = UIKit.Texto(conteudo, c.apelido, 46, Cores.Contorno);
            nome.rectTransform.Posicionar(new Vector2(0.5f, 0.17f), new Vector2(260, 70));
            nome.enableAutoSizing = true;
            nome.fontSizeMin = 24;
            nome.fontSizeMax = 46;
            // selos para o adulto ver a configuração de cada criança (sem "TEA" no cartão: não expõe ninguém)
            if (c.lingua != (int)Lingua.Portugues) Selo(conteudo, "Libras", Cores.Roxo, new Vector2(0.75f, 0.94f));
            if (c.calmo) Selo(conteudo, "Calmo", Cores.Azul, new Vector2(0.25f, 0.94f));
            return (RectTransform)b.transform;
        }

        static void Selo(Transform pai, string texto, Color cor, Vector2 ancora)
        {
            var fundo = UIKit.Imagem(pai, "Selo_" + texto, Formas.Arredondado, cor, true);
            fundo.preserveAspect = false;
            fundo.raycastTarget = false;
            fundo.rectTransform.Posicionar(ancora, new Vector2(120, 44));
            var t = UIKit.Texto(fundo.transform, texto, 26, Color.white);
            t.rectTransform.Esticar(4);
            t.enableAutoSizing = true;
            t.fontSizeMin = 16;
            t.fontSizeMax = 26;
        }

        void EntrarComo(Crianca c)
        {
            // o botão da tela inicial só LIGA: Modo Calmo, ou Libras para quem ainda está em Português
            if (inicioCalmo && !c.calmo)
            {
                c.calmo = true;
                c.cfgCalmo ??= new ConfigCalmo();
            }
            if (inicioLingua.HasValue && c.lingua == (int)Lingua.Portugues) c.lingua = (int)inicioLingua.Value;
            bool diaNovo = Perfis.Selecionar(c);
            var novas = Conquistas.Verificar();
            Perfis.Salvar();
            MostrarVila(diaNovo ? "volte_amanha" : null, novas);
        }

        // ------------------------------------------------------------------ criar perfil
        void MostrarCriarPerfil()
        {
            // criança nova: começa calma só se a tela inicial pediu (ou se o adulto ligar aqui)
            Calmo.Experimentar(inicioCalmo);
            Cenario.I?.Definir("Cenarios/praca", 0.35f);
            TrocarTela(tela =>
            {
                PosicionarPipoca(new Vector2(0.08f, 0.02f), 0.7f);
                Pipoca.Pose(Pipoca.Apontando);
                BotaoVoltar(tela, () =>
                {
                    Libras.Experimentar(inicioLingua); // volta ao que a tela inicial escolheu
                    Calmo.Experimentar(inicioCalmo ? true : (bool?)null);
                    if (Perfis.Lista().Count > 0) MostrarPerfis(); else MostrarAbertura();
                });

                // desde 15/12/2026 a criança não escolhe um bichinho: só diz o nome, e a Pipoca conduz a trilha
                var titulo = UIKit.Texto(tela, "Qual é o seu nome?", 80, Color.white, TextAlignmentOptions.Center, 0.22f);
                titulo.rectTransform.Posicionar(new Vector2(0.55f, 0.91f), new Vector2(1300, 120));

                var painel = Pele.Painel(tela, "Painel", new Vector2(1560, 690));
                painel.rectTransform.Posicionar(new Vector2(0.55f, 0.535f), painel.rectTransform.sizeDelta);
                EscolhaLingua(painel.transform, new Vector2(-190, -268), true, 360f);
                ChaveCalmoPrevia(painel.transform, new Vector2(585, -268));

                // a Pipoca e a fileira de bichinhos da trilha, de A a Z, mostram o caminho que vem pela frente
                var trilha = Dominio.Trilha;
                for (int i = 0; i < trilha.Count; i++)
                {
                    var img = UIKit.Imagem(painel.transform, "Trilha_" + trilha[i].letra, trilha[i].Sprite);
                    img.raycastTarget = false;
                    int linha = i / 13, col = i % 13;
                    img.rectTransform.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(100, 100),
                        new Vector2((col - 6f) * 112f, 230f - linha * 105f));
                    Anim.Pop(img.rectTransform, 0.3f, 0.1f + i * 0.03f);
                }

                var campo = CampoTexto(painel.transform, "Seu nome ou apelido", new Vector2(0.5f, 0.5f), new Vector2(760, 120));
                ((RectTransform)campo.transform).anchoredPosition = new Vector2(-170, -40);
                var pronto = UIKit.Botao(painel.transform, "Pronto", new Vector2(330, 130), Cores.Acerto, () =>
                {
                    var c = Perfis.Criar(campo.text, "A");
                    EntrarComo(c);
                }, "Pronto!");
                ((RectTransform)pronto.transform).Posicionar(new Vector2(0.5f, 0.5f), new Vector2(330, 130), new Vector2(420, -40));
                StartCoroutine(PulsarDepois(pronto.transform, 1.5f));
                StartCoroutine(Pipoca.Dizer("novo_perfil", Pipoca.Apontando));
            });
        }

        /// <summary>
        /// As três versões do jogo: Português, Libras (criança surda) e Aprender Libras (criança ouvinte).
        /// Na criação do perfil, experimenta a língua (o intérprete aparece na hora); nas Opções, muda a da criança.
        /// </summary>
        void EscolhaLingua(Transform pai, Vector2 pos, bool experimentar, float largura = 440f, bool descricao = true)
        {
            var linha = UIKit.Novo("Lingua", pai);
            linha.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(largura * 3 + 60, 96), pos);
            var atual = experimentar ? (Libras.Previa ?? Libras.Padrao) : Libras.Atual;
            var botoes = new Dictionary<Lingua, Botao>();
            TextMeshProUGUI desc = null;
            if (descricao)
            {
                desc = UIKit.Texto(pai, Libras.Descricao(atual), 30, Cores.Contorno);
                desc.rectTransform.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(1400, 44), pos + new Vector2(0, -66));
                desc.enableAutoSizing = true;
                desc.fontSizeMin = 20;
                desc.fontSizeMax = 30;
            }
            var cores = new[] { Cores.Azul, Cores.Roxo, Cores.Verde };
            var linguas = new[] { Lingua.Portugues, Lingua.Surdo, Lingua.AprendeLibras };
            void Pintar()
            {
                foreach (var kv in botoes)
                {
                    bool sel = kv.Key == atual;
                    kv.Value.Pintar(sel ? cores[(int)kv.Key] : Cores.Cinza);
                    kv.Value.transform.localScale = Vector3.one * (sel ? 1.06f : 0.94f);
                }
                if (desc != null) desc.text = Libras.Descricao(atual);
            }
            for (int i = 0; i < linguas.Length; i++)
            {
                var lg = linguas[i];
                var b = UIKit.Botao(linha, "L_" + lg, new Vector2(largura, 84), cores[i], () =>
                {
                    atual = lg;
                    if (experimentar) Libras.Experimentar(lg);
                    else if (Perfis.AtualSeHouver != null) Libras.Definir(Perfis.AtualSeHouver, lg);
                    else { Libras.Padrao = lg; Interprete.I?.Atualizar(); }
                    Pintar();
                    if (Libras.Ativo) Interprete.I?.Sinalizar("fala_ola", Libras.Descricao(lg), false);
                }, Libras.NomeCurto(lg));
                ((RectTransform)b.transform).Posicionar(new Vector2(0.5f, 0.5f), new Vector2(largura, 84), new Vector2((i - 1) * (largura + 30f), 0));
                botoes[lg] = b;
            }
            Pintar();
        }

        /// <summary>Liga/desliga o Modo Calmo da criança que está sendo criada (prévia na hora).</summary>
        void ChaveCalmoPrevia(Transform pai, Vector2 pos)
        {
            Botao b = null;
            string Rotulo() => Calmo.Ativo ? "Modo calmo: Sim" : "Modo calmo: Não";
            b = UIKit.Botao(pai, "Calmo", new Vector2(330, 84), Calmo.Ativo ? Cores.Azul : Cores.Cinza, () =>
            {
                Calmo.Experimentar(!Calmo.Ativo);
                b.Pintar(Calmo.Ativo ? Cores.Azul : Cores.Cinza);
                var t = b.Conteudo.GetComponentInChildren<TextMeshProUGUI>();
                if (t != null) t.text = Rotulo();
            }, Rotulo());
            ((RectTransform)b.transform).Posicionar(new Vector2(0.5f, 0.5f), new Vector2(330, 84), pos);
        }

        static TMP_InputField CampoTexto(Transform pai, string dica, Vector2 ancora, Vector2 tamanho)
        {
            var spr = Pele.Get("painel_simples");
            var fundo = UIKit.Imagem(pai, "Campo", spr ?? Formas.Arredondado, spr != null ? Color.white : Cores.Creme, true);
            fundo.preserveAspect = false;
            fundo.rectTransform.Posicionar(ancora, tamanho);
            var area = UIKit.Novo("Area", fundo.transform).Esticar();
            area.offsetMin = new Vector2(36, 12);
            area.offsetMax = new Vector2(-36, -12);
            area.gameObject.AddComponent<RectMask2D>();
            var placeholder = UIKit.Texto(area, dica, 46, new Color(Cores.Contorno.r, Cores.Contorno.g, Cores.Contorno.b, 0.4f), TextAlignmentOptions.Left);
            placeholder.fontStyle = FontStyles.Italic;
            var texto = UIKit.Texto(area, "", 50, Cores.Contorno, TextAlignmentOptions.Left);
            texto.textWrappingMode = TextWrappingModes.NoWrap;
            // o campo é montado desativado: o OnEnable do TMP_InputField precisa já ver o texto e a área
            fundo.gameObject.SetActive(false);
            var campo = fundo.gameObject.AddComponent<TMP_InputField>();
            campo.targetGraphic = fundo;
            campo.textViewport = area;
            campo.textComponent = texto;
            campo.placeholder = placeholder;
            campo.fontAsset = UIKit.Fonte;
            campo.pointSize = 50;
            campo.characterLimit = 14;
            campo.lineType = TMP_InputField.LineType.SingleLine;
            fundo.gameObject.SetActive(true);
            return campo;
        }

        // ================================================================== Sondagem
        void IniciarSondagem()
        {
            Som.I.TocarMusica("trilha_jogo");
            Cenario.I?.Definir("Cenarios/praca", 0.4f);
            TrocarTela(tela =>
            {
                PosicionarPipoca(new Vector2(0.09f, 0.02f), 0.7f);
                var area = AreaDeJogo(tela);
                var s = tela.gameObject.AddComponent<Sondagem>();
                BotaoVoltar(tela, () => MostrarVila());
                BotaoOuvir(tela, s.RepetirAudio);
                s.Montar(this, area, CriarBarraProgresso(tela), _ =>
                {
                    s.Aplicar();
                    StartCoroutine(FimSondagem(tela));
                });
            });
        }

        IEnumerator FimSondagem(RectTransform tela)
        {
            Efeitos.Confete(40);
            yield return Pipoca.Dizer("sondagem_fim", Pipoca.Comemorando);
            // tocou em Voltar durante a fala: já está na Vila (as medalhas aparecem na próxima conquista)
            if (tela == null || tela != telaAtual) yield break;
            var novas = Conquistas.Verificar();
            Perfis.Salvar(); // as medalhas novas não podem se perder se o app fechar
            MostrarVila(null, novas);
        }

        // ================================================================== Vila (mapa)
        public void MostrarVila(string falaInicial = null, List<Medalha> medalhasNovas = null)
        {
            missaoIndice = -1;
            Som.I.TocarMusica("tema_menu");
            Cenario.I?.Definir("Cenarios/mapa_vila", 0f);
            var c = Perfis.Atual;
            TrocarTela(tela =>
            {
                PosicionarPipoca(new Vector2(0.06f, 0.01f), 0.62f);
                Pipoca.Pose(Pipoca.Apontando);
                Topo(tela, MostrarPerfis);

                // os marcadores ficam presos ao retângulo da arte do mapa (em 4:3 a arte é cortada dos lados)
                var arteMapa = Resources.Load<Sprite>("Cenarios/mapa_vila");
                var mapa = UIKit.Imagem(tela, "Mapa", arteMapa, arteMapa != null ? Color.white : new Color(1, 1, 1, 0));
                mapa.preserveAspect = false;
                mapa.raycastTarget = false;
                mapa.rectTransform.Esticar();
                var ajuste = mapa.gameObject.AddComponent<AspectRatioFitter>();
                ajuste.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
                ajuste.aspectRatio = arteMapa != null ? arteMapa.rect.width / arteMapa.rect.height : 16f / 9f;
                mapa.transform.SetAsFirstSibling();

                // tamanho real da arte (envelope) para manter os marcadores dentro da área visível
                var areaTela = tela.rect.size;
                float asp = ajuste.aspectRatio;
                var tamMapa = areaTela.y > 0f && areaTela.x / areaTela.y > asp
                    ? new Vector2(areaTela.x, areaTela.x / asp)
                    : new Vector2(areaTela.y * asp, areaTela.y);

                // Trilha da Pipoca (desde 15/12/2026): a criança não escolhe a região; a Pipoca leva de A a Z
                trilhaLetra = null;
                trilhaPasso = -1;
                var atual = Dominio.LetraAtual();
                CartaoDaTrilha(tela, atual);
                FileiraDaTrilha(tela, atual);

                // Missão do Dia e Álbum
                bool feita = c.missaoDia == Perfis.Hoje;
                var missaoBt = UIKit.Botao(tela, "Missao", new Vector2(400, 150), feita ? Cores.Cinza : Cores.Amarelo, IniciarMissao,
                    feita ? "Missão feita!" : "Missão do Dia");
                ((RectTransform)missaoBt.transform).Posicionar(new Vector2(1f, 0f), new Vector2(400, 150), new Vector2(-240, 100));
                if (!feita) StartCoroutine(PulsarDepois(missaoBt.transform, 1f));
                var album = UIKit.Botao(tela, "Album", new Vector2(150, 150), Cores.Roxo, () => MostrarAlbum(), null, Pele.IcAlbum, Formas.Circulo);
                // acima da Missão, no canto: em (-540, 100) cobria o marcador e a placa da Praia do Vento
                ((RectTransform)album.transform).Posicionar(new Vector2(1f, 0f), new Vector2(150, 150), new Vector2(-90, 275));

                StartCoroutine(FalasDaVila(tela, falaInicial, medalhasNovas));
            });
        }

        IEnumerator FalasDaVila(RectTransform tela, string falaInicial, List<Medalha> medalhas)
        {
            yield return new WaitForSecondsRealtime(0.6f);
            if (medalhas != null)
            {
                // Modo Calmo: as medalhas novas aparecem juntas num cartão parado
                if (CelebracaoCalma) yield return GanhosCalmo(null, null, medalhas);
                else foreach (var m in medalhas) yield return MostrarMedalha(m);
            }
            // a criança pode já ter saído da Vila: as falas daqui não podem tocar por cima de outra tela
            if (tela == null || tela != telaAtual) yield break;
            if (!string.IsNullOrEmpty(falaInicial))
            {
                Pipoca.Comemorar();
                yield return Pipoca.Dizer(falaInicial, Pipoca.Comemorando);
            }
            if (!cumprimentouVila && tela != null && tela == telaAtual)
            {
                cumprimentouVila = true;
                var atual = Dominio.LetraAtual();
                if (Dominio.Trilha.All(Dominio.TrilhaFeita)) yield return Pipoca.Dizer("trilha_fim", Pipoca.Comemorando);
                else if (Dominio.TrilhaFeita(atual)) yield return Pipoca.Dizer("trilha_espera", Pipoca.Joinha);
                else
                {
                    yield return Pipoca.Dizer("trilha_vamos", Pipoca.Apontando);
                    if (tela != null && tela == telaAtual) yield return Som.I.FalarEEsperar(atual.audioNome, atual.letra);
                }
            }
        }

        // ================================================================== Trilha da Pipoca
        // A criança segue as letras em ordem alfabética. Em cada letra (uma etapa) passa por todas as
        // brincadeiras da casa e depois pelos 5 jogos de sílabas. Com "uma letra por aula" (Painel do
        // professor), a próxima letra espera o adulto liberar.

        Letra trilhaLetra;
        int trilhaPasso = -1;
        // agenda visual (Modo Calmo): o passo que já mostrou "Agora → Depois" (não repete ao tocar "Vamos!")
        Letra agendaLetra;
        int agendaPasso = -1;
        bool EmTrilha => trilhaLetra != null && trilhaPasso >= 0;

        /// <summary>Cartão grande da letra de agora, com o botão "Vamos!".</summary>
        void CartaoDaTrilha(RectTransform tela, Letra atual)
        {
            bool tudo = Dominio.Trilha.All(Dominio.TrilhaFeita);
            bool esperando = !tudo && Dominio.TrilhaFeita(atual); // terminou a letra e espera a próxima aula
            var cartao = Pele.Painel(tela, "CartaoTrilha", new Vector2(900, 400)).rectTransform;
            cartao.Posicionar(new Vector2(0.54f, 0.62f), cartao.sizeDelta);
            Anim.Pop(cartao, 0.4f, 0.1f);

            var bicho = UIKit.Imagem(cartao, "Bicho", atual.Sprite);
            bicho.rectTransform.Posicionar(new Vector2(0f, 0.5f), new Vector2(330, 330), new Vector2(190, 10));
            bicho.raycastTarget = false;
            var tile = AtividadeBase.Tile(cartao, atual.letra + atual.minuscula, atual.ordem, 110);
            tile.Posicionar(new Vector2(0f, 0f), tile.sizeDelta, new Vector2(320, 70));

            string titulo = tudo ? "Trilha completa!" : esperando ? "Até a próxima aula!" : $"Letra {atual.letra}";
            var t = UIKit.Texto(cartao, titulo, 76, Cores.Coral, TextAlignmentOptions.Center, 0.12f);
            t.rectTransform.Posicionar(new Vector2(0.69f, 0.8f), new Vector2(520, 100));
            t.enableAutoSizing = true;
            t.fontSizeMin = 40;
            t.fontSizeMax = 76;
            var n = UIKit.Texto(cartao, atual.NomeCompleto, 40, Cores.Contorno);
            n.rectTransform.Posicionar(new Vector2(0.69f, 0.6f), new Vector2(520, 70));
            n.enableAutoSizing = true;
            n.fontSizeMin = 24;
            n.fontSizeMax = 40;

            if (esperando)
            {
                var aviso = UIKit.Texto(cartao, "Um adulto libera a próxima letra no Painel do professor.", 30, Cores.Contorno);
                aviso.rectTransform.Posicionar(new Vector2(0.69f, 0.3f), new Vector2(520, 130));
                aviso.enableAutoSizing = true;
                aviso.fontSizeMin = 20;
                aviso.fontSizeMax = 30;
                return;
            }
            var vamos = UIKit.Botao(cartao, "Vamos", new Vector2(380, 150), Cores.Acerto, () => MostrarCasa(atual), tudo ? "De novo!" : "Vamos!");
            ((RectTransform)vamos.transform).Posicionar(new Vector2(0.69f, 0.27f), new Vector2(380, 150));
            StartCoroutine(PulsarDepois(vamos.transform, 1.2f));
        }

        /// <summary>As 26 letras da trilha: feitas (dá para brincar de novo), a de agora e as que vêm depois.</summary>
        void FileiraDaTrilha(RectTransform tela, Letra atual)
        {
            var trilha = Dominio.Trilha;
            var faixa = Pele.Painel(tela, "FaixaTrilha", new Vector2(1440, 250), false).rectTransform;
            faixa.Posicionar(new Vector2(0.54f, 0.27f), faixa.sizeDelta);
            for (int i = 0; i < trilha.Count; i++)
            {
                var l = trilha[i];
                bool feita = Dominio.TrilhaFeita(l), agora = l == atual && !feita, livre = Dominio.Liberada(l);
                var cor = feita ? Cores.Acerto : agora ? Cores.Amarelo : Cores.Cinza;
                int linha = i / 13, col = i % 13;
                var b = UIKit.Botao(faixa, "Letra_" + l.letra, new Vector2(96, 96), cor, () =>
                {
                    if (Dominio.Liberada(l)) { MostrarCasa(l); return; }
                    Som.I.Efeito("erro");
                    Anim.Tremer((RectTransform)faixa.Find("Letra_" + l.letra));
                    Pipoca.DizerSemEsperar(Dominio.EsperandoAula(l) ? "trilha_espera" : "trilha_ainda", Pipoca.Pensando);
                }, null, null, Formas.Circulo);
                var rt = (RectTransform)b.transform;
                rt.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(96, 96), new Vector2((col - 6f) * 106f, 56f - linha * 112f));
                Anim.Pop(rt, 0.3f, 0.2f + i * 0.025f);
                if (agora || feita)
                {
                    var bicho = UIKit.Imagem(b.Conteudo, "Bicho", l.Sprite);
                    bicho.rectTransform.Esticar(6);
                    bicho.raycastTarget = false;
                }
                var letra = UIKit.Texto(b.Conteudo, l.letra, agora || feita ? 30 : 52, agora || feita ? Cores.Contorno : Color.white,
                    TextAlignmentOptions.Center, agora || feita ? 0f : 0.2f);
                if (agora || feita) letra.rectTransform.Posicionar(new Vector2(0.82f, 0.16f), new Vector2(44, 44));
                else letra.rectTransform.Esticar();
                if (!livre && !feita)
                {
                    var cad = UIKit.Imagem(b.Conteudo, "Cadeado", Pele.IcCadeado, new Color(1, 1, 1, 0.85f));
                    cad.rectTransform.Posicionar(new Vector2(0.8f, 0.18f), new Vector2(38, 38));
                    cad.raycastTarget = false;
                }
                if (agora) StartCoroutine(PulsarDepois(rt, 0.8f + i * 0.02f));
            }
        }

        /// <summary>
        /// Deslocamento que mantém um marcador (e a placa embaixo dele) dentro da tela. Em 20:9 e 4:3 a arte
        /// do mapa é cortada (envelope) e marcadores perto da borda ficavam fora da tela; nos cantos de baixo
        /// ficam a Pipoca (esquerda) e os botões Missão/Álbum (direita), que cobriam os marcadores.
        /// </summary>
        static Vector2 DentroDaTela(Vector2 ancora, Vector2 tamMapa, Vector2 area)
        {
            if (area.x <= 0f || area.y <= 0f) return Vector2.zero;
            var p = Vector2.Scale(ancora - new Vector2(0.5f, 0.5f), tamMapa); // em relação ao centro da tela
            float mx = Mathf.Max(0f, area.x / 2f - 170f);
            bool canto = p.x < -area.x / 2f + 330f || p.x > area.x / 2f - 480f;
            float yMin = -area.y / 2f + (canto ? 360f : 185f);
            float yMax = Mathf.Max(yMin, area.y / 2f - 275f); // barra de cima (voltar, criança, sementes)
            var alvo = new Vector2(Mathf.Clamp(p.x, -mx, mx), Mathf.Clamp(p.y, yMin, yMax));
            return alvo - p;
        }

        void MarcadorRegiao(RectTransform tela, Regiao r, int ordem, Letra atual, Vector2 tamMapa, Vector2 area)
        {
            bool livre = Dominio.RegiaoLiberada(r);
            bool completa = Dominio.RegiaoCompleta(r);
            var letras = Alfabeto.DaRegiao(r);
            var cor = livre ? Cores.DaSilaba(ordem) : Cores.Cinza;
            var b = UIKit.Botao(tela, "Regiao_" + r.id, new Vector2(170, 170), cor, () =>
            {
                if (!Dominio.RegiaoLiberada(r))
                {
                    Som.I.Efeito("erro");
                    Anim.Tremer((RectTransform)tela.Find("Regiao_" + r.id));
                    Pipoca.DizerSemEsperar("dormindo", Pipoca.Pensando);
                    return;
                }
                MostrarRegiao(r);
            }, null, null, Formas.Circulo);
            var rt = (RectTransform)b.transform;
            var pos = r.PosicaoMapa;
            rt.anchorMin = rt.anchorMax = pos;
            rt.anchoredPosition = DentroDaTela(pos, tamMapa, area);
            Anim.Pop(rt, 0.4f, 0.15f + ordem * 0.1f);

            // bichinho da 1ª letra da região, ou cadeado
            if (livre)
            {
                var guia = letras.FirstOrDefault(l => l == atual) ?? letras[0];
                var bicho = UIKit.Imagem(b.Conteudo, "Bicho", guia.Sprite);
                bicho.rectTransform.Esticar(8);
                bicho.raycastTarget = false;
            }
            else
            {
                var cad = UIKit.Imagem(b.Conteudo, "Cadeado", Pele.IcCadeado, Color.white);
                cad.rectTransform.Esticar(38);
                cad.raycastTarget = false;
            }

            // plaquinha com o nome e as amizades
            var placa = Pele.Painel(rt, "Placa", new Vector2(320, 96), false);
            placa.rectTransform.Posicionar(new Vector2(0.5f, 0f), placa.rectTransform.sizeDelta, new Vector2(0, -40));
            placa.raycastTarget = false;
            var nome = UIKit.Texto(placa.transform, $"{r.nome}\n<size=70%>{Dominio.AmigasNaRegiao(r)}/{letras.Count} amigos</size>", 30, Cores.Contorno);
            nome.lineSpacing = -18;
            nome.rectTransform.Esticar(6);

            if (completa)
            {
                var med = UIKit.Imagem(rt, "Medalha", Pele.IcMedalha, Color.white);
                med.rectTransform.Posicionar(new Vector2(1f, 1f), new Vector2(80, 100), new Vector2(-10, -10));
                med.raycastTarget = false;
            }
            if (letras.Contains(atual) && livre)
            {
                // mãozinha apontando para onde a criança está aprendendo agora
                var mao = UIKit.Imagem(rt, "Mao", Pele.IcMao, Color.white);
                mao.rectTransform.Posicionar(new Vector2(0.5f, 1f), new Vector2(90, 110), new Vector2(40, 60));
                mao.rectTransform.localEulerAngles = new Vector3(0, 0, 160);
                mao.raycastTarget = false;
                Anim.Rodar(mao.rectTransform, "flutuar", Flutuar(mao.rectTransform, 14f, 4f));
            }
        }

        void MarcadorIlha(RectTransform tela, int ordem, Vector2 tamMapa, Vector2 area)
        {
            var ilha = Alfabeto.Ilha;
            bool livre = Progresso.TodosLiberados || Dominio.TotalAmigas >= 9;
            var b = UIKit.Botao(tela, "Ilha", new Vector2(170, 170), livre ? Cores.Amarelo : Cores.Cinza, () =>
            {
                if (!(Progresso.TodosLiberados || Dominio.TotalAmigas >= 9))
                {
                    Som.I.Efeito("erro");
                    Anim.Tremer((RectTransform)tela.Find("Ilha"));
                    Pipoca.DizerSemEsperar("dormindo", Pipoca.Pensando);
                    return;
                }
                MostrarMapa();
            }, null, null, Formas.Circulo);
            var rt = (RectTransform)b.transform;
            rt.anchorMin = rt.anchorMax = ilha != null ? ilha.PosicaoMapa : new Vector2(0.85f, 0.73f);
            rt.anchoredPosition = DentroDaTela(rt.anchorMin, tamMapa, area);
            Anim.Pop(rt, 0.4f, 0.15f + ordem * 0.1f);
            var ic = UIKit.Imagem(b.Conteudo, "Icone", livre ? Pele.IcTrofeu : Pele.IcCadeado, Color.white);
            ic.rectTransform.Esticar(34);
            ic.raycastTarget = false;
            var placa = Pele.Painel(rt, "Placa", new Vector2(320, 80), false);
            placa.rectTransform.Posicionar(new Vector2(0.5f, 0f), placa.rectTransform.sizeDelta, new Vector2(0, -34));
            placa.raycastTarget = false;
            UIKit.Texto(placa.transform, ilha?.nome ?? "Ilha das Sílabas", 30, Cores.Contorno);
        }

        /// <summary>Barra de cima das telas da Vila: voltar, criança atual e sementes.</summary>
        void Topo(RectTransform tela, Action voltar)
        {
            if (voltar != null) BotaoVoltar(tela, voltar);
            var c = Perfis.Atual;
            var chip = Pele.Painel(tela, "Crianca", new Vector2(330, 110), false);
            chip.rectTransform.Posicionar(new Vector2(0f, 1f), chip.rectTransform.sizeDelta, new Vector2(370, -95));
            var av = UIKit.Imagem(chip.transform, "Avatar", c.Avatar.Sprite);
            av.rectTransform.Posicionar(new Vector2(0f, 0.5f), new Vector2(120, 120), new Vector2(55, 10));
            av.raycastTarget = false;
            var nome = UIKit.Texto(chip.transform, c.apelido, 40, Cores.Contorno, TextAlignmentOptions.Left);
            nome.rectTransform.offsetMin = new Vector2(125, 0);
            nome.enableAutoSizing = true;
            nome.fontSizeMin = 22;
            nome.fontSizeMax = 40;
            Pele.Contador(tela, "semente", c.sementes.ToString(), new Vector2(1f, 1f), new Vector2(-175, -95));
        }

        // ================================================================== Região
        void MostrarRegiao(Regiao r)
        {
            // primeira visita da criança à região: vídeo de chegada
            if (VideoAntes(Cinema.Fase(r.id), () => MostrarRegiao(r))) return;
            missaoIndice = -1;
            Cenario.I?.Definir(r.cenario, 0f);
            TrocarTela(tela =>
            {
                PosicionarPipoca(new Vector2(0.06f, 0.01f), 0.62f);
                Pipoca.Pose(Pipoca.Acenando);
                Topo(tela, () => MostrarVila());

                var faixaSpr = Pele.Get("faixa");
                RectTransform titulo;
                if (faixaSpr != null)
                {
                    var faixa = UIKit.Imagem(tela, "Faixa", faixaSpr, Color.white, true);
                    faixa.preserveAspect = false;
                    titulo = faixa.rectTransform;
                    titulo.Posicionar(new Vector2(0.55f, 0.88f), new Vector2(820, 150));
                    var t = UIKit.Texto(titulo, r.nome, 56, Color.white, TextAlignmentOptions.Center, 0.2f);
                    t.rectTransform.offsetMin = new Vector2(120, 30);
                    t.rectTransform.offsetMax = new Vector2(-120, -10);
                }
                else
                {
                    var t = UIKit.Texto(tela, r.nome, 80, Color.white, TextAlignmentOptions.Center, 0.22f);
                    titulo = t.rectTransform;
                    titulo.Posicionar(new Vector2(0.55f, 0.88f), new Vector2(1200, 120));
                }
                Anim.Pop(titulo, 0.4f);

                var letras = Alfabeto.DaRegiao(r);
                for (int i = 0; i < letras.Count; i++)
                {
                    float x = Mathf.Lerp(0.24f, 0.88f, letras.Count == 1 ? 0.5f : i / (float)(letras.Count - 1));
                    float y = i % 2 == 0 ? 0.36f : 0.48f;
                    CasaDoBicho(tela, letras[i], new Vector2(x, y), i);
                }
                StartCoroutine(Pipoca.Dizer("regiao_escolha"));
            });
        }

        void CasaDoBicho(RectTransform tela, Letra l, Vector2 ancora, int ordem)
        {
            bool livre = Dominio.Liberada(l);
            bool amiga = Dominio.Amiga(l);
            var raiz = UIKit.Novo("Casa_" + l.letra, tela);
            raiz.Posicionar(ancora, new Vector2(300, 380));
            Anim.Pop(raiz, 0.4f, 0.1f + ordem * 0.1f);

            // anel de domínio
            var anelFundo = UIKit.Imagem(raiz, "AnelFundo", Formas.Anel, new Color(1, 1, 1, 0.55f));
            anelFundo.rectTransform.Posicionar(new Vector2(0.5f, 0.6f), new Vector2(290, 290));
            anelFundo.raycastTarget = false;
            var anel = UIKit.Imagem(raiz, "Anel", Formas.Anel, amiga ? Cores.Acerto : l.Cor);
            anel.rectTransform.Posicionar(new Vector2(0.5f, 0.6f), new Vector2(290, 290));
            anel.type = Image.Type.Filled;
            anel.fillMethod = Image.FillMethod.Radial360;
            anel.fillOrigin = (int)Image.Origin360.Top;
            anel.fillClockwise = true;
            anel.fillAmount = livre ? Mathf.Max(0.04f, Dominio.DominioLetra(l)) : 0f;
            anel.raycastTarget = false;

            var bicho = UIKit.Imagem(raiz, "Bicho", l.Sprite, livre ? Color.white : new Color(0.32f, 0.3f, 0.38f, 0.85f));
            bicho.rectTransform.Posicionar(new Vector2(0.5f, 0.6f), new Vector2(250, 250));
            var vivo = bicho.gameObject.AddComponent<Vivo>();
            vivo.parado = !livre;
            vivo.Quadros(l);
            vivo.aoTocar = () =>
            {
                if (!Dominio.Liberada(l))
                {
                    Pipoca.DizerSemEsperar("dormindo", Pipoca.Pensando);
                    return;
                }
                MostrarCasa(l);
            };

            var tile = AtividadeBase.Tile(raiz, l.letra + l.minuscula, l.ordem, 100);
            tile.Posicionar(new Vector2(0.5f, 0f), tile.sizeDelta, new Vector2(0, 50));
            if (!livre)
            {
                var zz = UIKit.Texto(raiz, "Zzz", 54, Color.white, TextAlignmentOptions.Center, 0.2f);
                zz.rectTransform.Posicionar(new Vector2(0.8f, 0.92f), new Vector2(160, 80));
                // Modo Calmo: o "Zzz" fica parado (são vários bichos dormindo ao mesmo tempo)
                if (!Calmo.MenosMovimento) Anim.Rodar(zz.rectTransform, "flutuar", Flutuar(zz.rectTransform, 10f, 2f));
            }
            if (amiga)
            {
                var cor = UIKit.Imagem(raiz, "Amiga", Pele.IcCoracao, Color.white);
                cor.rectTransform.Posicionar(new Vector2(0.85f, 0.88f), new Vector2(80, 70));
                cor.raycastTarget = false;
            }
            // Modo Calmo: o Cantinho da Calma fica sempre à mão nas telas da Vila
            if (Calmo.Cantinho) CantinhoCalma.CriarBotao(tela, new Vector2(0f, 1f), new Vector2(620, -95));
        }

        // ================================================================== Casa da Letra
        /// <summary>
        /// Casa da letra = etapa da trilha. A Pipoca apresenta o bichinho e mostra os passos da etapa
        /// (todas as brincadeiras e os 5 jogos de sílabas). "Vamos!" segue do passo em que a criança parou;
        /// os passos já feitos dá para repetir tocando neles.
        /// </summary>
        void MostrarCasa(Letra l)
        {
            missaoIndice = -1;
            var reg = Alfabeto.Regiao(l.regiao);
            var est = Dominio.Estado(l);
            var passos = Dominio.Passos(l);
            int feitos = est.trilha ? passos.Count : Mathf.Clamp(est.passo, 0, passos.Count);
            int proximo = trilhaLetra == l && trilhaPasso >= 0 && trilhaPasso < passos.Count
                ? trilhaPasso
                : (est.trilha ? 0 : Mathf.Min(feitos, passos.Count - 1));
            trilhaLetra = l;
            trilhaPasso = proximo;
            agendaPasso = -1;
            // primeira vez num lugar da cidade: o vídeo da região abre a etapa
            if (reg != null && VideoAntes(Cinema.Fase(reg.id), () => MostrarCasa(l))) return;
            Som.I.TocarMusica("tema_menu");
            Cenario.I?.Definir(reg?.cenario, 0.2f);
            TrocarTela(tela =>
            {
                // a Pipoca fica no canto e é quem apresenta o bichinho (os bichos não falam)
                PosicionarPipoca(new Vector2(0.05f, 0.01f), 0.45f, true, true);
                Topo(tela, () => MostrarVila());

                // o bichinho grandão à esquerda
                var vivo = AtividadeBase.Bicho(tela, l, new Vector2(0.2f, 0.52f), 460);
                Anim.Pop(vivo.transform, 0.45f);
                vivo.aoTocar = () => Anim.Rodar(vivo, "falar", Falar(vivo, l.audioApresentacao, l.apresentacao));
                var nome = UIKit.Texto(tela, l.NomeCompleto, 50, Color.white, TextAlignmentOptions.Center, 0.22f);
                nome.rectTransform.Posicionar(new Vector2(0.2f, 0.2f), new Vector2(620, 80));
                var tile = AtividadeBase.Tile(tela, l.letra + " " + l.minuscula, l.ordem, 130);
                tile.Posicionar(new Vector2(0.2f, 0.09f), tile.sizeDelta);
                tile.gameObject.AddComponent<Toque>().acao = () =>
                {
                    Anim.Pulo(tile, 0.6f);
                    var (somAudio, somTexto) = l.SomDaVez();
                    Anim.Rodar(vivo, "falar", Falar(vivo, somAudio, somTexto));
                };

                // os passos da etapa
                var painel = Pele.Painel(tela, "Painel", new Vector2(1160, 800));
                // com o intérprete de Libras no canto direito, o painel chega um pouco para a esquerda
                painel.rectTransform.Posicionar(new Vector2(Libras.Ativo ? 0.62f : 0.67f, 0.46f), painel.rectTransform.sizeDelta);
                var titulo = UIKit.Texto(painel.transform, $"Trilha da letra {l.letra}", 54, Cores.Coral, TextAlignmentOptions.Center, 0.1f);
                titulo.rectTransform.Posicionar(new Vector2(0.5f, 1f), new Vector2(900, 80), new Vector2(0, -62));

                int porLinha = Mathf.CeilToInt(passos.Count / 2f);
                const float passoX = 152f;
                var tamBotao = new Vector2(140, 150);
                for (int i = 0; i < passos.Count; i++)
                {
                    int idx = i;
                    var p = passos[i];
                    string rotulo, icone = null, glifo = null;
                    Color cor;
                    int estrelas;
                    Sprite figura = null;
                    if (p.jogo)
                    {
                        var m = Modos.First(x => x.modo == p.modo);
                        rotulo = m.nome;
                        cor = m.cor;
                        figura = Arte.Carregar("Palavras/" + m.icone);
                        estrelas = est.jogos != null && est.jogos.Length > (int)p.modo ? est.jogos[(int)p.modo] : 0;
                    }
                    else
                    {
                        var info = Info(p.atividade);
                        rotulo = info.nome;
                        cor = info.cor;
                        icone = info.icone;
                        glifo = info.glifo;
                        estrelas = est.estrelas[(int)p.atividade];
                    }
                    bool feito = i < feitos, agora = i == proximo, aberto = feito || agora;
                    int linha = i < porLinha ? 0 : 1;
                    int naLinha = linha == 0 ? Mathf.Min(porLinha, passos.Count) : passos.Count - porLinha;
                    int col = linha == 0 ? i : i - porLinha;
                    var pos = new Vector2((col - (naLinha - 1) / 2f) * passoX, linha == 0 ? 175f : -10f);
                    var b = UIKit.Botao(painel.transform, "Passo_" + i, tamBotao, aberto ? cor : Cores.Cinza, () =>
                    {
                        if (!aberto)
                        {
                            Som.I.Efeito("erro");
                            Pipoca.DizerSemEsperar("trilha_ainda", Pipoca.Pensando);
                            return;
                        }
                        trilhaPasso = idx;
                        ExecutarPasso();
                    });
                    var rt = (RectTransform)b.transform;
                    rt.Posicionar(new Vector2(0.5f, 0.5f), tamBotao, pos);
                    Anim.Pop(rt, 0.3f, 0.2f + i * 0.04f);
                    if (agora) StartCoroutine(PulsarDepois(rt, 1f));
                    if (figura != null)
                    {
                        var ic = UIKit.Imagem(b.Conteudo, "Figura", figura);
                        ic.rectTransform.Posicionar(new Vector2(0.5f, 0.62f), new Vector2(92, 92));
                        ic.raycastTarget = false;
                    }
                    else if (icone != null)
                    {
                        var ic = UIKit.Imagem(b.Conteudo, "Icone", Pele.Icone(icone, Formas.Estrela), Color.white);
                        ic.rectTransform.Posicionar(new Vector2(0.5f, 0.62f), new Vector2(80, 80));
                        ic.raycastTarget = false;
                    }
                    else
                    {
                        var g = UIKit.Texto(b.Conteudo, glifo, 54, Color.white, TextAlignmentOptions.Center, 0.2f);
                        g.rectTransform.Posicionar(new Vector2(0.5f, 0.62f), new Vector2(130, 90));
                    }
                    var n = UIKit.Texto(b.Conteudo, rotulo, 24, Color.white, TextAlignmentOptions.Center, 0.2f);
                    n.rectTransform.Posicionar(new Vector2(0.5f, 0.15f), new Vector2(134, 50));
                    n.enableAutoSizing = true;
                    n.fontSizeMin = 14;
                    n.fontSizeMax = 24;
                    Estrelas(rt, estrelas, new Vector2(0.5f, 1f), 34, new Vector2(0, 4));
                }

                var vamos = UIKit.Botao(painel.transform, "Vamos", new Vector2(360, 140), Cores.Acerto, ExecutarPasso,
                    est.trilha ? "De novo!" : feitos > 0 ? "Continuar!" : "Vamos!");
                ((RectTransform)vamos.transform).Posicionar(new Vector2(0.5f, 0.5f), new Vector2(360, 140), new Vector2(0, -185));
                StartCoroutine(PulsarDepois(vamos.transform, 1.6f));

                // corações da amizade: Conhecer, Traçar e mais 2 brincadeiras
                // (sem traçado são 3 outras, como em Dominio.Concluir: senão os 4 enchiam antes da amizade)
                int outras = Enumerable.Range(2, est.estrelas.Length - 2).Count(i => est.estrelas[i] > 0);
                bool semTraco = !Dominio.Disponivel(l, Atividade.Tracar);
                bool[] cheios =
                {
                    est.amiga || est.estrelas[0] > 0,
                    est.amiga || (semTraco ? outras >= 1 : est.estrelas[1] > 0),
                    est.amiga || outras >= (semTraco ? 2 : 1),
                    est.amiga || outras >= (semTraco ? 3 : 2),
                };
                var rotuloAmizade = UIKit.Texto(painel.transform, est.amiga ? "Amigos!" : "Amizade:", 40, Cores.Contorno, TextAlignmentOptions.Right);
                rotuloAmizade.rectTransform.Posicionar(new Vector2(0.5f, 0f), new Vector2(300, 70), new Vector2(-230, 78));
                for (int i = 0; i < 4; i++)
                {
                    var h = UIKit.Imagem(painel.transform, "Coracao" + i, Pele.IcCoracao, cheios[i] ? Color.white : new Color(0.3f, 0.3f, 0.3f, 0.35f));
                    h.rectTransform.Posicionar(new Vector2(0.5f, 0f), new Vector2(64, 57), new Vector2(-40 + i * 80, 78));
                    h.raycastTarget = false;
                }

                Anim.Rodar(vivo, "falar", PrimeiraFala(vivo, l, est));
            });
        }

        /// <summary>Começa o passo atual da etapa (brincadeira da casa ou jogo de sílabas).</summary>
        void ExecutarPasso()
        {
            if (trilhaLetra == null) { MostrarVila(); return; }
            var passos = Dominio.Passos(trilhaLetra);
            if (trilhaPasso < 0 || trilhaPasso >= passos.Count) trilhaPasso = 0;
            // Modo Calmo: antes de cada passo, a agenda mostra o que vem agora e o que vem depois
            if (Calmo.AgendaVisual && (agendaLetra != trilhaLetra || agendaPasso != trilhaPasso))
            {
                agendaLetra = trilhaLetra;
                agendaPasso = trilhaPasso;
                MostrarAgenda(trilhaLetra, trilhaPasso);
                return;
            }
            var p = passos[trilhaPasso];
            if (p.jogo) IniciarJogoDaTrilha(trilhaLetra, p.modo);
            else IniciarAtividade(trilhaLetra, p.atividade);
        }

        /// <summary>
        /// Agenda visual do Modo Calmo (suporte visual para crianças autistas): "Agora" e "Depois" em
        /// figuras grandes e, embaixo, a fileira com todos os passos da etapa (feitos, o de agora e os
        /// que faltam). Nada começa sozinho: a criança toca "Vamos!" quando estiver pronta.
        /// </summary>
        void MostrarAgenda(Letra l, int idx)
        {
            var passos = Dominio.Passos(l);
            var est = Dominio.Estado(l);
            int feitos = est.trilha ? passos.Count : Mathf.Clamp(est.passo, 0, passos.Count);
            var reg = Alfabeto.Regiao(l.regiao);
            Cenario.I?.Definir(reg?.cenario, 0.35f);
            TrocarTela(tela =>
            {
                PosicionarPipoca(new Vector2(0.07f, 0.01f), 0.5f, true, true);
                Pipoca.Pose(Pipoca.Apontando);
                Topo(tela, () => MostrarCasa(l));
                // com o intérprete de Libras no canto direito, tudo chega um pouco para a esquerda
                float cx = Libras.Ativo ? 0.47f : 0.53f;
                var titulo = UIKit.Texto(tela, $"Trilha da letra {l.letra}", 56, Color.white, TextAlignmentOptions.Center, 0.22f);
                titulo.rectTransform.Posicionar(new Vector2(cx, 1f), new Vector2(640, 90), new Vector2(0, -100));

                CartaoAgenda(tela, "Agora", passos[idx], new Vector2(cx, 0.56f), new Vector2(-300, 0), true);
                var seta = UIKit.Imagem(tela, "Seta", Pele.IcPlay, Color.white);
                seta.rectTransform.Posicionar(new Vector2(cx, 0.56f), new Vector2(100, 100));
                seta.raycastTarget = false;
                if (idx + 1 < passos.Count)
                    CartaoAgenda(tela, "Depois", passos[idx + 1], new Vector2(cx, 0.56f), new Vector2(300, 0), false);
                else
                {
                    // último passo: depois vem o fim da letra
                    var fim = Pele.Painel(tela, "Depois", new Vector2(440, 470)).rectTransform;
                    fim.Posicionar(new Vector2(cx, 0.56f), fim.sizeDelta, new Vector2(300, 0));
                    fim.gameObject.AddComponent<CanvasGroup>().alpha = 0.85f;
                    var rot = UIKit.Texto(fim, "Depois", 50, Cores.Contorno);
                    rot.rectTransform.Posicionar(new Vector2(0.5f, 1f), new Vector2(400, 70), new Vector2(0, -60));
                    var tr = UIKit.Imagem(fim, "Trofeu", Pele.IcTrofeu, Color.white);
                    tr.rectTransform.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(220, 220), new Vector2(0, -5));
                    tr.raycastTarget = false;
                    var nomeFim = UIKit.Texto(fim, $"Fim da letra {l.letra}!", 40, Cores.Contorno);
                    nomeFim.rectTransform.Posicionar(new Vector2(0.5f, 0f), new Vector2(400, 70), new Vector2(0, 62));
                }

                // a fileira de todos os passos da etapa
                const float passoX = 92f;
                for (int i = 0; i < passos.Count; i++)
                {
                    bool feito = i < feitos && i != idx, agora = i == idx;
                    var cor = DadosPasso(passos[i]).cor;
                    float lado = agora ? 104f : 80f;
                    var bola = UIKit.Imagem(tela, "Passo_" + i, Formas.Circulo, agora ? cor : feito ? new Color(cor.r, cor.g, cor.b, 0.55f) : new Color(0.72f, 0.69f, 0.65f, 0.8f));
                    bola.rectTransform.Posicionar(new Vector2(cx, 0.24f), new Vector2(lado, lado), new Vector2((i - (passos.Count - 1) / 2f) * passoX, 0));
                    bola.raycastTarget = false;
                    if (agora)
                    {
                        var anel = UIKit.Imagem(bola.transform, "Anel", Formas.Anel, Color.white);
                        anel.rectTransform.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(lado + 22, lado + 22));
                        anel.raycastTarget = false;
                    }
                    FiguraDoPasso(bola.transform, passos[i], lado * 0.62f);
                    if (feito)
                    {
                        var ok = UIKit.Imagem(bola.transform, "Feito", Pele.IcCerto, Color.white);
                        ok.rectTransform.Posicionar(new Vector2(1f, 1f), new Vector2(40, 40), new Vector2(-8, -8));
                        ok.raycastTarget = false;
                    }
                }

                var vamos = UIKit.Botao(tela, "Vamos", new Vector2(340, 140), Cores.Acerto, ExecutarPasso, "Vamos!");
                ((RectTransform)vamos.transform).Posicionar(new Vector2(cx, 0f), new Vector2(340, 140), new Vector2(0, 95));
            });
        }

        /// <summary>Cartão grande da agenda: "Agora" (cheio) ou "Depois" (mais apagadinho).</summary>
        void CartaoAgenda(RectTransform tela, string rotulo, Dominio.Passo p, Vector2 ancora, Vector2 deslocamento, bool agora)
        {
            var d = DadosPasso(p);
            var cartao = Pele.Painel(tela, rotulo, new Vector2(440, 470)).rectTransform;
            cartao.Posicionar(ancora, cartao.sizeDelta, deslocamento);
            if (!agora)
            {
                cartao.gameObject.AddComponent<CanvasGroup>().alpha = 0.85f;
                cartao.localScale = Vector3.one * 0.9f;
            }
            var rot = UIKit.Texto(cartao, rotulo, 50, agora ? Cores.Coral : Cores.Contorno);
            rot.rectTransform.Posicionar(new Vector2(0.5f, 1f), new Vector2(400, 70), new Vector2(0, -60));
            var fundo = UIKit.Imagem(cartao, "Fundo", Formas.Arredondado, d.cor, true);
            fundo.preserveAspect = false;
            fundo.rectTransform.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(250, 250), new Vector2(0, -5));
            fundo.raycastTarget = false;
            FiguraDoPasso(fundo.transform, p, 180f);
            var nome = UIKit.Texto(cartao, d.nome, 40, Cores.Contorno);
            nome.rectTransform.Posicionar(new Vector2(0.5f, 0f), new Vector2(400, 70), new Vector2(0, 62));
            nome.enableAutoSizing = true;
            nome.fontSizeMin = 24;
            nome.fontSizeMax = 40;
        }

        /// <summary>Nome, cor e figura de um passo da etapa (brincadeira da casa ou jogo de sílabas).</summary>
        (string nome, Color cor, Sprite figura, string icone, string glifo) DadosPasso(Dominio.Passo p)
        {
            if (p.jogo)
            {
                var m = Modos.First(x => x.modo == p.modo);
                return (m.nome, m.cor, Arte.Carregar("Palavras/" + m.icone), null, null);
            }
            var info = Info(p.atividade);
            return (info.nome, info.cor, null, info.icone, info.glifo);
        }

        void FiguraDoPasso(Transform pai, Dominio.Passo p, float lado)
        {
            var d = DadosPasso(p);
            if (d.figura != null)
            {
                var ic = UIKit.Imagem(pai, "Figura", d.figura);
                ic.rectTransform.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(lado, lado));
                ic.raycastTarget = false;
            }
            else if (d.icone != null)
            {
                var ic = UIKit.Imagem(pai, "Icone", Pele.Icone(d.icone, Formas.Estrela), Color.white);
                ic.rectTransform.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(lado * 0.9f, lado * 0.9f));
                ic.raycastTarget = false;
            }
            else
            {
                var g = UIKit.Texto(pai, d.glifo ?? "", lado * 0.5f, Color.white, TextAlignmentOptions.Center, 0.2f);
                g.rectTransform.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(lado * 1.5f, lado));
            }
        }

        /// <summary>Terminou um passo: guarda o avanço e segue para o próximo (ou fecha a etapa).</summary>
        void AvancarTrilha()
        {
            var l = trilhaLetra;
            if (l == null) { MostrarVila(); return; }
            var passos = Dominio.Passos(l);
            var est = Dominio.Estado(l);
            bool eraJogo = trilhaPasso >= 0 && trilhaPasso < passos.Count && passos[trilhaPasso].jogo;
            trilhaPasso++;
            if (!est.trilha) est.passo = Mathf.Max(est.passo, trilhaPasso);
            Perfis.Salvar();
            if (trilhaPasso >= passos.Count) { FimDaEtapa(l); return; }
            // das brincadeiras da casa para os jogos de sílabas: a Pipoca avisa
            if (!eraJogo && passos[trilhaPasso].jogo) StartCoroutine(Aviso("trilha_jogos", ExecutarPasso));
            else ExecutarPasso();
        }

        /// <summary>A Pipoca fala sozinha na tela (sem nada para tocar) e depois segue.</summary>
        IEnumerator Aviso(string fala, Action depois)
        {
            RectTransform minha = null;
            TrocarTela(tela =>
            {
                minha = tela;
                PosicionarPipoca(new Vector2(0.5f, 0.08f), 1.1f);
                Pipoca.Pose(Pipoca.Pulando);
            });
            yield return new WaitForSecondsRealtime(0.4f);
            yield return Pipoca.Dizer(fala, Pipoca.Pulando);
            yield return new WaitForSecondsRealtime(0.3f);
            if (minha != null && minha == telaAtual) depois();
        }

        /// <summary>Fim da etapa da letra: festa, e a próxima letra (ou espera a próxima aula).</summary>
        void FimDaEtapa(Letra l)
        {
            var est = Dominio.Estado(l);
            bool primeiraVez = !est.trilha;
            est.trilha = true;
            est.passo = Dominio.Passos(l).Count;
            if (primeiraVez) Perfis.Atual.sementes += 30;
            var novas = Conquistas.Verificar();
            Perfis.Salvar();
            trilhaPasso = -1;
            int i = Dominio.IndiceTrilha(l);
            var proxima = i + 1 < Dominio.Trilha.Count ? Dominio.Trilha[i + 1] : null;
            bool fimDoAlfabeto = Dominio.Trilha.All(Dominio.TrilhaFeita);
            bool espera = proxima != null && !Dominio.Liberada(proxima);
            TrocarTela(tela =>
            {
                Som.I.TocarMusica("vinheta_vitoria");
                PosicionarPipoca(new Vector2(0.16f, 0.04f), 1f);
                Pipoca.Pose(Pipoca.Comemorando);
                var painel = Pele.Painel(tela, "Painel", new Vector2(1060, 760)).rectTransform;
                painel.Posicionar(new Vector2(0.62f, 0.5f), painel.sizeDelta);
                Anim.Pop(painel, 0.45f);
                var titulo = UIKit.Texto(painel, fimDoAlfabeto ? "De A a Z!" : $"Letra {l.letra} completa!", 84, Cores.Coral, TextAlignmentOptions.Center, 0.12f);
                titulo.rectTransform.Posicionar(new Vector2(0.5f, 0.86f), new Vector2(980, 120));
                titulo.enableAutoSizing = true;
                titulo.fontSizeMin = 48;
                titulo.fontSizeMax = 84;
                var bicho = UIKit.Imagem(painel, "Bicho", l.Sprite);
                bicho.rectTransform.Posicionar(new Vector2(0.3f, 0.5f), new Vector2(330, 330));
                bicho.raycastTarget = false;
                if (primeiraVez) Pele.Contador(painel, "semente", "+30", new Vector2(0.3f, 0.2f), Vector2.zero);
                if (!CelebracaoCalma) Efeitos.Confete(90);

                if (proxima != null && !espera)
                {
                    var prox = UIKit.Imagem(painel, "Proxima", proxima.Sprite);
                    prox.rectTransform.Posicionar(new Vector2(0.72f, 0.56f), new Vector2(240, 240));
                    prox.raycastTarget = false;
                    var t = UIKit.Texto(painel, $"Agora: {proxima.letra}", 46, Cores.Contorno);
                    t.rectTransform.Posicionar(new Vector2(0.72f, 0.3f), new Vector2(420, 70));
                    var seguir = UIKit.Botao(painel, "Proxima", new Vector2(300, 140), Cores.Acerto, () => MostrarCasa(proxima), "Vamos!");
                    ((RectTransform)seguir.transform).Posicionar(new Vector2(0.72f, 0.13f), new Vector2(300, 140));
                    StartCoroutine(PulsarDepois(seguir.transform, 2f));
                }
                else
                {
                    var t = UIKit.Texto(painel, espera ? "Na próxima aula tem mais!" : "Você conhece todas as letras!", 44, Cores.Contorno);
                    t.rectTransform.Posicionar(new Vector2(0.72f, 0.5f), new Vector2(440, 200));
                    t.enableAutoSizing = true;
                    t.fontSizeMin = 28;
                    t.fontSizeMax = 44;
                }
                var mapa = UIKit.Botao(painel, "Mapa", new Vector2(150, 140), Cores.Azul, () => MostrarVila(null, novas), null, Pele.IcMapa);
                ((RectTransform)mapa.transform).Posicionar(new Vector2(proxima != null && !espera ? 0.4f : 0.72f, 0.13f), new Vector2(150, 140));

                StartCoroutine(FalaFimDaEtapa(fimDoAlfabeto, espera));
            });
        }

        IEnumerator FalaFimDaEtapa(bool fimDoAlfabeto, bool espera)
        {
            yield return Pipoca.Dizer(fimDoAlfabeto ? "trilha_fim" : "trilha_letra_fim", Pipoca.Comemorando);
            if (espera) yield return Pipoca.Dizer("trilha_espera", Pipoca.Joinha);
            if (fimDoAlfabeto) yield return TalvezFinal();
        }

        /// <summary>Jogo de sílabas dentro da trilha: as palavras têm a letra da etapa.</summary>
        void IniciarJogoDaTrilha(Letra l, Modo modo)
        {
            Som.I.TocarMusica("trilha_jogo");
            Cenario.I?.Definir("Cenarios/ilha", 0.45f);
            TrocarTela(tela =>
            {
                PosicionarPipoca(new Vector2(0.09f, 0.02f), 0.7f);
                Pipoca.Pose(Pipoca.Acenando);
                var area = AreaDeJogo(tela);
                ModoBase m = modo switch
                {
                    Modo.Completar => tela.gameObject.AddComponent<ModoCompletar>(),
                    Modo.Montar => tela.gameObject.AddComponent<ModoMontar>(),
                    Modo.PegaSilaba => tela.gameObject.AddComponent<ModoPegaSilaba>(),
                    Modo.Memoria => tela.gameObject.AddComponent<ModoMemoria>(),
                    _ => tela.gameObject.AddComponent<ModoRoleta>(),
                };
                m.palavrasDaTrilha = Banco.Palavras.Where(p => Alfabeto.LetrasDe(p).Contains(l.C) && Banco.Imagem(p) != null).ToList();
                BotaoVoltar(tela, () => MostrarCasa(l));
                BotaoOuvir(tela, m.RepetirAudio);
                var etapa = UIKit.Texto(tela, $"Trilha da letra {l.letra}", 40, Color.white, TextAlignmentOptions.Center, 0.2f);
                etapa.rectTransform.Posicionar(new Vector2(0.5f, 1f), new Vector2(600, 60), new Vector2(0, -150));
                m.Iniciar(this, modo, 1, area, CriarBarraProgresso(tela), estrelas => MostrarResultadoJogoDaTrilha(l, modo, estrelas));
            });
        }

        void MostrarResultadoJogoDaTrilha(Letra l, Modo modo, int estrelas)
        {
            int sementes = Dominio.ConcluirJogo(l, modo, estrelas);
            TrocarTela(tela =>
            {
                Som.I.PararMusica();
                PosicionarPipoca(new Vector2(0.17f, 0.06f), 1f);
                Pipoca.Pose(Pipoca.Comemorando);
                var painel = Pele.Painel(tela, "Painel", new Vector2(1000, 740)).rectTransform;
                painel.Posicionar(new Vector2(0.63f, 0.5f), painel.sizeDelta);
                Anim.Pop(painel, 0.45f);
                var titulo = UIKit.Texto(painel, "Muito bem!", 96, Cores.Coral, TextAlignmentOptions.Center, 0.12f);
                titulo.rectTransform.Posicionar(new Vector2(0.5f, 0.82f), new Vector2(800, 130));
                var sub = UIKit.Texto(painel, $"{Modos.First(x => x.modo == modo).nome} · {l.letra}", 44, Cores.Contorno);
                sub.rectTransform.Posicionar(new Vector2(0.5f, 0.7f), new Vector2(800, 70));
                var linha = Estrelas(painel, 0, new Vector2(0.5f, 0.5f), 150);
                Pele.Contador(painel, "semente", "+" + sementes, new Vector2(0.5f, 0.31f), Vector2.zero);
                var denovo = UIKit.Botao(painel, "DeNovo", new Vector2(220, 170), Cores.Azul, () => IniciarJogoDaTrilha(l, modo), null, Formas.Repetir);
                ((RectTransform)denovo.transform).Posicionar(new Vector2(0.3f, 0.12f), new Vector2(220, 170));
                var seguir = UIKit.Botao(painel, "Seguir", new Vector2(220, 170), Cores.Acerto, AvancarTrilha, null, Pele.IcPlay);
                ((RectTransform)seguir.transform).Posicionar(new Vector2(0.7f, 0.12f), new Vector2(220, 170));
                StartCoroutine(AnimarEstrelas(linha, estrelas, false));
                StartCoroutine(PulsarDepois(seguir.transform, 2.5f));
            });
        }

        /// <summary>
        /// A Pipoca fala sobre o bichinho (a boca dela mexe com a voz; o bicho não fala).
        /// O bicho dá um pulinho e fica quietinho enquanto ela fala dele.
        /// </summary>
        IEnumerator Falar(Vivo vivo, string audio, string texto)
        {
            vivo.falando = true;
            if (!Calmo.MenosMovimento) Anim.Pulo((RectTransform)vivo.transform, 0.4f);
            yield return Som.I.FalarEEsperar(audio, texto);
            if (vivo != null) vivo.falando = false;
        }

        IEnumerator PrimeiraFala(Vivo vivo, Letra l, EstadoLetra est)
        {
            yield return new WaitForSecondsRealtime(0.5f);
            // já saiu da casa (tocou numa brincadeira logo de cara): não fala por cima da atividade
            if (vivo == null || trocando) yield break;
            if (est.estrelas.Sum() == 0) yield return Falar(vivo, l.audioApresentacao, l.apresentacao);
            else
            {
                var (somAudio, somTexto) = l.SomDaVez();
                yield return Falar(vivo, somAudio, somTexto);
            }
        }

        // ================================================================== Atividade
        void IniciarAtividade(Letra l, Atividade a)
        {
            Som.I.TocarMusica("trilha_jogo");
            var reg = Alfabeto.Regiao(l.regiao);
            Cenario.I?.Definir(reg?.cenario, 0.45f);
            TrocarTela(tela =>
            {
                PosicionarPipoca(new Vector2(0.09f, 0.02f), 0.7f);
                Pipoca.Pose(Pipoca.Acenando);
                var area = AreaDeJogo(tela);
                AtividadeBase at = a switch
                {
                    Atividade.Conhecer => tela.gameObject.AddComponent<AtividadeConhecer>(),
                    Atividade.Tracar => tela.gameObject.AddComponent<AtividadeTracar>(),
                    Atividade.CacaSom => tela.gameObject.AddComponent<AtividadeCacaSom>(),
                    Atividade.Estoura => tela.gameObject.AddComponent<AtividadeEstoura>(),
                    Atividade.Junta => tela.gameObject.AddComponent<AtividadeJunta>(),
                    Atividade.Leitura => tela.gameObject.AddComponent<AtividadeLeitura>(),
                    Atividade.Sinal => tela.gameObject.AddComponent<AtividadeSinal>(),
                    Atividade.Maos => tela.gameObject.AddComponent<AtividadeMaos>(),
                    _ => tela.gameObject.AddComponent<AtividadeDitado>(),
                };
                BotaoVoltar(tela, () =>
                {
                    missaoIndice = -1;
                    MostrarCasa(l);
                });
                BotaoOuvir(tela, at.RepetirAudio);
                if (EmMissao)
                {
                    var etapa = UIKit.Texto(tela, $"Missão {missaoIndice + 1}/{missao.Count}", 40, Color.white, TextAlignmentOptions.Center, 0.2f);
                    etapa.rectTransform.Posicionar(new Vector2(0.5f, 1f), new Vector2(500, 60), new Vector2(0, -150));
                }
                at.IniciarAtividade(this, l, area, CriarBarraProgresso(tela), estrelas => MostrarResultadoAtividade(l, a, estrelas));
            });
        }

        RectTransform AreaDeJogo(RectTransform tela)
        {
            var area = UIKit.Novo("Area", tela).Esticar();
            area.offsetMin = new Vector2(260, 20);   // espaço da Pipoca à esquerda
            area.offsetMax = new Vector2(-40 - Interprete.Reserva, -170); // barra de cima (e o intérprete de Libras à direita)
            return area;
        }

        void BotaoOuvir(RectTransform tela, Action acao)
        {
            var ouvir = UIKit.Botao(tela, "Ouvir", new Vector2(130, 130), Cores.Azul, acao, null, Pele.IcSom, Formas.Circulo);
            ((RectTransform)ouvir.transform).Posicionar(new Vector2(1f, 1f), new Vector2(130, 130), new Vector2(-95, -95));
        }

        void MostrarResultadoAtividade(Letra l, Atividade a, int estrelas)
        {
            var r = Dominio.Concluir(l, a, estrelas);
            TrocarTela(tela =>
            {
                Som.I.PararMusica();
                PosicionarPipoca(new Vector2(0.17f, 0.06f), 1f);
                Pipoca.Pose(Pipoca.Comemorando);

                var painel = Pele.Painel(tela, "Painel", new Vector2(1000, 740)).rectTransform;
                painel.Posicionar(new Vector2(0.63f, 0.5f), painel.sizeDelta);
                Anim.Pop(painel, 0.45f);

                var titulo = UIKit.Texto(painel, "Muito bem!", 96, Cores.Coral, TextAlignmentOptions.Center, 0.12f);
                titulo.rectTransform.Posicionar(new Vector2(0.5f, 0.82f), new Vector2(800, 130));
                var sub = UIKit.Texto(painel, $"{Info(a).nome} · {l.letra}", 44, Cores.Contorno);
                sub.rectTransform.Posicionar(new Vector2(0.5f, 0.7f), new Vector2(800, 70));

                var linha = Estrelas(painel, 0, new Vector2(0.5f, 0.5f), 150);
                var sementes = Pele.Contador(painel, "semente", "+" + r.sementes, new Vector2(0.5f, 0.31f), Vector2.zero);

                var denovo = UIKit.Botao(painel, "DeNovo", new Vector2(220, 170), Cores.Azul, () => IniciarAtividade(l, a), null, Formas.Repetir);
                ((RectTransform)denovo.transform).Posicionar(new Vector2(0.3f, 0.12f), new Vector2(220, 170));
                var seguir = UIKit.Botao(painel, "Seguir", new Vector2(220, 170), Cores.Acerto, () =>
                {
                    if (EmMissao)
                    {
                        missaoIndice++;
                        ProximaDaMissao();
                    }
                    else if (EmTrilha && trilhaLetra == l) AvancarTrilha();
                    else MostrarCasa(l);
                }, null, Pele.IcPlay);
                ((RectTransform)seguir.transform).Posicionar(new Vector2(0.7f, 0.12f), new Vector2(220, 170));

                StartCoroutine(Celebrar(linha, estrelas, r, l));
            });
        }

        IEnumerator Celebrar(RectTransform linha, int estrelas, Dominio.Retorno r, Letra l)
        {
            yield return AnimarEstrelas(linha, estrelas, false);
            // Modo Calmo: amizade, festa e medalhas viram um cartão só, parado; o que vem depois é o mesmo
            if (CelebracaoCalma) yield return GanhosCalmo(r.novaAmizade ? l : null, r.regiaoCompleta ? Alfabeto.Regiao(l.regiao) : null, r.medalhas);
            else
            {
                if (r.novaAmizade) yield return Amizade(l);
                if (r.regiaoCompleta) yield return Festa(Alfabeto.Regiao(l.regiao));
                foreach (var m in r.medalhas) yield return MostrarMedalha(m);
            }
            yield return TalvezFinal();
        }

        /// <summary>Figurinha nova: o card do bichinho entra girando, com confete.</summary>
        IEnumerator Amizade(Letra l)
        {
            var camada = UIKit.Novo("Amizade", CamadaEfeitos).Esticar();
            var veu = UIKit.Imagem(camada, "Veu", Formas.Arredondado, new Color(0, 0, 0, 0.55f), true);
            veu.preserveAspect = false;
            veu.rectTransform.Esticar(-20);
            var card = Pele.Painel(camada, "Figurinha", new Vector2(440, 560), false).rectTransform;
            card.Posicionar(new Vector2(0.5f, 0.52f), card.sizeDelta);
            var img = UIKit.Imagem(card, "Bicho", l.Sprite);
            img.rectTransform.Posicionar(new Vector2(0.5f, 0.58f), new Vector2(380, 380));
            var nome = UIKit.Texto(card, $"{l.letra} · {l.nome}", 56, Cores.Contorno);
            nome.rectTransform.Posicionar(new Vector2(0.5f, 0.1f), new Vector2(420, 90));
            card.localScale = Vector3.zero;
            float t = 0f;
            Som.I.Efeito("nivel_liberado", 0f);
            while (t < 0.7f)
            {
                t += Time.unscaledDeltaTime;
                float k = Ease.OutBack(Mathf.Clamp01(t / 0.7f));
                card.localScale = Vector3.one * k;
                card.localEulerAngles = new Vector3(0, 0, (1f - k) * 540f);
                yield return null;
            }
            Efeitos.Confete();
            Efeitos.Brilho(card, 14);
            yield return Pipoca.Dizer("amizade", Pipoca.Comemorando);
            yield return Som.I.FalarEEsperar(l.audioNome, l.letra);
            yield return new WaitForSecondsRealtime(0.6f);
            var cg = camada.gameObject.AddComponent<CanvasGroup>();
            yield return Anim.Fade(cg, 0f, 0.3f);
            Destroy(camada.gameObject);
        }

        /// <summary>Festa da Região: desfile dos bichinhos da região com confete.</summary>
        IEnumerator Festa(Regiao r)
        {
            if (r == null) yield break;
            var camada = UIKit.Novo("Festa", CamadaEfeitos).Esticar();
            Som.I.TocarMusica("vinheta_vitoria");
            var letras = Alfabeto.DaRegiao(r);
            for (int i = 0; i < letras.Count; i++)
            {
                var img = UIKit.Imagem(camada, "Desfile", letras[i].Sprite);
                img.raycastTarget = false;
                var rt = img.rectTransform;
                rt.anchorMin = rt.anchorMax = new Vector2(0f, 0f);
                rt.pivot = new Vector2(0.5f, 0f);
                rt.sizeDelta = new Vector2(260, 260);
                rt.anchoredPosition = new Vector2(-200 - i * 280, 40);
                Anim.Rodar(rt, "andar", Andar(rt, Jogo.LarguraTela + 400, 330f));
            }
            Efeitos.Confete(90);
            yield return Pipoca.Dizer("regiao_completa", Pipoca.Comemorando);
            yield return new WaitForSecondsRealtime(3.5f);
            Efeitos.Confete(60);
            yield return new WaitForSecondsRealtime(2f);
            if (camada != null) Destroy(camada.gameObject);
        }

        /// <summary>Medalha nova: aparece no alto da tela e a Pipoca comemora.</summary>
        IEnumerator MostrarMedalha(Medalha m)
        {
            var toast = Pele.Painel(CamadaEfeitos, "Medalha", new Vector2(760, 170), false).rectTransform;
            toast.anchorMin = toast.anchorMax = new Vector2(0.5f, 1f);
            toast.anchoredPosition = new Vector2(0, 150);
            var ic = UIKit.Imagem(toast, "Icone", Pele.Icone(m.icone, Formas.Estrela), Color.white);
            ic.rectTransform.Posicionar(new Vector2(0f, 0.5f), new Vector2(130, 140), new Vector2(90, 0));
            var t = UIKit.Texto(toast, $"{m.nome}\n<size=65%>{m.descricao}</size>", 46, Cores.Contorno, TextAlignmentOptions.Left);
            t.rectTransform.offsetMin = new Vector2(180, 10);
            t.lineSpacing = -10;
            Som.I.Efeito("estrela", 0f);
            yield return Anim.Mover(toast, new Vector2(0, -110), 0.45f, Ease.OutBack);
            Efeitos.Brilho(toast, 10);
            yield return Pipoca.Dizer("medalha", Pipoca.Comemorando);
            yield return new WaitForSecondsRealtime(1.2f);
            if (toast == null) yield break;
            yield return Anim.Mover(toast, new Vector2(0, 150), 0.35f, Ease.InCubic);
            if (toast != null) Destroy(toast.gameObject);
        }

        // ------------------------------------------------------------------ Modo Calmo: cartão do que ganhou
        /// <summary>No Modo Calmo as comemorações (amizade, festa, medalhas, missão) viram um cartão parado.</summary>
        static bool CelebracaoCalma => Calmo.ComemoracaoSimples || Calmo.MenosMovimento;

        /// <summary>
        /// Modo Calmo: amizade nova, festa da região e medalhas num cartão só (no lugar da figurinha girando,
        /// do desfile com confete e dos avisos que descem). Nada se mexe; a Pipoca fala o mesmo que no modo normal.
        /// </summary>
        IEnumerator GanhosCalmo(Letra amiga, Regiao festa, List<Medalha> medalhas)
        {
            string titulo = null;
            var figuras = new List<Sprite>();
            var linhas = new List<string>();
            if (amiga != null)
            {
                titulo = "Amigo novo!";
                figuras.Add(amiga.Sprite);
                linhas.Add($"{amiga.letra} · {amiga.nome}");
            }
            if (festa != null)
            {
                titulo ??= "Região completa!";
                // a "foto" da turma da região, parada
                foreach (var x in Alfabeto.DaRegiao(festa)) if (x != amiga) figuras.Add(x.Sprite);
                linhas.Add($"Região completa: {festa.nome}");
            }
            if (medalhas != null && medalhas.Count > 0)
            {
                titulo ??= medalhas.Count > 1 ? "Medalhas novas!" : "Medalha nova!";
                foreach (var m in medalhas)
                {
                    figuras.Add(Pele.Icone(m.icone, Formas.Estrela));
                    linhas.Add($"Medalha: {m.nome}");
                }
            }
            if (titulo == null) yield break;
            yield return CartaoCalmo(CamadaEfeitos, titulo, figuras, linhas, FalasDosGanhos(amiga, festa, medalhas));
        }

        IEnumerator FalasDosGanhos(Letra amiga, Regiao festa, List<Medalha> medalhas)
        {
            if (amiga != null)
            {
                yield return Pipoca.Dizer("amizade", Pipoca.Joinha);
                yield return Som.I.FalarEEsperar(amiga.audioNome, amiga.letra);
            }
            if (festa != null) yield return Pipoca.Dizer("regiao_completa", Pipoca.Joinha);
            if (medalhas != null && medalhas.Count > 0) yield return Pipoca.Dizer("medalha", Pipoca.Joinha);
        }

        /// <summary>
        /// Cartão calmo: fundo suave, figuras paradas lado a lado, o texto e, depois das falas,
        /// "Toque para continuar". Espera o toque (sem tempo) e some devagar.
        /// </summary>
        IEnumerator CartaoCalmo(Transform pai, string titulo, List<Sprite> figuras, List<string> linhas, IEnumerator falas)
        {
            var camada = UIKit.Novo("CartaoCalmo", pai).Esticar();
            var cg = camada.gameObject.AddComponent<CanvasGroup>();
            cg.alpha = 0f;
            var veu = UIKit.Imagem(camada, "Veu", Formas.Arredondado, new Color(0, 0, 0, 0.35f), true);
            veu.preserveAspect = false;
            veu.rectTransform.Esticar(-20); // também segura os toques nas telas de baixo
            var cartao = Pele.Painel(camada, "Cartao", new Vector2(1040, 700)).rectTransform;
            // com o intérprete de Libras no canto direito, o cartão chega para a esquerda (os sinais ficam à vista)
            cartao.Posicionar(new Vector2(0.6f, 0.5f), cartao.sizeDelta, new Vector2(-Interprete.Reserva * 0.5f, 0));

            var t = UIKit.Texto(cartao, titulo, 72, Cores.Coral, TextAlignmentOptions.Center, 0.12f);
            t.rectTransform.Posicionar(new Vector2(0.5f, 0.86f), new Vector2(900, 110));
            int n = figuras.Count;
            float lado = n > 0 ? Mathf.Min(240f, 880f / n - 16f) : 0f;
            for (int i = 0; i < n; i++)
            {
                var img = UIKit.Imagem(cartao, "Figura" + i, figuras[i]);
                img.raycastTarget = false;
                img.rectTransform.Posicionar(new Vector2(0.5f, 0.58f), new Vector2(lado, lado), new Vector2((i - (n - 1) / 2f) * (lado + 16f), 0));
            }
            if (linhas.Count > 0)
            {
                var txt = UIKit.Texto(cartao, string.Join("\n", linhas), 44, Cores.Contorno);
                txt.rectTransform.Posicionar(new Vector2(0.5f, 0.28f), new Vector2(900, 150));
                txt.enableAutoSizing = true;
                txt.fontSizeMin = 24;
                txt.fontSizeMax = 44;
            }
            var dica = UIKit.Texto(cartao, "Toque para continuar", 38, Cores.Contorno);
            dica.rectTransform.Posicionar(new Vector2(0.5f, 0.09f), new Vector2(900, 60));
            var cgDica = dica.gameObject.AddComponent<CanvasGroup>();
            cgDica.alpha = 0f;

            yield return Anim.Fade(cg, 1f, 0.5f);
            if (camada == null) yield break; // a tela se foi no meio da entrada: as falas não tocam por cima da outra
            if (falas != null) yield return falas;
            if (camada == null) yield break;
            bool fechar = false;
            camada.gameObject.AddComponent<Toque>().acao = () => fechar = true;
            yield return Anim.Fade(cgDica, 1f, 0.4f);
            while (!fechar && camada != null) yield return null;
            if (camada == null) yield break;
            // o véu continua bloqueando toques durante o fade, para o toque não cair nos botões de baixo
            yield return Anim.Fade(cg, 0f, 0.4f);
            if (camada != null) Destroy(camada.gameObject);
        }

        // ================================================================== Missão do Dia
        void IniciarMissao()
        {
            missao = Dominio.Missao();
            missaoIndice = -1;
            Cenario.I?.Definir("Cenarios/mapa_vila", 0.45f);
            TrocarTela(tela =>
            {
                PosicionarPipoca(new Vector2(0.12f, 0.04f), 0.9f);
                Pipoca.Pose(Pipoca.Apontando);
                BotaoVoltar(tela, () => MostrarVila());
                var painel = Pele.Painel(tela, "Painel", new Vector2(1300, 720)).rectTransform;
                painel.Posicionar(new Vector2(0.6f, 0.5f), painel.sizeDelta);
                Anim.Pop(painel, 0.4f);
                var titulo = UIKit.Texto(painel, "Missão do Dia", 84, Cores.Coral, TextAlignmentOptions.Center, 0.1f);
                titulo.rectTransform.Posicionar(new Vector2(0.5f, 0.84f), new Vector2(900, 120));

                for (int i = 0; i < missao.Count; i++)
                {
                    var (l, a) = missao[i];
                    float x = (i - (missao.Count - 1) / 2f) * 175f;
                    var passo = UIKit.Novo("Passo" + i, painel);
                    passo.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(160, 240), new Vector2(x, 20));
                    var b = UIKit.Imagem(passo, "Bicho", l.Sprite);
                    b.rectTransform.Posicionar(new Vector2(0.5f, 0.68f), new Vector2(150, 150));
                    b.raycastTarget = false;
                    var n = UIKit.Texto(passo, Info(a).nome, 28, Cores.Contorno);
                    n.rectTransform.Posicionar(new Vector2(0.5f, 0.12f), new Vector2(170, 70));
                    n.enableAutoSizing = true;
                    n.fontSizeMin = 16;
                    n.fontSizeMax = 28;
                    Anim.Pop(passo, 0.3f, 0.3f + i * 0.08f);
                }

                var vamos = UIKit.Botao(painel, "Vamos", new Vector2(380, 150), Cores.Acerto, () =>
                {
                    missaoIndice = 0;
                    ProximaDaMissao();
                }, "Vamos!");
                ((RectTransform)vamos.transform).Posicionar(new Vector2(0.5f, 0.13f), new Vector2(380, 150));
                StartCoroutine(PulsarDepois(vamos.transform, 1.2f));
                StartCoroutine(Pipoca.Dizer("missao", Pipoca.Apontando));
            });
        }

        void ProximaDaMissao()
        {
            if (missao == null || missaoIndice < 0) { MostrarVila(); return; }
            if (missaoIndice < missao.Count)
            {
                var (l, a) = missao[missaoIndice];
                IniciarAtividade(l, a);
                return;
            }
            // missão cumprida!
            var c = Perfis.Atual;
            bool ganhou = c.missaoDia != Perfis.Hoje;
            if (ganhou)
            {
                c.missoes++;
                c.missaoDia = Perfis.Hoje;
                c.sementes += 20;
            }
            var novas = Conquistas.Verificar();
            Perfis.Salvar();
            missaoIndice = -1;
            TrocarTela(tela =>
            {
                if (CelebracaoCalma)
                {
                    // Modo Calmo: cartão parado (sem título "estourando" nem confete); o toque leva à Vila, como o Ok.
                    // A Pipoca fica no canto, como nas outras telas, para o balão não cobrir o cartão.
                    PosicionarPipoca(new Vector2(0.1f, 0.04f), 0.85f);
                    Pipoca.Pose(Pipoca.Joinha);
                    StartCoroutine(MissaoCumpridaCalma(tela, ganhou, novas));
                    return;
                }
                PosicionarPipoca(new Vector2(0.25f, 0.06f), 1.1f);
                Pipoca.Pose(Pipoca.Comemorando);
                var t = UIKit.Texto(tela, "Missão cumprida!", 120, Cores.Amarelo, TextAlignmentOptions.Center, 0.22f);
                t.rectTransform.Posicionar(new Vector2(0.62f, 0.7f), new Vector2(1200, 180));
                Anim.Pop(t.rectTransform, 0.5f);
                if (ganhou) Pele.Contador(tela, "semente", "+20", new Vector2(0.62f, 0.5f), Vector2.zero);
                var ok = UIKit.Botao(tela, "Ok", new Vector2(300, 150), Cores.Acerto, () => MostrarVila(null, novas), null, Pele.IcPlay);
                ((RectTransform)ok.transform).Posicionar(new Vector2(0.62f, 0.25f), new Vector2(300, 150));
                Efeitos.Confete(100);
                Som.I.TocarMusica("vinheta_vitoria");
                StartCoroutine(Pipoca.Dizer("missao_fim", Pipoca.Comemorando));
            });
        }

        IEnumerator MissaoCumpridaCalma(RectTransform tela, bool ganhou, List<Medalha> novas)
        {
            var figuras = new List<Sprite>();
            var linhas = new List<string>();
            if (ganhou)
            {
                figuras.Add(Pele.Icone("semente", Formas.Estrela));
                linhas.Add("+20 sementes");
            }
            yield return CartaoCalmo(tela, "Missão cumprida!", figuras, linhas, Pipoca.Dizer("missao_fim", Pipoca.Joinha));
            if (tela != null && tela == telaAtual) MostrarVila(null, novas);
        }

        // ================================================================== Álbum
        void MostrarAlbum(bool medalhas) => MostrarAlbum(medalhas ? 1 : 0);

        /// <summary>Álbum: 0 = figurinhas, 1 = medalhas, 2 = meus sinais (só nas versões em Libras).</summary>
        void MostrarAlbum(int aba = 0)
        {
            Cenario.I?.Definir("Cenarios/praca", 0.4f);
            var c = Perfis.Atual;
            if (aba == 2 && !Libras.Ativo) aba = 0;
            TrocarTela(tela =>
            {
                PosicionarPipoca(new Vector2(0.06f, 0.01f), 0.55f);
                Topo(tela, () => MostrarVila());
                var painel = Pele.Painel(tela, "Painel", new Vector2(1600, 880)).rectTransform;
                painel.Posicionar(new Vector2(0.57f, 0.45f), painel.sizeDelta);

                var abas = new List<(string nome, string rotulo)>
                {
                    ("Figurinhas", $"Figurinhas {Dominio.TotalAmigas}/26"),
                    ("Medalhas", $"Medalhas {c.medalhas.Count}/{Conquistas.Todas.Count}"),
                };
                if (Libras.Ativo) abas.Add(("Sinais", "Meus sinais"));
                float passo = abas.Count == 3 ? 345f : 360f;
                for (int i = 0; i < abas.Count; i++)
                {
                    int idx = i;
                    var b = UIKit.Botao(tela, abas[i].nome, new Vector2(330, 110), aba == i ? Cores.Coral : Cores.Cinza, () => MostrarAlbum(idx), abas[i].rotulo);
                    ((RectTransform)b.transform).Posicionar(new Vector2(0.57f, 1f), new Vector2(330, 110), new Vector2((i - (abas.Count - 1) / 2f) * passo, -95));
                }

                if (aba == 0) Figurinhas(painel);
                else if (aba == 1) Medalhas(painel, c);
                else MeusSinais(painel);
                if (aba != 2) StartCoroutine(Pipoca.Dizer("album"));
            });
        }

        void Figurinhas(RectTransform painel)
        {
            var letras = Alfabeto.Letras.OrderBy(l => l.letra).ToList();
            const int porLinha = 7;
            for (int i = 0; i < letras.Count; i++)
            {
                var l = letras[i];
                bool amiga = Dominio.Amiga(l);
                int linha = i / porLinha, col = i % porLinha;
                int naLinha = Mathf.Min(porLinha, letras.Count - linha * porLinha);
                var card = Pele.Painel(painel, "Card_" + l.letra, new Vector2(170, 175), false).rectTransform;
                card.Posicionar(new Vector2(0.5f, 0.5f), card.sizeDelta, new Vector2((col - (naLinha - 1) / 2f) * 190f, 280f - linha * 190f));
                var img = UIKit.Imagem(card, "Bicho", l.Sprite, amiga ? Color.white : new Color(0.25f, 0.2f, 0.15f, 0.35f));
                img.rectTransform.Posicionar(new Vector2(0.5f, 0.6f), new Vector2(130, 130));
                img.raycastTarget = false;
                var t = UIKit.Texto(card, amiga ? l.letra + " " + l.nome : l.letra + " ?", 30, Cores.Contorno);
                t.rectTransform.Posicionar(new Vector2(0.5f, 0.1f), new Vector2(170, 50));
                t.enableAutoSizing = true;
                t.fontSizeMin = 16;
                t.fontSizeMax = 30;
                var toque = card.gameObject.AddComponent<Toque>();
                toque.acao = () =>
                {
                    if (amiga)
                    {
                        Anim.Pulo(card, 0.7f);
                        Som.I.Falar(l.audioApresentacao, l.apresentacao);
                    }
                    else
                    {
                        Anim.Tremer(card);
                        Som.I.Efeito("erro");
                    }
                };
                Anim.Pop(card, 0.25f, i * 0.02f);
            }
        }

        void Medalhas(RectTransform painel, Crianca c)
        {
            var todas = Conquistas.Todas;
            const int porLinha = 5;
            for (int i = 0; i < todas.Count; i++)
            {
                var m = todas[i];
                bool tem = Conquistas.Tem(c, m);
                int linha = i / porLinha, col = i % porLinha;
                int naLinha = Mathf.Min(porLinha, todas.Count - linha * porLinha);
                var item = UIKit.Novo("Medalha_" + m.id, painel);
                item.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(260, 220), new Vector2((col - (naLinha - 1) / 2f) * 280f, 230f - linha * 240f));
                var ic = UIKit.Imagem(item, "Icone", Pele.Icone(m.icone, Formas.Estrela), tem ? Color.white : new Color(0.2f, 0.2f, 0.2f, 0.3f));
                ic.rectTransform.Posicionar(new Vector2(0.5f, 0.62f), new Vector2(130, 130));
                var t = UIKit.Texto(item, m.nome, 28, tem ? Cores.Contorno : new Color(0.3f, 0.3f, 0.3f, 0.6f));
                t.rectTransform.Posicionar(new Vector2(0.5f, 0.1f), new Vector2(260, 70));
                t.enableAutoSizing = true;
                t.fontSizeMin = 16;
                t.fontSizeMax = 28;
                ic.gameObject.AddComponent<Toque>().acao = () =>
                {
                    Anim.Pulo(ic.rectTransform, 0.6f);
                    StartCoroutine(Pipoca.DizerAudio(null, m.descricao));
                };
                Anim.Pop(item, 0.25f, i * 0.03f);
            }
        }
    }

    /// <summary>Utilidade de layout compartilhada fora dos modos.</summary>
    public static class ModoBaseUtil
    {
        public static List<float> Posicoes(IList<float> larguras, float espaco)
        {
            float total = larguras.Sum() + espaco * (larguras.Count - 1);
            var res = new List<float>();
            float x = -total / 2f;
            foreach (var l in larguras)
            {
                res.Add(x + l / 2f);
                x += l + espaco;
            }
            return res;
        }
    }
}
