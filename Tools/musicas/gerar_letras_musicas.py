#!/usr/bin/env python3
"""Rascunho das letras das 26 músicas das letras (uma por bicho), no modelo da música-piloto da B.

Regras (CLAUDE.md e Docs/PROPOSTA_v2.md, item 4):
- só a Pipoca fala: a canção é cantada por uma narradora, sempre na 3ª pessoa ("Olha a Bia, a baleia!
  Ela é a letra B!"); nenhuma linha na 1ª pessoa de um bicho;
- só palavras do banco da letra e só o que a fase ensina (a família de sílabas da casa);
- estrutura previsível: Verso 1, Refrão, Verso 2, Refrão, Final; uma sílaba por batida;
- K, W e Y têm poucas palavras e ganham só um jingle curto;
- nunca nome nem trecho de cantiga existente (termos do Eleven Music).

As letras são um RASCUNHO: uma pessoa da Delumo revisa, ajusta e assina (Lei 9.610/98, art. 11).

Saída: Tools/musicas/letras_musicas.json e Docs/Musicas_das_letras.md
Uso: python3 Tools/musicas/gerar_letras_musicas.py
"""
import json
import os
import re
import sys

RAIZ = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
DADOS = os.path.join(RAIZ, "Assets", "_Project", "Resources", "Data")

sys.path.insert(0, os.path.join(RAIZ, "Tools"))
from gerar_lista_voz import NOMES_LETRAS, VOZ_PALAVRA  # noqa: E402  (grafias aprovadas na revisão da voz)

# Quem canta (pedido da Delumo, 24/12/2026): alterna a voz feminina do piloto com uma voz masculina
# de adulto com timbre de menino. A canção segue na 3ª pessoa: quem canta não é o bicho.
CANTORES = {
    "feminina": "one warm, clear, friendly young female voice",
    "menino": "one cheerful adult male singer with a light, bright, boyish, childlike high voice",
}

PROMPT = ("Gentle acoustic children's song in Brazilian Portuguese, sung by {cantor} "
          "with very clear diction, one syllable per beat and the stressed syllable on the strong "
          "beat. Acoustic guitar, ukulele, soft shaker and glockenspiel, about 92 BPM, calm and cheerful, steady "
          "volume all the way through, no drums, no sudden sounds, soft gentle ending.")
PROMPT_JINGLE = ("Short gentle acoustic children's jingle in Brazilian Portuguese, sung by {cantor} "
                 "with very clear diction, one syllable per beat. Ukulele, soft shaker and "
                 "glockenspiel, about 92 BPM, calm and cheerful, steady volume, no drums, no sudden sounds, soft ending.")

VOGAIS = {  # como a vogal é cantada (igual ao som da letra no jogo)
    "A": "a, a, a", "E": "é, é, é", "I": "i, i, i", "O": "ô, ô, ô", "U": "u, u, u",
}
JINGLES = {
    "K": ("cá", "Kiwi, karatê,"),
    "W": ("u", "Wombat, wombat,"),
    "Y": ("i", "Yak, yak, yak,"),
}


def carregar():
    letras = json.load(open(os.path.join(DADOS, "letras.json"), encoding="utf-8"))
    letras = letras["letras"] if isinstance(letras, dict) else letras
    pal = json.load(open(os.path.join(DADOS, "palavras.json"), encoding="utf-8"))
    pal = pal["palavras"] if isinstance(pal, dict) else pal
    return letras, {p["id"]: p for p in pal}


def para_cantar(texto, L):
    """Letra que vai para o gerador: nome da letra por extenso e grafias aprovadas na revisão da voz."""
    nome = NOMES_LETRAS[L].lower()
    linhas = []
    for t in texto.split("\n"):
        if not t.startswith("["):
            t = re.sub(rf"\b{L}, {L}, {L}\b", f"{nome}, {nome}, {nome}", t)
            t = re.sub(rf"(?<=letra ){L}\b|(?<=com ){L}\b|^{L}(?= de )|(?<=, ){L}(?=!)|(?<=^O ){L}\b", nome, t)
            t = t.replace("com o U:", "com o ú:")
            if L == "H":
                t = re.sub("ha, he, hi, ho, hu", "á, ê, í, ó, ú", t, flags=re.I)
            for a, b in {**VOZ_PALAVRA, "quati": "quatí", "narval": "narvál"}.items():
                t = re.sub(rf"\b{a}\b", b, t)
            t = t[:1].upper() + t[1:] if t[:1] and linhas and linhas[-1].startswith("[") else t
        linhas.append(t)
    return "\n".join(linhas)


def verso2(l, pal):
    animal = l["animal"]
    outras = [pal[w] for w in l["palavras"] if w != animal and w in pal]
    if len(outras) < 2 and animal in pal:
        outras.append(pal[animal])
    # palavra inteira: com hífen ("bo-ne-ca") a cantora errou a pronúncia no piloto do B
    ws = [p["texto"].lower() for p in outras[:5]]
    if len(ws) >= 5:
        linhas = [f"{ws[0]}, {ws[1]}, {ws[2]},", f"{ws[3]} e {ws[4]} também!"]
    elif len(ws) == 4:
        linhas = [f"{ws[0]}, {ws[1]},", f"{ws[2]} e {ws[3]} também!"]
    elif len(ws) == 3:
        linhas = [f"{ws[0]}, {ws[1]}", f"e {ws[2]} também!"]
    else:
        linhas = [f"{ws[0]}", f"e {ws[1]} também!"]
    linhas[0] = linhas[0][0].upper() + linhas[0][1:]
    return linhas


def letra_musica(l, pal):
    L = l["letra"]
    ela = l["artigo"] == "a"
    art = "a" if ela else "o"
    animal = pal[l["animal"]]["texto"] if l["animal"] in pal else l["animal"]
    nome = l["nome"]
    abre = [f"Olha {art} {nome}, {art} {animal}!", f"{'Ela' if ela else 'Ele'} é a letra {L}!"]

    if L in JINGLES:
        som, refrao = JINGLES[L]
        return "\n".join([
            "[Verso]", *abre, f"O {L} veio de longe", f"e faz {som}, de {animal}!", "",
            "[Refrão]", refrao, f"{L}, {L}, {L}!", "",
            "[Final]", *abre,
        ]), 35

    fam = ", ".join(l["familia"])
    Fam = fam[0].upper() + fam[1:]
    if L in VOGAIS:
        faz = f"A letra {L} faz {VOGAIS[L]}"
        fam_linha = f"{Fam}, {fam}!"
    elif L == "H":
        faz = "O H é mudinho, não faz som"
        fam_linha = f"{Fam}!"
    elif L == "Q":
        faz = f"O Q anda com o U: {fam}"
        fam_linha = f"{Fam}!"
    elif L == "C":
        # "ca, co, cu" fica como no jogo, mas sem a linha que repete a família sozinha
        faz = f"O C faz {fam}"
        fam_linha = "Casa, coruja, cama!"
    else:
        faz = f"O {L} faz {fam}"
        fam_linha = f"{Fam}!"
    refrao = [f"{faz}!", fam_linha, f"{faz},", f"de {animal}!"]
    v2 = verso2(l, pal)
    return "\n".join([
        "[Verso 1]", *abre, f"{L}, {L}, {L}, de {animal},", f"vem cantar com {art} {nome}, vem!", "",
        "[Refrão]", *refrao, "",
        "[Verso 2]", *v2, f"Tudo isso começa com {L},", f"{L} de {nome}, de {animal}, {L}!", "",
        "[Refrão]", *refrao, "",
        "[Final]", *abre,
    ]), 75


def main():
    letras, pal = carregar()
    saida, md = [], []
    md.append("# Músicas das letras: rascunho das letras\n")
    md.append("Gerado por `Tools/musicas/gerar_letras_musicas.py` a partir do banco de palavras do jogo. "
              "**É rascunho:** uma pessoa da Delumo revisa, ajusta e assina cada letra antes de gerar "
              "(autoria humana, Lei 9.610/98, art. 11). Cantadas por um narrador ou narradora, sempre na 3ª pessoa "
              "(só a Pipoca fala). Modelo: ElevenLabs Music v2.5, `lyrics_type: custom`.\n")
    md.append(f"Estilo (igual para todas): {PROMPT.format(cantor='<cantor>')}\n\n"
              f"Cantor, alternando a cada letra: {CANTORES}. O texto enviado ao gerador (`letra_voz` no JSON) "
              "traz o nome da letra por extenso.\n")
    md.append("Pontos para a revisão humana: no C, o \"ca, co, cu\" é o mesmo do jogo, mas a linha que repetia a "
              "família sozinha virou palavras; no H, a cantora não pode aspirar o \"ha\" (o H é mudo); "
              "no K, W e Y, o nome da letra repetido (\"cá\", \"dáblio\", \"ípsilon\"); e o \"B, B, B, de baleia\" "
              "(nome da letra em série) apontado na PROPOSTA_v2.\n")
    for i, l in enumerate(sorted(letras, key=lambda x: x["letra"])):
        texto, dur = letra_musica(l, pal)
        cantor = "menino" if i % 2 == 0 else "feminina"
        base = PROMPT_JINGLE if dur < 60 else PROMPT
        saida.append({
            "letra": l["letra"], "arquivo": f"musica_{l['letra'].lower()}",
            "duracao": dur, "cantor": cantor, "prompt": base.format(cantor=CANTORES[cantor]),
            "letra_cancao": texto, "letra_voz": para_cantar(texto, l["letra"]),
        })
        md.append(f"## {l['letra']}: {l['nome']} ({dur} s, voz {cantor})\n\n```\n{texto}\n```\n")
    json.dump(saida, open(os.path.join(RAIZ, "Tools", "musicas", "letras_musicas.json"), "w", encoding="utf-8"),
              ensure_ascii=False, indent=1)
    open(os.path.join(RAIZ, "Docs", "Musicas_das_letras.md"), "w", encoding="utf-8").write("\n".join(md))
    print(len(saida), "letras;", sum(1 for s in saida if s["duracao"] == 75), "de 75 s e",
          sum(1 for s in saida if s["duracao"] < 60), "jingles")


if __name__ == "__main__":
    main()
