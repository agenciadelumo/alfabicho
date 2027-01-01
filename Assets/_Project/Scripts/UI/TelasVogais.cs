using System;
using UnityEngine;
using TMPro;

namespace JogoDasSilabas
{
    /// <summary>
    /// A abertura "As cinco vogais", antes da primeira letra que a criança visita ou da primeira Missão.
    /// A letra A é só uma das vogais: quem conhece as cinco já pode ler BOLA, GATO e MALA nas primeiras casas.
    /// </summary>
    public partial class Jogo
    {
        /// <summary>Se falta a abertura, mostra e devolve true. Ao terminar (ou pular), chama seguir.</summary>
        bool VogaisAntes(Letra depois, Action seguir)
        {
            var c = Perfis.Atual;
            if (!Dominio.PrecisaVogais(c)) return false;
            // Modo Calmo: nada começa sozinho. Primeiro o cartão "Agora → Depois"
            if (Calmo.AgendaVisual) MostrarAgendaVogais(depois, seguir);
            else IniciarVogais(seguir);
            return true;
        }

        void FimDasVogais(bool viu, Action seguir)
        {
            Perfis.Atual.vogais = viu ? 1 : 2; // pulou: não volta sozinha; o adulto marca em "Já conhece"
            Perfis.Salvar();
            if (!trocando) seguir(); // tocou em Voltar no mesmo instante: já está indo para a Vila
        }

        void MostrarAgendaVogais(Letra depois, Action seguir)
        {
            Cenario.I?.Definir("Cenarios/praca", 0.35f);
            TrocarTela(tela =>
            {
                PosicionarPipoca(new Vector2(0.07f, 0.01f), 0.5f, true, true);
                Pipoca.Pose(Pipoca.Apontando);
                Topo(tela, () => MostrarVila());
                float cx = Libras.Ativo ? 0.47f : 0.53f; // o intérprete de Libras fica à direita
                var ancora = new Vector2(cx, 0.52f);
                CartaoAgenda(tela, "Agora", "As cinco vogais", Cores.Azul, fundo =>
                {
                    var t = UIKit.Texto(fundo, "A E I\nO U", 84, Color.white, TextAlignmentOptions.Center, 0.2f);
                    t.rectTransform.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(250, 230));
                }, ancora, new Vector2(-300, 0), true);
                var seta = UIKit.Imagem(tela, "Seta", Pele.IcPlay, Color.white);
                seta.rectTransform.Posicionar(ancora, new Vector2(100, 100));
                seta.raycastTarget = false;
                CartaoAgenda(tela, "Depois", depois != null ? "Letra " + depois.letra : "Missão do Dia", depois != null ? depois.Cor : Cores.Coral, fundo =>
                {
                    var ic = UIKit.Imagem(fundo, "Figura", depois != null ? depois.Sprite : Formas.Estrela, Color.white);
                    ic.rectTransform.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(210, 210));
                    ic.raycastTarget = false;
                }, ancora, new Vector2(300, 0), false);

                var vamos = UIKit.Botao(tela, "Vamos", new Vector2(340, 140), Cores.Acerto, () => IniciarVogais(seguir), "Vamos!");
                ((RectTransform)vamos.transform).Posicionar(new Vector2(cx, 0f), new Vector2(340, 140), new Vector2(-130, 95));
                var pular = UIKit.Botao(tela, "Pular", new Vector2(220, 110), Cores.Cinza, () => FimDasVogais(false, seguir), "Pular");
                ((RectTransform)pular.transform).Posicionar(new Vector2(cx, 0f), new Vector2(220, 110), new Vector2(210, 95));
            });
        }

        void IniciarVogais(Action seguir)
        {
            Som.I.TocarMusica("trilha_jogo");
            Cenario.I?.Definir("Cenarios/praca", 0.45f);
            TrocarTela(tela =>
            {
                PosicionarPipoca(new Vector2(0.09f, 0.02f), 0.7f);
                Pipoca.Pose(Pipoca.Acenando);
                var area = AreaDeJogo(tela);
                var at = tela.gameObject.AddComponent<AberturaVogais>();
                BotaoVoltar(tela, () => MostrarVila()); // sair no meio não conta como pular: ela volta na próxima vez
                BotaoOuvir(tela, at.RepetirAudio);
                at.Abrir(this, area, CriarBarraProgresso(tela), Dominio.JaViuAsVogais(Perfis.Atual), viu => FimDasVogais(viu, seguir));
            });
        }
    }
}
