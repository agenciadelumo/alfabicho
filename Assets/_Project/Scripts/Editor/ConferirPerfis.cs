using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace JogoDasSilabas.EditorTools
{
    /// <summary>
    /// Protege o progresso de quem já joga: antes de cada compilação, perfis de exemplo gravados no formato das
    /// versões anteriores (Tools/testes/perfis) passam por <see cref="Perfis.Converter"/>. Se um deles perder
    /// estrela, amigo, semente ou medalha, a compilação para e nada é publicado.
    /// </summary>
    public static class ConferirPerfis
    {
        const string Pasta = "Tools/testes/perfis";
        const int Minimo = 7;

        [MenuItem("Alfabicho/Conferir perfis antigos")]
        public static void Conferir()
        {
            var arquivos = Directory.Exists(Pasta) ? Directory.GetFiles(Pasta, "*.json").OrderBy(f => f).ToArray() : new string[0];
            if (arquivos.Length < Minimo) throw new Exception($"perfis de exemplo: esperava {Minimo} em {Pasta}, achei {arquivos.Length}");
            var erros = new List<string>();
            foreach (var f in arquivos) Um(Path.GetFileNameWithoutExtension(f), File.ReadAllText(f), erros);
            CriancaNova(erros);
            if (erros.Count > 0) throw new Exception("perfis antigos perderiam progresso:\n" + string.Join("\n", erros));
            Debug.Log($"Perfis antigos: {arquivos.Length} exemplos convertidos sem perder nada");
        }

        static void Um(string nome, string json, List<string> erros)
        {
            void Exigir(bool ok, string oque) { if (!ok) erros.Add($"  {nome}: {oque}"); }

            var antes = JsonUtility.FromJson<Crianca>(json);
            var c = JsonUtility.FromJson<Crianca>(json);
            Exigir(antes.versaoTrilha < Perfis.VersaoTrilhaAtual, "o exemplo precisa ser de uma versão anterior");
            Exigir(antes.letras.Count > 0 || antes.habilidades.Count == 0, "exemplo sem letras");
            Perfis.Converter(c);

            Exigir(c.versaoTrilha == Perfis.VersaoTrilhaAtual, "versão não foi atualizada");
            Exigir(c.apelido == antes.apelido && c.avatar == antes.avatar && c.lingua == antes.lingua, "apelido, avatar ou língua mudou");
            Exigir(c.sementes == antes.sementes, "sementes mudaram");
            Exigir(c.palavrasLidas == antes.palavrasLidas && c.tracados == antes.tracados && c.missoes == antes.missoes, "contadores mudaram");
            Exigir(c.diasSeguidos == antes.diasSeguidos && c.segundosUso == antes.segundosUso, "tempo ou dias seguidos mudaram");
            Exigir(c.medalhas.SequenceEqual(antes.medalhas), "medalhas mudaram");
            Exigir(c.umaPorAula == antes.umaPorAula && c.aulaAte == antes.aulaAte, "uma letra por aula mudou");
            Exigir(c.letras.Count == antes.letras.Count, "número de letras mudou");
            for (int i = 0; i < Mathf.Min(c.letras.Count, antes.letras.Count); i++)
            {
                var d = c.letras[i];
                var a = antes.letras[i];
                Exigir(d.letra == a.letra && d.amiga == a.amiga && d.liberada == a.liberada && d.passo == a.passo, $"letra {a.letra}: amizade, liberação ou passo mudou");
                // antes da trilha, letra amiga conta como etapa feita
                Exigir(d.trilha == (a.trilha || antes.versaoTrilha < 1 && a.amiga), $"letra {a.letra}: etapa feita mudou");
                Exigir(d.estrelas.Length == EstadoLetra.Total && d.jogos.Length == 5, $"letra {a.letra}: tamanho das estrelas");
                Exigir(Iguais(d.estrelas, a.estrelas) && Iguais(d.jogos, a.jogos), $"letra {a.letra}: estrelas mudaram");
            }
            Exigir(c.habilidades.Count == antes.habilidades.Count, "número de habilidades mudou");
            for (int i = 0; i < Mathf.Min(c.habilidades.Count, antes.habilidades.Count); i++)
            {
                var d = c.habilidades[i];
                var a = antes.habilidades[i];
                // 0,60 escrito aqui de propósito, e não Motor.Teto: se alguém mudar o teto, a compilação avisa
                Exigir(Mathf.Abs(d.p - Mathf.Min(a.p, 0.60f)) < 0.0001f, $"{a.id}: domínio {a.p:0.00} virou {d.p:0.00}");
                Exigir(d.id == a.id && d.caixa == a.caixa && d.proxima == a.proxima && d.acertos == a.acertos && d.erros == a.erros, $"{a.id}: revisão ou contagem mudou");
            }

            string uma = JsonUtility.ToJson(c);
            Perfis.Converter(c);
            Exigir(JsonUtility.ToJson(c) == uma, "converter duas vezes dá outro resultado");
            var relido = JsonUtility.FromJson<Crianca>(uma);
            Perfis.Converter(relido);
            Exigir(JsonUtility.ToJson(relido) == uma, "gravar e abrir de novo dá outro resultado");
        }

        /// <summary>Quem começa na regra nova não recebe o teto de quem veio da antiga.</summary>
        static void CriancaNova(List<string> erros)
        {
            var c = new Crianca { id = "nova", versaoTrilha = Perfis.VersaoTrilhaAtual, versaoCalmo = 1 };
            c.habilidades.Add(new Habilidade { id = "som:A", p = 0.9f });
            Perfis.Converter(c);
            if (Mathf.Abs(c.habilidades[0].p - 0.9f) > 0.0001f) erros.Add("  criança nova: recebeu o teto de quem já jogava");
        }

        /// <summary>As listas antigas podem ser mais curtas (brincadeiras que ainda não existiam): o resto é zero.</summary>
        static bool Iguais(int[] depois, int[] antes)
        {
            for (int i = 0; i < depois.Length; i++)
                if (depois[i] != (antes != null && i < antes.Length ? antes[i] : 0)) return false;
            return antes == null || antes.Length <= depois.Length;
        }
    }
}
