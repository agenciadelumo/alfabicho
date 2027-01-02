using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace JogoDasSilabas
{
    /// <summary>
    /// A mascote Pipoca (capivara): troca de pose, respira, "fala" no ritmo da voz
    /// e mostra um balão com o texto (ajuda quem já começa a ler).
    /// Poses em Resources/Mascote: acenando, pulando, pensando, apontando,
    /// comemorando, joinha, surpresa, falando. Quadros extras (opcionais): "olhos" (a pose acenando
    /// de olhos fechados, para piscar) e "falando_boca" (a pose falando de boca fechada, para a boca
    /// acompanhar a voz).
    /// </summary>
    public class Pipoca : MonoBehaviour
    {
        public const string Acenando = "acenando", Pulando = "pulando", Pensando = "pensando", Apontando = "apontando",
            Comemorando = "comemorando", Joinha = "joinha", Surpresa = "surpresa", FalandoPose = "falando";

        Image corpo, fundoBalao;
        RectTransform corpoRT, balao;
        TextMeshProUGUI textoBalao;
        CanvasGroup balaoGrupo;
        readonly Dictionary<string, Sprite> poses = new Dictionary<string, Sprite>();
        string poseBase = Acenando, poseAtual = Acenando;
        Sprite sprPisca, sprBocaFechada;
        float tempo, proximaPiscada = 2f, fimPiscada, podeTrocarBoca;
        bool bocaAberta = true;
        Coroutine falaAtual;
        int falaSeq; // cada fala ganha um número: só a mais recente esconde o balão

        public static Pipoca Criar(Transform pai)
        {
            var rt = UIKit.Novo("Pipoca", pai);
            var p = rt.gameObject.AddComponent<Pipoca>();
            p.Montar();
            return p;
        }

        void Montar()
        {
            var rt = (RectTransform)transform;
            rt.sizeDelta = new Vector2(420, 420);

            // sombra no chão
            var sombra = UIKit.Imagem(rt, "SombraChao", Formas.Circulo, new Color(0, 0, 0, 0.15f));
            sombra.preserveAspect = false;
            sombra.rectTransform.Posicionar(new Vector2(0.5f, 0f), new Vector2(260, 40), new Vector2(0, 14));
            sombra.raycastTarget = false;

            corpo = UIKit.Imagem(rt, "Corpo", null);
            corpoRT = corpo.rectTransform;
            corpoRT.anchorMin = corpoRT.anchorMax = new Vector2(0.5f, 0f);
            corpoRT.pivot = new Vector2(0.5f, 0f);
            corpoRT.sizeDelta = new Vector2(420, 420);
            corpoRT.anchoredPosition = Vector2.zero;
            corpo.raycastTarget = false;
            // tocar na Pipoca = ela dá uma risadinha. A área de toque é só o corpo dela (o quadrado de
            // 420 px inteiro, com as partes transparentes, engolia os toques dos botões por perto)
            var toque = UIKit.Imagem(rt, "AreaToque", null, new Color(1f, 1f, 1f, 0f));
            toque.rectTransform.Posicionar(new Vector2(0.5f, 0f), new Vector2(210, 290), new Vector2(0, 160));
            toque.raycastTarget = true;
            var b = toque.gameObject.AddComponent<Botao>();
            b.somAoTocar = false;
            b.aoTocar = () =>
            {
                Som.I?.Efeito("pipoca_risada");
                Anim.Pulo(corpoRT, 0.8f);
            };

            // balão de fala
            balao = UIKit.Novo("Balao", rt);
            balao.anchorMin = balao.anchorMax = new Vector2(1f, 0.85f);
            balao.pivot = new Vector2(0f, 0.5f);
            balao.sizeDelta = new Vector2(560, 170);
            balao.anchoredPosition = new Vector2(-30, 0);
            var spr = Pele.Get("balao");
            fundoBalao = UIKit.Imagem(balao, "Fundo", spr ?? Formas.Arredondado, Color.white, true);
            fundoBalao.preserveAspect = false;
            fundoBalao.rectTransform.Esticar();
            fundoBalao.raycastTarget = false;
            if (spr != null)
            {
                // o balão ilustrado tem a "pontinha" embaixo à esquerda: estica um pouco para caber o texto
                fundoBalao.rectTransform.offsetMin = new Vector2(-10, -40);
                fundoBalao.rectTransform.offsetMax = new Vector2(10, 10);
            }
            else
            {
                var outline = fundoBalao.gameObject.AddComponent<Outline>();
                outline.effectColor = Cores.Contorno;
                outline.effectDistance = new Vector2(3, -3);
            }
            textoBalao = UIKit.Texto(balao, "", 40, Cores.Contorno);
            textoBalao.rectTransform.Esticar(22);
            textoBalao.enableAutoSizing = true;
            textoBalao.fontSizeMin = 26;
            textoBalao.fontSizeMax = 44;
            balaoGrupo = balao.gameObject.AddComponent<CanvasGroup>();
            balaoGrupo.alpha = 0f;
            balaoGrupo.blocksRaycasts = false;

            foreach (var nome in new[] { Acenando, Pulando, Pensando, Apontando, Comemorando, Joinha, Surpresa, FalandoPose })
            {
                var s = Arte.Carregar("Mascote/" + nome);
                if (s != null) poses[nome] = s;
            }
            sprPisca = Arte.Carregar("Mascote/olhos");
            sprBocaFechada = Arte.Carregar("Mascote/falando_boca");
            Pose(Acenando);
        }

        /// <summary>Lado do balão: true = à direita da Pipoca, false = à esquerda. Altura: 0 = nos pés, 0,85 = na cabeça.</summary>
        public void BalaoDireita(bool direita, float altura = 0.85f)
        {
            balao.anchorMin = balao.anchorMax = new Vector2(direita ? 1f : 0f, altura);
            balao.pivot = new Vector2(direita ? 0f : 1f, 0.5f);
            balao.anchoredPosition = new Vector2(direita ? -30 : 30, 0);
            // a pontinha do balão aponta sempre para a Pipoca
            if (fundoBalao != null) fundoBalao.rectTransform.localScale = new Vector3(direita ? 1f : -1f, 1f, 1f);
        }

        /// <summary>
        /// Balão em cima da cabeça, para telas com um painel logo à direita dela.
        /// <paramref name="centro"/> é a distância do meio da Pipoca até a beirada esquerda da tela: perto dela, o balão
        /// chega para a direita para caber inteiro.
        /// </summary>
        public void BalaoCima(float centro, float escala)
        {
            BalaoDireita(true);
            balao.anchorMin = balao.anchorMax = new Vector2(0.5f, 0f);
            balao.pivot = new Vector2(0.5f, 0f);
            float metade = balao.sizeDelta.x / 2f + 20f;
            balao.anchoredPosition = new Vector2(Mathf.Max(0f, metade - centro / escala), 450f);
        }

        public void Pose(string nome, bool definirBase = true)
        {
            if (definirBase) poseBase = nome;
            poseAtual = nome;
            bocaAberta = true;
            if (poses.TryGetValue(nome, out var s)) corpo.sprite = s;
            corpo.preserveAspect = true;
        }

        void Update()
        {
            tempo += Time.unscaledDeltaTime;
            float v = Som.I != null ? Som.I.NivelVoz : 0f;
            Quadros(v);
            if (sprBocaFechada != null)
            {
                // Pipoca 3D: só respira, devagar (a boca de verdade já fala; achatar rápido parece tremer)
                float r = Mathf.Sin(tempo * 1.6f) * (Calmo.MenosMovimento ? 0.006f : 0.01f);
                if (!Anim.Ocupado(corpoRT, "escala")) corpoRT.localScale = new Vector3(1f - r * 0.4f, 1f + r, 1f);
                return;
            }
            // arte antiga: respiração + "boca" (achatamento no ritmo da voz)
            float resp = Mathf.Sin(tempo * 2.2f) * 0.015f;
            float fala = v * 0.06f;
            if (!Anim.Ocupado(corpoRT, "escala"))
                corpoRT.localScale = new Vector3(1f + resp * 0.5f + fala * 0.4f, 1f + resp - fala * 0.5f + Mathf.Abs(Mathf.Sin(tempo * 18f)) * fala, 1f);
        }

        /// <summary>
        /// Piscar (na pose acenando, parada) e boca abrindo e fechando com a voz (na pose falando).
        /// Toda voz do jogo é da Pipoca (os bichinhos não falam): se a voz toca com ela na pose de
        /// descanso, ela passa a falar, mexendo a boca.
        /// </summary>
        void Quadros(float v)
        {
            bool vozTocando = Som.I != null && Som.I.Falando;
            string pose = poseAtual;
            if (vozTocando && pose == poseBase && pose != Comemorando && pose != Pulando && pose != Surpresa
                && poses.ContainsKey(FalandoPose))
                pose = FalandoPose;
            if (!poses.TryGetValue(pose, out var spr)) return;
            float agora = Time.unscaledTime;
            if (pose == FalandoPose && sprBocaFechada != null)
            {
                bool falandoAgora = vozTocando;
                bool quer = falandoAgora && (bocaAberta ? v > 0.05f : v > 0.12f);
                if (quer != bocaAberta && agora >= podeTrocarBoca)
                {
                    bocaAberta = quer;
                    podeTrocarBoca = agora + 0.08f;
                }
                corpo.sprite = bocaAberta ? spr : sprBocaFechada;
                return;
            }
            if (pose == Acenando && sprPisca != null)
            {
                if (agora >= proximaPiscada)
                {
                    fimPiscada = agora + 0.14f;
                    // calmo: piscadas mais espaçadas
                    proximaPiscada = agora + (Calmo.MenosMovimento ? Random.Range(5f, 8f) : Random.Range(2.5f, 6f));
                }
                corpo.sprite = agora < fimPiscada ? sprPisca : spr;
                return;
            }
            corpo.sprite = spr; // volta da boca falando para a pose parada
        }

        // ---------- ações ----------

        /// <summary>Diz uma fala do banco (Voz/fala_id) e espera terminar.</summary>
        /// <param name="balao">false quando a própria tela já mostra o texto</param>
        public IEnumerator Dizer(string falaId, string pose = FalandoPose, bool balao = true)
        {
            var f = Banco.Fala(falaId);
            if (f == null) yield break;
            yield return DizerAudio(f.audio, f.texto, pose, balao);
        }

        /// <param name="balao">false quando a própria tela já mostra o texto (ex.: apresentação do bichinho)</param>
        public IEnumerator DizerAudio(string audio, string texto, string pose = FalandoPose, bool balao = true)
        {
            int minha = ++falaSeq;
            Pose(pose, false);
            if (balao) MostrarBalao(texto);
            float d = Som.I != null ? Som.I.Falar(audio, texto) : 1f;
            yield return new WaitForSecondsRealtime(d + 0.1f);
            // outra fala começou (ou a tela mudou) no meio desta: o balão e a pose agora são dela
            if (minha != falaSeq) yield break;
            EsconderBalao();
            Pose(poseBase, false);
        }

        /// <summary>Fala sem bloquear quem chamou.</summary>
        public void DizerSemEsperar(string falaId, string pose = FalandoPose)
        {
            if (falaAtual != null) StopCoroutine(falaAtual);
            falaAtual = null;
            if (!isActiveAndEnabled)
            {
                // Pipoca escondida (ex.: casa da letra): só a voz, sem balão
                var f = Banco.Fala(falaId);
                if (f != null) Som.I?.Falar(f.audio, f.texto);
                return;
            }
            falaAtual = StartCoroutine(Dizer(falaId, pose));
        }

        /// <summary>Interrompe a fala em andamento (troca de tela): esconde o balão e volta à pose base.</summary>
        public void Calar()
        {
            falaSeq++;
            if (falaAtual != null) StopCoroutine(falaAtual);
            falaAtual = null;
            EsconderBalao();
            Pose(poseBase, false);
        }

        public void Comemorar()
        {
            // Modo Calmo: comemoração simples e sempre igual (joinha), sem pulo nem som de pulo
            if (Calmo.ComemoracaoSimples || Calmo.MenosMovimento)
            {
                Pose(Joinha, false);
                VoltarPoseDepois(1.2f);
                return;
            }
            Pose(Comemorando, false);
            Som.I?.Efeito("pipoca_pulo");
            Anim.Pulo(corpoRT, 1.2f);
            VoltarPoseDepois(1.2f);
        }

        public void Pensar()
        {
            Pose(Pensando, false);
            VoltarPoseDepois(1.5f);
        }

        public void Apontar()
        {
            Pose(Apontando, false);
            VoltarPoseDepois(2f);
        }

        // com a Pipoca escondida não dá para iniciar corrotina nela (erro no console e a pose não voltava)
        void VoltarPoseDepois(float t)
        {
            if (isActiveAndEnabled) StartCoroutine(VoltarPose(t));
            else Pose(poseBase, false);
        }

        IEnumerator VoltarPose(float t)
        {
            yield return new WaitForSecondsRealtime(t);
            if (Som.I == null || !Som.I.Falando) Pose(poseBase, false);
        }

        void MostrarBalao(string texto)
        {
            if (string.IsNullOrEmpty(texto)) return;
            textoBalao.text = texto;
            if (Calmo.MenosMovimento)
            {
                // Modo Calmo: o balão só aparece devagar (fade), sem "estourar"
                Anim.Parar(balao, "escala");
                balao.localScale = Vector3.one;
                Anim.Fade(balaoGrupo, 1f, 0.3f);
                return;
            }
            Anim.Fade(balaoGrupo, 1f, 0.15f);
            Anim.Pop(balao, 0.3f);
        }

        void EsconderBalao() => Anim.Fade(balaoGrupo, 0f, 0.25f);
    }
}
