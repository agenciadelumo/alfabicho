"""Gera Docs/lista_libras.json: tudo o que o intérprete de Libras do Alfabicho precisa sinalizar.

Os ids são os mesmos dos áudios de voz (Libras.IdDaVoz no jogo):
  palavra_<id>    sinal da palavra (120)
  fala_<id>       falas da Pipoca (instruções, acertos, erros...)
  letra_<x>_ola   apresentação de cada bichinho ("Oi! Eu sou a Aninha, a abelha!...")
  letra_<x>       a letra no alfabeto manual (datilologia) — vira também a imagem da mão

Uso: python3 Tools/libras/lista_libras.py
"""
import json
from pathlib import Path

RAIZ = Path(__file__).resolve().parents[2]
DADOS = RAIZ / "Assets/_Project/Resources/Data"


def main():
    palavras = json.loads((DADOS / "palavras.json").read_text(encoding="utf-8"))
    letras = json.loads((DADOS / "letras.json").read_text(encoding="utf-8"))
    itens = []
    for l in letras["letras"]:
        x = l["letra"].lower()
        # só a letra: o tradutor devolve a própria letra e o avatar faz a mão do alfabeto manual
        itens.append({"id": f"letra_{x}", "texto": l["letra"], "glosa": l["letra"], "tipo": "letra"})
    for l in letras["letras"]:
        itens.append({"id": f"letra_{l['letra'].lower()}_ola", "texto": l["apresentacao"], "tipo": "apresentacao"})
    for p in palavras["palavras"]:
        itens.append({"id": f"palavra_{p['id']}", "texto": p["texto"], "tipo": "palavra"})
    for f in palavras["falas"]:
        itens.append({"id": f"fala_{f['id']}", "texto": f["texto"], "tipo": "fala"})
    saida = RAIZ / "Docs/lista_libras.json"
    saida.write_text(json.dumps({"itens": itens}, ensure_ascii=False, indent=1), encoding="utf-8")
    print(f"{len(itens)} sinais → {saida.relative_to(RAIZ)}")


if __name__ == "__main__":
    main()
