using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace JogoDasSilabas
{
    /// <summary>
    /// Modo 4 — Memória: pares de figura + palavra escrita (separada em sílabas).
    /// Ao virar, a Pipoca fala a palavra — a criança liga som, imagem e escrita.
    /// </summary>
    public class ModoMemoria : ModoBase
    {
        List<Palavra> palavras;
        int pares;
        int achados;
        int comparando; // comparações (com a comemoração) ainda em andamento
        bool travado;
        Carta primeira;

        protected override int Rodadas => 1;
        protected override string FalaInstrucao => "instr_memoria";

        class Carta
        {
            public RectTransform rt;
            public GameObject verso, frente;
            public Palavra palavra;
            public bool figura, aberta, feita;
        }

        protected override void MarcarProgresso(int feitas) => barra.Marcar(achados);

        protected override int CalcularEstrelas()
        {
            if (erros <= pares / 2) return 3;
            if (erros <= pares + 2) return 2;
            return 1;
        }

        /// <summary>Palavras com a letra do dia. Não registra no motor: o jogo mede memória, não leitura.</summary>
        protected override void Preparar()
        {
            palavras = Plano.Memoria(nivel <= 1 ? 4 : 6);
            pares = palavras.Count; // banco com menos palavras: senão a rodada nunca termina
        }

        protected override IEnumerator Rodada(int indice)
        {
            achados = 0;
            barra.Configurar(pares);
            var cartas = new List<Carta>();
            foreach (var p in palavras)
            {
                cartas.Add(new Carta { palavra = p, figura = true });
                cartas.Add(new Carta { palavra = p, figura = false });
            }
            Sorteio.Embaralhar(cartas);

            int colunas = 4;
            int linhas = cartas.Count / colunas;
            float tam = linhas >= 3 ? 230f : 270f;
            for (int i = 0; i < cartas.Count; i++)
            {
                int col = i % colunas, lin = i / colunas;
                var pos = new Vector2((col - (colunas - 1) / 2f) * (tam + 40f), ((linhas - 1) / 2f - lin) * (tam + 30f));
                MontarCarta(cartas[i], pos, tam, i);
            }
            // espera a comemoração do último par (senão a tela troca no meio da fala da Pipoca)
            yield return new WaitUntil(() => achados >= pares && comparando == 0);
            yield return new WaitForSecondsRealtime(0.4f);
        }

        void MontarCarta(Carta c, Vector2 pos, float tam, int ordem)
        {
            c.rt = UIKit.Novo("Carta", area);
            c.rt.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(tam, tam), pos);

            var verso = UIKit.Imagem(c.rt, "Verso", Formas.Arredondado, Cores.Roxo, true);
            verso.rectTransform.Esticar();
            var est = UIKit.Imagem(verso.transform, "Estrela", Formas.Estrela, new Color(1, 1, 1, 0.5f));
            est.rectTransform.Esticar(tam * 0.25f);
            est.raycastTarget = false;
            c.verso = verso.gameObject;

            var frente = UIKit.Imagem(c.rt, "Frente", Formas.Arredondado, Color.white, true);
            frente.rectTransform.Esticar();
            if (c.figura)
            {
                var img = UIKit.Imagem(frente.transform, "Figura", Banco.Imagem(c.palavra));
                img.rectTransform.Esticar(tam * 0.1f);
                img.raycastTarget = false;
                BrocheVazio.Cobrir(img, c.palavra.imagem);
            }
            else
            {
                // palavra escrita com as sílabas coloridas (ex.: <color>pi</color><color>po</color>…)
                var sb = new System.Text.StringBuilder();
                for (int i = 0; i < c.palavra.Quantas; i++)
                {
                    sb.Append("<color=#").Append(ColorUtility.ToHtmlStringRGB(Cores.Escurecer(Cores.DaSilaba(i), 0.85f))).Append('>')
                      .Append(c.palavra.silabas[i]).Append("</color>");
                    if (i < c.palavra.Quantas - 1) sb.Append("<color=#B8B0A6>-</color>");
                }
                var t = UIKit.Texto(frente.transform, sb.ToString(), tam * 0.26f, Cores.Contorno);
                t.rectTransform.Esticar(12);
                t.enableAutoSizing = true;
                t.fontSizeMin = 24;
                t.fontSizeMax = tam * 0.28f;
            }
            c.frente = frente.gameObject;
            c.frente.SetActive(false);

            var sombra = c.rt.gameObject.AddComponent<Image>();
            sombra.color = new Color(0, 0, 0, 0f); // área de toque
            var b = c.rt.gameObject.AddComponent<Botao>();
            b.somAoTocar = false;
            b.aoTocar = () => Tocar(c);
            Anim.Pop(c.rt, 0.35f, 0.05f * ordem);
        }

        void Tocar(Carta c)
        {
            if (travado || c.aberta || c.feita) return;
            StartCoroutine(Virar(c, true));
            if (primeira == null)
            {
                primeira = c;
                return;
            }
            var a = primeira;
            primeira = null;
            StartCoroutine(Comparar(a, c));
        }

        IEnumerator Virar(Carta c, bool abrir)
        {
            c.aberta = abrir;
            Som.I.Efeito("carta_virar");
            // calmo: a carta vira um pouco mais devagar (o OutBack já vira OutCubic sozinho no Anim)
            yield return Anim.Escala(c.rt, new Vector3(0f, 1.05f, 1f), global::JogoDasSilabas.Calmo.Dur(0.12f), Ease.InCubic);
            c.frente.SetActive(abrir);
            c.verso.SetActive(!abrir);
            yield return Anim.Escala(c.rt, Vector3.one, global::JogoDasSilabas.Calmo.Dur(0.16f), Ease.OutBack);
            if (abrir) Som.I.Perguntar(c.palavra.audio, c.palavra.texto); // o sinal e a palavra escrita vêm com o par achado
        }

        IEnumerator Comparar(Carta a, Carta b)
        {
            travado = true;
            comparando++;
            // calmo (sem pressa): mais tempo para olhar as duas cartas viradas (o número de pares é o mesmo)
            bool semPressa = global::JogoDasSilabas.Calmo.Ativo && global::JogoDasSilabas.Calmo.Cfg.semPressa;
            yield return new WaitForSecondsRealtime(semPressa ? 1.5f : 0.9f);
            if (a.palavra == b.palavra)
            {
                a.feita = b.feita = true;
                achados++;
                barra.Marcar(achados);
                Anim.Pulo(a.rt);
                Anim.Pulo(b.rt);
                a.frente.GetComponent<Image>().color = Color.Lerp(Color.white, Cores.Acerto, 0.25f);
                b.frente.GetComponent<Image>().color = Color.Lerp(Color.white, Cores.Acerto, 0.25f);
                travado = false;
                yield return Acertou(b.rt);
                // já virou outra carta: a fala do par anterior passaria por cima da nova
                if (primeira == null && comparando == 1) yield return Soletrar(a.palavra);
                comparando--;
            }
            else
            {
                erros++;
                Som.I.Efeito("erro", 0f);
                Pipoca.Pensar();
                yield return new WaitForSecondsRealtime(semPressa ? 1.0f : 0.5f); // calmo: as cartas não somem de repente
                StartCoroutine(Virar(a, false));
                yield return Virar(b, false);
                travado = false;
                comparando--;
            }
        }

        public override void RepetirAudio()
        {
            Pipoca.DizerSemEsperar(FalaInstrucao, Pipoca.Apontando);
        }
    }
}
