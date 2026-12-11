using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace JogoDasSilabas
{
    /// <summary>Telas: Abertura → Mapa de níveis → Escolha da brincadeira → Jogo → Resultado (+ Opções).</summary>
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

        // ------------------------------------------------------------------ Abertura
        public void MostrarAbertura()
        {
            TrocarTela(tela =>
            {
                PosicionarPipoca(new Vector2(0.27f, 0.12f), 1.25f);
                Pipoca.Pose(Pipoca.Acenando);

                var titulo = UIKit.Texto(tela, "Jogo das\nSílabas", 170, Cores.Amarelo, TextAlignmentOptions.Center, 0.25f);
                titulo.rectTransform.Posicionar(new Vector2(0.66f, 0.68f), new Vector2(1000, 420));
                titulo.lineSpacing = -25;
                Anim.Pop(titulo.rectTransform, 0.6f, 0.2f);
                Anim.Rodar(titulo.rectTransform, "flutuar", Flutuar(titulo.rectTransform, 10f, 1.4f));

                var jogar = UIKit.Botao(tela, "Jogar", new Vector2(420, 190), Cores.Acerto, () =>
                {
                    Som.I.TocarMusica("tema_menu");
                    StartCoroutine(AberturaParaMapa());
                }, null, Formas.Triangulo);
                ((RectTransform)jogar.transform).Posicionar(new Vector2(0.66f, 0.28f), new Vector2(420, 190));
                Anim.Pop(jogar.transform, 0.5f, 0.6f);
                StartCoroutine(PulsarDepois(jogar.transform, 1.2f));

                var opcoes = UIKit.Botao(tela, "Opcoes", new Vector2(120, 120), Cores.Cinza, MostrarOpcoes, null, Formas.Engrenagem);
                ((RectTransform)opcoes.transform).Posicionar(new Vector2(1f, 1f), new Vector2(120, 120), new Vector2(-90, -90));
            });
        }

        IEnumerator AberturaParaMapa()
        {
            if (!jaCumprimentou)
            {
                jaCumprimentou = true;
                Pipoca.Comemorar();
                yield return Pipoca.Dizer("ola");
            }
            MostrarMapa();
        }

        static IEnumerator PulsarDepois(Transform t, float atraso)
        {
            yield return new WaitForSecondsRealtime(atraso);
            if (t != null) Anim.Pulsar(t, 0.05f, 4f);
        }

        static IEnumerator Flutuar(RectTransform rt, float amp, float vel)
        {
            var b = rt.anchoredPosition;
            float t = 0;
            while (rt != null)
            {
                t += Time.unscaledDeltaTime;
                rt.anchoredPosition = b + new Vector2(0, Mathf.Sin(t * vel) * amp);
                yield return null;
            }
        }

        // ------------------------------------------------------------------ Mapa
        public void MostrarMapa()
        {
            Som.I.TocarMusica("tema_menu");
            TrocarTela(tela =>
            {
                PosicionarPipoca(new Vector2(0.1f, 0.04f), 0.85f);
                Pipoca.Pose(Pipoca.Apontando);

                BotaoVoltar(tela, MostrarAbertura);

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

            var face = b.face;
            if (livre)
            {
                var num = UIKit.Texto(face, nivel.ToString(), 150, Color.white, TextAlignmentOptions.Center, 0.2f);
                num.rectTransform.anchorMin = new Vector2(0, 0.25f);
            }
            else
            {
                var cad = UIKit.Imagem(face, "Cadeado", Formas.Cadeado, Color.white);
                cad.rectTransform.Posicionar(new Vector2(0.5f, 0.55f), new Vector2(130, 130));
            }
            var nome = UIKit.Texto(rt, Banco.NomeNivel(nivel), 40, Cores.Contorno);
            nome.rectTransform.Posicionar(new Vector2(0.5f, 0f), new Vector2(380, 60), new Vector2(0, -40));
            var est = UIKit.Texto(face, $"{Progresso.EstrelasDoNivel(nivel)}/15", 36, Color.white, TextAlignmentOptions.Center, 0.2f);
            est.rectTransform.Posicionar(new Vector2(0.58f, 0.2f), new Vector2(160, 60));
            var estIc = UIKit.Imagem(face, "Estrela", Formas.Estrela, Cores.Amarelo);
            estIc.rectTransform.Posicionar(new Vector2(0.32f, 0.2f), new Vector2(54, 54));
        }

        // ------------------------------------------------------------------ Escolha
        public void MostrarEscolha()
        {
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

                    var ic = UIKit.Imagem(b.face, "Icone", Resources.Load<Sprite>("Palavras/" + m.icone));
                    ic.rectTransform.Posicionar(new Vector2(0.5f, 0.62f), new Vector2(170, 170));
                    var nome = UIKit.Texto(b.face, m.nome, 50, Color.white, TextAlignmentOptions.Center, 0.2f);
                    nome.rectTransform.Posicionar(new Vector2(0.5f, 0.17f), new Vector2(380, 70));
                    Estrelas(b.face, Progresso.Estrelas(m.modo, nivelAtual), new Vector2(0.5f, 1f), 58, new Vector2(0, 8));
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
                var e = UIKit.Imagem(linha, "E" + i, Formas.Estrela, i < cheias ? Cores.Amarelo : new Color(1, 1, 1, 0.45f));
                e.rectTransform.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(tamanho, tamanho), new Vector2((i - 1) * tamanho * 1.1f, i == 1 ? tamanho * 0.15f : 0f));
            }
            return linha;
        }

        void BotaoVoltar(RectTransform tela, Action acao)
        {
            var b = UIKit.Botao(tela, "Voltar", new Vector2(130, 130), Cores.Coral, acao, null, Formas.Triangulo);
            var rt = (RectTransform)b.transform;
            rt.Posicionar(new Vector2(0f, 1f), new Vector2(130, 130), new Vector2(95, -95));
            rt.Find("Face/Icone").localEulerAngles = new Vector3(0, 0, 180);
        }

        // ------------------------------------------------------------------ Jogo
        public void IniciarModo(Modo modo)
        {
            Som.I.TocarMusica("trilha_jogo");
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
                var ouvir = UIKit.Botao(tela, "Ouvir", new Vector2(130, 130), Cores.Azul, m.RepetirAudio, null, Formas.AltoFalante);
                ((RectTransform)ouvir.transform).Posicionar(new Vector2(1f, 1f), new Vector2(130, 130), new Vector2(-95, -95));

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
                PosicionarPipoca(new Vector2(0.2f, 0.06f), 1.05f);
                Pipoca.Pose(Pipoca.Comemorando);

                var painel = UIKit.Imagem(tela, "Painel", Formas.Arredondado, Cores.Creme, true).rectTransform;
                painel.Posicionar(new Vector2(0.64f, 0.52f), new Vector2(900, 700));
                var sombra = painel.gameObject.AddComponent<Shadow>();
                sombra.effectColor = new Color(0, 0, 0, 0.25f);
                sombra.effectDistance = new Vector2(0, -12);
                Anim.Pop(painel, 0.45f);

                var titulo = UIKit.Texto(painel, "Muito bem!", 100, Cores.Coral, TextAlignmentOptions.Center, 0.15f);
                titulo.rectTransform.Posicionar(new Vector2(0.5f, 0.84f), new Vector2(800, 140));

                var linha = Estrelas(painel, 0, new Vector2(0.5f, 0.55f), 170);
                StartCoroutine(AnimarEstrelas(linha, estrelas, liberou));

                var denovo = UIKit.Botao(painel, "DeNovo", new Vector2(220, 170), Cores.Azul, () => IniciarModo(modo), null, Formas.Repetir);
                ((RectTransform)denovo.transform).Posicionar(new Vector2(0.3f, 0.17f), new Vector2(220, 170));
                var seguir = UIKit.Botao(painel, "Seguir", new Vector2(220, 170), Cores.Acerto, MostrarEscolha, null, Formas.Triangulo);
                ((RectTransform)seguir.transform).Posicionar(new Vector2(0.7f, 0.17f), new Vector2(220, 170));
            });
        }

        IEnumerator AnimarEstrelas(RectTransform linha, int estrelas, bool liberou)
        {
            Som.I.TocarMusica("vinheta_vitoria");
            yield return new WaitForSecondsRealtime(0.5f);
            for (int i = 0; i < estrelas; i++)
            {
                var e = linha.GetChild(i).GetComponent<Image>();
                e.color = Cores.Amarelo;
                Anim.Pop(e.transform, 0.4f);
                Som.I.Efeito("estrela", 0f);
                Efeitos.Brilho(e.rectTransform, 8);
                yield return new WaitForSecondsRealtime(0.45f);
            }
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
            TrocarTela(tela =>
            {
                PosicionarPipoca(new Vector2(0.1f, 0.04f), 0.8f, true, true);
                Pipoca.Pose(Pipoca.Joinha);
                BotaoVoltar(tela, MostrarAbertura);

                var painel = UIKit.Imagem(tela, "Painel", Formas.Arredondado, Cores.Creme, true).rectTransform;
                painel.Posicionar(new Vector2(0.56f, 0.48f), new Vector2(1180, 820));

                var titulo = UIKit.Texto(painel, "Opções", 80, Cores.Contorno);
                titulo.rectTransform.Posicionar(new Vector2(0.5f, 0.92f), new Vector2(800, 110));

                Nivelador(painel, "Música", 0.76f, () => Progresso.VolumeMusica, v => Progresso.VolumeMusica = v);
                Nivelador(painel, "Efeitos", 0.62f, () => Progresso.VolumeEfeitos, v => Progresso.VolumeEfeitos = v);
                Nivelador(painel, "Voz", 0.48f, () => Progresso.VolumeVoz, v => Progresso.VolumeVoz = v);
                Chave(painel, "Modo calmo (sem pressa)", 0.34f, () => Progresso.ModoCalmo, v => Progresso.ModoCalmo = v);

                // Área do professor: segure 3 segundos (evita que a criança apague o progresso sem querer)
                var prof = UIKit.Botao(painel, "Professor", new Vector2(560, 100), Cores.Roxo, null, "Área do professor (segure)");
                ((RectTransform)prof.transform).Posicionar(new Vector2(0.5f, 0.12f), new Vector2(560, 100));
                var seg = prof.gameObject.AddComponent<Segurar>();
                seg.aoCompletar = () => AreaProfessor(painel);
            });
        }

        void AreaProfessor(RectTransform painel)
        {
            var prof = painel.Find("Professor");
            if (prof != null) Destroy(prof.gameObject);
            Chave(painel, "Liberar todos os níveis", 0.2f, () => Progresso.TodosLiberados, v => Progresso.TodosLiberados = v);
            var apagar = UIKit.Botao(painel, "Apagar", new Vector2(420, 90), Cores.Coral, () =>
            {
                Progresso.ApagarTudo();
                Som.I.Efeito("erro");
                MostrarAbertura();
            }, "Apagar progresso");
            ((RectTransform)apagar.transform).Posicionar(new Vector2(0.5f, 0.07f), new Vector2(420, 90));
        }

        void Nivelador(RectTransform pai, string rotulo, float y, Func<float> ler, Action<float> gravar)
        {
            var t = UIKit.Texto(pai, rotulo, 50, Cores.Contorno, TextAlignmentOptions.Right);
            t.rectTransform.Posicionar(new Vector2(0.28f, y), new Vector2(360, 80));
            const int passos = 5;
            var blocos = new Image[passos + 1];
            for (int i = 0; i <= passos; i++)
            {
                int idx = i;
                var b = UIKit.Botao(pai, rotulo + i, new Vector2(90, 80), Cores.Azul, () =>
                {
                    gravar(idx / (float)passos);
                    PlayerPrefs.Save();
                    Pintar();
                    if (rotulo == "Voz") Pipoca.DizerSemEsperar("acerto_1");
                }, i == 0 ? "0" : null);
                ((RectTransform)b.transform).Posicionar(new Vector2(0.38f + i * 0.085f, y), new Vector2(90, 80 + i * 6));
                blocos[i] = b.face.GetComponent<Image>();
            }
            void Pintar()
            {
                int atual = Mathf.RoundToInt(ler() * passos);
                for (int i = 0; i <= passos; i++) blocos[i].color = i <= atual && atual > 0 && i > 0 ? Cores.Azul : (i == 0 && atual == 0 ? Cores.Coral : Cores.Cinza);
            }
            Pintar();
        }

        void Chave(RectTransform pai, string rotulo, float y, Func<bool> ler, Action<bool> gravar)
        {
            var t = UIKit.Texto(pai, rotulo, 46, Cores.Contorno, TextAlignmentOptions.Right);
            t.rectTransform.Posicionar(new Vector2(0.4f, y), new Vector2(640, 80));
            Botao b = null;
            b = UIKit.Botao(pai, rotulo, new Vector2(200, 90), ler() ? Cores.Acerto : Cores.Cinza, () =>
            {
                gravar(!ler());
                PlayerPrefs.Save();
                b.face.GetComponent<Image>().color = ler() ? Cores.Acerto : Cores.Cinza;
                b.face.GetComponentInChildren<TextMeshProUGUI>().text = ler() ? "Sim" : "Não";
            }, ler() ? "Sim" : "Não");
            ((RectTransform)b.transform).Posicionar(new Vector2(0.82f, y), new Vector2(200, 90));
        }
    }

    /// <summary>Bolinhas de progresso da fase (uma por rodada).</summary>
    public class BarraProgresso : MonoBehaviour
    {
        Image[] bolinhas = new Image[0];

        public void Configurar(int total)
        {
            UIKit.Limpar(transform);
            bolinhas = new Image[total];
            var rt = (RectTransform)transform;
            for (int i = 0; i < total; i++)
            {
                var b = UIKit.Imagem(rt, "B" + i, Formas.Circulo, new Color(1, 1, 1, 0.6f));
                b.rectTransform.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(54, 54), new Vector2((i - (total - 1) / 2f) * 80f, 0));
                bolinhas[i] = b;
            }
        }

        public void Marcar(int feitas)
        {
            for (int i = 0; i < bolinhas.Length; i++)
            {
                bool cheia = i < feitas;
                var cor = cheia ? Cores.Amarelo : new Color(1, 1, 1, 0.6f);
                if (bolinhas[i].color != cor && cheia) Anim.Pop(bolinhas[i].transform, 0.3f);
                bolinhas[i].color = cor;
            }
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
