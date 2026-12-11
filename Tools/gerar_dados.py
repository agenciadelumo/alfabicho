"""Gera o banco de palavras (palavras.json) e a lista de áudios/imagens a produzir.

Edite a lista PALAVRAS abaixo e rode:  python3 Tools/gerar_dados.py
Saídas:
  Assets/_Project/Resources/Data/palavras.json   (lido pelo jogo)
  Docs/lista_audios.csv                           (todo áudio de voz a gerar)
  Docs/lista_imagens.csv                          (toda ilustração a gerar)
"""
import csv
import json
import unicodedata
from pathlib import Path

RAIZ = Path(__file__).resolve().parent.parent

# nível: 1 = CV 2 sílabas · 2 = CV 3 sílabas · 3 = NH/LH/CH · 4 = sílabas complexas
# (palavra separada por hífen, categoria, descrição para a ilustração)
PALAVRAS = {
    1: [
        ("bo-la", "brinquedo", "a colorful ball"),
        ("ca-sa", "lugar", "a small cozy house"),
        ("da-do", "brinquedo", "a dice"),
        ("ga-to", "animal", "a cat"),
        ("pa-to", "animal", "a yellow duck"),
        ("sa-po", "animal", "a green frog"),
        ("va-ca", "animal", "a cow"),
        ("fa-ca", "objeto", "a butter knife with rounded tip"),
        ("bo-lo", "comida", "a birthday cake"),
        ("ma-la", "objeto", "a suitcase"),
        ("u-va", "comida", "a bunch of purple grapes"),
        ("de-do", "corpo", "a hand pointing with the index finger"),
        ("fo-ca", "animal", "a seal"),
        ("ra-to", "animal", "a mouse"),
        ("pi-pa", "brinquedo", "a kite"),
        ("lu-a", "natureza", "a crescent moon"),
    ],
    2: [
        ("bo-ne-ca", "brinquedo", "a rag doll"),
        ("ma-ca-co", "animal", "a monkey"),
        ("sa-pa-to", "roupa", "a shoe"),
        ("ja-ne-la", "lugar", "an open window"),
        ("to-ma-te", "comida", "a tomato"),
        ("ca-va-lo", "animal", "a horse"),
        ("gi-ra-fa", "animal", "a giraffe"),
        ("ba-na-na", "comida", "a banana"),
        ("pa-ne-la", "objeto", "a cooking pot"),
        ("pe-te-ca", "brinquedo", "a Brazilian peteca shuttlecock toy with feathers"),
        ("ca-ne-ca", "objeto", "a mug"),
        ("co-ru-ja", "animal", "an owl"),
        ("ca-me-lo", "animal", "a camel"),
        ("ja-ca-ré", "animal", "a caiman alligator"),
        ("pi-po-ca", "comida", "a bucket of popcorn"),
        ("me-ni-na", "pessoa", "a little girl"),
    ],
    3: [
        ("ga-li-nha", "animal", "a hen"),
        ("mi-nho-ca", "animal", "an earthworm"),
        ("a-be-lha", "animal", "a bee"),
        ("o-ve-lha", "animal", "a sheep"),
        ("co-e-lho", "animal", "a rabbit"),
        ("cha-ve", "objeto", "a key"),
        ("chi-ne-lo", "roupa", "a flip-flop sandal"),
        ("jo-a-ni-nha", "animal", "a ladybug"),
        ("a-ra-nha", "animal", "a friendly spider"),
        ("pa-lha-ço", "pessoa", "a clown"),
        ("fo-lha", "natureza", "a green leaf"),
        ("ni-nho", "natureza", "a bird nest with eggs"),
    ],
    4: [
        ("sor-ve-te", "comida", "an ice cream cone"),
        ("por-co", "animal", "a pig"),
        ("pra-to", "objeto", "a plate"),
        ("li-vro", "objeto", "a book"),
        ("es-tre-la", "natureza", "a star"),
        ("flor", "natureza", "a flower"),
        ("ca-chor-ro", "animal", "a dog"),
        ("a-vi-ão", "transporte", "an airplane"),
        ("dra-gão", "fantasia", "a friendly dragon"),
        ("trem", "transporte", "a toy train"),
        ("pão", "comida", "a loaf of bread"),
        ("bi-ci-cle-ta", "transporte", "a bicycle"),
    ],
}

NOMES_NIVEIS = {
    1: "Sílabas simples",
    2: "Palavras maiores",
    3: "NH, LH e CH",
    4: "Sílabas desafio",
}

# Falas da mascote Pipoca (id, texto). O jogo escolhe pelo id.
FALAS = [
    ("ola", "Oi! Eu sou a Pipoca! Vamos brincar com as sílabas?"),
    ("escolha_jogo", "Escolha uma brincadeira!"),
    ("instr_completar", "Qual sílaba está faltando? Toque na sílaba certa!"),
    ("instr_montar", "Arraste as sílabas na ordem certa para formar a palavra!"),
    ("instr_toupeira", "Pegue as sílabas que aparecem na palavra!"),
    ("instr_memoria", "Encontre os pares: a figura e a palavra!"),
    ("instr_roleta", "Gire a roleta! Depois toque na figura que começa com essa sílaba!"),
    ("acerto_1", "Muito bem!"),
    ("acerto_2", "Isso mesmo!"),
    ("acerto_3", "Você é demais!"),
    ("acerto_4", "Parabéns!"),
    ("acerto_5", "Uau, que rápido!"),
    ("erro_1", "Quase! Tente de novo."),
    ("erro_2", "Hmm, escute outra vez."),
    ("erro_3", "Vamos tentar juntos?"),
    ("dica", "Escute bem a palavra, sílaba por sílaba."),
    ("ouca", "Ouça:"),
    ("fim_fase", "Você terminou a fase! Ganhou estrelas!"),
    ("novo_nivel", "Um novo nível foi liberado!"),
    ("tchau", "Até a próxima! Tchau!"),
]


def slug(texto: str) -> str:
    sem_acento = unicodedata.normalize("NFD", texto)
    sem_acento = "".join(c for c in sem_acento if unicodedata.category(c) != "Mn")
    return sem_acento.lower().replace(" ", "_").replace("-", "")


def main() -> None:
    palavras = []
    silabas = {}
    for nivel, itens in PALAVRAS.items():
        for hifenizada, categoria, desc in itens:
            partes = hifenizada.split("-")
            texto = "".join(partes)
            pid = slug(texto)
            palavras.append({
                "id": pid,
                "texto": texto,
                "silabas": partes,
                "nivel": nivel,
                "categoria": categoria,
                "imagem": f"Palavras/{pid}",
                "audio": f"Voz/palavra_{pid}",
            })
            for s in partes:
                silabas.setdefault(s, slug(s))

    dados = {
        "versao": 1,
        "niveis": [{"nivel": n, "nome": nome} for n, nome in NOMES_NIVEIS.items()],
        "palavras": palavras,
        "silabas": [{"texto": s, "audio": f"Voz/silaba_{sid}"} for s, sid in sorted(silabas.items())],
        "falas": [{"id": fid, "texto": t, "audio": f"Voz/fala_{fid}"} for fid, t in FALAS],
    }
    saida = RAIZ / "Assets/_Project/Resources/Data/palavras.json"
    saida.write_text(json.dumps(dados, ensure_ascii=False, indent=2), encoding="utf-8")

    with open(RAIZ / "Docs/lista_audios.csv", "w", newline="", encoding="utf-8") as f:
        w = csv.writer(f)
        w.writerow(["arquivo", "tipo", "texto_falado"])
        for s, sid in sorted(silabas.items()):
            w.writerow([f"silaba_{sid}", "silaba", s])
        for p in palavras:
            w.writerow([f"palavra_{p['id']}", "palavra", p["texto"]])
        for fid, t in FALAS:
            w.writerow([f"fala_{fid}", "fala", t])

    with open(RAIZ / "Docs/lista_imagens.csv", "w", newline="", encoding="utf-8") as f:
        w = csv.writer(f)
        w.writerow(["arquivo", "nivel", "palavra", "descricao"])
        for nivel, itens in PALAVRAS.items():
            for hifenizada, _, desc in itens:
                texto = hifenizada.replace("-", "")
                w.writerow([slug(texto), nivel, texto, desc])

    print(f"{len(palavras)} palavras · {len(silabas)} sílabas · {len(FALAS)} falas "
          f"= {len(palavras) + len(silabas) + len(FALAS)} áudios de voz")


if __name__ == "__main__":
    main()
