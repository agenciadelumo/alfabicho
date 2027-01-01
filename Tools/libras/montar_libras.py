"""Transforma as gravações do avatar do VLibras (gravar_libras.js) nos arquivos do jogo.

  StreamingAssets/Libras/<id>.mp4   vídeo de cada sinal (H.264, quadrado, sem áudio, cortado no sinal)
  Resources/Data/libras.json        manifesto (o jogo só toca o que está aqui; duração de cada sinal)
  Resources/Libras/Maos/<L>.png     a mão de cada letra do alfabeto manual (quadro do meio de letra_<l>)
  Resources/Libras/avatar.png       o avatar parado (quando não está sinalizando)

Uso: python3 Tools/libras/montar_libras.py <pasta de saída do gravar_libras.js> [avatar]
"""
import json
import subprocess
import sys
from pathlib import Path

RAIZ = Path(__file__).resolve().parents[2]
VIDEOS = RAIZ / "Assets/StreamingAssets/Libras"
MAOS = RAIZ / "Assets/_Project/Resources/Libras/Maos"
LADO = 360
ANTES, DEPOIS = 0.12, 0.35  # folga antes e depois do sinal (em segundos do vídeo final)
# o avatar fica no meio e embaixo da captura: recorte quadrado do tronco (cabeça às mãos abertas)
RECORTE = "crop=iw*0.68:iw*0.68:iw*0.16:ih*0.19"
# dentro do recorte do tronco, a mão das letras (o avatar faz o alfabeto manual na altura do peito)
RECORTE_MAO = RECORTE + ",crop=iw*0.52:iw*0.52:iw*0.06:ih*0.33"



def ff(*args):
    subprocess.run(["ffmpeg", "-hide_banner", "-loglevel", "error", "-y", *args], check=True)


def duracao(arq: Path) -> float:
    r = subprocess.run(["ffprobe", "-v", "error", "-show_entries", "format=duration", "-of", "csv=p=0", str(arq)],
                       capture_output=True, text=True, check=True)
    return float(r.stdout.strip())


def main():
    if len(sys.argv) < 2:
        print(__doc__)
        sys.exit(1)
    pasta = Path(sys.argv[1])
    avatar = sys.argv[2] if len(sys.argv) > 2 else "guga"
    meta = json.loads((pasta / "gravacoes.json").read_text(encoding="utf-8"))
    VIDEOS.mkdir(parents=True, exist_ok=True)
    MAOS.mkdir(parents=True, exist_ok=True)

    clipes = []
    for cid, m in sorted(meta.items()):
        webm = pasta / "webm" / f"{cid}.webm"
        if not webm.exists():
            continue
        acel = m.get("acelerar", 1.0)  # gravado em câmera lenta: volta à velocidade (com mais quadros)
        ini = max(0.0, m["inicio"] - ANTES * acel)
        fim = m["fim"] + DEPOIS * acel
        mp4 = VIDEOS / f"{cid}.mp4"
        if not mp4.exists() or mp4.stat().st_mtime < webm.stat().st_mtime:
            ff("-i", str(webm), "-ss", f"{ini:.3f}", "-to", f"{fim:.3f}", "-an",
               "-vf", f"{RECORTE},setpts=(PTS-STARTPTS)/{acel},scale={LADO}:{LADO}:flags=lanczos,fps=30,format=yuv420p",
               "-c:v", "libx264", "-profile:v", "baseline", "-level", "3.1", "-preset", "slow", "-crf", "30",
               "-movflags", "+faststart", str(mp4))
        clipes.append({"id": cid, "texto": m["texto"], "glosa": m["glosa"], "seg": round(duracao(mp4), 2)})

        # a mão da letra: quadro do meio do sinal (a configuração de mão está formada)
        if cid.startswith("letra_") and len(cid) == len("letra_a"):
            meio = (m["inicio"] + m["fim"]) / 2
            ff("-ss", f"{meio:.3f}", "-i", str(webm), "-frames:v", "1",
               "-vf", f"{RECORTE_MAO},scale=400:400:flags=lanczos", str(MAOS / f"{cid[-1].upper()}.png"))

    # o avatar parado: primeiro quadro de uma fala qualquer (antes de começar a sinalizar)
    ref = pasta / "webm" / "fala_ola.webm"
    if ref.exists():
        ff("-i", str(ref), "-frames:v", "1", "-vf", f"{RECORTE},scale={LADO * 2}:{LADO * 2}:flags=lanczos",
           str(RAIZ / "Assets/_Project/Resources/Libras/avatar.png"))

    # grava só os sinais novos? os que já estavam na lista (e ainda têm vídeo) continuam nela
    destino = RAIZ / "Assets/_Project/Resources/Data/libras.json"
    if destino.exists():
        juntos = {c["id"]: c for c in json.loads(destino.read_text(encoding="utf-8"))["clipes"]}
        juntos.update({c["id"]: c for c in clipes})
        clipes = [juntos[k] for k in sorted(juntos) if (VIDEOS / f"{k}.mp4").exists()]

    manifesto = {
        "versao": 1,
        "avatar": avatar,
        "origem": "Suíte VLibras (UFPB / Governo Federal), LGPL-3.0 — https://github.com/spbgovbr-vlibras",
        "clipes": clipes,
    }
    destino.write_text(
        json.dumps(manifesto, ensure_ascii=False, indent=1), encoding="utf-8")
    tam = sum(f.stat().st_size for f in VIDEOS.glob("*.mp4")) / 1e6
    print(f"{len(clipes)} sinais · {tam:.1f} MB em StreamingAssets/Libras")


if __name__ == "__main__":
    main()
