#!/usr/bin/env bash
# Comprime os vídeos HappyWan (masters em Art/_Fontes/videos) para o jogo:
# H.264 1080p 24fps, sem áudio, faststart (começa a tocar antes de baixar tudo no WebGL).
set -euo pipefail
cd "$(dirname "$0")/.."
mkdir -p Assets/StreamingAssets/Videos
for f in Art/_Fontes/videos/*.mp4; do
  n=$(basename "$f")
  out="Assets/StreamingAssets/Videos/$n"
  [ -f "$out" ] && [ "$out" -nt "$f" ] && continue
  ffmpeg -hide_banner -loglevel error -y -i "$f" -an -c:v libx264 -preset slow -crf 22 \
    -profile:v high -level 4.1 -pix_fmt yuv420p -movflags +faststart "$out"
  echo "$n: $(du -h "$f" | cut -f1) -> $(du -h "$out" | cut -f1)"
done
