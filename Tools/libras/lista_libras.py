"""Gera Docs/lista_libras.json: tudo o que o intérprete de Libras do Alfabicho precisa sinalizar.

Os ids são os mesmos dos áudios de voz (Libras.IdDaVoz no jogo):
  palavra_<id>    sinal da palavra (120)
  fala_<id>       falas da Pipoca (instruções, acertos, erros...)
  letra_<x>_ola   a Pipoca apresenta cada bichinho ("Olha só! Esta é a Aninha, a abelha!...")
  letra_<x>       a letra no alfabeto manual (datilologia) — vira também a imagem da mão

Uso: python3 Tools/libras/lista_libras.py [bundles.json]
  bundles.json (https://dicionario2.vlibras.gov.br/bundles): com ele, toda palavra recebe glosa
  fixa — a própria palavra se o sinal existe, senão ela sem acento (soletrada). Sem o tradutor
  automático, que trocava substantivos por verbos (roda → RODAR, escova → ESCOVAR).
"""
import sys
import json
import unicodedata
from pathlib import Path

RAIZ = Path(__file__).resolve().parents[2]
DADOS = RAIZ / "Assets/_Project/Resources/Data"
# Glosas escritas à mão (auditoria de Docs/auditoria_libras.md): sentido certo das palavras
# ambíguas e frases que o tradutor automático errava. Vão direto ao avatar, sem tradutor.
MANUAIS = Path(__file__).with_name("glosas_manuais.json")


def sem_acento(s):
    # o alfabeto manual do VLibras não tem letras acentuadas (só Ç): nomes soletrados vão sem acento
    sem = "".join(c for c in unicodedata.normalize("NFD", s) if unicodedata.category(c) != "Mn" or c == "\u0327")
    return unicodedata.normalize("NFC", sem)


def apresentacao(l, animal):
    """'Olha só! Esta é a Aninha, a abelha! Ela é a letra A!' (a Pipoca apresenta o bicho, em 3ª pessoa)
    em ordem de Libras. Sem EU: o bicho não fala (decidido em 15/12/2026; glosa aprovada em 16/12/2026).
    O tradutor lia 'letra A/E' como artigo/conjunção, 'letra I/V/X' como algarismo romano e trocava
    nomes por palavras parecidas (Vivi, antigo nome da vaca → MORAR, Miro → MIRAR, Gugu → apresentador famoso)."""
    nome = sem_acento(l["nome"]).upper()
    return f"OLHAR [EXCLAMAÇÃO] NOME {nome} [PONTO] {animal} [PONTO] LETRA {l['letra']} [EXCLAMAÇÃO]"


def main():
    palavras = json.loads((DADOS / "palavras.json").read_text(encoding="utf-8"))
    letras = json.loads((DADOS / "letras.json").read_text(encoding="utf-8"))
    manuais = json.loads(MANUAIS.read_text(encoding="utf-8")) if MANUAIS.exists() else {}
    manuais = {k: v for k, v in manuais.items() if not k.startswith("_")}
    textos = {p["id"]: p["texto"] for p in palavras["palavras"]}
    itens = []
    for l in letras["letras"]:
        x = l["letra"].lower()
        # só a letra: o tradutor devolve a própria letra e o avatar faz a mão do alfabeto manual
        itens.append({"id": f"letra_{x}", "texto": l["letra"], "glosa": l["letra"], "tipo": "letra"})
    for l in letras["letras"]:
        animal = manuais.get(f"palavra_{l['animal']}", textos.get(l["animal"], l["animal"]).upper())
        itens.append({"id": f"letra_{l['letra'].lower()}_ola", "texto": l["apresentacao"],
                      "glosa": manuais.get(f"letra_{l['letra'].lower()}_ola", apresentacao(l, animal)), "tipo": "apresentacao"})
    for p in palavras["palavras"]:
        itens.append({"id": f"palavra_{p['id']}", "texto": p["texto"], "tipo": "palavra"})
    for f in palavras["falas"]:
        itens.append({"id": f"fala_{f['id']}", "texto": f["texto"], "tipo": "fala"})
    dic = set(json.loads(Path(sys.argv[1]).read_text(encoding="utf-8"))) if len(sys.argv) > 1 else None
    for it in itens:
        if it["id"] in manuais and it["tipo"] in ("palavra", "fala"):
            it["glosa"] = manuais[it["id"]]
        elif it["tipo"] == "palavra" and dic is not None:
            w = it["texto"].upper()
            it["glosa"] = w if w in dic else sem_acento(w)
    saida = RAIZ / "Docs/lista_libras.json"
    saida.write_text(json.dumps({"itens": itens}, ensure_ascii=False, indent=1), encoding="utf-8")
    print(f"{len(itens)} sinais → {saida.relative_to(RAIZ)}")


if __name__ == "__main__":
    main()
