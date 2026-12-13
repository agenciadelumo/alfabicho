#!/usr/bin/env python3
"""Auditoria dos sinais de Libras gravados com o VLibras.

Confere, para cada item de Docs/lista_libras.json:
  * se há gravação (webm) e duração plausível;
  * a glosa usada (tradutor automático ou escrita à mão) contra o texto esperado;
  * se cada termo da glosa existe no dicionário do VLibras (bundles.json) — termo ausente
    vira datilologia (soletração), o que é aceitável para nomes próprios, mas não para a
    palavra que a criança está aprendendo;
  * variantes do dicionário (PALAVRA&SENTIDO) que podem ser a escolha certa.

Uso:
  python3 Tools/libras/auditar_libras.py <gravacao/> <bundles.json> [saída.md]
  (bundles.json: https://dicionario2.vlibras.gov.br/bundles)
"""
import json
import re
import sys
import unicodedata
from pathlib import Path

RAIZ = Path(__file__).resolve().parents[2]

RESUMO = """## O que a auditoria encontrou e corrigiu

O tradutor automático do VLibras (português → glosa) errava muito para um jogo de alfabetização,
por isso **nenhuma glosa passa mais por ele**: todas são fixas e conferidas no dicionário oficial.

| Problema do tradutor | Exemplos | Correção |
|---|---|---|
| Letra lida como algarismo romano | "letra I/V/X" → LETRA 1 / 5 / 10 | apresentações montadas de `letras.json` |
| Letra lida como artigo/conjunção | "letra A/E/D" → só LETRA | idem |
| Nome trocado por palavra parecida | Vivi (antigo nome da vaca) → MORAR, Miro → MIRAR, Gugu → apresentador famoso, Olívia → OLÍVIA&PAÍS | nomes soletrados (sem acento) após NOME |
| Nome omitido | Cacá, Zazá sumiam | idem |
| Substantivo virando verbo | roda → RODAR, foca → FOCAR, dado → DAR, escova → ESCOVAR | palavra = o próprio sinal do dicionário |
| Sentido errado | rosa, pena, saia, dado, vela, folha, quadro, chave, vaso, estrela, porco | sentido escolhido pela figura (ROSA&FLOR, PENA&AVE…) |
| Erro da API soletrado | sorvete → o texto de erro inteiro em datilologia (36 s) | glosa fixa |
| Falas com sinal errado | "toque" → TOCAR&MÚSICA, "veja o sinal" → 1S_VER_2S SINAL&VESTÍGIO, "monte" → MONTE, "álbum" → ÁLBUM&MÚSICA, "figurinha" → PESSOA | 53 falas reescritas em ordem de Libras (`glosas_manuais.json`) |
| Bicho com outro sentido | KIWI do dicionário é a fruta; o do jogo é o pássaro | soletrado K-I-W-I |
| Acento no alfabeto manual | ÍMÃ, IOIÔ, XEXÉU (o alfabeto do VLibras só tem Ç) | IMÃ (sinal existe), IOIO, XEXEU |
| Vídeo cortado | frases de >36 s paravam no limite de espera | limite de 5 min e erro se cortar |

Também: as letras com movimento (H, J, K, X, Z, Ç) aparecem em vídeo na brincadeira "Mãos que falam",
porque a foto parada não mostra o movimento. As 21 letras paradas foram conferidas uma a uma.

### Alertas que ficam (aceitos)
* **Soletradas por falta de sinal no dicionário** (é o que se faz em Libras quando não há sinal
  difundido): iguana, narval, quati, wombat, xexéu, yak, ioiô, umbigo, jipe, karatê, joaninha,
  os nomes dos bichinhos e ALFABICHO.
* **Sinal genérico** (sem PALAVRA&SENTIDO) em escada, bota, bola, macaco, janela, avião — a forma
  base é o sinal comum.
* **PIPOCA** é usado como sinal-nome da mascote (mesmo sinal da comida).

### O que só um humano pode validar
A auditoria garante a glosa certa e o sinal existente; **a execução do sinal pelo avatar e a
naturalidade das frases precisam ser validadas por um surdo fluente ou intérprete de Libras
(TILS)**, de preferência da região do público, porque há variação regional de sinais.
"""


def sem_acento(s):
    return "".join(c for c in unicodedata.normalize("NFD", s) if unicodedata.category(c) != "Mn")


def main():
    grav = Path(sys.argv[1])
    dic = set(json.load(open(sys.argv[2], encoding="utf-8")))
    saida = Path(sys.argv[3]) if len(sys.argv) > 3 else None
    itens = json.load(open(RAIZ / "Docs/lista_libras.json", encoding="utf-8"))["itens"]
    meta = json.load(open(grav / "gravacoes.json", encoding="utf-8")) if (grav / "gravacoes.json").exists() else {}
    por_base = {}
    for d in dic:
        por_base.setdefault(d.split("&")[0], []).append(d)

    linhas, problemas = [], {"falta": [], "palavra": [], "frase": [], "soletrada": []}
    for it in itens:
        i, m = it["id"], meta.get(it["id"])
        if not m:
            problemas["falta"].append(i)
            continue
        dur = (m["fim"] - m["inicio"]) / m.get("acelerar", 1)
        toks = [t for t in m["glosa"].split() if not t.startswith("[")]
        ausentes = [t for t in toks if t not in dic and not re.fullmatch(r"[A-ZÇ]", t)]
        nota = []
        if it.get("glosa") and it["glosa"] != m["glosa"]:
            nota.append("REGRAVAR: glosa manual nova")
        if it["tipo"] == "palavra":
            alvo = it["texto"].upper()
            if m["glosa"].split("&")[0] not in (alvo, sem_acento(alvo)) and m["glosa"].replace(" ", "") != sem_acento(alvo):
                nota.append(f"glosa difere de {alvo}")
            if ausentes:
                nota.append("SEM SINAL no dicionário → soletrada")
                problemas["soletrada"].append(i)
            var = sorted(set(por_base.get(alvo, []) + por_base.get(sem_acento(alvo), [])))
            if len(var) > 1 and "&" not in m["glosa"]:
                nota.append("sentido não escolhido; variantes: " + ", ".join(var))
            if nota:
                problemas["palavra"].append(i)
        elif it["tipo"] in ("apresentacao", "fala"):
            palavras = re.findall(r"[\wÀ-ú]+", it["texto"])
            if ausentes:
                nota.append("soletrados: " + " ".join(ausentes))
            if re.search(r"\bLETRA \d+\b", m["glosa"]) or (it["tipo"] == "apresentacao" and not re.search(r"\bLETRA [A-Z]\b", m["glosa"])):
                nota.append("LETRA sem a letra certa")
            if len(toks) < len(palavras) * 0.4:
                nota.append("glosa curta demais")
            if nota:
                problemas["frase"].append(i)
        if dur < 0.8 or dur > (45 if it["tipo"] in ("apresentacao", "fala") else 12):
            nota.append(f"duração estranha {dur:.1f}s")
        linhas.append(f"| `{i}` | {it['texto']} | {m['glosa']} | {dur:.1f} | {'; '.join(nota)} |")

    rel = ["# Auditoria das glosas de Libras", "",
           f"Itens: {len(itens)} · gravados: {len(meta)} · sem gravação: {len(problemas['falta'])}",
           f"Palavras com alerta: {len(problemas['palavra'])} (soletradas por falta de sinal: {len(problemas['soletrada'])})",
           f"Frases com alerta: {len(problemas['frase'])}", "", RESUMO,
           "## Tabela completa (gerada por Tools/libras/auditar_libras.py)", "",
           "| id | texto | glosa | s | alerta |", "|---|---|---|---|---|", *linhas]
    if problemas["falta"]:
        rel += ["", "Sem gravação: " + ", ".join(problemas["falta"])]
    txt = "\n".join(rel) + "\n"
    if saida:
        saida.write_text(txt, encoding="utf-8")
    print(txt)


if __name__ == "__main__":
    main()
