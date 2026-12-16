using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace JogoDasSilabas
{
    /// <summary>
    /// Painel do Professor (só para adultos: Opções → segurar 3 s → Painel).
    /// Mapa de calor do domínio por letra e por criança, nível de escrita estimado
    /// (Ferreiro &amp; Teberosky), pares de confusão, tempo de uso e palavras lidas.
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

                var painel = Pele.Painel(tela, "Painel", new Vector2(1780, 960), false).rectTransform;
                painel.Posicionar(new Vector2(0.52f, 0.46f), painel.sizeDelta);
                // 1780 px não cabem em 4:3 (~1660 de largura) e em 20:9 (~970 de altura) o título cobria as letras
                var areaTela = tela.rect.size;
                if (areaTela.x > 0f && areaTela.y > 0f)
                    painel.localScale = Vector3.one * Mathf.Min(1f, (areaTela.x - 60f) / painel.sizeDelta.x, (areaTela.y - 170f) / painel.sizeDelta.y);
                var titulo = UIKit.Texto(tela, "Painel do professor", 64, Color.white, TextAlignmentOptions.Center, 0.2f);
                titulo.rectTransform.Posicionar(new Vector2(0.52f, 1f), new Vector2(1000, 100), new Vector2(0, -80));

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
                    for (int j = 0; j < letras.Count; j++)
                    {
                        var l = letras[j];
                        bool comecou = Dominio.Comecou(c, l);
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

                if (selecionada != null) Detalhes(painel, selecionada, yl - 60f);
            });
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
                ChaveMeia(painel, "Menos movimento", 0.25f, 0.74f, () => cfg.menosMovimento, v => { cfg.menosMovimento = v; Mudou(); });
                ChaveMeia(painel, "Sons suaves (sem som de erro)", 0.72f, 0.74f, () => cfg.sonsSuaves, v => { cfg.sonsSuaves = v; Mudou(); });
                ChaveMeia(painel, "Música de fundo", 0.25f, 0.62f, () => cfg.musicaDeFundo, v => { cfg.musicaDeFundo = v; Mudou(); });
                ChaveMeia(painel, "Comemoração simples", 0.72f, 0.62f, () => cfg.comemoracaoSimples, v => { cfg.comemoracaoSimples = v; Mudou(); });
                ChaveMeia(painel, "Perguntar antes dos vídeos", 0.25f, 0.50f, () => cfg.avisarVideos, v => { cfg.avisarVideos = v; Mudou(); });
                ChaveMeia(painel, "Sem pressa (mais tempo)", 0.72f, 0.50f, () => cfg.semPressa, v => { cfg.semPressa = v; Mudou(); });
                ChaveMeia(painel, "Dica já no 1º erro", 0.25f, 0.38f, () => cfg.dicaNoPrimeiroErro, v => { cfg.dicaNoPrimeiroErro = v; Mudou(); });
                ChaveMeia(painel, "Agenda visual (agora e depois)", 0.72f, 0.38f, () => cfg.agendaVisual, v => { cfg.agendaVisual = v; Mudou(); });
                ChaveMeia(painel, "Cantinho da Calma", 0.25f, 0.26f, () => cfg.cantinho, v => { cfg.cantinho = v; Mudou(); });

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

        /// <summary>Onde a criança está na trilha, para o adulto.</summary>
        static string TextoTrilha(Crianca c)
        {
            int feitas = Dominio.Trilha.Count(l => Dominio.TrilhaFeita(c, l));
            if (feitas >= Dominio.Trilha.Count) return "completa, de A a Z";
            var l0 = Dominio.LetraDaTrilha(c);
            var e = c.letras.FirstOrDefault(x => x.letra == l0.letra);
            string passo = e != null && e.passo > 0 ? $", passo {e.passo + 1} de {Dominio.Passos(l0).Count}" : "";
            string espera = c.umaPorAula && Dominio.IndiceTrilha(l0) > c.aulaAte ? " (esperando liberar)" : "";
            return $"letra {l0.letra}{passo}{espera} · {feitas}/26 letras feitas";
        }

        /// <summary>Há uma letra esperando o adulto liberar?</summary>
        static bool PodeLiberar(Crianca c, out Letra proxima)
        {
            proxima = Dominio.LetraDaTrilha(c);
            return !Dominio.TrilhaFeita(c, proxima) && Dominio.IndiceTrilha(proxima) > c.aulaAte;
        }

        static Color CorDominio(float v) =>
            v < 0.5f ? Color.Lerp(Cores.Coral, Cores.Amarelo, v * 2f) : Color.Lerp(Cores.Amarelo, Cores.Acerto, (v - 0.5f) * 2f);

        void Detalhes(RectTransform painel, Crianca c, float yTopo)
        {
            float x0 = -painel.sizeDelta.x / 2f + 60f;
            int amigas = c.letras.Count(e => e.amiga);
            var conf = Dominio.PrincipaisConfusoes(c);
            string confTxt = conf.Count == 0 ? "nenhuma ainda" : string.Join(", ", conf.Select(x => $"{x.alvo.ToUpperInvariant()} × {x.escolhido.ToUpperInvariant()} ({x.vezes}x)"));
            int minutos = Mathf.RoundToInt(c.segundosUso / 60f);
            string texto =
                $"<b>{c.apelido}</b>   ·   Nível de escrita estimado: <b>{Dominio.NivelEscrita(c)}</b>" +
                (string.IsNullOrEmpty(c.sondagem) ? "" : $"  (sondagem: {c.sondagem})") +
                $"   ·   Versão: <b>{Libras.Nome((Lingua)c.lingua)}</b>   ·   Modo calmo: <b>{(c.calmo ? "Sim" : "Não")}</b>\n" +
                $"Letras amigas: <b>{amigas}/26</b>   ·   Palavras lidas: <b>{c.palavrasLidas}</b>   ·   Letras traçadas: <b>{c.tracados}</b>\n" +
                $"Tempo de uso: <b>{minutos} min</b>   ·   Dias seguidos: <b>{c.diasSeguidos}</b>   ·   Missões: <b>{c.missoes}</b>   ·   Medalhas: <b>{c.medalhas.Count}</b>\n" +
                $"Trocas mais frequentes: <b>{confTxt}</b>\n" +
                $"Alternativas por pergunta agora: <b>{c.opcoes}</b> (o jogo ajusta para ~80% de acerto)\n" +
                $"Trilha: <b>{TextoTrilha(c)}</b>";
            var t = UIKit.Texto(painel, texto, 34, Cores.Contorno, TextAlignmentOptions.TopLeft);
            t.rectTransform.anchorMin = t.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            t.rectTransform.pivot = new Vector2(0f, 1f);
            t.rectTransform.sizeDelta = new Vector2(1250, 360);
            t.rectTransform.anchoredPosition = new Vector2(x0, yTopo);
            t.lineSpacing = 8;

            // Modo Calmo da criança: ligar/desligar e ajustar cada item (o autismo é diverso)
            var calmo = UIKit.Botao(painel, "AjustesCalmo", new Vector2(360, 100), Cores.Azul, () => MostrarAjustesCalmo(c), "Modo calmo…");
            ((RectTransform)calmo.transform).Posicionar(new Vector2(0.5f, 0.5f), new Vector2(360, 100), new Vector2(painel.sizeDelta.x / 2f - 240f, yTopo - 205f));

            // Trilha: "uma letra por aula" faz a próxima letra esperar o adulto liberar
            var aula = UIKit.Botao(painel, "UmaPorAula", new Vector2(360, 100), c.umaPorAula ? Cores.Acerto : Cores.Cinza, () =>
            {
                c.umaPorAula = !c.umaPorAula;
                // ao ligar, a letra em que a criança está continua liberada
                if (c.umaPorAula) c.aulaAte = Mathf.Max(c.aulaAte, Dominio.IndiceTrilha(Dominio.LetraDaTrilha(c)));
                Perfis.Salvar(c);
                MostrarPainelProfessor(c);
            }, c.umaPorAula ? "Uma letra por aula: sim" : "Uma letra por aula: não");
            ((RectTransform)aula.transform).Posicionar(new Vector2(0.5f, 0.5f), new Vector2(360, 100), new Vector2(painel.sizeDelta.x / 2f - 240f, yTopo + 25f));
            if (c.umaPorAula && PodeLiberar(c, out var proxima))
            {
                var liberar = UIKit.Botao(painel, "LiberarLetra", new Vector2(360, 100), Cores.Amarelo, () =>
                {
                    Dominio.LiberarProximaAula(c);
                    Som.I.Efeito("nivel_liberado");
                    MostrarPainelProfessor(c);
                }, $"Liberar a letra {proxima.letra}");
                ((RectTransform)liberar.transform).Posicionar(new Vector2(0.5f, 0.5f), new Vector2(360, 100), new Vector2(painel.sizeDelta.x / 2f - 240f, yTopo - 320f));
            }

            var apagar = UIKit.Botao(painel, "ApagarPerfil", new Vector2(360, 100), Cores.Coral, null, "Apagar perfil (segure)");
            ((RectTransform)apagar.transform).Posicionar(new Vector2(0.5f, 0.5f), new Vector2(360, 100), new Vector2(painel.sizeDelta.x / 2f - 240f, yTopo - 90f));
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
