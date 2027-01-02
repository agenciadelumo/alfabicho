using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace JogoDasSilabas
{
    /// <summary>
    /// Modo 3 — Pega-sílaba (estilo "acerte a toupeira"): sílabas saem dos buracos;
    /// a criança pega só as que formam a palavra da figura. No modo calmo elas ficam mais tempo.
    /// As sílabas que ela ainda não estudou já vêm no lugar. O Plano escolhe a palavra e as sílabas erradas.
    /// </summary>
    public class ModoPegaSilaba : ModoBase
    {
        const float TamVaga = 130f;
        List<RodadaPlano> rodadas = new List<RodadaPlano>();
        RodadaPlano rodada;
        Palavra atual;
        bool resolvido, dica;
        readonly List<RectTransform> vagas = new List<RectTransform>(); // null = a sílaba já veio no lugar
        readonly List<bool> preenchida = new List<bool>();
        readonly List<Buraco> buracos = new List<Buraco>();

        /// <summary>"Pegue as sílabas..." (no plural) só serve se faltar mais de uma em todas as rodadas.</summary>
        protected override string FalaInstrucao => rodadas.Any(r => r.prontas.Count(p => !p) == 1) ? "instr_completar" : "instr_toupeira";

        protected override int Rodadas => rodadas.Count;

        protected override void Preparar() => rodadas = Plano.PegaSilaba();

        class Buraco
        {
            public RectTransform mascara, bicho;
            public bool ocupado;
            public string silaba;
            public Coroutine rotina;
        }

        protected override IEnumerator Rodada(int indice)
        {
            rodada = rodadas[indice];
            atual = rodada.palavra;
            resolvido = dica = false;
            vagas.Clear();
            preenchida.Clear();
            buracos.Clear();

            var fig = Figura(atual, area, new Vector2(0.22f, 0.78f), 250);
            Anim.Pop(fig.transform, 0.4f);
            var bFig = fig.gameObject.AddComponent<Botao>();
            bFig.somAoTocar = false;
            bFig.aoTocar = () => StartCoroutine(Soletrar(atual, !resolvido));

            var linha = UIKit.Novo("Vagas", area);
            linha.Posicionar(new Vector2(0.6f, 0.8f), new Vector2(10, TamVaga));
            var larg = new List<float>();
            foreach (var s in atual.silabas) larg.Add(LarguraCartao(s, TamVaga));
            var xs = PosicoesEmLinha(larg, 14f);
            for (int i = 0; i < atual.Quantas; i++)
            {
                preenchida.Add(rodada.prontas[i]);
                if (rodada.prontas[i])
                {
                    // já encaixada: entra parada, sem brilho
                    var pronta = UIKit.CartaoSilaba(linha, atual.silabas[i], Cores.DaSilaba(i), TamVaga);
                    pronta.Posicionar(new Vector2(0.5f, 0.5f), pronta.sizeDelta, new Vector2(xs[i], 0));
                    vagas.Add(null);
                    continue;
                }
                vagas.Add(Vaga(linha, new Vector2(larg[i], TamVaga), new Vector2(xs[i], 0), false));
                if (rodada.ajuda == Ajuda.Modelo) MostrarModelo(vagas[i], atual.silabas[i]);
            }

            // 6 buracos: 2 fileiras de 3
            for (int i = 0; i < 6; i++)
            {
                float x = 0.2f + 0.3f * (i % 3);
                float y = i < 3 ? 0.4f : 0.13f;
                buracos.Add(CriarBuraco(new Vector2(x, y)));
            }

            yield return Soletrar(atual, true);
            var gerador = StartCoroutine(Gerar());
            yield return new WaitUntil(() => resolvido);
            StopCoroutine(gerador);
            foreach (var b in buracos) if (b.rotina != null) StopCoroutine(b.rotina);
            while (Som.I.Falando) yield return null; // deixa a última sílaba terminar antes da Pipoca falar
            yield return Acertou((RectTransform)fig.transform);
            yield return Soletrar(atual);
        }

        Buraco CriarBuraco(Vector2 ancora)
        {
            var raiz = UIKit.Novo("Buraco", area);
            raiz.Posicionar(ancora, new Vector2(260, 260));
            var buraco = UIKit.Imagem(raiz, "Terra", Formas.Circulo, Cores.Escurecer(Cores.Pipoca, 0.55f));
            buraco.preserveAspect = false;
            buraco.rectTransform.Posicionar(new Vector2(0.5f, 0f), new Vector2(250, 80), new Vector2(0, 40));
            var borda = UIKit.Imagem(raiz, "Borda", Formas.Anel, Cores.Escurecer(Cores.Verde, 0.7f));
            borda.preserveAspect = false;
            borda.rectTransform.Posicionar(new Vector2(0.5f, 0f), new Vector2(262, 90), new Vector2(0, 40));

            var mascara = UIKit.Novo("Mascara", raiz);
            mascara.anchorMin = new Vector2(0f, 0f);
            mascara.anchorMax = new Vector2(1f, 1f);
            mascara.offsetMin = new Vector2(0, 40);
            mascara.offsetMax = Vector2.zero;
            mascara.gameObject.AddComponent<RectMask2D>();

            var b = new Buraco { mascara = mascara };
            Anim.Pop(raiz, 0.35f, Random.Range(0f, 0.3f));
            return b;
        }

        IEnumerator Gerar()
        {
            yield return new WaitForSecondsRealtime(0.4f);
            while (!resolvido)
            {
                var livres = buracos.FindAll(x => !x.ocupado);
                string silaba = livres.Count > 0 ? EscolherSilaba() : null;
                if (silaba != null)
                {
                    var b = Sorteio.Um(livres);
                    b.rotina = StartCoroutine(Aparecer(b, silaba));
                }
                yield return new WaitForSecondsRealtime(Calmo(dica ? 1.3f : 0.95f) * Random.Range(0.8f, 1.2f));
            }
        }

        /// <summary>As sílabas da palavra que ainda faltam.</summary>
        List<string> Faltam() => atual.silabas.Where((s, i) => !preenchida[i]).ToList();

        /// <summary>Uma sílaba que falta ou uma das erradas do plano (nunca outra). Null = tudo o que podia sair já está na tela.</summary>
        string EscolherSilaba()
        {
            var faltam = Faltam();
            if (faltam.Count == 0) return null; // a última ainda está voando para a vaga
            // não repetir o que já está na tela
            var naTela = new HashSet<string>();
            foreach (var b in buracos) if (b.ocupado) naTela.Add(b.silaba);
            var certas = faltam.FindAll(s => !naTela.Contains(s));
            // sem nenhuma errada permitida: a certa aparece em mais de um buraco
            if (rodada.erradas.Count == 0) return Sorteio.Um(certas.Count > 0 ? certas : faltam);
            var erradas = rodada.erradas.FindAll(s => !naTela.Contains(s));
            float chance = dica ? 0.75f : 0.5f;
            if (certas.Count > 0 && (erradas.Count == 0 || Random.value < chance)) return Sorteio.Um(certas);
            return erradas.Count > 0 ? Sorteio.Um(erradas) : null;
        }

        /// <summary>
        /// Só a sílaba pedida vai para o motor, e enquanto ela falta: vale o primeiro toque nela ou numa errada.
        /// Pegar outra sílaba da palavra está certo, mas não diz nada sobre a pedida.
        /// </summary>
        void Anotar(string silaba)
        {
            var faltam = Faltam();
            bool errada = rodada.erradas.Contains(silaba);
            if (!rodada.conta || !faltam.Contains(rodada.certa) || (silaba != rodada.certa && !errada)) return;
            Responder(Dominio.Silaba(rodada.certa), !errada, faltam.Distinct().Count() + rodada.erradas.Count, silaba);
        }

        IEnumerator Aparecer(Buraco b, string silaba)
        {
            b.ocupado = true;
            b.silaba = silaba;
            var bicho = UIKit.Novo("Silaba", b.mascara);
            bicho.anchorMin = bicho.anchorMax = new Vector2(0.5f, 0f);
            bicho.pivot = new Vector2(0.5f, 0f);
            bicho.sizeDelta = new Vector2(190, 190);
            var corpo = UIKit.Imagem(bicho, "Corpo", Formas.Circulo, Cores.Amarelo);
            corpo.rectTransform.Esticar();
            var olhoE = UIKit.Imagem(bicho, "Olho", Formas.Circulo, Cores.Contorno);
            olhoE.rectTransform.Posicionar(new Vector2(0.36f, 0.78f), new Vector2(18, 24));
            var olhoD = UIKit.Imagem(bicho, "Olho", Formas.Circulo, Cores.Contorno);
            olhoD.rectTransform.Posicionar(new Vector2(0.64f, 0.78f), new Vector2(18, 24));
            var t = UIKit.Texto(bicho, silaba, 78, Cores.Contorno); // branco sobre amarelo quase não se lê
            t.rectTransform.anchorMax = new Vector2(1f, 0.72f);
            b.bicho = bicho;
            bicho.anchoredPosition = new Vector2(0, -200);

            bool pego = false;
            var botao = corpo.gameObject.AddComponent<Botao>();
            botao.somAoTocar = false;
            botao.aoTocar = () =>
            {
                if (pego || !preenchida.Contains(false)) return; // palavra completa: o resto não é mais pergunta
                pego = true;
                StartCoroutine(Pegar(b, silaba));
            };

            Som.I.Efeito("silaba_sai_buraco");
            yield return Anim.Mover(bicho, new Vector2(0, 8), Devagar(0.25f), Ease.OutBack);
            float visivel = Calmo(dica ? 2.6f : 1.9f);
            // calmo (sem pressa): a sílaba fica pelo menos 6 s fora do buraco, dá tempo de ler e decidir
            if (SemPressaCalmo) visivel = Mathf.Max(visivel, 6f);
            float fim = Time.unscaledTime + visivel;
            while (Time.unscaledTime < fim && !pego) yield return null;
            if (!pego)
            {
                yield return Anim.Mover(bicho, new Vector2(0, -200), Devagar(0.2f), Ease.InCubic);
                if (pego) yield break; // tocada enquanto descia: o Pegar já cuida (e pode já ter destruído)
                Destroy(bicho.gameObject);
                b.ocupado = false;
            }
        }

        IEnumerator Pegar(Buraco b, string silaba)
        {
            var bicho = b.bicho;
            Anotar(silaba);
            int pos = -1;
            for (int i = 0; i < atual.Quantas; i++)
                if (!preenchida[i] && atual.silabas[i] == silaba) { pos = i; break; }

            if (pos < 0)
            {
                if (Errou(bicho)) { dica = true; StartCoroutine(DicaFala()); }
                // calmo: espera o "não" lento terminar (0,6 s) antes de descer, para os dois não brigarem pela posição
                yield return new WaitForSecondsRealtime(global::JogoDasSilabas.Calmo.MenosMovimento ? 0.65f : 0.35f);
                yield return Anim.Mover(bicho, new Vector2(0, -200), Devagar(0.2f), Ease.InCubic);
                Destroy(bicho.gameObject);
                b.ocupado = false;
                yield break;
            }

            preenchida[pos] = true;
            Som.I.Efeito("silaba_pega");
            if (!global::JogoDasSilabas.Calmo.ComemoracaoSimples) Efeitos.Brilho(bicho, 6); // calmo: sem estrelinhas voando
            // vira um cartão de sílaba e voa para a vaga
            var cartao = UIKit.CartaoSilaba(Jogo.I.CamadaEfeitos, silaba, Cores.DaSilaba(pos), TamVaga);
            cartao.position = bicho.position + new Vector3(0, 95 * bicho.lossyScale.y, 0);
            Destroy(bicho.gameObject);
            b.ocupado = false;
            yield return Encaixar(cartao, vagas[pos]);
            Som.I.Falar(atual.audioSilabas[pos], silaba);
            if (!preenchida.Contains(false)) resolvido = true;
        }

        IEnumerator DicaFala()
        {
            yield return new WaitForSecondsRealtime(1.5f);
            for (int i = 0; i < atual.Quantas; i++)
                if (!preenchida[i])
                {
                    Som.I.Falar(atual.audioSilabas[i], atual.silabas[i]);
                    break;
                }
        }

        /// <summary>Calmo: a sílaba sobe e desce devagar (sem saltar do buraco nem sumir de repente).</summary>
        static float Devagar(float d) => global::JogoDasSilabas.Calmo.MenosMovimento ? d * 2.5f : d;

        /// <summary>"Sem pressa" do Modo Calmo (a antiga chave do aparelho continua só com o tempo 1,6×).</summary>
        static bool SemPressaCalmo => global::JogoDasSilabas.Calmo.Ativo && global::JogoDasSilabas.Calmo.Cfg.semPressa;

        public override void RepetirAudio()
        {
            if (atual != null) StartCoroutine(Soletrar(atual, !resolvido));
        }
    }
}
