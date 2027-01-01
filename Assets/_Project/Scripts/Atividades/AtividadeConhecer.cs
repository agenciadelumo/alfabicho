using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

namespace JogoDasSilabas
{
    /// <summary>
    /// 1. Conhecer: o bichinho se apresenta, mostra a letra maiúscula e a minúscula e faz o som.
    /// A criança toca nas letras e em 3 figuras que começam com ela. Não tem erro: é descoberta.
    /// </summary>
    public class AtividadeConhecer : AtividadeBase
    {
        public override Atividade Tipo => Atividade.Conhecer;
        protected override string FalaInstrucao => "instr_conhecer";
        protected override int Rodadas => 3;
        int etapa;
        List<Palavra> figuras;

        protected override IEnumerator Instrucao()
        {
            yield break; // quem fala primeiro é o bichinho
        }

        protected override void Preparar()
        {
            var ps = letra.Palavras();
            var semBicho = ps.Where(p => p.id != letra.animal).ToList();
            figuras = Sorteio.Alguns(semBicho.Count >= 3 ? semBicho : ps, 3);
        }

        protected override int CalcularEstrelas() => 3;

        protected override IEnumerator Rodada(int indice)
        {
            etapa = indice;
            if (indice == 0) yield return Apresentar();
            else if (indice == 1) yield return TocarLetras();
            else yield return TocarFiguras();
        }

        IEnumerator Apresentar()
        {
            var bicho = Bicho(area, letra, new Vector2(0.5f, 0.55f), 560);
            Anim.Pop(bicho.transform, 0.5f);
            var fala = UIKit.Texto(area, letra.apresentacao, 52, Color.white, TextAlignmentOptions.Center, 0.2f);
            fala.rectTransform.Posicionar(new Vector2(0.5f, 0.08f), new Vector2(1300, 140));
            yield return new WaitForSecondsRealtime(0.5f);
            // quem apresenta é a Pipoca (os bichos não falam); a legenda já está na tela, sem balão
            bicho.falando = true;
            if (!global::JogoDasSilabas.Calmo.MenosMovimento) Anim.Pulo((RectTransform)bicho.transform, 0.4f);
            yield return Pipoca.DizerAudio(letra.audioApresentacao, letra.apresentacao, Pipoca.FalandoPose, false);
            bicho.falando = false;
            yield return Pipoca.Dizer(FalaInstrucao, Pipoca.Apontando);
        }

        IEnumerator TocarLetras()
        {
            var bicho = Bicho(area, letra, new Vector2(0.5f, 0.5f), 300);
            bicho.falando = false;
            var tocadas = new HashSet<int>();
            var tiles = new List<RectTransform>();
            string[] textos = { letra.letra, letra.minuscula };
            for (int i = 0; i < 2; i++)
            {
                int idx = i;
                var t = Tile(area, textos[i], letra.ordem, 320);
                t.Posicionar(new Vector2(0.5f, 0.5f), t.sizeDelta, new Vector2(i == 0 ? -420 : 420, 20));
                Anim.Pop(t, 0.4f, 0.15f * i);
                var toque = t.gameObject.AddComponent<Toque>();
                toque.acao = () =>
                {
                    tocadas.Add(idx);
                    Anim.PararPulsar(t);
                    Anim.Pulo(t, 0.8f);
                    if (!global::JogoDasSilabas.Calmo.ComemoracaoSimples) Efeitos.Brilho(t, 6); // calmo: sem estrelinhas voando
                    bicho.falando = true;
                    Som.I.FalarSomDaLetra(letra);
                };
                tiles.Add(t);
            }
            // versões em Libras: a mão da letra no alfabeto manual, embaixo do bichinho
            var mao = Libras.Ativo ? Libras.Mao(letra.C) : null;
            if (mao != null)
            {
                var cartao = UIKit.Imagem(area, "Mao", Formas.Arredondado, Cores.Creme, true);
                cartao.rectTransform.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(230, 230), new Vector2(0, -290));
                var img = UIKit.Imagem(cartao.transform, "Imagem", mao, Color.white);
                img.rectTransform.Esticar(18);
                img.raycastTarget = false;
                Anim.Pop(cartao.transform, 0.4f, 0.3f);
                cartao.gameObject.AddComponent<Toque>().acao = () =>
                {
                    Anim.Pulo(cartao.rectTransform, 0.8f);
                    Som.I.Falar(letra.audioNome, letra.letra); // o intérprete faz a letra com a mão
                };
            }
            float espera = 0f, limite = EsperaDica(6f);
            while (tocadas.Count < 2)
            {
                espera += Time.unscaledDeltaTime;
                if (espera > limite)
                {
                    espera = 0f;
                    for (int i = 0; i < 2; i++) if (!tocadas.Contains(i)) Anim.Pulsar(tiles[i]);
                    Pipoca.Apontar();
                }
                yield return null;
            }
            while (Som.I.Falando) yield return null;
            bicho.falando = false;
            Som.I.Efeito("acerto", 0f);
            yield return new WaitForSecondsRealtime(0.4f);
        }

        IEnumerator TocarFiguras()
        {
            var tocadas = new HashSet<Palavra>();
            var pos = PosicoesEmLinha(figuras.Select(_ => 360f).ToList(), figuras.Count < 3 ? 120 : 70); // W/Y/K/H/Z têm menos de 3 figuras: centraliza e abre espaço para os nomes compridos do H
            var cartas = new List<RectTransform>();
            for (int i = 0; i < figuras.Count; i++)
            {
                var p = figuras[i];
                var carta = FiguraTocavel(p, area, new Vector2(pos[i], 60), 360, rt =>
                {
                    tocadas.Add(p);
                    Anim.PararPulsar(rt);
                    Anim.Pulo(rt, 0.6f);
                    Som.I.Falar(p.audio, p.texto);
                });
                var rt0 = (RectTransform)carta.transform;
                Anim.Pop(rt0, 0.4f, i * 0.12f);
                RotuloPalavra(rt0, p.texto, letra, 58, new Vector2(0, -62));
                cartas.Add(rt0);
            }
            float espera = 0f, limite = EsperaDica(7f);
            while (tocadas.Count < figuras.Count)
            {
                espera += Time.unscaledDeltaTime;
                if (espera > limite)
                {
                    espera = 0f;
                    for (int i = 0; i < figuras.Count; i++) if (!tocadas.Contains(figuras[i])) { Anim.Pulsar(cartas[i]); break; }
                }
                yield return null;
            }
            while (Som.I.Falando) yield return null;
            yield return Acertou();
        }

        /// <summary>Calmo (sem pressa): a dica visual (pulsar e a Pipoca apontar) só vem depois de 10 s sem toque.</summary>
        static float EsperaDica(float normal) =>
            global::JogoDasSilabas.Calmo.Ativo && global::JogoDasSilabas.Calmo.Cfg.semPressa ? 10f : normal;

        public override void RepetirAudio()
        {
            if (etapa == 0) Som.I.Falar(letra.audioApresentacao, letra.apresentacao);
            else if (etapa == 1) Som.I.FalarSomDaLetra(letra);
            else StartCoroutine(Pipoca.Dizer(FalaInstrucao));
        }
    }
}
