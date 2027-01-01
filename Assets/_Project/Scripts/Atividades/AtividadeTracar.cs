using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace JogoDasSilabas
{
    /// <summary>
    /// 2. Traçar: seguir com o dedo o traçado da letra bastão. Pontos-guia, número de cada traço,
    /// seta de direção. 1ª vez com guia forte, 2ª com guia clarinha. Sair muito do caminho conta como desvio.
    /// </summary>
    public class AtividadeTracar : AtividadeBase
    {
        public override Atividade Tipo => Atividade.Tracar;
        protected override string FalaInstrucao => "instr_tracar";
        protected override int Rodadas => 2;

        protected override int CalcularEstrelas()
        {
            if (erros <= 3) return 3;
            if (erros <= 9) return 2;
            return 1;
        }

        protected override IEnumerator Rodada(int indice)
        {
            var bicho = Bicho(area, letra, new Vector2(0.86f, 0.3f), 280);
            float lado = area.rect.height > 300f ? Mathf.Min(area.rect.height, 760f) : 700f;
            var caixa = UIKit.Novo("Caixa", area);
            caixa.Posicionar(new Vector2(0.45f, 0.5f), new Vector2(lado, lado));
            var fundo = UIKit.Imagem(caixa, "Fundo", Pele.Get("painel_simples") ?? Formas.Arredondado,
                Pele.Get("painel_simples") != null ? new Color(1, 1, 1, 0.9f) : Cores.Creme, true);
            fundo.preserveAspect = false;
            fundo.rectTransform.Esticar(-30);
            Anim.Pop(caixa, 0.4f);

            var tr = caixa.gameObject.AddComponent<Tracador>();
            bool terminou = false;
            tr.Montar(letra.tracos, letra.Cor, indice == 0 ? 0.85f : 0.3f, indice == 0);
            tr.aoDesviar = () =>
            {
                erros++;
                Som.I.Efeito("erro", 0f);
                if (++errosNaRodada % 3 == 0) Pipoca.DizerSemEsperar("erro_2", Pipoca.Pensando);
            };
            tr.aoTerminarTraco = n => Som.I.Efeito("encaixe");
            tr.aoTerminar = () => terminou = true;

            while (!terminou) yield return null;
            // traço torto é da mão, não é "não conhece a letra": vai só para o registro do traçado
            bool firme = errosNaRodada <= 3;
            Dominio.Traco(letra, firme);
            if (firme) Responder(Dominio.Forma(letra), true, 3);
            bicho.falando = true;
            // espera o som da letra: a fala da Pipoca no Acertou cortaria o áudio logo no começo
            yield return Som.I.FalarSomDaLetraEEsperar(letra);
            bicho.falando = false;
            yield return Acertou(caixa);
        }

        public override void RepetirAudio() => StartCoroutine(Pipoca.Dizer(FalaInstrucao));
    }

    /// <summary>Área de traçado: desenha os pontos-guia e acompanha o dedo ao longo de cada traço.</summary>
    public class Tracador : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        public Action aoDesviar;
        public Action<int> aoTerminarTraco;
        public Action aoTerminar;

        const float Margem = 0.84f;      // a letra ocupa 84% da caixa
        const float Tolerancia = 0.095f; // distância (em unidades da letra) para "pegar" o próximo ponto

        Traco[] tracos;
        readonly List<List<Image>> pontos = new List<List<Image>>();
        RectTransform rt, marcador, seta;
        Color cor;
        int traco, ponto;
        int dedo; // só o dedo que começou o traço desenha (a palma ou outro dedo não interrompe nem conta desvio)
        bool desenhando, fora, acabou;

        public void Montar(Traco[] tracos, Color cor, float forcaGuia, bool comSetas)
        {
            this.tracos = tracos;
            this.cor = cor;
            rt = (RectTransform)transform;
            var alvo = gameObject.AddComponent<Image>();
            alvo.color = new Color(1, 1, 1, 0);
            float lado = rt.rect.width > 0 ? rt.rect.width : rt.sizeDelta.x;
            float tamPonto = lado * 0.055f;

            for (int t = 0; t < tracos.Length; t++)
            {
                var lista = new List<Image>();
                for (int i = 0; i < tracos[t].Pontos; i++)
                {
                    var img = UIKit.Imagem(rt, $"P{t}_{i}", Formas.Circulo, new Color(0.55f, 0.48f, 0.42f, forcaGuia));
                    img.rectTransform.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(tamPonto, tamPonto), Local(tracos[t].Ponto(i), lado));
                    img.raycastTarget = false;
                    lista.Add(img);
                }
                pontos.Add(lista);
                if (comSetas && tracos[t].Pontos > 4)
                {
                    int k = Mathf.Min(3, tracos[t].Pontos - 2);
                    var a = Local(tracos[t].Ponto(k), lado);
                    var b = Local(tracos[t].Ponto(k + 1), lado);
                    var s = UIKit.Imagem(rt, "Seta" + t, Formas.Triangulo, new Color(cor.r, cor.g, cor.b, 0.8f));
                    s.rectTransform.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(tamPonto * 1.3f, tamPonto * 1.3f), a);
                    s.rectTransform.localEulerAngles = new Vector3(0, 0, Mathf.Atan2(b.y - a.y, b.x - a.x) * Mathf.Rad2Deg);
                    s.raycastTarget = false;
                }
            }

            // marcador de início do traço: bolinha verde com o número do traço
            marcador = UIKit.Imagem(rt, "Inicio", Formas.Circulo, Cores.Acerto).rectTransform;
            marcador.sizeDelta = new Vector2(tamPonto * 2.1f, tamPonto * 2.1f);
            marcador.GetComponent<Image>().raycastTarget = false;
            var num = UIKit.Texto(marcador, "1", tamPonto * 1.3f, Color.white, TMPro.TextAlignmentOptions.Center, 0.2f);
            num.name = "Numero";
            PosicionarMarcador();
        }

        Vector2 Local(Vector2 p, float lado) => (p - new Vector2(0.5f, 0.5f)) * lado * Margem;

        Vector2 Norm(PointerEventData e)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(rt, e.position, e.pressEventCamera, out var v);
            return v / (rt.rect.width * Margem) + new Vector2(0.5f, 0.5f);
        }

        void PosicionarMarcador()
        {
            if (traco >= tracos.Length) { marcador.gameObject.SetActive(false); return; }
            float lado = rt.rect.width > 0 ? rt.rect.width : rt.sizeDelta.x;
            marcador.anchorMin = marcador.anchorMax = new Vector2(0.5f, 0.5f);
            marcador.anchoredPosition = Local(tracos[traco].Ponto(0), lado);
            marcador.GetComponentInChildren<TMPro.TextMeshProUGUI>().text = (traco + 1).ToString();
            marcador.SetAsLastSibling();
            Anim.Pop(marcador, 0.3f);
            StartCoroutine(PulsarDepois());
        }

        IEnumerator PulsarDepois()
        {
            yield return new WaitForSecondsRealtime(0.35f);
            if (marcador != null) Anim.Pulsar(marcador, 0.12f, 6f);
        }

        public void OnPointerDown(PointerEventData e)
        {
            if (acabou) return;
            var p = Norm(e);
            if (Vector2.Distance(p, tracos[traco].Ponto(ponto)) < Tolerancia * 1.8f)
            {
                desenhando = true;
                dedo = e.pointerId;
                fora = false;
                Avancar(p);
            }
        }

        public void OnDrag(PointerEventData e)
        {
            if (!desenhando || acabou || e.pointerId != dedo) return;
            var p = Norm(e);
            Avancar(p);
            if (!desenhando) return;
            // longe demais dos próximos pontos = desvio (conta uma vez por "escapada")
            float menor = float.MaxValue;
            for (int i = ponto; i < Mathf.Min(ponto + 4, tracos[traco].Pontos); i++)
                menor = Mathf.Min(menor, Vector2.Distance(p, tracos[traco].Ponto(i)));
            if (ponto > 0) menor = Mathf.Min(menor, Vector2.Distance(p, tracos[traco].Ponto(ponto - 1)));
            if (menor > Tolerancia * 2.6f)
            {
                if (!fora) aoDesviar?.Invoke();
                fora = true;
            }
            else if (menor < Tolerancia * 1.5f) fora = false;
        }

        public void OnPointerUp(PointerEventData e)
        {
            if (e.pointerId == dedo) desenhando = false;
        }

        void Avancar(Vector2 p)
        {
            var t = tracos[traco];
            // pode pular até 3 pontos à frente (dedo rápido)
            for (int i = Mathf.Min(ponto + 3, t.Pontos - 1); i >= ponto; i--)
            {
                if (Vector2.Distance(p, t.Ponto(i)) >= Tolerancia) continue;
                for (int k = ponto; k <= i; k++) Pintar(pontos[traco][k]);
                ponto = i + 1;
                if (ponto == 1) Anim.PararPulsar(marcador);
                break;
            }
            if (ponto < t.Pontos) return;

            // traço completo
            aoTerminarTraco?.Invoke(traco);
            traco++;
            ponto = 0;
            desenhando = false;
            if (traco >= tracos.Length)
            {
                acabou = true;
                marcador.gameObject.SetActive(false);
                aoTerminar?.Invoke();
            }
            else PosicionarMarcador();
        }

        void Pintar(Image img)
        {
            if (img.color == cor) return;
            img.color = cor;
            img.rectTransform.sizeDelta *= 1.45f;
            if (Calmo.MenosMovimento)
            {
                // calmo: a bolinha cresce devagar do tamanho que já tinha (sem sumir e "estourar" a cada ponto do dedo)
                img.transform.localScale = Vector3.one / 1.45f;
                Anim.Escala(img.transform, Vector3.one, 0.25f);
            }
            else Anim.Pop(img.transform, 0.18f);
        }
    }
}
