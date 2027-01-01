#!/usr/bin/env python3
"""Refaz no gamebook as partes que saem dos dados do jogo: o banco de palavras (anexo B), as falas (anexo C)
e o número de linhas de código. Os capítulos são texto escrito à mão e não mudam aqui.

Uso: python3 Tools/atualizar_gamebook.py
"""
import json
import re
import textwrap
from collections import Counter
from pathlib import Path

RAIZ = Path(__file__).resolve().parent.parent
LIVRO = RAIZ / "Docs/GAMEBOOK_Alfabicho.txt"
DADOS = RAIZ / "Assets/_Project/Resources/Data/palavras.json"
LINHA = "=" * 78


def titulo(t: str) -> str:
    return f"{LINHA}\n{t}\n{LINHA}\n"


def anexo_b(d: dict) -> str:
    ps = d["palavras"]
    cont = Counter(p["categoria"] for p in ps).most_common()
    grupos = Counter(p["grupo"] for p in ps)
    txt = [titulo("ANEXO B - BANCO DE PALAVRAS"),
           textwrap.fill(f"{len(ps)} palavras. Nível 0 = palavras das letras; níveis 1 a 4 = Ilha das Sílabas. "
                         "Grupo = quando a palavra pode ser pedida sem ajuda (capítulo 9): "
                         + "; ".join(f"grupo {g}, {grupos[g]} palavras" for g in sorted(grupos)) + ".", 78), "",
           textwrap.fill("Por categoria: " + ", ".join(f"{c} {n}" for c, n in cont) + ".", 78), ""]
    cab = ("Palavra", "Sílabas", "Nível", "Grupo", "Categoria")
    linhas = [(p["texto"], "-".join(p["silabas"]), str(p["nivel"]), str(p["grupo"]), p["categoria"])
              for p in sorted(ps, key=lambda p: (p["nivel"], p["texto"]))]
    larg = [max(len(x[i]) for x in [cab] + linhas) for i in range(5)]
    for x in [cab, tuple("-" * n for n in larg)] + linhas:
        txt.append(("  " + "  ".join(c.ljust(n) for c, n in zip(x, larg))).rstrip())
    silabas = sorted({s for p in ps for s in p["silabas"]})
    txt += ["", textwrap.fill(f"Sílabas faladas isoladamente ({len(silabas)}): " + ", ".join(silabas) + ".", 78,
                              break_on_hyphens=False), ""]
    return "\n".join(txt) + "\n"


def anexo_c(d: dict) -> str:
    txt = [titulo("ANEXO C - FALAS DA PIPOCA")]
    for f in d["falas"]:
        txt.append(textwrap.fill(f"  [{f['id']}] {f['texto']}", 78, subsequent_indent="      "))
    return "\n".join(txt) + "\n\n"


def main() -> None:
    d = json.loads(DADOS.read_text(encoding="utf-8"))
    s = LIVRO.read_text(encoding="utf-8")
    for letra, seguinte, novo in (("B", "ANEXO C", anexo_b(d)), ("C", "ANEXO D", anexo_c(d))):
        ini = s.index(f"{LINHA}\nANEXO {letra} - ")
        fim = s.index(f"{LINHA}\n{seguinte} - ")
        s = s[:ini] + novo + s[fim:]
    n = sum(len(p.read_text(encoding="utf-8").splitlines())
            for p in (RAIZ / "Assets/_Project/Scripts").rglob("*.cs"))
    s, k = re.subn(r"(  Código +)\d+ linhas de C#", rf"\g<1>{n} linhas de C#", s)
    assert k == 1, "não achei a linha do código na ficha técnica"
    LIVRO.write_text(s, encoding="utf-8")
    print(f"Gamebook: {len(d['palavras'])} palavras, {len(d['falas'])} falas, {n} linhas de C#")


if __name__ == "__main__":
    main()
