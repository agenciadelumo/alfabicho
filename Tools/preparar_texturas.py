"""
Prepara as figuras 3D para o navegador (WebGL) ficarem comprimidas.

Por que: no WebGL a textura só é comprimida (DXT + crunch) quando largura e altura são
múltiplas de 4 em todos os níveis de mipmap, o que na prática exige potência de 2.
As figuras 3D têm tamanhos soltos (ex.: 475x800, 512x511), então o Unity as guardava
sem compressão: 449 MB de textura e um arquivo de 182 MB para baixar (15/12/2026).

O que faz: põe cada PNG de Bichos/, Letras/, Mascote/ e Palavras/ numa tela transparente
quadrada em potência de 2 (1024 ou 512), com o desenho no canto de cima à esquerda, e grava
o recorte do desenho em Resources/Data/recortes.json. No jogo, Arte.Carregar recria o sprite
só com o recorte, então nada muda na tela.

Pode rodar de novo à vontade: figura já preparada (registrada no recortes.json e já no
tamanho certo) fica como está. Figura nova ou refeita entra sozinha.

    python3 Tools/preparar_texturas.py
"""
import json
from pathlib import Path

from PIL import Image

RAIZ = Path(__file__).resolve().parent.parent / "Assets/_Project/Resources"
PASTAS = ["Bichos", "Letras", "Mascote", "Palavras"]
MANIFESTO = RAIZ / "Data/recortes.json"


def pot(n):
    p = 1
    while p < n:
        p *= 2
    return p


def main():
    antigos = {}
    if MANIFESTO.exists():
        for it in json.loads(MANIFESTO.read_text(encoding="utf-8"))["itens"]:
            antigos[it["id"]] = it
    itens, novos = [], 0
    for pasta in PASTAS:
        for f in sorted((RAIZ / pasta).glob("*.png")):
            ident = f"{pasta}/{f.stem}"
            im = Image.open(f)
            w, h = im.size
            ant = antigos.get(ident)
            if ant and w == h == pot(w) and ant["caixa"] == w:
                itens.append(ant)  # já preparada
                continue
            caixa = pot(max(w, h))
            tela = Image.new("RGBA", (caixa, caixa), (0, 0, 0, 0))
            tela.paste(im.convert("RGBA"), (0, 0))
            tela.save(f, optimize=True)
            # recorte em coordenadas do Unity (origem embaixo à esquerda)
            itens.append({"id": ident, "x": 0, "y": caixa - h, "w": w, "h": h, "caixa": caixa})
            novos += 1
    MANIFESTO.write_text(json.dumps({"itens": itens}, ensure_ascii=False, indent=0) + "\n", encoding="utf-8")
    print(f"{len(itens)} figuras no manifesto, {novos} preparadas agora")


if __name__ == "__main__":
    main()
