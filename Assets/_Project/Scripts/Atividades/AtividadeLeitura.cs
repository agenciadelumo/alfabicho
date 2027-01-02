using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

namespace JogoDasSilabas
{
    /// <summary>
    /// 6. Leitura mágica (decodificação), em dois jeitos. O Plano decide qual em cada rodada:
    ///  • Ouve e acha: a Pipoca fala a palavra (criança surda: o sinal grande) e a criança toca na palavra ESCRITA.
    ///  • Lê sozinha: só quando as letras já estão firmes. Lê a palavra e escolhe a figura.
    /// Pedir para ouvir antes de responder transforma a leitura sozinha em leitura com ajuda: não é erro.
    /// </summary>
    public class AtividadeLeitura : AtividadeBase
    {
        public override Atividade Tipo => Atividade.Leitura;
        protected override string FalaInstrucao => rodada.ajuda == Ajuda.Nenhuma ? "instr_leitura"
            : Libras.Surdo ? "instr_sinal_surdo" : "instr_leitura_ouvir";
        protected override int Rodadas => rodadas?.Count ?? 4;
        List<RodadaPlano> rodadas;
        RodadaPlano rodada;
        Palavra atual;
        string dita;            // última fala de formato: só fala de novo quando o formato muda
        bool resolvido = true;  // true também enquanto não há pergunta na tela
        bool comAjuda, dicaDita;
        int opcoes;
        RectTransform cartaCerta;
        PainelSinal sinal;      // só no "ouve e acha" da criança surda
        Coroutine pedacinhos;   // sílaba por sílaba: para ao responder, senão corta a palavra e a comemoração

        /// <summary>A instrução muda com o jeito da rodada: quem fala é a própria Rodada.</summary>
        protected override IEnumerator Instrucao() { yield break; }

        protected override void Preparar() => rodadas = Plano.Leitura();

        protected override IEnumerator Rodada(int indice)
        {
            rodada = rodadas[indice];
            atual = rodada.palavra;
            if (FalaInstrucao != dita)
            {
                dita = FalaInstrucao;
                yield return Pipoca.Dizer(dita, Pipoca.Apontando);
            }

            comAjuda = rodada.ajuda != Ajuda.Nenhuma;
            dicaDita = false;
            sinal = null;
            var ps = new List<Palavra>(rodada.palavrasErradas) { atual };
            Sorteio.Embaralhar(ps);
            opcoes = ps.Count;
            resolvido = false;
            if (comAjuda)
            {
                OuveEAcha(ps);
                yield return new WaitForSecondsRealtime(0.3f);
                if (!resolvido && errosNaRodada == 0) Ouvir(); // respondeu antes de ouvir: não corta a fala da resposta
            }
            else LeSozinha(ps);
            while (!resolvido) yield return null;
            while (Anim.Ocupado(this, "comemorar")) yield return null;
        }

        /// <summary>A palavra escrita na placa; a criança lê e toca na figura.</summary>
        void LeSozinha(List<Palavra> ps)
        {
            // a palavra, com cada sílaba de uma cor (andaime visual)
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < atual.Quantas; i++)
                sb.Append($"<color=#{ColorUtility.ToHtmlStringRGB(Cores.DaSilaba(i))}>{atual.silabas[i].ToUpperInvariant()}</color>");
            var placa = Pele.Painel(area, "Placa", new Vector2(Mathf.Max(520, 120 + atual.texto.Length * 105), 220), false);
            placa.rectTransform.Posicionar(new Vector2(0.5f, 0.8f), placa.rectTransform.sizeDelta);
            var txt = UIKit.Texto(placa.transform, sb.ToString(), 130, Color.white, TextAlignmentOptions.Center, 0.18f);
            txt.characterSpacing = 6;
            Anim.Pop(placa.transform, 0.4f);
            placa.gameObject.AddComponent<Toque>().acao = RepetirAudio;

            float tam = ps.Count >= 4 ? 290 : 330;
            var xs = PosicoesEmLinha(ps.Select(_ => tam).ToList(), 60);
            for (int i = 0; i < ps.Count; i++)
            {
                var p = ps[i];
                var toque = FiguraTocavel(p, area, new Vector2(xs[i], -170), tam, rt => Escolher(p, rt));
                if (p == atual) cartaCerta = (RectTransform)toque.transform;
                Anim.Pop(toque.transform, 0.35f, 0.3f + i * 0.08f);
            }
        }

        /// <summary>A Pipoca fala (ou o avatar sinaliza) e a criança acha a palavra escrita.</summary>
        void OuveEAcha(List<Palavra> ps)
        {
            var alto = new Vector2(0.5f, 0.74f);
            if (Libras.Surdo)
            {
                sinal = PainelSinal.Criar(area, "Sinal", 360);
                ((RectTransform)sinal.transform).Posicionar(alto, new Vector2(360, 360), new Vector2(-200, 0));
                sinal.gameObject.AddComponent<Toque>().acao = RepetirAudio;
                var alvoToque = sinal.gameObject.AddComponent<UnityEngine.UI.Image>();
                alvoToque.color = new Color(1, 1, 1, 0);
                Anim.Pop(sinal.transform, 0.4f);
                // a figura vai junto: 11 palavras não têm sinal no dicionário e são soletradas
                var fig = Figura(atual, area, alto, 300, new Vector2(200, 0));
                fig.gameObject.AddComponent<Toque>().acao = RepetirAudio;
                Anim.Pop(fig.transform, 0.4f);
            }
            else
            {
                // sem figura: ela entregaria o assunto antes de a criança procurar a palavra escrita
                var ouvir = UIKit.Botao(area, "OuvirPalavra", new Vector2(240, 240), Cores.Azul, RepetirAudio, null, Pele.IcSom, Formas.Circulo);
                ouvir.somAoTocar = false;
                ((RectTransform)ouvir.transform).Posicionar(alto, new Vector2(240, 240));
                Anim.Pop(ouvir.transform, 0.4f);
            }

            const float espaco = 40f;
            var larguras = LargurasCartas(ps, espaco);
            var xs = PosicoesEmLinha(larguras, espaco);
            for (int i = 0; i < ps.Count; i++)
            {
                var p = ps[i];
                var carta = CartaPalavra(p, new Vector2(xs[i], -250), larguras[i], rt => Escolher(p, rt));
                if (p == atual) cartaCerta = carta;
                Anim.Pop(carta, 0.35f, 0.3f + i * 0.08f);
            }
        }

        void Escolher(Palavra p, RectTransform rt)
        {
            if (resolvido) return;
            PararPedacinhos();
            bool certo = p == atual, dePrimeira = !JaRespondeu;
            if (rodada.conta)
                Responder(comAjuda ? "ouvida:" + atual.id : Dominio.PalavraId(atual), certo, opcoes, certo ? null : p.id, "", Motor.Palavra);
            if (!certo)
            {
                if (Errou(rt)) Dica();
                return;
            }
            resolvido = true;
            if (rodada.conta && dePrimeira) Dominio.Leu(atual, !comAjuda);
            Anim.Rodar(this, "comemorar", Comemorar(rt));
        }

        IEnumerator Comemorar(RectTransform rt)
        {
            Anim.PararPulsar(rt);
            if (rodada.ajuda == Ajuda.Nenhuma) yield return Som.I.FalarEEsperar(atual.audio, atual.texto);
            else
            {
                // a figura aparece em cima da palavra: o que ela ouviu (ou viu em Libras) = palavra escrita = coisa
                var fig = Figura(atual, rt, new Vector2(0.5f, 1f), 200, new Vector2(0, 120));
                Anim.Pop(fig.transform, 0.4f);
                float d = Ouvir();
                // criança surda: a voz (para a família) vai junto, sem repetir o sinal no canto; espera a mão terminar
                if (sinal != null) d = Mathf.Max(d, Som.I.Falar(atual.audio, atual.texto, false));
                yield return new WaitForSecondsRealtime(d + 0.2f);
            }
            yield return Acertou(rt);
        }

        /// <summary>A Pipoca fala a palavra; a criança surda vê o sinal grande. Devolve quanto tempo leva.</summary>
        float Ouvir()
        {
            // antes de responder, só a voz: a legenda do intérprete escreveria a palavra que ela tem de achar
            if (sinal == null)
            {
                if (!resolvido) Interprete.I?.Parar(); // nem a palavra da rodada anterior, que pode ser uma das erradas de agora
                return Som.I.Falar(atual.audio, atual.texto, resolvido);
            }
            float d = sinal.Tocar(Libras.IdPalavra(atual));
            return d > 0f ? d : sinal.Soletrar(atual.texto);
        }

        /// <summary>Hora da dica: a certa se destaca e a palavra vai pedacinho por pedacinho.</summary>
        void Dica()
        {
            Anim.Pulsar(cartaCerta, 0.06f, 5f);
            // a frase da dica é dita uma vez por rodada (no jeito de antes da regra, a dica vai direto aos pedacinhos)
            bool frase = !dicaDita && !Plano.Regra.Livre;
            dicaDita = true;
            pedacinhos = StartCoroutine(Pedacinhos(frase));
        }

        IEnumerator Pedacinhos(bool frase)
        {
            if (frase)
            {
                // sem balão (nem o do erro, que acabou de abrir): ele cobriria a primeira palavra escrita
                Pipoca.Calar();
                var f = Banco.Fala("dica");
                if (f != null) yield return Pipoca.DizerAudio(f.audio, f.texto, Pipoca.Pensando, false);
            }
            if (sinal != null)
            {
                sinal.Soletrar(atual.texto); // "letra por letra", com as mãos, no painel grande
                yield break;
            }
            // os passos andam aqui dentro, e não numa corrotina à parte: parar esta para a fala toda
            var passos = Som.I.FalarSilabas(atual);
            while (passos.MoveNext()) yield return passos.Current;
        }

        void PararPedacinhos()
        {
            if (pedacinhos == null) return;
            StopCoroutine(pedacinhos);
            pedacinhos = null;
            Pipoca.Calar(); // parou no meio da frase da dica: o balão não pode ficar para trás
        }

        /// <summary>Botão Ouvir, placa, alto-falante ou painel do sinal.</summary>
        public override void RepetirAudio()
        {
            if (resolvido) return;
            PararPedacinhos();
            if (rodada.ajuda != Ajuda.Nenhuma)
            {
                Ouvir();
                return;
            }
            // ouviu antes de responder: a rodada vale como leitura com ajuda (não é erro)
            if (!JaRespondeu) comAjuda = true;
            pedacinhos = StartCoroutine(Pedacinhos(false));
        }
    }
}
