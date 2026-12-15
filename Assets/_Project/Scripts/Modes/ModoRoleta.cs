using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace JogoDasSilabas
{
    /// <summary>
    /// Modo 5 — Roleta silábica: a criança gira a roleta, ouve a sílaba sorteada
    /// e escolhe a figura cuja palavra COMEÇA com ela (consciência silábica inicial).
    /// </summary>
    public class ModoRoleta : ModoBase
    {
        const int Fatias = 6;
        List<Palavra> palavras;
        List<string> fatias;
        RectTransform roda, ponteiro;
        Botao botaoGirar;
        Palavra atual;
        bool girou, resolvido, ocupado;
        readonly List<RectTransform> figuras = new List<RectTransform>();

        protected override string FalaInstrucao => "instr_roleta";

        protected override void Preparar()
        {
            // palavras com primeira sílaba diferente entre si (no som: "la" e "lá" contam como iguais)
            var pool = Pool();
            Sorteio.Embaralhar(pool);
            var doNivel = Banco.DoNivel(nivel).Except(pool).ToList();
            Sorteio.Embaralhar(doNivel);
            pool.AddRange(doNivel); // as palavras com a letra da trilha (se houver) vêm primeiro
            for (int n = nivel - 1; n >= 1 && pool.Select(p => SomSilaba(p.silabas[0])).Distinct().Count() < Rodadas; n--) pool.AddRange(Banco.DoNivel(n));
            palavras = new List<Palavra>();
            var usadas = new HashSet<string>();
            foreach (var p in pool)
            {
                if (usadas.Add(SomSilaba(p.silabas[0]))) palavras.Add(p);
                if (palavras.Count == Rodadas) break;
            }
            fatias = palavras.Select(p => p.silabas[0]).ToList();
            foreach (var d in DistratoresSilaba(fatias[0], Fatias, fatias))
            {
                if (fatias.Count >= Fatias) break;
                fatias.Add(d);
            }
            Sorteio.Embaralhar(fatias);
        }

        protected override IEnumerator Rodada(int indice)
        {
            atual = palavras[indice];
            girou = resolvido = ocupado = false;
            figuras.Clear();
            MontarRoda();
            botaoGirar.interativo = true;
            Anim.Pulsar(botaoGirar.transform, 0.08f, 5f);
            yield return new WaitUntil(() => girou);

            // figuras: 1 certa + 2 que começam com outra sílaba
            // distratoras que começam com o mesmo som também estariam certas ("ca" × karatê, "la" × lápis, "so" × sorvete)
            var som = SomSilaba(atual.silabas[0]);
            var outras = Banco.Palavras.Where(p => p != atual && !SomSilaba(p.silabas[0]).StartsWith(som) && Banco.Imagem(p) != null).ToList();
            var opcoes = Sorteio.Alguns(outras, 2);
            opcoes.Add(atual);
            Sorteio.Embaralhar(opcoes);
            for (int i = 0; i < opcoes.Count; i++)
            {
                var p = opcoes[i];
                var f = Figura(p, area, new Vector2(0.8f, 0.82f - 0.33f * i), 250).rectTransform;
                figuras.Add(f);
                var b = f.gameObject.AddComponent<Botao>();
                b.somAoTocar = false;
                b.aoTocar = () => Escolher(p, f);
                Anim.Pop(f, 0.35f, 0.1f * i);
            }
            yield return new WaitUntil(() => resolvido);
        }

        void MontarRoda()
        {
            if (roda == null) CriarRoda(); // a área é limpa entre rodadas
        }

        void CriarRoda()
        {
            var base_ = UIKit.Novo("Roleta", area);
            base_.Posicionar(new Vector2(0.33f, 0.47f), new Vector2(640, 640));

            var aro = UIKit.Imagem(base_, "Aro", Formas.Circulo, Cores.Contorno);
            aro.rectTransform.Esticar(-14);

            roda = UIKit.Novo("Roda", base_).Esticar();
            for (int i = 0; i < Fatias; i++)
            {
                var f = UIKit.Imagem(roda, "Fatia" + i, Formas.Circulo, Cores.DaSilaba(i % Cores.Silaba.Length));
                f.type = Image.Type.Filled;
                f.fillMethod = Image.FillMethod.Radial360;
                f.fillOrigin = (int)Image.Origin360.Top;
                f.fillClockwise = true;
                f.fillAmount = 1f / Fatias;
                f.rectTransform.Esticar();
                f.rectTransform.localEulerAngles = new Vector3(0, 0, -i * 360f / Fatias);
                f.raycastTarget = false;

                float ang = (i + 0.5f) * 360f / Fatias * Mathf.Deg2Rad;
                var t = UIKit.Texto(roda, fatias[i], 72, Color.white, TMPro.TextAlignmentOptions.Center, 0.25f);
                t.rectTransform.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(200, 100), new Vector2(Mathf.Sin(ang), Mathf.Cos(ang)) * 205f);
                t.rectTransform.localEulerAngles = new Vector3(0, 0, -(i + 0.5f) * 360f / Fatias);
                t.name = "Rotulo" + i;
            }

            ponteiro = UIKit.Imagem(base_, "Ponteiro", Formas.Triangulo, Cores.Contorno).rectTransform;
            ponteiro.Posicionar(new Vector2(0.5f, 1f), new Vector2(110, 110), new Vector2(0, 20));
            ponteiro.localEulerAngles = new Vector3(0, 0, -90);

            botaoGirar = UIKit.Botao(base_, "Girar", new Vector2(210, 210), Cores.Amarelo, Girar, null, Formas.Repetir, Formas.Circulo);
            ((RectTransform)botaoGirar.transform).Posicionar(new Vector2(0.5f, 0.5f), new Vector2(210, 210));
        }

        protected override void MarcarProgresso(int feitas)
        {
            base.MarcarProgresso(feitas);
            roda = null; // a área será limpa: recriar na próxima rodada
        }

        void Girar()
        {
            if (girou || ocupado) return;
            ocupado = true;
            botaoGirar.interativo = false;
            Anim.PararPulsar(botaoGirar.transform);
            StartCoroutine(GirarRotina());
        }

        IEnumerator GirarRotina()
        {
            int alvo = fatias.IndexOf(atual.silabas[0]);
            float centro = (alvo + 0.5f) * 360f / Fatias;
            float atualZ = roda.localEulerAngles.z;
            // calmo: gira pouco e devagar, sem tranco no começo nem no fim (1 volta + o caminho até a fatia:
            // cerca de 1,5 volta em 2 s); a fatia sorteada é a mesma
            bool calmo = global::JogoDasSilabas.Calmo.MenosMovimento;
            float final = atualZ - Mathf.Repeat(atualZ, 360f) + 360f * (calmo ? 1f : 4f) + centro + Random.Range(-18f, 18f);
            Som.I.Efeito("roleta_girando", 0f);
            if (calmo) yield return Anim.Girar(roda, final, 2f, Ease.InOutSine);
            else yield return Anim.Girar(roda, final, 3.2f, Ease.OutCubic);
            Som.I.Efeito("roleta_para", 0f);
            if (!calmo) // calmo: o ponteiro já mostra a fatia, sem pulinho ao parar
            {
                var rotulo = roda.Find("Rotulo" + alvo);
                if (rotulo != null) Anim.Pulo(rotulo, 1.2f);
                Anim.Pulo(ponteiro, 0.8f);
            }
            yield return new WaitForSecondsRealtime(0.3f);
            yield return Som.I.FalarEEsperar(atual.audioSilabas[0], atual.silabas[0]);
            ocupado = false;
            girou = true;
        }

        void Escolher(Palavra p, RectTransform f)
        {
            if (!girou || resolvido || ocupado) return;
            if (p == atual)
            {
                ocupado = true;
                StartCoroutine(Certo(f));
            }
            else
            {
                Som.I.Falar(p.audio, p.texto);
                if (Errou(f)) StartCoroutine(Dica());
            }
        }

        IEnumerator Certo(RectTransform f)
        {
            foreach (var x in figuras) Anim.PararPulsar(x);
            foreach (var x in figuras) if (x != f) Anim.Escala(x, Vector3.one * 0.8f, 0.2f);
            Anim.Pulo(f);
            yield return Acertou(f);
            yield return Soletrar(atual);
            resolvido = true;
        }

        IEnumerator Dica()
        {
            yield return new WaitForSecondsRealtime(1.5f);
            if (resolvido || ocupado) yield break; // já acertou: não corta a comemoração
            int i = figuras.FindIndex(x => x.name == "Figura_" + atual.id);
            if (i >= 0) Anim.Pulsar(figuras[i], 0.08f, 6f);
            Som.I.Falar(atual.audioSilabas[0], atual.silabas[0]);
        }

        public override void RepetirAudio()
        {
            if (atual == null) return;
            if (girou) Som.I.Falar(atual.audioSilabas[0], atual.silabas[0]);
            else Pipoca.DizerSemEsperar(FalaInstrucao, Pipoca.Apontando);
        }
    }
}
