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
    ///  ouvinte: figura), só com letras já vistas. Faltou palavra: a rodada vira uma das duas primeiras.
    /// As mãos parecidas só entram como opção errada quando a criança já vai bem (ver <see cref="Plano"/>).
    /// </summary>
    public class AtividadeMaos : AtividadeBase
    {
        public override Atividade Tipo => Atividade.Maos;
        protected override string FalaInstrucao => "instr_maos";
        protected override int Rodadas => rodadas.Count;
        const int Total = 4;

        // mãos que as crianças confundem no alfabeto manual (formas parecidas)
        static readonly string[] Parecidas = { "AES", "BC", "DFT", "GQ", "HKP", "IJY", "MN", "RUV", "OC", "LX" };

        readonly List<System.Func<IEnumerator>> rodadas = new List<System.Func<IEnumerator>>();
        Palavra atual;
        PainelSinal tela;

        protected override IEnumerator Instrucao()
        {
            yield return Pipoca.Dizer(FalaInstrucao, Pipoca.Apontando);
        }

        protected override void Preparar()
        {
            rodadas.Add(MaoParaLetra);
            rodadas.Add(LetraParaMao);
            foreach (var r in Plano.MaosSoletram(p => Libras.Letras(p.texto).All(TemMao))) rodadas.Add(() => PalavraSoletrada(r));
            // faltou palavra só com letras já vistas: volta para mão → letra e letra → mão
            while (rodadas.Count < Total) rodadas.Add(rodadas[rodadas.Count - 2]);
        }

        static bool TemMao(char c) => Libras.Mao(c) != null;

        /// <summary>A letra da casa e as erradas desta rodada, misturadas.</summary>
        List<char> Opcoes()
        {
            var parecidas = string.Concat(Parecidas.Where(g => g.IndexOf(letra.C) >= 0));
            var res = Plano.MaosErradas(parecidas, TemMao).Select(x => x[0]).ToList();
            res.Add(letra.C);
            Sorteio.Embaralhar(res);
            return res;
        }

        protected override IEnumerator Rodada(int indice)
        {
            // a comemoração deixa no canto a letra da casa, que é também a resposta desta rodada
            if (indice > 0 && !Libras.Surdo) Interprete.I?.Parar();
            yield return rodadas[indice]();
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

            var letras = Opcoes();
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
                        Responder("mao:" + letra.letra, true, letras.Count);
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

            var letras = Opcoes();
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
                        Responder("mao:" + letra.letra, true, letras.Count);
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
        IEnumerator PalavraSoletrada(RodadaPlano r)
        {
            var p = atual = r.palavra;
            bool escrita = Libras.Surdo;
            tela = PainelSinal.Criar(area, "Soletrar", 340);
            ((RectTransform)tela.transform).Posicionar(new Vector2(0.5f, 0.74f), new Vector2(340, 340));
            tela.Velocidade = 0.8f;
            tela.gameObject.AddComponent<Toque>().acao = Soletrar;
            var alvo = tela.gameObject.AddComponent<Image>();
            alvo.color = new Color(1, 1, 1, 0);

            var opcoes = new List<Palavra>(r.palavrasErradas) { p };
            Sorteio.Embaralhar(opcoes);
            float tam = opcoes.Count >= 4 ? 250 : 290;
            var larguras = escrita ? LargurasCartas(opcoes, 40) : opcoes.Select(_ => tam).ToList();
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
                        Responder("mao:" + letra.letra, true, opcoes.Count);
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
                    MargemDaCarta(t);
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
                RotuloPalavra(rt, atual.texto, letra, 54, new Vector2(0, -54));
            }
            // depois de soletrar, o sinal da palavra (quando existe): datilologia → sinal → palavra escrita
            float d = tela != null && Libras.Tem(Libras.IdPalavra(atual)) ? tela.Tocar(Libras.IdPalavra(atual)) : 0f;
            float v = Som.I.Falar(atual.audio, atual.texto, false);
            yield return new WaitForSecondsRealtime(Mathf.Max(d, v) + 0.2f);
            yield return Acertou(rt);
        }

        public override void RepetirAudio()
        {
            if (tela != null && atual != null)
            {
                Soletrar();
                return;
            }
            if (Anim.Ocupado(this, "comemorar")) return;
            // repete a pergunta (a mão da letra no canto seria a resposta), sem balão: ele cobriria as opções
            var f = Banco.Fala(FalaInstrucao);
            if (f == null) return;
            Pipoca.Calar();
            StartCoroutine(Pipoca.DizerAudio(f.audio, f.texto, Pipoca.Apontando, false));
        }
    }
}
