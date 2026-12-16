"""Deixa as imagens da interface (Resources/UI, Resources/Marca) com largura e altura múltiplas de 4.

No WebGL o Unity só comprime textura (DXT/BC7) com lados múltiplos de 4; as outras ficam cruas
(RGBA 32 bits): um ícone de 256x255 pesava 256 KB, o painel 1,6 MB e o logo da Delumo 2,7 MB.
Este script põe uma bordinha transparente (dividida entre os dois lados, 1 a 3 px) e corrige as
bordas 9-slice e o tamanho em Resources/UI/ui_kit.json, para o desenho ficar igual na tela.

Uso: python3 Tools/ajustar_ui_multiplo4.py
"""
import json
from pathlib import Path

from PIL import Image

RAIZ = Path(__file__).resolve().parents[1]
RES = RAIZ / "Assets/_Project/Resources"
KIT = RES / "UI/ui_kit.json"


def main():
    kit = json.loads(KIT.read_text(encoding="utf-8"))
    mudou = 0
    for arq in sorted(list((RES / "UI").rglob("*.png")) + list((RES / "Marca").glob("*.png"))):
        img = Image.open(arq)
        w, h = img.size
        pw, ph = (-w) % 4, (-h) % 4
        if not pw and not ph:
            continue
        esq, cima = pw // 2, ph // 2
        dir_, baixo = pw - esq, ph - cima
        nova = Image.new("RGBA", (w + pw, h + ph), (0, 0, 0, 0))
        nova.paste(img.convert("RGBA"), (esq, cima))
        nova.save(arq, optimize=True)
        nome = arq.relative_to(RES / "UI").with_suffix("").as_posix() if arq.is_relative_to(RES / "UI") else None
        s = kit["sprites"].get(nome) if nome else None
        if s:
            s["tamanho"] = [w + pw, h + ph]
            if s.get("borda") and any(s["borda"]):
                e, b, d, c = s["borda"]
                s["borda"] = [e + esq, b + baixo, d + dir_, c + cima]
        mudou += 1
        print(f"{arq.relative_to(RES)}: {w}x{h} → {w + pw}x{h + ph}")
    KIT.write_text(json.dumps(kit, ensure_ascii=False, indent=1) + "\n", encoding="utf-8")
    print(f"{mudou} imagens ajustadas")


if __name__ == "__main__":
    main()
