using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace JogoDasSilabas
{
    /// <summary>
    /// Ilha das Sílabas (o jogo de sílabas original): Mapa de níveis → Escolha da brincadeira → Jogo → Resultado.
    /// Também as Opções. A abertura e a Vila ficam em TelasVila.cs.
    /// </summary>
    public partial class Jogo
    {
        int nivelAtual = 1;
        bool jaCumprimentou;

        public static readonly (Modo modo, string nome, string fala, string icone, Color cor)[] Modos =
        {
            (Modo.Completar, "Complete", "instr_completar", "bola", Cores.Coral),
            (Modo.Montar, "Monte", "instr_montar", "casa", Cores.Azul),
            (Modo.PegaSilaba, "Pega-sílaba", "instr_toupeira", "rato", Cores.Verde),
            (Modo.Memoria, "Memória", "instr_memoria", "coruja", Cores.Roxo),
            (Modo.Roleta, "Roleta", "instr_roleta", "pipa", Cores.Rosa),
        };

        static IEnumerator PulsarDepois(Transform t, float atraso)
        {
            yield return new WaitForSecondsRealtime(atraso);
            if (t != null) Anim.Pulsar(t, 0.05f, 4f);
        }

        static IEnumerator Flutuar(RectTransform rt, float amp, float vel)
        {
            var b = rt.anchoredPosition;
            float t = 0;
            // Modo Calmo: sobe e desce bem pouco e devagar (nada balança forte sem parar)
            if (Calmo.MenosMovimento)
            {
                amp *= 0.3f;
                vel *= 0.5f;
            }
            while (rt != null)
            {
                t += Time.unscaledDeltaTime;
                rt.anchoredPosition = b + new Vector2(0, Mathf.Sin(t * vel) * amp);
                yield return null;
            }
        }

        // ------------------------------------------------------------------ Mapa
        bool cumprimentouIlha;

        public void MostrarMapa()
        {
            if (VideoAntes(Cinema.Fase("ilha"), MostrarMapa)) return;
            Som.I.TocarMusica("tema_menu");
            Cenario.I?.Definir("Cenarios/ilha", 0.1f);
            TrocarTela(tela =>
            {
                PosicionarPipoca(new Vector2(0.1f, 0.04f), 0.85f);
                Pipoca.Pose(Pipoca.Apontando);

                BotaoVoltar(tela, () => MostrarVila());
                if (!cumprimentouIlha)
                {
                    cumprimentouIlha = true;
                    StartCoroutine(Pipoca.Dizer("ilha"));
                }

                int n = Banco.TotalNiveis;
                // ilhas em zigue-zague, como uma trilha
                for (int i = 0; i < n; i++)
                {
                    int nivel = i + 1;
                    float x = Mathf.Lerp(0.3f, 0.86f, n == 1 ? 0.5f : i / (float)(n - 1));
                    float y = i % 2 == 0 ? 0.42f : 0.66f;
                    CriarIlha(tela, nivel, new Vector2(x, y), i);
                }
            });
        }

        void CriarIlha(RectTransform tela, int nivel, Vector2 ancora, int ordem)
        {
            bool livre = Progresso.Liberado(nivel);
            Color cor = livre ? Cores.DaSilaba(nivel - 1) : Cores.Cinza;
            var b = UIKit.Botao(tela, "Nivel" + nivel, new Vector2(300, 300), cor, () =>
            {
                if (!Progresso.Liberado(nivel))
                {
                    Som.I.Efeito("erro");
                    Anim.Tremer((RectTransform)tela.Find("Nivel" + nivel));
                    return;
                }
                nivelAtual = nivel;
                MostrarEscolha();
            }, null, null, Formas.Circulo);
            var rt = (RectTransform)b.transform;
            rt.Posicionar(ancora, new Vector2(300, 300));
            Anim.Pop(rt, 0.45f, 0.1f + ordem * 0.12f);

            var face = b.Conteudo;
            if (livre)
            {
                var num = UIKit.Texto(face, nivel.ToString(), 150, Color.white, TextAlignmentOptions.Center, 0.2f);
                num.rectTransform.anchorMin = new Vector2(0, 0.25f);
            }
            else
            {
                var cad = UIKit.Imagem(face, "Cadeado", Pele.IcCadeado, Color.white);
                cad.rectTransform.Posicionar(new Vector2(0.5f, 0.55f), new Vector2(130, 130));
            }
            var placa = Pele.Painel(rt, "Placa", new Vector2(380, 80), false);
            placa.rectTransform.Posicionar(new Vector2(0.5f, 0f), placa.rectTransform.sizeDelta, new Vector2(0, -40));
            placa.raycastTarget = false;
            var nome = UIKit.Texto(placa.transform, Banco.NomeNivel(nivel), 36, Cores.Contorno);
            var est = UIKit.Texto(face, $"{Progresso.EstrelasDoNivel(nivel)}/15", 36, Color.white, TextAlignmentOptions.Center, 0.2f);
            est.rectTransform.Posicionar(new Vector2(0.58f, 0.2f), new Vector2(160, 60));
            var estIc = UIKit.Imagem(face, "Estrela", Formas.Estrela, Cores.Amarelo);
            Pele.PintarEstrela(estIc, true);
            estIc.rectTransform.Posicionar(new Vector2(0.32f, 0.2f), new Vector2(54, 54));
        }

        // ------------------------------------------------------------------ Escolha
        public void MostrarEscolha()
        {
            Cenario.I?.Definir("Cenarios/ilha", 0.25f);
            TrocarTela(tela =>
            {
                PosicionarPipoca(new Vector2(0.1f, 0.04f), 0.85f);
                Pipoca.Pose(Pipoca.Joinha);
                BotaoVoltar(tela, MostrarMapa);

                var titulo = UIKit.Texto(tela, $"Nível {nivelAtual}: {Banco.NomeNivel(nivelAtual)}", 70, Color.white, TextAlignmentOptions.Center, 0.22f);
                titulo.rectTransform.Posicionar(new Vector2(0.5f, 0.9f), new Vector2(1300, 120));

                for (int i = 0; i < Modos.Length; i++)
                {
                    var m = Modos[i];
                    float x = 0.3f + 0.27f * (i % 3);
                    float y = i < 3 ? 0.62f : 0.28f;
                    if (i >= 3) x += 0.135f;
                    var b = UIKit.Botao(tela, m.nome, new Vector2(400, 300), m.cor, () => IniciarModo(m.modo));
                    var rt = (RectTransform)b.transform;
                    rt.Posicionar(new Vector2(x, y), new Vector2(400, 300));
                    Anim.Pop(rt, 0.4f, 0.1f + i * 0.08f);

                    var ic = UIKit.Imagem(b.Conteudo, "Icone", Arte.Carregar("Palavras/" + m.icone) ?? Formas.Estrela); // sem a figura: estrela, não um quadrado branco
                    ic.rectTransform.Posicionar(new Vector2(0.5f, 0.62f), new Vector2(170, 170));
                    var nome = UIKit.Texto(b.Conteudo, m.nome, 50, Color.white, TextAlignmentOptions.Center, 0.2f);
                    nome.rectTransform.Posicionar(new Vector2(0.5f, 0.17f), new Vector2(380, 70));
                    Estrelas(rt, Progresso.Estrelas(m.modo, nivelAtual), new Vector2(0.5f, 1f), 58, new Vector2(0, 8));
                }
                StartCoroutine(Pipoca.Dizer("escolha_jogo", Pipoca.Joinha));
            });
        }

        /// <summary>Fileira de 3 estrelas (cheias/vazias).</summary>
        public static RectTransform Estrelas(Transform pai, int cheias, Vector2 ancora, float tamanho, Vector2 deslocamento = default)
        {
            var linha = UIKit.Novo("Estrelas", pai);
            linha.Posicionar(ancora, new Vector2(tamanho * 3.3f, tamanho), deslocamento);
            for (int i = 0; i < 3; i++)
            {
                var e = UIKit.Imagem(linha, "E" + i, Formas.Estrela, Color.white);
                Pele.PintarEstrela(e, i < cheias);
                e.rectTransform.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(tamanho, tamanho), new Vector2((i - 1) * tamanho * 1.1f, i == 1 ? tamanho * 0.15f : 0f));
            }
            return linha;
        }

        void BotaoVoltar(RectTransform tela, Action acao)
        {
            var icone = Pele.IcVoltar;
            var b = UIKit.Botao(tela, "Voltar", new Vector2(130, 130), Cores.Coral, acao, null, icone, Formas.Circulo);
            var rt = (RectTransform)b.transform;
            rt.Posicionar(new Vector2(0f, 1f), new Vector2(130, 130), new Vector2(95, -95));
            if (icone == Formas.Triangulo)
            {
                var ic = b.Conteudo.Find("Icone");
                if (ic != null) ic.localEulerAngles = new Vector3(0, 0, 180);
            }
        }

        // ------------------------------------------------------------------ Jogo
        public void IniciarModo(Modo modo)
        {
            Som.I.TocarMusica("trilha_jogo");
            Cenario.I?.Definir("Cenarios/ilha", 0.45f);
            TrocarTela(tela =>
            {
                PosicionarPipoca(new Vector2(0.09f, 0.02f), 0.7f);
                Pipoca.Pose(Pipoca.Acenando);

                var area = UIKit.Novo("Area", tela).Esticar();
                area.offsetMin = new Vector2(260, 20);  // espaço da Pipoca à esquerda
                area.offsetMax = new Vector2(-40, -170); // barra de cima

                ModoBase m = modo switch
                {
                    Modo.Completar => tela.gameObject.AddComponent<ModoCompletar>(),
                    Modo.Montar => tela.gameObject.AddComponent<ModoMontar>(),
                    Modo.PegaSilaba => tela.gameObject.AddComponent<ModoPegaSilaba>(),
                    Modo.Memoria => tela.gameObject.AddComponent<ModoMemoria>(),
                    _ => tela.gameObject.AddComponent<ModoRoleta>(),
                };

                BotaoVoltar(tela, MostrarEscolha);
                BotaoOuvir(tela, m.RepetirAudio);

                m.Iniciar(this, modo, nivelAtual, area, CriarBarraProgresso(tela), estrelas => MostrarResultado(modo, estrelas));
            });
        }

        BarraProgresso CriarBarraProgresso(RectTransform tela)
        {
            var rt = UIKit.Novo("Progresso", tela);
            rt.Posicionar(new Vector2(0.5f, 1f), new Vector2(700, 70), new Vector2(0, -85));
            return rt.gameObject.AddComponent<BarraProgresso>();
        }

        // ------------------------------------------------------------------ Resultado
        void MostrarResultado(Modo modo, int estrelas)
        {
            bool liberou = Progresso.Registrar(modo, nivelAtual, estrelas);
            TrocarTela(tela =>
            {
                Som.I.PararMusica();
                PosicionarPipoca(new Vector2(0.17f, 0.06f), 1f, balaoCima: true);
                Pipoca.Pose(Pipoca.Comemorando);

                var painel = Pele.Painel(tela, "Painel", new Vector2(960, 720)).rectTransform;
                painel.Posicionar(new Vector2(0.64f, 0.52f), painel.sizeDelta);
                Anim.Pop(painel, 0.45f);

                var titulo = UIKit.Texto(painel, "Muito bem!", 100, Cores.Coral, TextAlignmentOptions.Center, 0.15f);
                titulo.rectTransform.Posicionar(new Vector2(0.5f, 0.84f), new Vector2(800, 140));

                var linha = Estrelas(painel, 0, new Vector2(0.5f, 0.55f), 170);
                StartCoroutine(AnimarEstrelas(linha, estrelas, liberou));

                var denovo = UIKit.Botao(painel, "DeNovo", new Vector2(220, 170), Cores.Azul, () => IniciarModo(modo), null, Formas.Repetir);
                ((RectTransform)denovo.transform).Posicionar(new Vector2(0.3f, 0.17f), new Vector2(220, 170));
                var seguir = UIKit.Botao(painel, "Seguir", new Vector2(220, 170), Cores.Acerto, MostrarEscolha, null, Pele.IcPlay);
                ((RectTransform)seguir.transform).Posicionar(new Vector2(0.7f, 0.17f), new Vector2(220, 170));
            });
        }

        IEnumerator AnimarEstrelas(RectTransform linha, int estrelas, bool liberou)
        {
            Som.I.TocarMusica("vinheta_vitoria");
            // Modo Calmo: as estrelas acendem uma a uma, devagar (fade), sem crescer nem espalhar brilhos
            bool calmo = Calmo.MenosMovimento;
            yield return new WaitForSecondsRealtime(0.5f);
            for (int i = 0; i < estrelas; i++)
            {
                // a criança pode ter tocado em "Seguir"/"De novo" antes do fim: a tela (e as estrelas) já se foram
                if (linha == null || i >= linha.childCount) yield break;
                var e = linha.GetChild(i).GetComponent<Image>();
                Pele.PintarEstrela(e, true);
                if (calmo)
                {
                    e.canvasRenderer.SetAlpha(0f);
                    e.CrossFadeAlpha(1f, 0.6f, true);
                }
                else Anim.Pop(e.transform, 0.4f);
                Som.I.Efeito("estrela", 0f);
                if (!calmo && !Calmo.ComemoracaoSimples) Efeitos.Brilho(e.rectTransform, 8);
                yield return new WaitForSecondsRealtime(Calmo.Dur(0.45f));
            }
            if (linha == null) yield break;
            Efeitos.Confete();
            Pipoca.Comemorar();
            yield return Pipoca.Dizer("fim_fase", Pipoca.Comemorando);
            if (liberou)
            {
                Som.I.Efeito("nivel_liberado", 0f);
                yield return Pipoca.Dizer("novo_nivel", Pipoca.Pulando);
            }
        }

        // ------------------------------------------------------------------ Opções
        public void MostrarOpcoes()
        {
            Cenario.I?.Definir("Cenarios/praca", 0.35f);
            TrocarTela(tela =>
            {
                PosicionarPipoca(new Vector2(0.1f, 0.04f), 0.8f, true, true);
                Pipoca.Pose(Pipoca.Joinha);
                BotaoVoltar(tela, MostrarAbertura);

                var painel = Pele.Painel(tela, "Painel", new Vector2(1240, 900)).rectTransform;
                painel.Posicionar(new Vector2(0.56f, 0.48f), painel.sizeDelta);

                var titulo = UIKit.Texto(painel, "Opções", 80, Cores.Contorno);
                titulo.rectTransform.Posicionar(new Vector2(0.5f, 0.92f), new Vector2(800, 110));

                Nivelador(painel, "Música", 0.79f, () => Progresso.VolumeMusica, v => Progresso.VolumeMusica = v);
                Nivelador(painel, "Efeitos", 0.68f, () => Progresso.VolumeEfeitos, v => Progresso.VolumeEfeitos = v);
                Nivelador(painel, "Voz", 0.57f, () => Progresso.VolumeVoz, v => Progresso.VolumeVoz = v);
                // Modo Calmo (TEA) da criança atual e a antiga chave "sem pressa" (vale para o aparelho todo)
                ChaveMeia(painel, "Modo calmo (TEA)", 0.27f, 0.46f, () => Perfis.AtualSeHouver?.calmo ?? Calmo.Padrao,
                    v => Calmo.Definir(Perfis.AtualSeHouver, v));
                ChaveMeia(painel, "Sem pressa", 0.73f, 0.46f, () => Progresso.ModoCalmo, v => Progresso.ModoCalmo = v);
                // versão do jogo da criança atual: Português, Libras (surdo) ou Aprender Libras
                var nome = Perfis.AtualSeHouver?.apelido;
                var rotLingua = UIKit.Texto(painel, nome != null ? $"Língua de {nome}:" : "Língua:", 40, Cores.Contorno);
                rotLingua.rectTransform.Posicionar(new Vector2(0.5f, 0.375f), new Vector2(1000, 56));
                EscolhaLingua(painel, new Vector2(0, -178), false, 335f, false); // mais largo entraria embaixo do intérprete

                var creditos = UIKit.Botao(painel, "Creditos", new Vector2(300, 100), Cores.Azul, () => MostrarCreditos(), "Créditos");
                ((RectTransform)creditos.transform).Posicionar(new Vector2(0.8f, 0.12f), new Vector2(300, 100));

                // Área do professor: segure 3 segundos (evita que a criança apague o progresso sem querer)
                var prof = UIKit.Botao(painel, "Professor", new Vector2(560, 100), Cores.Roxo, null, "Área do professor (segure)");
                ((RectTransform)prof.transform).Posicionar(new Vector2(0.38f, 0.12f), new Vector2(560, 100));
                var seg = prof.gameObject.AddComponent<Segurar>();
                seg.aoCompletar = () => AreaProfessor(painel);
            });
        }

        void AreaProfessor(RectTransform painel)
        {
            var prof = painel.Find("Professor");
            if (prof != null) Destroy(prof.gameObject);
            // "Apagar tudo" ocupa o lugar de "Créditos" (os dois ficavam sobrepostos)
            var creditos = painel.Find("Creditos");
            if (creditos != null) creditos.gameObject.SetActive(false);
            Chave(painel, "Liberar todas as letras e níveis", 0.2f, () => Progresso.TodosLiberados, v => Progresso.TodosLiberados = v);
            var painelProf = UIKit.Botao(painel, "PainelProf", new Vector2(460, 100), Cores.Roxo, MostrarPainelProfessor, "Painel do professor");
            ((RectTransform)painelProf.transform).Posicionar(new Vector2(0.3f, 0.1f), new Vector2(460, 100));
            var apagar = UIKit.Botao(painel, "Apagar", new Vector2(420, 100), Cores.Coral, null, "Apagar tudo (segure)");
            ((RectTransform)apagar.transform).Posicionar(new Vector2(0.72f, 0.1f), new Vector2(420, 100));
            var seg = apagar.gameObject.AddComponent<Segurar>();
            seg.aoCompletar = () =>
            {
                Progresso.ApagarTudo();
                Som.I.Efeito("erro");
                MostrarAbertura();
            };
        }

        void Nivelador(RectTransform pai, string rotulo, float y, Func<float> ler, Action<float> gravar)
        {
            var t = UIKit.Texto(pai, rotulo, 50, Cores.Contorno, TextAlignmentOptions.Right);
            // termina antes do 1º bloco (x = 0,38 − 45 px), senão o texto fica embaixo do botão "0"
            t.rectTransform.Posicionar(new Vector2(0.2f, y), new Vector2(300, 80));
            const int passos = 5;
            var blocos = new Botao[passos + 1];
            for (int i = 0; i <= passos; i++)
            {
                int idx = i;
                var b = UIKit.Botao(pai, rotulo + i, new Vector2(90, 90), Cores.Azul, () =>
                {
                    gravar(idx / (float)passos);
                    PlayerPrefs.Save();
                    Pintar();
                    if (rotulo == "Voz") Pipoca.DizerSemEsperar("acerto_1");
                }, i == 0 ? "0" : null);
                // bolinhas que crescem um pouco com o volume, sem encostar na linha de cima nem na de baixo
                ((RectTransform)b.transform).Posicionar(new Vector2(0.38f + i * 0.085f, y), Vector2.one * (78 + i * 3));
                blocos[i] = b;
            }
            void Pintar()
            {
                int atual = Mathf.RoundToInt(ler() * passos);
                for (int i = 0; i <= passos; i++) blocos[i].Pintar(i <= atual && atual > 0 && i > 0 ? Cores.Azul : (i == 0 && atual == 0 ? Cores.Coral : Cores.Cinza));
            }
            Pintar();
        }

        /// <summary>Chave Sim/Não ocupando meia linha (duas chaves lado a lado).</summary>
        void ChaveMeia(RectTransform pai, string rotulo, float x, float y, Func<bool> ler, Action<bool> gravar, float letra = 44f)
        {
            var t = UIKit.Texto(pai, rotulo, letra, Cores.Contorno, TextAlignmentOptions.Right);
            t.rectTransform.Posicionar(new Vector2(x - 0.085f, y), new Vector2(360, letra < 44f ? 104 : 80));
            t.lineSpacing = -25;
            t.enableAutoSizing = true;
            t.fontSizeMin = 26;
            t.fontSizeMax = letra;
            Botao b = null;
            b = UIKit.Botao(pai, rotulo, new Vector2(170, 90), ler() ? Cores.Acerto : Cores.Cinza, () =>
            {
                gravar(!ler());
                PlayerPrefs.Save();
                b.Pintar(ler() ? Cores.Acerto : Cores.Cinza);
                b.face.GetComponentInChildren<TextMeshProUGUI>().text = ler() ? "Sim" : "Não";
            }, ler() ? "Sim" : "Não");
            ((RectTransform)b.transform).Posicionar(new Vector2(x + 0.15f, y), new Vector2(170, 90));
        }

        void Chave(RectTransform pai, string rotulo, float y, Func<bool> ler, Action<bool> gravar)
        {
            var t = UIKit.Texto(pai, rotulo, 46, Cores.Contorno, TextAlignmentOptions.Right);
            t.rectTransform.Posicionar(new Vector2(0.4f, y), new Vector2(640, 80));
            t.enableAutoSizing = true;
            t.fontSizeMin = 28;
            t.fontSizeMax = 46;
            Botao b = null;
            b = UIKit.Botao(pai, rotulo, new Vector2(200, 90), ler() ? Cores.Acerto : Cores.Cinza, () =>
            {
                gravar(!ler());
                PlayerPrefs.Save();
                b.Pintar(ler() ? Cores.Acerto : Cores.Cinza);
                b.face.GetComponentInChildren<TextMeshProUGUI>().text = ler() ? "Sim" : "Não";
            }, ler() ? "Sim" : "Não");
            ((RectTransform)b.transform).Posicionar(new Vector2(0.82f, y), new Vector2(200, 90));
        }
    }

    /// <summary>Bolinhas de progresso da fase (uma por rodada).</summary>
    public class BarraProgresso : MonoBehaviour
    {
        Image[] bolinhas = new Image[0];
        bool[] cheias;

        public void Configurar(int total)
        {
            UIKit.Limpar(transform);
            cheias = null;
            bolinhas = new Image[total];
            var rt = (RectTransform)transform;
            for (int i = 0; i < total; i++)
            {
                var b = UIKit.Imagem(rt, "B" + i, Formas.Circulo, new Color(1, 1, 1, 0.6f));
                if (Pele.Ativa) Pele.PintarEstrela(b, false);
                b.rectTransform.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(64, 64), new Vector2((i - (total - 1) / 2f) * 80f, 0));
                bolinhas[i] = b;
            }
        }

        public void Marcar(int feitas)
        {
            for (int i = 0; i < bolinhas.Length; i++)
            {
                bool cheia = i < feitas;
                bool era = cheias != null && i < cheias.Length && cheias[i];
                if (cheia && !era) Anim.Pop(bolinhas[i].transform, 0.3f);
                if (Pele.Ativa) Pele.PintarEstrela(bolinhas[i], cheia);
                else bolinhas[i].color = cheia ? Cores.Amarelo : new Color(1, 1, 1, 0.6f);
            }
            cheias = new bool[bolinhas.Length];
            for (int i = 0; i < cheias.Length; i++) cheias[i] = i < feitas;
        }
    }

    /// <summary>Segurar por X segundos para confirmar (porta para adultos).</summary>
    public class Segurar : MonoBehaviour, UnityEngine.EventSystems.IPointerDownHandler, UnityEngine.EventSystems.IPointerUpHandler
    {
        public Action aoCompletar;
        public float segundos = 3f;
        float inicio = -1f;

        public void OnPointerDown(UnityEngine.EventSystems.PointerEventData e) => inicio = Time.unscaledTime;
        public void OnPointerUp(UnityEngine.EventSystems.PointerEventData e) => inicio = -1f;

        void Update()
        {
            if (inicio < 0f) return;
            transform.localScale = Vector3.one * (1f + 0.05f * Mathf.Sin((Time.unscaledTime - inicio) * 20f));
            if (Time.unscaledTime - inicio >= segundos)
            {
                inicio = -1f;
                transform.localScale = Vector3.one;
                aoCompletar?.Invoke();
            }
        }
    }
}
