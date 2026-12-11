"""Recorta os áudios "soletrar_<id>.mp3" em sílabas e palavra.

Cada arquivo de soletração tem N sílabas separadas por pausas e, no fim, a palavra
inteira. Este script acha as pausas (ffmpeg silencedetect), confere que há N+1
trechos de fala e grava:
    Voz/sil_<id>_<n>.mp3   (cada sílaba)
    Voz/palavra_<id>.mp3   (palavra inteira)
Também normaliza o volume de todos (loudnorm), para nada soar mais alto que o resto.

Uso:  python3 Tools/recortar_voz.py            (processa todos)
      python3 Tools/recortar_voz.py pipoca bola (só alguns)
"""
import json
import re
import subprocess
import sys
from pathlib import Path

RAIZ = Path(__file__).resolve().parent.parent
VOZ = RAIZ / "Assets/_Project/Resources/Voz"
DADOS = RAIZ / "Assets/_Project/Resources/Data/palavras.json"
MARGEM = 0.06  # segundos de folga antes/depois de cada trecho


def duracao(arq: Path) -> float:
    out = subprocess.run(["ffprobe", "-v", "error", "-show_entries", "format=duration", "-of", "csv=p=0", str(arq)],
                         capture_output=True, text=True).stdout
    return float(out.strip())


def trechos_de_fala(arq: Path, limiar_db: int, min_silencio: float):
    log = subprocess.run(["ffmpeg", "-hide_banner", "-i", str(arq), "-af",
                          f"silencedetect=n={limiar_db}dB:d={min_silencio}", "-f", "null", "-"],
                         capture_output=True, text=True).stderr
    inicios = [float(x) for x in re.findall(r"silence_start: ([\d.]+)", log)]
    fins = [float(x) for x in re.findall(r"silence_end: ([\d.]+)", log)]
    total = duracao(arq)
    # fala = intervalos entre silêncios
    falas, cursor = [], 0.0
    for ini, fim in zip(inicios, fins + [total]):
        if ini - cursor > 0.05:
            falas.append((cursor, ini))
        cursor = fim
    if total - cursor > 0.05:
        falas.append((cursor, total))
    return falas, total


def cortar(arq: Path, ini: float, fim: float, saida: Path, total: float):
    ini = max(0.0, ini - MARGEM)
    fim = min(total, fim + MARGEM)
    dur = fim - ini
    filtro = (f"afade=t=in:d=0.02,afade=t=out:st={max(0.0, dur - 0.04):.3f}:d=0.04,"
              "loudnorm=I=-16:TP=-1.5:LRA=11")
    subprocess.run(["ffmpeg", "-y", "-loglevel", "error", "-ss", f"{ini:.3f}", "-t", f"{dur:.3f}", "-i", str(arq),
                    "-af", filtro, "-ar", "44100", "-ac", "1", "-b:a", "96k", str(saida)], check=True)


def processar(p: dict) -> bool:
    arq = VOZ / f"soletrar_{p['id']}.mp3"
    if not arq.exists():
        print(f"  falta {arq.name}")
        return False
    n = len(p["silabas"])
    # tenta alguns ajustes até achar exatamente N sílabas + a palavra
    for limiar in (-40, -35, -45, -30, -50):
        for min_sil in (0.25, 0.18, 0.35):
            falas, total = trechos_de_fala(arq, limiar, min_sil)
            if len(falas) == n + 1:
                for i in range(n):
                    cortar(arq, *falas[i], VOZ / f"sil_{p['id']}_{i + 1}.mp3", total)
                cortar(arq, *falas[n], VOZ / f"palavra_{p['id']}.mp3", total)
                return True
    print(f"  ATENÇÃO {p['id']}: esperava {n + 1} trechos, achei {len(falas)} — revisar/gerar de novo")
    return False


def main():
    dados = json.loads(DADOS.read_text(encoding="utf-8"))
    filtro = set(sys.argv[1:])
    ok = falhas = 0
    for p in dados["palavras"]:
        if filtro and p["id"] not in filtro:
            continue
        if processar(p):
            ok += 1
        else:
            falhas += 1
    print(f"{ok} palavras recortadas, {falhas} com problema")


if __name__ == "__main__":
    main()
