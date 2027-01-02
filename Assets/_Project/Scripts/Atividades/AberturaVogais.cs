using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace JogoDasSilabas
{
    /// <summary>
    /// Abertura "As cinco vogais": uma tela curta que aparece uma vez só, antes da primeira letra ou da Missão.
    ///  Parte 1 (uma rodada): os 5 bichinhos das vogais; a criança toca em cada um e ouve (surda: vê a mão).
    ///  Parte 2 (cinco rodadas): ouve o som (surda: vê a mão) e toca na letra certa, entre duas vogais.
    /// Quem já conhece as cinco faz só as perguntas. Dá para pular a qualquer hora.
    /// </summary>
    public class AberturaVogais : ModoBase
    {
        // vizinhas no som: nunca aparecem juntas na pergunta
        static readonly string[] Vizinhas = { "EI", "OU" };

        protected override string FalaInstrucao => "vogais_inicio";
        protected override int Rodadas => perguntas.Count + (soPerguntas ? 0 : 1);

        List<Letra> vogais = new List<Letra>(), perguntas = new List<Letra>();
        bool soPerguntas, saiu;
        int respondidas;
        Action<bool> aoSair;
        Action ouvir; // o que o botão "Ouvir" repete agora (nulo: nada, para não cortar o elogio)

        bool ViuTudo => respondidas >= perguntas.Count;

        /// <param name="soPerguntas">a criança já viu as cinco vogais: pula a parte dos bichinhos</param>
        /// <param name="aoSair">true = foi até o fim; false = tocou em Pular (o botão Voltar não passa por aqui)</param>
        public void Abrir(Jogo jogo, RectTransform area, BarraProgresso barra, bool soPerguntas, Action<bool> aoSair)
        {
            this.soPerguntas = soPerguntas;
            this.aoSair = aoSair;
            vogais = "AEIOU".Select(c => Alfabeto.Get(c)).Where(l => l != null).ToList();
            perguntas = Sorteio.Alguns(vogais, vogais.Count); // uma por vogal, em ordem sorteada
            BotaoPular();
            Comecar(jogo, area, barra, _ => StartCoroutine(Fim()));
        }

        /// <summary>
        /// Fica na tela, fora da área das rodadas (que é limpa a cada uma): no canto de baixo à direita,
        /// longe da Pipoca e antes do espaço do intérprete.
        /// </summary>
        void BotaoPular()
        {
            var tam = new Vector2(260, 120);
            var b = UIKit.Botao(transform, "Pular", tam, Cores.Creme, () => Sair(ViuTudo), "Pular"); // sem ícone: com ele a palavra sairia minúscula
            ((RectTransform)b.transform).Posicionar(new Vector2(1f, 0f), tam, new Vector2(-170 - Interprete.Reserva, 85));
        }

        protected override IEnumerator Instrucao()
        {
            yield break; // "Toque em cada bichinho!" é dito com os bichinhos já na tela
        }

        protected override IEnumerator Rodada(int indice)
        {
            if (!soPerguntas && indice == 0) return Conhecer();
            int i = soPerguntas ? indice : indice - 1;
            return Perguntar(perguntas[i], i == 0);
        }

        // ---------------- parte 1: os cinco bichinhos ----------------

        class Coluna
        {
            public Letra letra;
            public RectTransform rt, tile;
            public Vivo bicho;
            public bool marcada;
        }

        IEnumerator Conhecer()
        {
            var colunas = new List<Coluna>();
            var fila = new Queue<Coluna>(); // tocou em outro antes de a voz acabar: espera a vez, nenhum som é cortado
            Coluna falando = null;
            float parado = 0f;
            float cabe = area.rect.width > 400f ? area.rect.width : 1500f;
            var xs = PosicoesEmLinha(vogais.Select(_ => Mathf.Min(300f, cabe / vogais.Count)).ToList(), 0f);
            for (int i = 0; i < vogais.Count; i++)
            {
                var c = CriarColuna(vogais[i], xs[i], Mathf.Min(300f, cabe / vogais.Count) - 10f);
                c.rt.gameObject.AddComponent<Toque>().acao = () =>
                {
                    parado = 0f;
                    TirarDestaque(c.tile);
                    Anim.Pulo(c.tile, 0.8f);
                    if (c != falando && !fila.Contains(c)) fila.Enqueue(c);
                };
                Anim.Pop(c.rt, 0.4f, i * 0.12f);
                colunas.Add(c);
            }

            // sem esperar a fala: quem já entendeu pode tocar (em Libras ela é longa)
            Pipoca.DizerSemEsperar(FalaInstrucao, Pipoca.Apontando);
            ouvir = () => { if (falando == null) Pipoca.DizerSemEsperar(FalaInstrucao, Pipoca.Apontando); };
            int ouvidas = 0;
            while (ouvidas < colunas.Count)
            {
                if (fila.Count == 0)
                {
                    parado = Som.I.Falando ? 0f : parado + Time.unscaledDeltaTime;
                    if (parado > Calmo(6f))
                    {
                        parado = 0f;
                        Destacar(colunas.First(c => !c.marcada).tile);
                        Pipoca.Apontar();
                    }
                    yield return null;
                    continue;
                }
                falando = fila.Dequeue();
                bool nova = !falando.marcada;
                if (nova) Marcar(falando);
                Pipoca.Calar(); // o toque interrompe a instrução: o balão sai junto
                TirarDestaque(falando.tile);
                Anim.Pulo(falando.tile, 0.8f);
                falando.bicho.Reagir(true, 0.7f);
                falando.bicho.falando = true;
                yield return FalarVogal(falando.letra);
                falando.bicho.falando = false;
                falando = null;
                parado = 0f;
                if (nova) ouvidas++;
            }
            ouvir = null;
            foreach (var c in colunas) Dominio.Estado(c.letra).apresentada = true;
            yield return Acertou();
        }

        /// <summary>O bichinho com a letra embaixo, num alvo só, bem grande (criança surda: sobra lugar para a mão).</summary>
        Coluna CriarColuna(Letra l, float x, float largura)
        {
            bool surda = Libras.Surdo;
            var alvo = UIKit.Imagem(area, "Vogal_" + l.letra, null, new Color(1, 1, 1, 0)); // só recebe o toque
            alvo.rectTransform.Posicionar(new Vector2(0.5f, 0.5f), new Vector2(largura, surda ? 590 : 490), new Vector2(x, 105));
            var bicho = AtividadeBase.Bicho(alvo.transform, l, new Vector2(0.5f, 0.5f), surda ? 210 : Mathf.Min(250f, largura), new Vector2(0, surda ? 185 : 110));
            if (bicho.TryGetComponent<Image>(out var img))
            {
                img.raycastTarget = false;        // quem responde é a coluna (sem risada por cima do som da letra)
                img.enabled = img.sprite != null; // faltou a figura: fica a letra
            }
            float lado = surda ? 160f : 190f;
            var tile = AtividadeBase.Tile(alvo.transform, l.letra, l.ordem, lado);
            tile.Posicionar(new Vector2(0.5f, 0.5f), tile.sizeDelta, new Vector2(0, surda ? -20 : -140));
            return new Coluna { letra = l, rt = alvo.rectTransform, tile = tile, bicho = bicho };
        }

        /// <summary>Primeiro toque: sinal de certo na letra e, para a criança surda, a mão da letra aparece embaixo.</summary>
        static void Marcar(Coluna c)
        {
            c.marcada = true;
            var ok = UIKit.Imagem(c.tile, "Certo", Pele.IcCerto, Color.white);
            ok.rectTransform.Posicionar(new Vector2(1f, 1f), new Vector2(80, 80), new Vector2(-6, -6));
            ok.raycastTarget = false;
            Anim.Pop(ok.transform, 0.3f);
            if (Libras.Surdo) CartaoMao(c.rt, Libras.Mao(c.letra.C), new Vector2(0.5f, 0.5f), 170, new Vector2(0, -200));
        }

        /// <summary>Cartão com a mão da letra no alfabeto manual (nulo se faltar a figura).</summary>
        public static RectTransform CartaoMao(Transform pai, Sprite mao, Vector2 ancora, float tamanho, Vector2 pos)
        {
            if (mao == null) return null;
            var cartao = UIKit.Imagem(pai, "Mao", Formas.Arredondado, Cores.Creme, true);
            cartao.rectTransform.Posicionar(ancora, new Vector2(tamanho, tamanho), pos);
            cartao.raycastTarget = false;
            var img = UIKit.Imagem(cartao.transform, "Imagem", mao, Color.white);
            img.rectTransform.Esticar(tamanho * 0.08f);
            img.raycastTarget = false;
            Anim.Pop(cartao.transform, 0.4f);
            return cartao.rectTransform;
        }

        /// <summary>O som da vogal. Criança surda: o nome da letra, que o intérprete faz com a mão (e a legenda é só a letra).</summary>
        static IEnumerator FalarVogal(Letra l) =>
            Libras.Surdo ? Som.I.FalarEEsperar(l.audioNome, l.letra) : Som.I.FalarSomDaLetraEEsperar(l);

        // ---------------- parte 2: uma pergunta por vogal ----------------

        IEnumerator Perguntar(Letra l, bool primeira)
        {
            bool surda = Libras.Surdo;
            var mao = surda ? Libras.Mao(l.C) : null;
            bool conta = !surda || mao != null;
            var opcoes = new List<Letra> { l, Sorteio.Um(vogais.Where(o => o != l && !Vizinhas.Any(v => v.Contains(o.C) && v.Contains(l.C))).ToList()) };
            Sorteio.Embaralhar(opcoes);

            // as letras só entram junto com o som: ninguém responde antes de ouvir
            if (!surda && primeira) yield return Pipoca.Dizer("ouca", Pipoca.Apontando);

            if (surda)
            {
                var cartao = CartaoMao(area, mao, new Vector2(0.5f, 1f), 260, new Vector2(0, -150));
                if (cartao == null)
                {
                    // faltou a figura da mão: vira "ache a letra igual", que não conta no motor
                    cartao = AtividadeBase.Tile(area, l.letra, l.ordem, 220);
                    cartao.Posicionar(new Vector2(0.5f, 1f), cartao.sizeDelta, new Vector2(0, -150));
                }
                ouvir = () => Anim.Pulo(cartao, 0.6f);
            }
            else
            {
                var som = l.SomDaVez(); // a mesma palavra de exemplo cada vez que a pergunta se repete
                ouvir = () =>
                {
                    Pipoca.Calar();
                    // sem o intérprete: a mão e a legenda dele já diriam qual é a letra
                    Som.I.Falar(som.audio, som.texto, false);
                };
                var b = UIKit.Botao(area, "Ouvir", new Vector2(170, 170), Cores.Azul, RepetirAudio, null, Pele.IcSom, Formas.Circulo);
                ((RectTransform)b.transform).Posicionar(new Vector2(0.5f, 1f), new Vector2(170, 170), new Vector2(0, -110));
            }

            bool certo = false, lembrou = false;
            float parado = 0f, repetirEm = float.MaxValue, tam = surda ? 250f : 300f;
            RectTransform certa = null;
            var xs = PosicoesEmLinha(new[] { tam, tam }, 120f);
            for (int i = 0; i < opcoes.Count; i++)
            {
                var o = opcoes[i];
                var tile = AtividadeBase.Tile(area, o.letra, o.ordem, tam);
                tile.Posicionar(new Vector2(0.5f, 0.5f), tile.sizeDelta, new Vector2(xs[i], 10));
                if (o == l) certa = tile;
                tile.gameObject.AddComponent<Toque>().acao = () =>
                {
                    // a letra ainda está balançando do erro: toque repetido não vira outro erro
                    if (certo || Anim.Ocupado(tile, "tremer")) return;
                    parado = 0f;
                    bool acertou = o == l;
                    if (conta)
                    {
                        // a mesma resposta prova que conhece a letra e o som dela (surda: a mão). A troca só é anotada uma vez
                        Responder(Dominio.Forma(l), acertou, opcoes.Count);
                        Responder(surda ? "mao:" + l.letra : Dominio.Som(l), acertou, opcoes.Count, acertou ? null : o.letra);
                    }
                    if (acertou)
                    {
                        certo = true;
                        return;
                    }
                    // depois do "escute outra vez", o som toca de novo (a mão da surda fica à vista)
                    if (!surda) repetirEm = Time.unscaledTime + 0.5f;
                    if (Errou(tile)) Destacar(certa);
                };
                Anim.Pop(tile, 0.35f, i * 0.08f);
            }

            if (!surda) ouvir();
            else if (primeira) Pipoca.DizerSemEsperar("instr_maos", Pipoca.Apontando);
            while (!certo)
            {
                parado = Som.I.Falando ? 0f : parado + Time.unscaledDeltaTime;
                if (Time.unscaledTime > repetirEm && !Som.I.Falando)
                {
                    repetirEm = float.MaxValue;
                    ouvir();
                }
                else if (!lembrou && parado > Calmo(8f))
                {
                    // parou sem responder: repete a pergunta, uma vez só
                    lembrou = true;
                    ouvir();
                    Pipoca.Apontar();
                }
                yield return null;
            }
            ouvir = null;
            respondidas++;
            TirarDestaque(certa);
            yield return Acertou(certa);
        }

        // ---------------- destaque, repetir e sair ----------------

        /// <summary>Chama a atenção para a letra. No Modo Calmo nada pulsa: ela ganha uma moldura parada.</summary>
        static void Destacar(RectTransform tile)
        {
            if (!global::JogoDasSilabas.Calmo.MenosMovimento)
            {
                Anim.Pulsar(tile, 0.06f, 5f);
                return;
            }
            if (tile.Find("Destaque") != null) return;
            var m = UIKit.Imagem(tile, "Destaque", Formas.MolduraArredondada, Cores.Acerto, true);
            m.rectTransform.Esticar(-18);
            m.raycastTarget = false;
        }

        static void TirarDestaque(RectTransform tile)
        {
            Anim.PararPulsar(tile);
            var m = tile.Find("Destaque");
            if (m != null) Destroy(m.gameObject);
        }

        public override void RepetirAudio() => ouvir?.Invoke();

        IEnumerator Fim()
        {
            bool simples = global::JogoDasSilabas.Calmo.ComemoracaoSimples;
            Efeitos.Confete(40); // na comemoração simples não cai confete
            yield return Pipoca.Dizer("vogais_fim", simples ? Pipoca.Joinha : Pipoca.Comemorando);
            Sair(true);
        }

        /// <summary>Fim ou Pular (uma vez só). Para tudo antes: nada fala nem anda por baixo da troca de tela.</summary>
        void Sair(bool viu)
        {
            if (saiu) return;
            saiu = true;
            ouvir = null;
            StopAllCoroutines();
            Som.I.Calar();
            Pipoca.Calar();
            aoSair?.Invoke(viu);
        }
    }
}
