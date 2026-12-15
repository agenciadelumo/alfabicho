using System;
using System.Collections;
using TMPro;
using UnityEngine;

namespace JogoDasSilabas
{
    /// <summary>Marca do jogo (Alfabicho) e da desenvolvedora (Delumo).</summary>
    public static class Marca
    {
        public const string Nome = "Alfabicho";
        public const string Slogan = "Cada letra é um amigo!";
        public const string Desenvolvedora = "Delumo";

        static Sprite logo, delumo;
        static bool carregou;

        static void Carregar()
        {
            if (carregou) return;
            carregou = true;
            logo = Resources.Load<Sprite>("Marca/logo_alfabicho");
            delumo = Resources.Load<Sprite>("Marca/delumo");
        }

        public static Sprite Logo { get { Carregar(); return logo; } }
        /// <summary>Logotipo da Delumo: coloque o PNG em Resources/Marca/delumo.png (fundo transparente).</summary>
        public static Sprite Delumo { get { Carregar(); return delumo; } }
    }

    public partial class Jogo
    {
        /// <summary>Logotipo do Alfabicho (ou o nome em peças de letra, se a imagem não existir).</summary>
        RectTransform LogoAlfabicho(RectTransform tela, Vector2 ancora, float largura, float atraso = 0f)
        {
            var spr = Marca.Logo;
            if (spr == null)
            {
                TituloDeTiles(tela, "ALFABICHO", ancora, atraso);
                return null;
            }
            var img = UIKit.Imagem(tela, "Logo", spr);
            img.raycastTarget = false;
            img.preserveAspect = true;
            float alt = largura * spr.rect.height / spr.rect.width;
            img.rectTransform.Posicionar(ancora, new Vector2(largura, alt));
            Anim.Pop(img.rectTransform, 0.6f, atraso);
            Anim.Rodar(img.rectTransform, "flutuar", FlutuarDepois(img.rectTransform, atraso + 0.7f));
            return img.rectTransform;
        }

        IEnumerator FlutuarDepois(RectTransform rt, float atraso)
        {
            yield return new WaitForSecondsRealtime(atraso);
            if (rt != null) yield return Flutuar(rt, 9f, 2.4f);
        }

        // ================================================================== Créditos
        static readonly (string titulo, string nome)[] Creditos =
        {
            ("Um jogo de alfabetização", "onde cada letra é um bichinho"),
            ("Ideia, design e programação", "Delumo"),
            ("Personagens, cenários e interface", "Arte em 3D de pelúcia criada com ElevenLabs · Nano Banana 3"),
            ("Vozes em português do Brasil", "ElevenLabs · voz Nandinha"),
            ("Vídeos de abertura e das fases", "HappyWan no ElevenLabs"),
            ("Sinais em Libras", "Avatar da Suíte VLibras (UFPB / Governo Federal) · software livre LGPL-3.0"),
            ("Mascote", "Pipoca, a capivara"),
            ("Os 26 amigos", "Abelha, Elefante, Iguana, Ovelha, Urso, Macaco, Pato, Leão, Tatu, Baleia, Dinossauro, Foca, Vaca, Narval, Sapo, Raposa, Coelho, Gato, Jacaré, Zebra, Xexéu, Hipopótamo, Quati, Kiwi, Wombat e Iaque"),
            ("Feito com", "Unity"),
            ("E você!", "Obrigado por brincar com a gente!"),
        };

        /// <summary>
        /// Créditos rolando, terminando no logotipo da Delumo.
        /// <paramref name="final"/>: veio do fim do jogo (todas as letras amigas).
        /// </summary>
        public void MostrarCreditos(bool final = false)
        {
            missaoIndice = -1;
            Som.I.TocarMusica(final ? "vinheta_vitoria" : "tema_menu");
            Cenario.I?.Definir("Cenarios/praca", 0.55f);
            Action voltar = () => { if (final && Perfis.Atual != null) MostrarVila(); else MostrarAbertura(); };
            TrocarTela(tela =>
            {
                PosicionarPipoca(new Vector2(0.1f, 0.03f), 0.8f, true, true);
                Pipoca.Pose(final ? Pipoca.Comemorando : Pipoca.Acenando);
                BotaoVoltar(tela, voltar);
                if (final) Efeitos.Confete(80);

                // faixa que rola de baixo para cima
                var janela = UIKit.Novo("Janela", tela);
                janela.Posicionar(new Vector2(0.58f, 0.5f), new Vector2(1250, 1080));
                janela.gameObject.AddComponent<UnityEngine.UI.RectMask2D>();
                var rolo = UIKit.Novo("Rolo", janela);
                rolo.anchorMin = rolo.anchorMax = new Vector2(0.5f, 1f);
                rolo.pivot = new Vector2(0.5f, 1f);

                float y = 0f;
                if (Marca.Logo != null)
                {
                    var logo = UIKit.Imagem(rolo, "Logo", Marca.Logo);
                    logo.raycastTarget = false;
                    float alt = 900f * Marca.Logo.rect.height / Marca.Logo.rect.width;
                    logo.rectTransform.Posicionar(new Vector2(0.5f, 1f), new Vector2(900, alt), new Vector2(0, -alt / 2f));
                    y -= alt + 20f;
                }
                else y = Linha(rolo, Marca.Nome, 120, Cores.Coral, y, 0.2f);
                y = Linha(rolo, Marca.Slogan, 54, Color.white, y, 0.25f) - 70f;

                foreach (var (titulo, nome) in Creditos)
                {
                    y = Linha(rolo, titulo, 40, Cores.Amarelo, y, 0.25f);
                    y = Linha(rolo, nome, 52, Color.white, y, 0.25f) - 60f;
                }

                y = Linha(rolo, "Desenvolvido por", 46, Cores.Creme, y - 40f, 0.25f) - 10f;
                var delumo = BlocoDelumo(rolo, y);
                float alturaTotal = -y + delumo + 140f;
                rolo.sizeDelta = new Vector2(1200, alturaTotal);
                rolo.anchoredPosition = new Vector2(0, -1080f);

                // para quando o centro do bloco da Delumo chega ao meio da janela (540 px do topo)
                Anim.Rodar(rolo, "rolar", Rolar(rolo, -y + delumo / 2f - 540f));
            });
        }

        /// <summary>Uma linha de texto centralizada no rolo; devolve o novo y.</summary>
        static float Linha(RectTransform rolo, string texto, float tam, Color cor, float y, float contorno)
        {
            // estimativa de linhas: ~0,5·tam de largura média por letra numa caixa de 1150 px
            int porLinha = Mathf.Max(1, Mathf.FloorToInt(1150f / (tam * 0.52f)));
            int linhas = Mathf.Max(1, Mathf.CeilToInt(texto.Length / (float)porLinha));
            float alt = tam * (1.3f * linhas + 0.15f);
            var t = UIKit.Texto(rolo, texto, tam, cor, TextAlignmentOptions.Center, contorno);
            t.rectTransform.Posicionar(new Vector2(0.5f, 1f), new Vector2(1150, alt), new Vector2(0, y - alt / 2f));
            t.textWrappingMode = TextWrappingModes.Normal;
            return y - alt;
        }

        /// <summary>Logotipo da Delumo (imagem, se houver; senão o nome em destaque). Devolve a altura usada.</summary>
        static float BlocoDelumo(RectTransform rolo, float y)
        {
            var spr = Marca.Delumo;
            if (spr != null)
            {
                // o logotipo é branco: vai sobre uma placa escura para ler bem em qualquer cenário
                float larg = Mathf.Min(760f, spr.rect.width);
                float alt = larg * spr.rect.height / spr.rect.width;
                var placaLogo = UIKit.Imagem(rolo, "PlacaDelumo", Formas.Arredondado, new Color(0.16f, 0.12f, 0.24f, 0.92f), true);
                placaLogo.raycastTarget = false;
                var tamPlaca = new Vector2(larg + 120f, alt + 100f);
                placaLogo.rectTransform.Posicionar(new Vector2(0.5f, 1f), tamPlaca, new Vector2(0, y - tamPlaca.y / 2f));
                var img = UIKit.Imagem(placaLogo.rectTransform, "Delumo", spr);
                img.raycastTarget = false;
                img.preserveAspect = true;
                img.rectTransform.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(larg, alt));
                return tamPlaca.y;
            }
            var placa = Pele.Painel(rolo, "Delumo", new Vector2(760, 230), false).rectTransform;
            placa.Posicionar(new Vector2(0.5f, 1f), placa.sizeDelta, new Vector2(0, y - 115f));
            var nome = UIKit.Texto(placa, Marca.Desenvolvedora.ToUpperInvariant(), 120, Cores.Contorno);
            nome.characterSpacing = 12;
            return 230f;
        }

        IEnumerator Rolar(RectTransform rolo, float alvo)
        {
            // Modo Calmo: rola mais devagar (dá tempo de ler e não cansa a vista)
            float vel = Calmo.MenosMovimento ? 60f : 95f;
            while (rolo != null && rolo.anchoredPosition.y < alvo)
            {
                var p = rolo.anchoredPosition;
                p.y += vel * Time.unscaledDeltaTime;
                rolo.anchoredPosition = p;
                yield return null;
            }
        }

        // Modo Calmo: criança que disse "Agora não" ao vídeo final (não perguntamos de novo nesta sessão)
        static string recusouFinal;

        /// <summary>Fim do jogo: todas as 26 letras viraram amigas → vídeo de encerramento + créditos.</summary>
        IEnumerator TalvezFinal()
        {
            if (Dominio.TotalAmigas < Alfabeto.Letras.Count || Cinema.Visto(Cinema.Encerramento)) yield break;
            // Modo Calmo: pergunta antes ("Vamos ver um filminho?") e só conta como visto se a criança quis assistir
            bool perguntar = Calmo.AvisarVideos;
            string quem = Perfis.AtualSeHouver?.id ?? "geral";
            if (perguntar && recusouFinal == quem) yield break;
            if (!perguntar) Cinema.MarcarVisto(Cinema.Encerramento);
            yield return new WaitForSecondsRealtime(0.8f);
            yield return Cinema.TocarSePermitido(Cinema.Encerramento, assistiu =>
            {
                if (!perguntar) return;
                if (assistiu) Cinema.MarcarVisto(Cinema.Encerramento);
                else recusouFinal = quem;
            });
            MostrarCreditos(true);
        }
    }
}
