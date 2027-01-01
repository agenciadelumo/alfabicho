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
    /// O plano decide as rodadas e as fatias (4 a 6): só sílabas que a criança já pode ler.
    /// </summary>
    public class ModoRoleta : ModoBase
    {
        PlanoRoleta roleta;
        RectTransform roda, ponteiro;
        Botao botaoGirar;
        RodadaPlano atual;
        bool girou, resolvido, ocupado;
        readonly List<RectTransform> figuras = new List<RectTransform>();

        protected override string FalaInstrucao => "instr_roleta";
        protected override int Rodadas => roleta.rodadas.Count;

        /// <summary>A sílaba da vez, na voz da palavra dela (sem o arquivo, Som calcula o tempo pelo texto).</summary>
        string AudioSilaba
        {
            get
            {
                var a = atual.palavra.audioSilabas;
                return a != null && atual.item < a.Length ? a[atual.item] : null;
            }
        }

        protected override void Preparar() => roleta = Plano.Roleta();

        protected override IEnumerator Rodada(int indice)
        {
            atual = roleta.rodadas[indice];
            girou = resolvido = ocupado = false;
            figuras.Clear();
            MontarRoda();
            botaoGirar.interativo = true;
            Anim.Pulsar(botaoGirar.transform, 0.08f, 5f);
            yield return new WaitUntil(() => girou);

            // figuras: 1 certa + 2 que começam com outra sílaba
            var opcoes = atual.palavrasErradas.Append(atual.palavra).ToList();
            Sorteio.Embaralhar(opcoes);
            for (int i = 0; i < opcoes.Count; i++)
            {
                var p = opcoes[i];
                var f = Figura(p, area, new Vector2(0.8f, 0.82f - 0.33f * i), 250).rectTransform;
                figuras.Add(f);
                // modelo: com o nome escrito embaixo da figura, dá para achar a sílaba comparando com a roda
                if (atual.ajuda == Ajuda.Modelo) AtividadeBase.RotuloPalavra(f, p.texto, Alfabeto.Get(atual.letra), 44, Vector2.zero, "Nome");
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
            int n = roleta.fatias.Count;
            for (int i = 0; i < n; i++)
            {
                // são 5 cores: a 6ª fatia encosta na 1ª e não pode repetir a cor dela (pareceriam uma fatia só)
                int cor = i == n - 1 && n % Cores.Silaba.Length == 1 ? 2 : i;
                var f = UIKit.Imagem(roda, "Fatia" + i, Formas.Circulo, Cores.DaSilaba(cor));
                f.type = Image.Type.Filled;
                f.fillMethod = Image.FillMethod.Radial360;
                f.fillOrigin = (int)Image.Origin360.Top;
                f.fillClockwise = true;
                f.fillAmount = 1f / n;
                f.rectTransform.Esticar();
                f.rectTransform.localEulerAngles = new Vector3(0, 0, -i * 360f / n);
                f.raycastTarget = false;

                float ang = (i + 0.5f) * 360f / n * Mathf.Deg2Rad;
                // modelo: em maiúsculas, com as mesmas letras do nome escrito embaixo das figuras
                string texto = atual.ajuda == Ajuda.Modelo ? roleta.fatias[i].ToUpperInvariant() : roleta.fatias[i];
                var t = UIKit.Texto(roda, texto, 72, Color.white, TMPro.TextAlignmentOptions.Center, 0.25f);
                t.rectTransform.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(200, 100), new Vector2(Mathf.Sin(ang), Mathf.Cos(ang)) * 205f);
                t.rectTransform.localEulerAngles = new Vector3(0, 0, -(i + 0.5f) * 360f / n);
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
            int alvo = roleta.fatias.IndexOf(atual.certa);
            float fatia = 360f / roleta.fatias.Count;
            float centro = (alvo + 0.5f) * fatia;
            float atualZ = roda.localEulerAngles.z;
            // calmo: gira pouco e devagar, sem tranco no começo nem no fim (1 volta + o caminho até a fatia:
            // cerca de 1,5 volta em 2 s); a fatia sorteada é a mesma
            bool calmo = global::JogoDasSilabas.Calmo.MenosMovimento;
            float final = atualZ - Mathf.Repeat(atualZ, 360f) + 360f * (calmo ? 1f : 4f) + centro + Random.Range(-0.3f, 0.3f) * fatia;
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
            yield return Som.I.FalarEEsperar(AudioSilaba, atual.certa);
            ocupado = false;
            girou = true;
        }

        void Escolher(Palavra p, RectTransform f)
        {
            if (!girou || resolvido || ocupado) return;
            bool certo = p == atual.palavra;
            // errou: anota a sílaba da figura tocada ("Trocas mais frequentes" do Painel)
            if (atual.conta) Responder(Dominio.Silaba(atual.certa), certo, figuras.Count, certo ? null : p.silabas[0].ToLowerInvariant());
            if (certo)
            {
                ocupado = true;
                StartCoroutine(Certo(f));
            }
            else
            {
                bool dica = Errou(f);
                if (nomeDaErrada != null) StopCoroutine(nomeDaErrada);
                nomeDaErrada = StartCoroutine(DepoisDoErro(p, dica));
            }
        }

        IEnumerator Certo(RectTransform f)
        {
            foreach (var x in figuras) Anim.PararPulsar(x);
            foreach (var x in figuras) if (x != f) Anim.Escala(x, Vector3.one * 0.8f, 0.2f);
            Anim.Pulo(f);
            yield return Acertou(f);
            yield return Soletrar(atual.palavra);
            resolvido = true;
        }

        Coroutine nomeDaErrada;

        /// <summary>Depois do "tente de novo", o nome da figura tocada (para comparar o começo) e, no segundo erro, a dica.</summary>
        IEnumerator DepoisDoErro(Palavra p, bool dica)
        {
            while (Som.I.Falando) yield return null;
            if (resolvido || ocupado) yield break; // já acertou: não corta a comemoração
            // só a voz: o sinal de "tente de novo" é bem mais comprido que a fala e continua até o fim
            yield return Som.I.FalarEEsperar(p.audio, p.texto, sinalizar: false);
            if (!dica || resolvido || ocupado) yield break;
            int i = figuras.FindIndex(x => x.name == "Figura_" + atual.palavra.id);
            if (i >= 0) Anim.Pulsar(figuras[i], 0.08f, 6f);
            Som.I.Falar(AudioSilaba, atual.certa);
        }

        public override void RepetirAudio()
        {
            if (atual == null) return;
            if (girou) Som.I.Falar(AudioSilaba, atual.certa);
            else Pipoca.DizerSemEsperar(FalaInstrucao, Pipoca.Apontando);
        }
    }
}
