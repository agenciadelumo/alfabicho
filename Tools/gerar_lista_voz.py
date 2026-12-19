"""Gera a lista de locuções do Alfabicho (voz Nandinha, ElevenLabs eleven_v4).

O texto de cada clipe é o que vai para a voz. Ele pode ser diferente do texto mostrado no jogo
(letras.json): nas famílias silábicas ("O D faz da, de, di...") as sílabas vão com acento
(dá, dê, dí, dô, dú), senão a voz lê "di" como "dji" e "te" como "ti" (auditoria de 16/12/2026).

Regra da soletração: CADA SÍLABA é gravada sozinha, num áudio próprio, e depois o
Tools/montar_voz.py junta as sílabas (com pausas) e a palavra inteira no
"soletrar_<id>.mp3". Assim a separação fica perfeita, sem depender de recorte.

Saída: Docs/lista_voz.json
    clipes:  [{arquivo, texto, tipo}]   o que precisa ser gerado no ElevenLabs
    copias:  {destino: origem}          sil_<id>_<n> / familia_<s> → silaba_<forma>
    soletrar:{id: [silabas..., palavra]}

Uso: python3 Tools/gerar_lista_voz.py
"""
import json
import re
import unicodedata
from pathlib import Path

RAIZ = Path(__file__).resolve().parent.parent
DADOS = RAIZ / "Assets/_Project/Resources/Data"

VOGAIS = "aeiou"
AGUDO = {"a": "á", "e": "ê", "i": "í", "o": "ô", "u": "ú"}  # e/o fechados quando a sílaba vem sem acento
JA_ACENTUADAS = set("áéíóúâêôãõà")


def tonica_isolada(s: str) -> str:
    """Forma para falar a sílaba sozinha: sempre com o acento na vogal do núcleo.

    "ba" → "bá", "que" → "quê", "lei" → "lêi", "pan" → "pân". Se já tem acento, fica igual.
    """
    s = s.lower()
    if any(c in JA_ACENTUADAS for c in s):
        return s
    for i, c in enumerate(s):
        if c not in VOGAIS:
            continue
        # "u" de "qua/que/gua/gui..." não é o núcleo
        if c == "u" and i > 0 and s[i - 1] in "qg" and i + 1 < len(s) and s[i + 1] in VOGAIS:
            continue
        return s[:i] + AGUDO[c] + s[i + 1:]
    return s


FAMILIA_NA_FRASE = re.compile(r"(faz |o U: )([a-zç]{1,3}(?:, [a-zç]{1,3})+)(?=, de )")


def para_voz(texto: str) -> str:
    """Texto que vai para a voz: sílabas da família com acento, como na sílaba gravada sozinha.

    "O D faz da, de, di, do, du, de dado!" → "O D faz dá, dê, dí, dô, dú, de dado!"
    "I! Iiii, de iguana!" → "Í! Iiii, de iguana!"
    O texto mostrado no jogo (letras.json) não muda.
    """
    texto = FAMILIA_NA_FRASE.sub(
        lambda m: m.group(1) + ", ".join(tonica_isolada(x) for x in m.group(2).split(", ")), texto)
    # "xxxx" o v4 lê "xis, xis": com "chhhh" sai o chiado arrastado (revisão da Delumo, 19/12/2026).
    texto = texto.replace("faz xxxx,", "faz chhhh,")
    # "I!" sozinho no começo a voz lê como "ai" (inglês): com acento sai "í".
    return re.sub(r"^I! ", "Í! ", texto)


# Palavra escrita de outro jeito só para a voz (revisão da Delumo, 19/12/2026).
VOZ_PALAVRA = {"trem": "trêm"}

# Clipes que ficaram com a gravação antiga (eleven_multilingual_v2): a Delumo preferiu a antiga
# na revisão de 19/12/2026, ou o v4 ainda não acertou a pronúncia (J, Y, narval, quati).
GRAVACAO_V2 = {
    "letra_a_som", "letra_l_nome", "letra_l_som_4", "letra_m_nome", "letra_s_nome",
    "palavra_casa", "palavra_iglu", "palavra_karate", "palavra_olho", "palavra_vaso", "palavra_wombat",
    "letra_j_nome", "letra_y_nome", "palavra_narval", "palavra_quati",
}


def nome_arquivo(forma: str) -> str:
    """"lêi" → "lei_c", "bá" → "ba", "pó" → "po_a": acento vira sufixo para não colidir."""
    base, marca = [], ""
    for c in unicodedata.normalize("NFD", forma):
        if c == "́":  # agudo
            marca = marca or "_a"
        elif c == "̂":  # circunflexo
            marca = marca or "_c"
        elif c == "̃":  # til
            marca = marca or "_t"
        elif c == "̧":  # cedilha
            base.append("c")
        elif unicodedata.category(c) != "Mn":
            base.append(c)
    nome = "".join(base)
    # agudo em a/i/u e circunflexo em e/o são o padrão da sílaba isolada: dispensam sufixo
    vogal = next((c for c in reversed(nome) if c in VOGAIS), "")
    if (marca == "_a" and vogal in "aiu") or (marca == "_c" and vogal in "eo"):
        marca = ""
    return f"silaba_{nome}{marca}"


def main():
    palavras = json.loads((DADOS / "palavras.json").read_text(encoding="utf-8"))
    letras = json.loads((DADOS / "letras.json").read_text(encoding="utf-8"))

    clipes, copias, soletrar = [], {}, {}
    silabas = {}  # forma falada → arquivo

    def silaba(forma_escrita: str) -> str:
        forma = tonica_isolada(forma_escrita)
        if forma not in silabas:
            arq = nome_arquivo(forma)
            # duas formas diferentes no mesmo nome? (não deve acontecer, mas garante)
            while arq in silabas.values():
                arq += "_"
            silabas[forma] = arq
            clipes.append({"arquivo": arq, "texto": forma + ".", "tipo": "silaba"})
        return silabas[forma]

    for p in palavras["palavras"]:
        fal = p.get("falar") or p["silabas"]
        arqs = [silaba(s) for s in fal]
        for i, a in enumerate(arqs):
            copias[f"sil_{p['id']}_{i + 1}"] = a
        clipes.append({"arquivo": f"palavra_{p['id']}", "texto": VOZ_PALAVRA.get(p["texto"], p["texto"]) + ".", "tipo": "palavra"})
        soletrar[p["id"]] = arqs + [f"palavra_{p['id']}"]

    for l in letras["letras"]:
        for s, destino in zip(l["familia"], l["audioFamilia"]):
            copias[destino.split("/")[-1]] = silaba(s)
        nome = l["letra"]
        clipes.append({"arquivo": l["audioApresentacao"].split("/")[-1], "texto": l["apresentacao"], "tipo": "letra"})
        clipes.append({"arquivo": l["audioSom"].split("/")[-1], "texto": para_voz(l["som"]), "tipo": "letra"})
        for t, a in zip(l.get("sonsExtras", []), l.get("audioSonsExtras", [])):
            clipes.append({"arquivo": a.split("/")[-1], "texto": para_voz(t), "tipo": "letra"})
        clipes.append({"arquivo": l["audioNome"].split("/")[-1], "texto": f"{nome_da_letra(nome)}.", "tipo": "letra"})

    for f in palavras["falas"]:
        clipes.append({"arquivo": f["audio"].split("/")[-1], "texto": f["texto"], "tipo": "fala"})

    vistos = set()
    unicos = []
    for c in clipes:
        if c["arquivo"] not in vistos:
            vistos.add(c["arquivo"])
            if c["arquivo"] in GRAVACAO_V2:
                c["modelo"] = "eleven_multilingual_v2"
            unicos.append(c)

    saida = {"voz": "Nandinha", "voice_id": "2X9Z76WMMBAwEqPIZQjd", "modelo": "eleven_v4",
             "clipes": unicos, "copias": copias, "soletrar": soletrar}
    (RAIZ / "Docs/lista_voz.json").write_text(json.dumps(saida, ensure_ascii=False, indent=1), encoding="utf-8")
    por_tipo = {}
    for c in unicos:
        por_tipo[c["tipo"]] = por_tipo.get(c["tipo"], 0) + 1
    print(f"{len(unicos)} clipes para gerar {por_tipo}, {len(copias)} cópias, {len(soletrar)} soletrações")


NOMES_LETRAS = {
    "A": "á", "B": "bê", "C": "cê", "D": "dê", "E": "é", "F": "éfe", "G": "gê", "H": "agá", "I": "í",
    "J": "jóta", "K": "cá", "L": "éle", "M": "ême", "N": "êne", "O": "ó", "P": "pê", "Q": "quê", "R": "érrê",
    "S": "ésse", "T": "tê", "U": "ú", "V": "vê", "W": "dáblio", "X": "xis", "Y": "ípsilon", "Z": "zê",
}


def nome_da_letra(l: str) -> str:
    return NOMES_LETRAS.get(l.upper(), l)


if __name__ == "__main__":
    main()
