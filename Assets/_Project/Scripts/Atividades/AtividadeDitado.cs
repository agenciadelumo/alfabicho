using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

namespace JogoDasSilabas
{
    /// <summary>
    /// 7. Ditado (codificação): ouve a palavra e monta, letra por letra.
    /// Peças sobrando vêm das letras que a criança confunde. Errou uma letra? A Pipoca repete a palavra.
    /// </summary>
    public class AtividadeDitado : AtividadeBase
    {
        public override Atividade Tipo => Atividade.Ditado;
        protected override string FalaInstrucao => "instr_ditado";
        protected override int Rodadas => 3;
        const float Tam = 150f;

        List<Palavra> palavras;
        Palavra atual;
        string alvo;
        int proxima;
        bool resolvido, ocupado;
        readonly List<RectTransform> vagas = new List<RectTransform>();
        readonly List<Arrastavel> pecas = new List<Arrastavel>();

        protected override IEnumerator Instrucao()
        {
            yield return Pipoca.Dizer(FalaInstrucao, Pipoca.Apontando);
        }

        protected override void Preparar()
        {
            var pool = Dominio.Decodificaveis(letra, 6).Where(p => Banco.Imagem(p) != null).ToList();
            if (pool.Count < Rodadas) pool.AddRange(letra.Palavras().Where(p => p.texto.Length <= 6).Except(pool));
            if (pool.Count < Rodadas) pool.AddRange(letra.Palavras().Except(pool));
            palavras = pool.OrderBy(p => p.texto.Length + Random.Range(0f, 2f)).Take(Rodadas).ToList();
            while (palavras.Count < Rodadas) palavras.Add(Sorteio.Um(pool));
        }

        protected override IEnumerator Rodada(int indice)
        {
            atual = palavras[indice];
            alvo = atual.texto.ToUpperInvariant();
            proxima = 0;
            resolvido = ocupado = false;
            vagas.Clear();
            pecas.Clear();

            var fig = Figura(atual, area, new Vector2(0.5f, 0.8f), 230);
            fig.gameObject.AddComponent<Toque>().acao = RepetirAudio;
            Anim.Pop(fig.transform, 0.35f);

            // vagas, uma por letra
            float tv = Mathf.Min(Tam, 1450f / alvo.Length - 18f);
            var xs = PosicoesEmLinha(alvo.Select(_ => tv).ToList(), 18);
            for (int i = 0; i < alvo.Length; i++)
                vagas.Add(Vaga(area, new Vector2(tv, tv), new Vector2(xs[i], 20), false));
            foreach (var v in vagas) v.anchorMin = v.anchorMax = new Vector2(0.5f, 0.5f);

            // peças: as letras da palavra + algumas que confundem
            var letras = alvo.Select(c => c.ToString()).ToList();
            int extras = Dominio.Opcoes - 1;
            foreach (var l in Dominio.Distratoras(Alfabeto.Get(Alfabeto.Normalizar(alvo.Substring(0, 1))[0]) ?? letra, 6))
            {
                if (extras <= 0) break;
                // "A" sobrando numa palavra com "Ã" (ou "O" com "Ô"...) seria uma opção quase igual à certa
                if (letras.Any(x => Alfabeto.Normalizar(x).ToUpperInvariant() == l.letra)) continue;
                letras.Add(l.letra);
                extras--;
            }
            Sorteio.Embaralhar(letras);
            float tp = Mathf.Min(Tam, 1500f / letras.Count - 26f);
            var xp = PosicoesEmLinha(letras.Select(_ => tp).ToList(), 26);
            for (int i = 0; i < letras.Count; i++)
            {
                var c = Tile(area, letras[i], i, tp);
                c.Posicionar(new Vector2(0.5f, 0.12f), c.sizeDelta, new Vector2(xp[i], 0));
                var a = c.gameObject.AddComponent<Arrastavel>();
                a.dado = letras[i];
                a.aoTocar = Tentar;
                a.aoSoltar = (peca, ponto) =>
                {
                    if (proxima < vagas.Count && Perto(vagas[proxima], ponto, 1.8f)) Tentar(peca);
                    else peca.Voltar();
                };
                pecas.Add(a);
                Anim.Pop(c, 0.3f, 0.3f + i * 0.06f);
            }

            yield return Som.I.FalarEEsperar(atual.audio, atual.texto);
            while (!resolvido) yield return null;
        }

        string Esperada => alvo.Substring(proxima, 1);

        void Tentar(Arrastavel a)
        {
            if (resolvido || ocupado || proxima >= alvo.Length)
            {
                a.Voltar(); // solta durante o encaixe de outra peça: não pode ficar largada fora do lugar
                return;
            }
            var rt = (RectTransform)a.transform;
            var esperada = Esperada;
            var l = Alfabeto.Get(Alfabeto.Normalizar(esperada)[0]);
            if ((string)a.dado == esperada)
            {
                ocupado = true;
                if (l != null) Responder(Dominio.Som(l), true, pecas.Count);
                StartCoroutine(Certo(a, rt));
            }
            else
            {
                if (l != null) Responder(Dominio.Som(l), false, pecas.Count, Alfabeto.Normalizar((string)a.dado).ToUpperInvariant());
                a.Voltar();
                if (Errou(rt))
                {
                    var certa = pecas.FirstOrDefault(p => (string)p.dado == esperada);
                    if (certa != null) Anim.Pulsar(certa.transform, 0.08f, 5f);
                    if (Libras.Ativo)
                    {
                        // ponte Libras → português: o intérprete mostra a mão da letra que falta
                        Som.I.Falar(atual.audio, atual.texto, false);
                        Interprete.I?.Soletrar(esperada);
                    }
                    else Som.I.Falar(atual.audio, atual.texto);
                }
            }
        }

        IEnumerator Certo(Arrastavel a, RectTransform rt)
        {
            foreach (var p in pecas) Anim.PararPulsar(p.transform);
            pecas.Remove(a);
            yield return Encaixar(rt, vagas[proxima]);
            proxima++;
            errosNaRodada = 0;
            if (proxima < alvo.Length)
            {
                ocupado = false;
                yield break;
            }

            Responder(Dominio.PalavraId(atual), true, 2);
            yield return Som.I.FalarEEsperar(atual.audio, atual.texto);
            yield return Acertou();
            resolvido = true;
        }

        public override void RepetirAudio() => Som.I.Falar(atual?.audio, atual?.texto);
    }
}
