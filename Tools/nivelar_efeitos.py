"""Nivela o volume dos efeitos sonoros (Resources/SFX), que vieram de gerações diferentes e com
volumes muito diferentes (o acerto ficava uns 40 dB acima do virar de carta e da estrela).

Mede o pico e o RMS máximo em janelas de 100 ms (efeitos curtos não têm LUFS integrado confiável)
e aplica um ganho para o RMS máximo chegar ao alvo, sem deixar o pico passar do teto:
  efeitos comuns:  RMS -22 dBFS, pico até -3 dBFS (um pouco abaixo da voz, que é -16 LUFS)
  *_suave (Modo Calmo): RMS -28 dBFS, pico até -9 dBFS (e o jogo ainda toca a 60%)
  transicao (toca a cada troca de tela) e erro: mais baixos, -26 dBFS.
Sai MP3 mono 44,1 kHz 128 kbps com o mesmo nome (o .meta do Unity continua valendo).

Uso: python3 Tools/nivelar_efeitos.py [--aplicar]   (sem --aplicar, só mostra o que faria)
"""
import math
import subprocess
import sys
import tempfile
from pathlib import Path

import numpy as np

RAIZ = Path(__file__).resolve().parents[1]
SFX = RAIZ / "Assets/_Project/Resources/SFX"
ALVOS = {"transicao": -26.0, "erro": -26.0}


def medir(arq: Path):
    raw = subprocess.run(["ffmpeg", "-v", "error", "-i", str(arq), "-f", "f32le", "-ac", "1", "-ar", "44100", "-"],
                         capture_output=True, check=True).stdout
    x = np.frombuffer(raw, dtype=np.float32)
    w = 4410
    n = max(1, len(x) // w)
    rms = max(math.sqrt(float(np.mean(x[i * w:(i + 1) * w] ** 2)) + 1e-12) for i in range(n))
    pico = float(np.max(np.abs(x))) + 1e-12
    return 20 * math.log10(rms), 20 * math.log10(pico)


def main():
    aplicar = "--aplicar" in sys.argv
    for arq in sorted(SFX.glob("*.mp3")):
        nome = arq.stem
        suave = nome.endswith("_suave")
        alvo = -28.0 if suave else ALVOS.get(nome, -22.0)
        teto = -9.0 if suave else -3.0
        rms, pico = medir(arq)
        ganho = min(alvo - rms, teto - pico)
        print(f"{nome:22s} RMS {rms:6.1f} → {rms + ganho:6.1f}   pico {pico:6.1f} → {pico + ganho:6.1f}   ganho {ganho:+5.1f} dB")
        if aplicar and abs(ganho) >= 1.0:  # menos de 1 dB é só a diferença da recodificação
            filtro = f"volume={ganho:.2f}dB"
            if ganho > 10:
                # muito ganho também sobe o chiado do fim: corta o rabo que fica 12 dB abaixo do pico do som
                corte = rms + ganho - 12
                filtro += (f",areverse,silenceremove=start_periods=1:start_threshold={corte:.0f}dB:start_silence=0.02,"
                           "areverse,afade=t=in:d=0.002")
            with tempfile.TemporaryDirectory() as tmp:
                meio = Path(tmp) / "meio.wav"
                saida = Path(tmp) / arq.name
                subprocess.run(["ffmpeg", "-v", "error", "-y", "-i", str(arq), "-af", filtro, "-c:a", "pcm_f32le", str(meio)], check=True)
                dur = float(subprocess.run(["ffprobe", "-v", "error", "-show_entries", "format=duration", "-of", "csv=p=0", str(meio)],
                                           capture_output=True, text=True, check=True).stdout)
                # fim suave de 40 ms (sem estalo no corte)
                subprocess.run(["ffmpeg", "-v", "error", "-y", "-i", str(meio), "-af", f"afade=t=out:st={max(0.0, dur - 0.04):.3f}:d=0.04",
                                "-ac", "1", "-ar", "44100", "-c:a", "libmp3lame", "-b:a", "128k", str(saida)], check=True)
                arq.write_bytes(saida.read_bytes())


if __name__ == "__main__":
    main()
