#!/usr/bin/env python3
"""Extrai componentes de UI de folhas geradas (fundo branco) em PNGs transparentes.

Método (inspirado no fluxo "concept -> component sheets -> extraction" da skill
SpriteCook UI kits): o fundo branco conectado à borda vira transparente, cada
componente conexo vira um sprite recortado, nomeado em ordem de leitura.

Uso:
  python3 Tools/extrair_ui.py <folha.png> <pasta_saida> nome1 nome2 ...
Os nomes seguem a ordem linha-a-linha (de cima p/ baixo, esquerda p/ direita).
Use "_" para descartar um componente.
"""
import sys, os
import numpy as np
from PIL import Image
from scipy import ndimage

LIMIAR_BRANCO = 236      # canal mínimo para considerar "branco de fundo"
AREA_MIN = 2500          # ignora sujeirinhas
MARGEM = 6


def extrair(caminho, saida, nomes, escala=1.0):
    im = Image.open(caminho).convert("RGB")
    a = np.asarray(im).astype(np.int16)
    branco = (a.min(axis=2) >= LIMIAR_BRANCO)
    # fundo = branco conectado à borda
    rot, _ = ndimage.label(branco)
    bordas = set(np.unique(np.concatenate([rot[0], rot[-1], rot[:, 0], rot[:, -1]]))) - {0}
    fundo = np.isin(rot, list(bordas))
    frente = ~fundo
    # agrupa partes próximas (ex.: ondas do alto-falante) num só componente
    grupos, n = ndimage.label(ndimage.binary_dilation(frente, iterations=10))
    lab = np.where(frente, grupos, 0)
    objs = ndimage.find_objects(lab)
    comps = []
    for i, sl in enumerate(objs):
        area = (lab[sl] == i + 1).sum()
        if area < AREA_MIN:
            continue
        y0, y1, x0, x1 = sl[0].start, sl[0].stop, sl[1].start, sl[1].stop
        comps.append((y0, y1, x0, x1, i + 1))
    # ordem de leitura: agrupa por linhas (centros verticais próximos)
    comps.sort(key=lambda c: (c[0] + c[1]) / 2)
    linhas, atual = [], []
    for c in comps:
        cy = (c[0] + c[1]) / 2
        if atual and abs(cy - np.mean([(d[0] + d[1]) / 2 for d in atual])) > 0.5 * max(d[1] - d[0] for d in atual + [c]):
            linhas.append(atual); atual = []
        atual.append(c)
    if atual:
        linhas.append(atual)
    ordenados = [c for l in linhas for c in sorted(l, key=lambda c: c[2])]
    print(f"{caminho}: {len(ordenados)} componentes, {len(nomes)} nomes")
    if len(ordenados) != len(nomes):
        for k, c in enumerate(ordenados):
            print("  ", k, "y", c[0], c[1], "x", c[2], c[3])
        raise SystemExit("quantidade de nomes não confere")

    # alfa suave na borda: distância ao branco dentro de uma faixa de 2px
    dist_branco = (255 - a.min(axis=2)).clip(0, 255).astype(np.float32)
    os.makedirs(saida, exist_ok=True)
    rgba = np.dstack([np.asarray(im), np.zeros(a.shape[:2], np.uint8)])
    for nome, (y0, y1, x0, x1, idx) in zip(nomes, ordenados):
        if nome == "_":
            continue
        m = lab == idx
        nucleo = ndimage.binary_erosion(m, iterations=2)
        faixa = m & ~nucleo
        alfa = np.zeros(m.shape, np.float32)
        alfa[nucleo] = 255
        alfa[faixa] = np.clip(dist_branco[faixa] * 4.0, 0, 255)
        Y0, Y1 = max(0, y0 - MARGEM), min(a.shape[0], y1 + MARGEM)
        X0, X1 = max(0, x0 - MARGEM), min(a.shape[1], x1 + MARGEM)
        out = rgba[Y0:Y1, X0:X1].copy()
        out[..., 3] = alfa[Y0:Y1, X0:X1].astype(np.uint8)
        # descontamina o branco da franja (premultiplica para longe do branco)
        f = out[..., 3:4].astype(np.float32) / 255.0
        cor = out[..., :3].astype(np.float32)
        with np.errstate(divide="ignore", invalid="ignore"):
            limpa = np.where(f > 0.02, (cor - 255 * (1 - f)) / np.maximum(f, 0.02), cor)
        out[..., :3] = np.clip(limpa, 0, 255).astype(np.uint8)
        img = Image.fromarray(out, "RGBA")
        if escala != 1.0:
            img = img.resize((max(1, int(img.width * escala)), max(1, int(img.height * escala))), Image.LANCZOS)
        img.save(os.path.join(saida, nome + ".png"), optimize=True)
        print(f"  {nome}.png {img.size}")


if __name__ == "__main__":
    if len(sys.argv) < 4:
        print(__doc__); sys.exit(1)
    extrair(sys.argv[1], sys.argv[2], sys.argv[3:])
