using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace JogoDasSilabas
{
    /// <summary>
    /// 4. Estoura-letra (reconhecimento visual): balões sobem com letras maiúsculas e minúsculas;
    /// estoura só os da letra do bichinho. Os balões "errados" usam as letras que a criança confunde.
    /// </summary>
    public class AtividadeEstoura : AtividadeBase
    {
        public override Atividade Tipo => Atividade.Estoura;
        protected override string FalaInstrucao => "instr_estoura";
        protected override int Rodadas => 3;
        const int PorOnda = 4;

        int faltam;
        readonly List<BalaoLetra> baloes = new List<BalaoLetra>();
        List<Letra> distratoras;

        // "I" maiúsculo e "l" minúsculo são o mesmo risco na fonte: um não serve de balão "errado" para o outro
        protected override void Preparar()
        {
            distratoras = Dominio.Distratoras(letra, 4).FindAll(d => !((d.C == 'I' && letra.C == 'L') || (d.C == 'L' && letra.C == 'I')));
            if (distratoras.Count > 3) distratoras.RemoveRange(3, distratoras.Count - 3);
        }

        protected override int CalcularEstrelas()
        {
            if (erros <= 2) return 3;
            if (erros <= 6) return 2;
            return 1;
        }

        protected override IEnumerator Rodada(int indice)
        {
            faltam = PorOnda;
            baloes.Clear();

            // modelo da letra no canto: "estoure M m"
            var modelo = Tile(area, letra.letra + " " + letra.minuscula, letra.ordem, 150);
            modelo.anchorMin = modelo.anchorMax = new Vector2(0f, 1f);
            modelo.anchoredPosition = new Vector2(modelo.sizeDelta.x / 2f + 10f, -90f);
            modelo.gameObject.AddComponent<Toque>().acao = () => StartCoroutine(FalarSom());

            if (indice > 0) yield return FalarSom();
            float proximo = 0f;
            int criados = 0;
            while (faltam > 0)
            {
                proximo -= Time.unscaledDeltaTime;
                if (proximo <= 0f)
                {
                    proximo = Calmo(0.95f) * UnityEngine.Random.Range(0.8f, 1.2f);
                    // garante alvos suficientes: a cada 2 balões, pelo menos 1 é da letra
                    bool alvo = criados % 2 == 0 || UnityEngine.Random.value < 0.35f;
                    CriarBalao(alvo);
                    criados++;
                }
                yield return null;
            }
            foreach (var b in baloes) if (b != null) b.Estourar(false);
            yield return Acertou();
        }

        void CriarBalao(bool alvo)
        {
            var l = alvo ? letra : Sorteio.Um(distratoras);
            bool maiuscula = UnityEngine.Random.value < 0.5f;
            string txt = maiuscula ? l.letra : l.minuscula;
            float w = area.rect.width > 400 ? area.rect.width : 1500f;
            var rt = UIKit.Novo("Balao_" + txt, area);
            rt.anchorMin = rt.anchorMax = new Vector2(0f, 0f);
            rt.sizeDelta = new Vector2(180, 230);
            rt.anchoredPosition = new Vector2(UnityEngine.Random.Range(140f, w - 140f), -160f);

            var cor = Cores.DaSilaba(UnityEngine.Random.Range(0, 5));
            var fio = UIKit.Imagem(rt, "Fio", Formas.Arredondado, new Color(0.35f, 0.25f, 0.2f, 0.7f), true);
            fio.preserveAspect = false;
            fio.rectTransform.Posicionar(new Vector2(0.5f, 0f), new Vector2(5, 110), new Vector2(0, -30));
            var corpo = UIKit.Imagem(rt, "Corpo", Formas.Circulo, cor);
            corpo.preserveAspect = false;
            corpo.rectTransform.Posicionar(new Vector2(0.5f, 0.58f), new Vector2(180, 205));
            var brilho = UIKit.Imagem(corpo.transform, "Brilho", Formas.Circulo, new Color(1, 1, 1, 0.45f));
            brilho.rectTransform.Posicionar(new Vector2(0.3f, 0.72f), new Vector2(40, 52));
            brilho.raycastTarget = false;
            var t = UIKit.Texto(corpo.transform, txt, 118, Color.white, TMPro.TextAlignmentOptions.Center, 0.22f);

            var b = rt.gameObject.AddComponent<BalaoLetra>();
            b.velocidade = Calmo(1f) > 1f ? UnityEngine.Random.Range(80f, 115f) : UnityEngine.Random.Range(120f, 175f);
            b.altura = area.rect.height > 300 ? area.rect.height : 900f;
            b.aoTocar = balao =>
            {
                if (l == letra)
                {
                    Responder(Dominio.Forma(letra), true, 4);
                    Som.I.Efeito("silaba_pega", 0.1f);
                    Efeitos.Brilho(balao.Rt, 8);
                    balao.Estourar(true);
                    faltam--;
                }
                else
                {
                    Responder(Dominio.Forma(letra), false, 4, l.letra);
                    ErrouRapido(balao.Rt);
                }
            };
            baloes.Add(b);
        }

        public override void RepetirAudio() => StartCoroutine(FalarSom());
    }

    /// <summary>Balão que sobe balançando; some lá no alto.</summary>
    public class BalaoLetra : MonoBehaviour, IPointerDownHandler
    {
        public float velocidade = 140f;
        public float altura = 900f;
        public Action<BalaoLetra> aoTocar;
        float t, x0;
        bool estourado;

        public RectTransform Rt => (RectTransform)transform;

        void Start()
        {
            x0 = Rt.anchoredPosition.x;
            t = UnityEngine.Random.value * 6f;
        }

        void Update()
        {
            if (estourado) return;
            t += Time.unscaledDeltaTime;
            var p = Rt.anchoredPosition;
            p.y += velocidade * Time.unscaledDeltaTime;
            p.x = x0 + Mathf.Sin(t * 1.6f) * 22f;
            Rt.anchoredPosition = p;
            Rt.localEulerAngles = new Vector3(0, 0, Mathf.Sin(t * 1.6f + 0.5f) * 6f);
            if (p.y > altura + 260f) Destroy(gameObject);
        }

        public void OnPointerDown(PointerEventData e)
        {
            if (!estourado) aoTocar?.Invoke(this);
        }

        public void Estourar(bool comSom)
        {
            if (estourado) return;
            estourado = true;
            StartCoroutine(Sumir());
        }

        IEnumerator Sumir()
        {
            var cg = gameObject.AddComponent<CanvasGroup>();
            cg.blocksRaycasts = false;
            for (float k = 0; k < 1f; k += Time.unscaledDeltaTime / 0.2f)
            {
                transform.localScale = Vector3.one * (1f + k * 0.5f);
                cg.alpha = 1f - k;
                yield return null;
            }
            Destroy(gameObject);
        }
    }
}
