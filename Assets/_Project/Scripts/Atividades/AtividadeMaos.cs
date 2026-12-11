using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace JogoDasSilabas
{
    /// <summary>
    /// 9. Mãos que falam (só nas versões em Libras): o alfabeto manual (datilologia), a ponte entre
    /// a Libras e o português escrito.
    ///  Rodada 1: a mão aparece → qual é a letra?
    ///  Rodada 2: a letra aparece → qual é a mão?
    ///  Rodadas 3 e 4: as mãos soletram uma palavra da letra → qual é? (surdo: palavra escrita;
    ///  ouvinte: figura). Os distratores têm letras com mãos parecidas quando possível.
    /// </summary>
    public class AtividadeMaos : AtividadeBase
    {
        public override Atividade Tipo => Atividade.Maos;
        protected override string FalaInstrucao => "instr_maos";
        protected override int Rodadas => 4;

        // mãos que as crianças confundem no alfabeto manual (formas parecidas)
        static readonly string[] Parecidas = { "AES", "BC", "DFT", "GQ", "HKP", "IJY", "MN", "RUV", "OC", "LX" };

        List<Palavra> palavras;
        Palavra atual;
        PainelSinal tela;

        protected override IEnumerator Instrucao()
        {
            yield return Pipoca.Dizer(FalaInstrucao, Pipoca.Apontando);
        }

        protected override void Preparar()
        {
            var pool = letra.Palavras().Where(p => p.texto.Length <= 7 && Banco.Imagem(p) != null && Libras.Letras(p.texto).All(c => Libras.Mao(c) != null)).ToList();
            palavras = Sorteio.Alguns(pool, Mathf.Min(2, pool.Count));
        }

        List<char> Distratoras(int quantas)
        {
            var res = new List<char>();
            foreach (var g in Parecidas.Where(g => g.IndexOf(letra.C) >= 0))
                foreach (var c in g)
                    if (c != letra.C && !res.Contains(c) && Libras.Mao(c) != null) res.Add(c);
            Sorteio.Embaralhar(res);
            foreach (var l in Dominio.Distratoras(letra, 8))
                if (l.C != letra.C && !res.Contains(l.C) && Libras.Mao(l.C) != null) res.Add(l.C);
            return res.Take(quantas).ToList();
        }

        protected override IEnumerator Rodada(int indice)
        {
            int tipo = indice < 2 || palavras.Count == 0 ? indice % 2 : 2;
            if (tipo == 0) yield return MaoParaLetra();
            else if (tipo == 1) yield return LetraParaMao();
            else yield return PalavraSoletrada(palavras[(indice - 2) % palavras.Count]);
        }

        // ---------------- mão → letra ----------------
        IEnumerator MaoParaLetra()
        {
            var mao = UIKit.Imagem(area, "Mao", Libras.Mao(letra.C), Color.white);
            mao.rectTransform.Posicionar(new Vector2(0.5f, 0.72f), new Vector2(330, 330));
            var cartao = UIKit.Imagem(area, "CartaoMao", Formas.Arredondado, Cores.Creme, true);
            cartao.rectTransform.Posicionar(new Vector2(0.5f, 0.72f), new Vector2(380, 380));
            cartao.transform.SetSiblingIndex(mao.transform.GetSiblingIndex());
            Anim.Pop(mao.transform, 0.4f);
            bool certo = false;

            // H, J, K, X, Z e Ç se fazem com movimento: a foto parada não basta, então o vídeo do sinal
            // fica repetindo no lugar dela (auditoria dos sinais, Docs/auditoria_libras.md)
            if (ComMovimento.IndexOf(letra.C) >= 0 && Libras.Tem(Libras.IdLetra(letra.C)))
            {
                var sinal = PainelSinal.Criar(area, "SinalLetra", 330);
                ((RectTransform)sinal.transform).Posicionar(new Vector2(0.5f, 0.72f), new Vector2(330, 330));
                sinal.Velocidade = 0.8f;
                mao.enabled = false;
                StartCoroutine(RepetirSinal(sinal, Libras.IdLetra(letra.C), () => certo));
            }

            var letras = Distratoras(Dominio.Opcoes - 1);
            letras.Add(letra.C);
            Sorteio.Embaralhar(letras);
            var xs = PosicoesEmLinha(letras.Select(_ => 200f).ToList(), 60);
            RectTransform certa = null;
            for (int i = 0; i < letras.Count; i++)
            {
                char c = letras[i];
                var l = Alfabeto.Get(c);
                var tile = Tile(area, c.ToString(), l != null ? l.ordem : i, 200);
                tile.Posicionar(new Vector2(0.5f, 0.5f), tile.sizeDelta, new Vector2(xs[i], -230));
                if (c == letra.C) certa = tile;
                tile.gameObject.AddComponent<Toque>().acao = () =>
                {
                    if (certo) return;
                    if (c == letra.C)
                    {
                        certo = true;
                        Responder("mao:" + letra.letra, errosNaRodada == 0, letras.Count);
                        Anim.Rodar(this, "comemorar", Comemorar(tile, letra.audioNome, letra.letra));
                    }
                    else
                    {
                        Responder("mao:" + letra.letra, false, letras.Count, c.ToString());
                        if (Errou(tile)) Anim.Pulsar(certa, 0.06f, 5f);
                    }
                };
                Anim.Pop(tile, 0.35f, 0.3f + i * 0.08f);
            }
            while (!certo) yield return null;
            while (Anim.Ocupado(this, "comemorar")) yield return null;
        }

        const string ComMovimento = "HJKXZÇ";

        IEnumerator RepetirSinal(PainelSinal sinal, string id, System.Func<bool> fim)
        {
            while (sinal != null && !fim())
            {
                float d = sinal.Tocar(id);
                float t = 0f;
                while (t < d + 0.8f && sinal != null && !fim()) { t += Time.deltaTime; yield return null; }
            }
        }

        // ---------------- letra → mão ----------------
        IEnumerator LetraParaMao()
        {
            var tileAlvo = Tile(area, letra.letra + letra.minuscula, letra.ordem, 220);
            tileAlvo.Posicionar(new Vector2(0.5f, 0.76f), tileAlvo.sizeDelta);
            Anim.Pop(tileAlvo, 0.4f);

            var letras = Distratoras(Dominio.Opcoes - 1);
            letras.Add(letra.C);
            Sorteio.Embaralhar(letras);
            float tam = letras.Count >= 4 ? 260 : 300;
            var xs = PosicoesEmLinha(letras.Select(_ => tam).ToList(), 50);
            bool certo = false;
            RectTransform certa = null;
            for (int i = 0; i < letras.Count; i++)
            {
                char c = letras[i];
                var cartao = UIKit.Imagem(area, "Mao_" + c, Formas.Arredondado, Color.white, true);
                cartao.rectTransform.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(tam, tam), new Vector2(xs[i], -170));
                var sombra = cartao.gameObject.AddComponent<Shadow>();
                sombra.effectColor = new Color(0, 0, 0, 0.18f);
                sombra.effectDistance = new Vector2(0, -8);
                var img = UIKit.Imagem(cartao.transform, "Imagem", Libras.Mao(c), Color.white);
                img.rectTransform.Esticar(tam * 0.08f);
                img.raycastTarget = false;
                var rt = cartao.rectTransform;
                if (c == letra.C) certa = rt;
                cartao.gameObject.AddComponent<Toque>().acao = () =>
                {
                    if (certo) return;
                    if (c == letra.C)
                    {
                        certo = true;
                        Responder("mao:" + letra.letra, errosNaRodada == 0, letras.Count);
                        Anim.Rodar(this, "comemorar", Comemorar(rt, letra.audioNome, letra.letra));
                    }
                    else
                    {
                        Responder("mao:" + letra.letra, false, letras.Count, c.ToString());
                        // mostra que letra era aquela mão (aprende com o erro)
                        var qual = UIKit.Texto(rt, c.ToString(), 64, Cores.Contorno);
                        qual.rectTransform.Posicionar(new Vector2(0.5f, 0f), new Vector2(200, 80), new Vector2(0, -44));
                        if (Errou(rt)) Anim.Pulsar(certa, 0.06f, 5f);
                    }
                };
                Anim.Pop(rt, 0.35f, 0.3f + i * 0.08f);
            }
            while (!certo) yield return null;
            while (Anim.Ocupado(this, "comemorar")) yield return null;
        }

        // ---------------- palavra soletrada → palavra/figura ----------------
        IEnumerator PalavraSoletrada(Palavra p)
        {
            atual = p;
            bool escrita = Libras.Surdo;
            tela = PainelSinal.Criar(area, "Soletrar", 340);
            ((RectTransform)tela.transform).Posicionar(new Vector2(0.5f, 0.74f), new Vector2(340, 340));
            tela.Velocidade = 0.8f;
            tela.gameObject.AddComponent<Toque>().acao = Soletrar;
            var alvo = tela.gameObject.AddComponent<Image>();
            alvo.color = new Color(1, 1, 1, 0);

            var candidatas = Banco.Palavras.Where(o => o != p && Banco.Imagem(o) != null && o.imagem != p.imagem && o.texto != p.texto)
                .OrderByDescending(o => (Alfabeto.Inicial(o) == Alfabeto.Inicial(p) ? 3 : 0)
                                        + (Mathf.Abs(o.texto.Length - p.texto.Length) <= 1 ? 1 : 0)
                                        + Random.Range(0f, 2.5f))
                .Take(Dominio.Opcoes - 1).ToList();
            var opcoes = new List<Palavra>(candidatas) { p };
            Sorteio.Embaralhar(opcoes);
            float tam = opcoes.Count >= 4 ? 250 : 290;
            var larguras = opcoes.Select(o => escrita ? Mathf.Max(260f, 90f + o.texto.Length * 46f) : tam).ToList();
            var xs = PosicoesEmLinha(larguras, escrita ? 40 : 56);
            bool certo = false;
            RectTransform certa = null;
            for (int i = 0; i < opcoes.Count; i++)
            {
                var o = opcoes[i];
                RectTransform carta;
                System.Action<RectTransform> tocar = rt =>
                {
                    if (certo) return;
                    if (o == p)
                    {
                        certo = true;
                        Responder("mao:" + letra.letra, errosNaRodada == 0, opcoes.Count);
                        Anim.Rodar(this, "comemorar", ComemorarPalavra(rt, escrita));
                    }
                    else
                    {
                        Responder("mao:" + letra.letra, false, opcoes.Count, o.id);
                        if (Errou(rt))
                        {
                            Anim.Pulsar(certa, 0.06f, 5f);
                            Soletrar();
                        }
                    }
                };
                if (escrita)
                {
                    var placa = Pele.Painel(area, "Palavra_" + o.id, new Vector2(larguras[i], 150), false);
                    carta = placa.rectTransform;
                    carta.Posicionar(new Vector2(0.5f, 0.5f), carta.sizeDelta, new Vector2(xs[i], -250));
                    var t = UIKit.Texto(carta, o.texto.ToUpperInvariant(), 72, Color.white, TextAlignmentOptions.Center, 0.18f);
                    t.enableAutoSizing = true;
                    t.fontSizeMin = 36;
                    t.fontSizeMax = 72;
                    var c = carta;
                    placa.gameObject.AddComponent<Toque>().acao = () => tocar(c);
                }
                else carta = (RectTransform)FiguraTocavel(o, area, new Vector2(xs[i], -200), tam, tocar).transform;
                if (o == p) certa = carta;
                Anim.Pop(carta, 0.35f, 0.3f + i * 0.08f);
            }
            yield return new WaitForSecondsRealtime(0.3f);
            Soletrar();
            while (!certo) yield return null;
            while (Anim.Ocupado(this, "comemorar")) yield return null;
        }

        void Soletrar()
        {
            if (tela != null && atual != null) tela.Soletrar(atual.texto);
        }

        IEnumerator Comemorar(RectTransform rt, string audio, string texto)
        {
            Anim.PararPulsar(rt);
            yield return Acertou(rt);
            yield return Som.I.FalarEEsperar(audio, texto);
        }

        IEnumerator ComemorarPalavra(RectTransform rt, bool escrita)
        {
            Anim.PararPulsar(rt);
            if (escrita)
            {
                var fig = Figura(atual, rt, new Vector2(0.5f, 1f), 200, new Vector2(0, 120));
                Anim.Pop(fig.transform, 0.4f);
            }
            else
            {
                var rotulo = UIKit.Texto(rt, Destacar(atual.texto, letra), 56, Cores.Contorno);
                rotulo.rectTransform.Posicionar(new Vector2(0.5f, 0f), new Vector2(420, 80), new Vector2(0, -50));
            }
            // depois de soletrar, o sinal da palavra (quando existe): datilologia → sinal → palavra escrita
            float d = tela != null && Libras.Tem(Libras.IdPalavra(atual)) ? tela.Tocar(Libras.IdPalavra(atual)) : 0f;
            float v = Som.I.Falar(atual.audio, atual.texto, false);
            yield return new WaitForSecondsRealtime(Mathf.Max(d, v) + 0.2f);
            yield return Acertou(rt);
        }

        public override void RepetirAudio()
        {
            if (tela != null && atual != null) Soletrar();
            else Interprete.I?.Soletrar(letra.letra);
        }
    }
}
