using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

namespace JogoDasSilabas
{
    /// <summary>
    /// "Meus sinais" (aba do Álbum, versões em Libras): dicionário das palavras das letras que a
    /// criança já abriu. Cada palavra junta as quatro formas dela: figura, sinal em Libras, palavra
    /// escrita e (para quem ouve) a voz. Para a criança surda é o caderno de vocabulário do português;
    /// para a ouvinte, o lugar de rever e treinar os sinais que viu o intérprete fazer.
    /// </summary>
    public partial class Jogo
    {
        const int SinaisPorPagina = 12;
        int paginaSinais;

        static List<Palavra> PalavrasDosSinais() =>
            Alfabeto.Letras.OrderBy(l => l.letra).Where(Dominio.Liberada)
                .SelectMany(l => l.Palavras()).Where(p => Banco.Imagem(p) != null)
                .GroupBy(p => p.id).Select(g => g.First()).ToList();

        void MeusSinais(RectTransform painel)
        {
            var palavras = PalavrasDosSinais();
            int paginas = Mathf.Max(1, Mathf.CeilToInt(palavras.Count / (float)SinaisPorPagina));
            paginaSinais = Mathf.Clamp(paginaSinais, 0, paginas - 1);

            // à esquerda: o sinal grande, a palavra escrita e os botões
            var detalhe = UIKit.Novo("Detalhe", painel);
            detalhe.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(520, 800), new Vector2(-520, 0));
            var sinal = PainelSinal.Criar(detalhe, "Sinal", 400);
            ((RectTransform)sinal.transform).Posicionar(new Vector2(0.5f, 1f), new Vector2(400, 400), new Vector2(0, -230));
            var palavra = UIKit.Texto(detalhe, "Toque numa figura!", 64, Cores.Contorno);
            palavra.rectTransform.Posicionar(new Vector2(0.5f, 1f), new Vector2(520, 100), new Vector2(0, -490));
            palavra.enableAutoSizing = true;
            palavra.fontSizeMin = 30;
            palavra.fontSizeMax = 72;
            palavra.characterSpacing = 4;
            Palavra atual = null;

            void Mostrar(Palavra p)
            {
                atual = p;
                var l = Alfabeto.Get(Alfabeto.Inicial(p));
                palavra.text = l != null ? AtividadeBase.Destacar(p.texto, l) : p.texto.ToUpperInvariant();
                Anim.Pulo(palavra.rectTransform, 0.5f);
                // o sinal grande aqui; a voz sem repetir o sinal no canto
                if (sinal.Tocar(Libras.IdPalavra(p)) <= 0f) sinal.Soletrar(p.texto);
                Som.I.Falar(p.audio, p.texto, false);
            }

            var rep = UIKit.Botao(detalhe, "Repetir", new Vector2(230, 96), Cores.Azul, () => { if (atual != null) Mostrar(atual); }, "Sinal", Pele.IcPlay);
            ((RectTransform)rep.transform).Posicionar(new Vector2(0.5f, 0f), new Vector2(230, 96), new Vector2(-125, 110));
            var sol = UIKit.Botao(detalhe, "Soletrar", new Vector2(230, 96), Cores.Verde, () => { if (atual != null) sinal.Soletrar(atual.texto); }, "Soletrar", Pele.IcMao);
            ((RectTransform)sol.transform).Posicionar(new Vector2(0.5f, 0f), new Vector2(230, 96), new Vector2(125, 110));

            // à direita: as figuras, 4 × 3 por página
            int ini = paginaSinais * SinaisPorPagina;
            var pagina = palavras.Skip(ini).Take(SinaisPorPagina).ToList();
            for (int i = 0; i < pagina.Count; i++)
            {
                var p = pagina[i];
                int linha = i / 4, col = i % 4;
                var card = Pele.Painel(painel, "Sinal_" + p.id, new Vector2(210, 225), false).rectTransform;
                card.Posicionar(new Vector2(0.5f, 0.5f), card.sizeDelta, new Vector2(200 + (col - 1.5f) * 230f, 265f - linha * 245f));
                var img = UIKit.Imagem(card, "Figura", Banco.Imagem(p));
                img.rectTransform.Posicionar(new Vector2(0.5f, 0.62f), new Vector2(150, 150));
                img.raycastTarget = false;
                var t = UIKit.Texto(card, p.texto.ToUpperInvariant(), 30, Cores.Contorno);
                t.rectTransform.Posicionar(new Vector2(0.5f, 0.12f), new Vector2(200, 50));
                t.enableAutoSizing = true;
                t.fontSizeMin = 16;
                t.fontSizeMax = 30;
                if (Libras.Tem(Libras.IdPalavra(p)))
                {
                    var ic = UIKit.Imagem(card, "TemSinal", Pele.IcMao, Color.white);
                    ic.rectTransform.Posicionar(new Vector2(1f, 1f), new Vector2(52, 52), new Vector2(-24, -24));
                    ic.raycastTarget = false;
                }
                card.gameObject.AddComponent<Toque>().acao = () =>
                {
                    Anim.Pulo(card, 0.6f);
                    Mostrar(p);
                };
                Anim.Pop(card, 0.25f, i * 0.03f);
            }

            if (paginas > 1)
            {
                var info = UIKit.Texto(painel, $"{paginaSinais + 1}/{paginas}", 40, Cores.Contorno);
                info.rectTransform.Posicionar(new Vector2(0.5f, 0f), new Vector2(200, 60), new Vector2(200, 50));
                if (paginaSinais > 0)
                {
                    var ant = UIKit.Botao(painel, "Anterior", new Vector2(110, 90), Cores.Azul, () => { paginaSinais--; MostrarAlbum(2); }, "<");
                    ((RectTransform)ant.transform).Posicionar(new Vector2(0.5f, 0f), new Vector2(110, 90), new Vector2(50, 50));
                }
                if (paginaSinais < paginas - 1)
                {
                    var prox = UIKit.Botao(painel, "Proxima", new Vector2(110, 90), Cores.Azul, () => { paginaSinais++; MostrarAlbum(2); }, ">");
                    ((RectTransform)prox.transform).Posicionar(new Vector2(0.5f, 0f), new Vector2(110, 90), new Vector2(350, 50));
                }
            }
            if (pagina.Count > 0) Mostrar(pagina[0]);
        }
    }
}
