#!/usr/bin/env python3
"""Nenhuma fala vai para o jogo de verdade sem voz e sem Libras.

Confere se cada fala, palavra e letra dos dados tem o arquivo de voz e se cada fala tem o sinal gravado.
No endereço de teste só avisa (o jogo mostra o balão e espera); na main, para a publicação.
Uso: python3 Tools/conferir_midia.py [--so-avisar]
"""
import json
import sys
from pathlib import Path

RAIZ = Path(__file__).resolve().parent.parent
RES = RAIZ / "Assets/_Project/Resources"


def ler(nome: str):
    return json.loads((RES / "Data" / nome).read_text(encoding="utf-8"))


def audios(x):
    """Todos os caminhos de voz citados nos dados, em qualquer campo."""
    if isinstance(x, dict):
        for v in x.values():
            yield from audios(v)
    elif isinstance(x, list):
        for v in x:
            yield from audios(v)
    elif isinstance(x, str) and x.startswith("Voz/"):
        yield x


def main() -> int:
    palavras, letras = ler("palavras.json"), ler("letras.json")
    gravados = {str(p.relative_to(RES).with_suffix("")) for p in (RES / "Voz").rglob("*")
                if p.suffix in (".mp3", ".ogg", ".wav")}
    sem_voz = sorted((set(audios(palavras)) | set(audios(letras))) - gravados)
    sinais = {c["id"] for c in ler("libras.json")["clipes"]}
    sem_libras = [f["id"] for f in palavras["falas"] if "fala_" + f["id"] not in sinais]
    nivel = "warning" if "--so-avisar" in sys.argv else "error"
    for a in sem_voz:
        print(f"::{nivel}::Falta gravar a voz: {a}")
    for f in sem_libras:
        print(f"::{nivel}::Falta gravar a Libras: fala_{f}")
    print(f"{len(gravados)} áudios, {len(sinais)} sinais; falta voz em {len(sem_voz)} e Libras em {len(sem_libras)}")
    return 1 if (sem_voz or sem_libras) and nivel == "error" else 0


if __name__ == "__main__":
    sys.exit(main())
