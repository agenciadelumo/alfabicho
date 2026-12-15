"""Monta a pasta Resources/Voz a partir das gravações da Nandinha (uma por clipe).

Entrada: uma pasta com os mp3 (ou wav) gerados no ElevenLabs, com o nome do campo "arquivo"
de Docs/lista_voz.json (silaba_ba.mp3, palavra_baleia.mp3, letra_a_ola.mp3, fala_ola.mp3...).

Para cada clipe: corta o silêncio do começo e do fim, deixa em mono 44.1 kHz e normaliza o
volume (-16 LUFS), para nenhuma fala soar mais alta que outra. Depois:
  • sil_<id>_<n>.mp3 e familia_<s>.mp3  → cópias da sílaba gravada sozinha;
  • soletrar_<id>.mp3                   → sílabas com pausa de 0,75 s + 0,9 s + palavra inteira.

As sílabas (silaba_*) saem 15% mais lentas, sem mudar o tom (rubberband), para a criança
ouvir cada pedaço com calma (pedido da Delumo em 15/12/2026).

Uso: python3 Tools/montar_voz.py <pasta_com_os_mp3>
     python3 Tools/montar_voz.py --remontar   (só refaz os soletrar_ com os mp3 que já estão em Voz)
"""
import json
import shutil
import subprocess
import sys
import tempfile
from pathlib import Path

RAIZ = Path(__file__).resolve().parent.parent
VOZ = RAIZ / "Assets/_Project/Resources/Voz"
PAUSA_SILABA = 0.75
PAUSA_PALAVRA = 0.9
RITMO_SILABA = 0.85  # sílabas 15% mais lentas

# corta silêncio nas pontas (com 40 ms de folga) e normaliza
FILTRO = ("silenceremove=start_periods=1:start_threshold=-45dB:start_silence=0.04,"
          "areverse,silenceremove=start_periods=1:start_threshold=-45dB:start_silence=0.06,areverse,"
          "loudnorm=I=-16:TP=-1.5:LRA=11")


def ff(*args):
    subprocess.run(["ffmpeg", "-hide_banner", "-loglevel", "error", "-y", *args], check=True)


def tratar(origem: Path, destino: Path):
    filtro = FILTRO
    if destino.name.startswith("silaba_"):
        filtro += f",rubberband=tempo={RITMO_SILABA}:pitchq=quality"
    ff("-i", str(origem), "-af", filtro, "-ar", "44100", "-ac", "1", "-c:a", "libmp3lame", "-b:a", "96k", str(destino))


def silencio(seg: float, destino: Path):
    ff("-f", "lavfi", "-i", "anullsrc=r=44100:cl=mono", "-t", f"{seg}", "-c:a", "pcm_s16le", str(destino))


def montar_soletrar(lista) -> int:
    with tempfile.TemporaryDirectory() as tmp:
        tmp = Path(tmp)
        p1, p2 = tmp / "p1.wav", tmp / "p2.wav"
        silencio(PAUSA_SILABA, p1)
        silencio(PAUSA_PALAVRA, p2)
        montados = 0
        for pid, partes in lista["soletrar"].items():
            arqs = [VOZ / (a + ".mp3") for a in partes]
            if not all(a.exists() for a in arqs):
                continue
            sequencia = []
            for i, a in enumerate(arqs):
                w = tmp / f"{pid}_{i}.wav"
                ff("-i", str(a), "-ar", "44100", "-ac", "1", "-c:a", "pcm_s16le", str(w))
                sequencia.append(w)
                if i < len(arqs) - 2:
                    sequencia.append(p1)
                elif i == len(arqs) - 2:
                    sequencia.append(p2)
            txt = tmp / f"{pid}.txt"
            txt.write_text("".join(f"file '{w}'\n" for w in sequencia))
            ff("-f", "concat", "-safe", "0", "-i", str(txt), "-c:a", "libmp3lame", "-b:a", "96k",
               str(VOZ / f"soletrar_{pid}.mp3"))
            montados += 1
    return montados


def main():
    if len(sys.argv) < 2:
        print(__doc__)
        sys.exit(1)
    lista = json.loads((RAIZ / "Docs/lista_voz.json").read_text(encoding="utf-8"))
    if sys.argv[1] == "--remontar":
        print(f"{montar_soletrar(lista)} soletrações montadas.")
        return
    entrada = Path(sys.argv[1])
    VOZ.mkdir(parents=True, exist_ok=True)

    faltando = []
    for c in lista["clipes"]:
        src = next((entrada / (c["arquivo"] + ext) for ext in (".wav", ".mp3")
                    if (entrada / (c["arquivo"] + ext)).exists()), None)
        if src is None:
            faltando.append(c["arquivo"])
            continue
        dst = VOZ / (c["arquivo"] + ".mp3")
        if not dst.exists() or dst.stat().st_mtime < src.stat().st_mtime:
            tratar(src, dst)

    for destino, origem in lista["copias"].items():
        o = VOZ / (origem + ".mp3")
        if o.exists():
            shutil.copyfile(o, VOZ / (destino + ".mp3"))

    montados = montar_soletrar(lista)

    print(f"{len(lista['clipes']) - len(faltando)} clipes tratados, {len(lista['copias'])} cópias, "
          f"{montados} soletrações montadas.")
    if faltando:
        print(f"Faltam {len(faltando)}: {', '.join(faltando[:15])}{' ...' if len(faltando) > 15 else ''}")


if __name__ == "__main__":
    main()
