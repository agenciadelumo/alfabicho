"""Recorta uma folha de sprites em grade (fundo branco) em PNGs com fundo transparente.

Uso:
  python3 Tools/recortar_sprites.py <imagem> <colunas> <linhas> <pasta_saida> nome1 nome2 ...

Remove o fundo claro e sem cor (branco e sombra cinza) ligado às bordas de cada
célula, recorta pelo contorno do desenho com margem e suaviza a borda.
"""
import sys
from pathlib import Path

import numpy as np
from PIL import Image, ImageFilter
from scipy import ndimage


def remover_fundo(rgb: np.ndarray) -> np.ndarray:
    """Devolve a máscara alfa (0-255) do desenho."""
    r, g, b = [rgb[..., i].astype(int) for i in range(3)]
    mx = np.maximum(np.maximum(r, g), b)
    mn = np.minimum(np.minimum(r, g), b)
    saturacao = (mx - mn) / np.maximum(mx, 1)
    parece_fundo = (mx > 190) & (saturacao < 0.12)
    rotulos, _ = ndimage.label(parece_fundo)
    borda = np.unique(np.concatenate([rotulos[0], rotulos[-1], rotulos[:, 0], rotulos[:, -1]]))
    fundo = np.isin(rotulos, borda[borda > 0])
    desenho = ~fundo
    # Fica só com o maior pedaço do desenho e o que estiver bem perto dele.
    rot, n = ndimage.label(ndimage.binary_dilation(desenho, iterations=6))
    if n > 1:
        tamanhos = ndimage.sum(desenho, rot, range(1, n + 1))
        desenho &= rot == (int(np.argmax(tamanhos)) + 1)
    desenho = ndimage.binary_fill_holes(desenho)
    alfa = Image.fromarray((desenho * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(1.2))
    return np.array(alfa)


def main() -> None:
    img_path, cols, linhas, saida, *nomes = sys.argv[1:]
    cols, linhas = int(cols), int(linhas)
    img = Image.open(img_path).convert("RGB")
    W, H = img.size
    Path(saida).mkdir(parents=True, exist_ok=True)
    for i, nome in enumerate(nomes):
        c, l = i % cols, i // cols
        celula = img.crop((c * W // cols, l * H // linhas, (c + 1) * W // cols, (l + 1) * H // linhas))
        rgb = np.array(celula)
        alfa = remover_fundo(rgb)
        ys, xs = np.where(alfa > 10)
        if len(xs) == 0:
            print(f"  ! {nome}: nada encontrado")
            continue
        m = 12
        x0, x1 = max(xs.min() - m, 0), min(xs.max() + m, rgb.shape[1])
        y0, y1 = max(ys.min() - m, 0), min(ys.max() + m, rgb.shape[0])
        rgba = np.dstack([rgb, alfa])[y0:y1, x0:x1]
        destino = Path(saida) / f"{nome}.png"
        Image.fromarray(rgba, "RGBA").save(destino, optimize=True)
        print(f"  {destino.name}: {x1 - x0}x{y1 - y0}")


if __name__ == "__main__":
    main()
