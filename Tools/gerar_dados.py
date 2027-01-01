"""Gera o banco de palavras (palavras.json) e a lista de áudios/imagens a produzir.

Edite a lista PALAVRAS abaixo e rode:  python3 Tools/gerar_dados.py
Saídas:
  Assets/_Project/Resources/Data/palavras.json   (lido pelo jogo)
  Docs/lista_audios.csv                           (todo áudio de voz a gerar)
  Docs/lista_imagens.csv                          (toda ilustração a gerar)
"""
import csv
import json
import re
import unicodedata
from pathlib import Path

RAIZ = Path(__file__).resolve().parent.parent

# nível: 1 = CV 2 sílabas · 2 = CV 3 sílabas · 3 = NH/LH/CH · 4 = sílabas complexas
# (palavra separada por hífen, categoria, descrição para a ilustração)
PALAVRAS = {
    # nível 0 = vocabulário da Bicharada das Letras (figuras usadas nas atividades de letras)
    0: [
        ("ba-lei-a", "animal", "bicho B"), ("di-nos-sau-ro", "animal", "bicho D"),
        ("e-le-fan-te", "animal", "bicho E"), ("hi-po-pó-ta-mo", "animal", "bicho H"),
        ("i-gua-na", "animal", "bicho I"), ("ki-wi", "animal", "bicho K"), ("le-ão", "animal", "bicho L"),
        ("nar-val", "animal", "bicho N"), ("qua-ti", "animal", "bicho Q"), ("ra-po-sa", "animal", "bicho R"),
        ("ta-tu", "animal", "bicho T"), ("ur-so", "animal", "bicho U"), ("wom-bat", "animal", "bicho W"),
        ("xe-xéu", "animal", "bicho X"), ("yak", "animal", "bicho Y"), ("ze-bra", "animal", "bicho Z"),
        ("a-nel", "objeto", "ring"), ("es-ca-da", "objeto", "ladder"), ("es-co-va", "objeto", "toothbrush"),
        ("i-lha", "lugar", "island"), ("i-o-iô", "brinquedo", "yo-yo"), ("i-glu", "lugar", "igloo"),
        ("í-mã", "objeto", "magnet"), ("o-vo", "comida", "egg"), ("o-lho", "corpo", "eye"),
        ("ô-ni-bus", "transporte", "bus"), ("u-nha", "corpo", "nails"), ("um-bi-go", "corpo", "belly button"),
        ("me-sa", "objeto", "table"), ("mo-to", "transporte", "motorcycle"), ("lá-pis", "objeto", "pencil"),
        ("la-ta", "objeto", "tin can"), ("ta-pe-te", "objeto", "rug"), ("te-sou-ra", "objeto", "scissors"),
        ("fa-da", "personagem", "fairy"), ("ve-la", "objeto", "candle"), ("va-so", "objeto", "flower pot"),
        ("vi-o-lão", "objeto", "guitar"), ("na-vi-o", "transporte", "ship"), ("nu-vem", "natureza", "cloud"),
        ("na-riz", "corpo", "nose"), ("sol", "natureza", "sun"), ("sai-a", "roupa", "skirt"),
        ("ro-sa", "natureza", "rose"), ("ro-da", "objeto", "wheel"), ("rei", "personagem", "king"),
        ("ca-ma", "objeto", "bed"), ("go-ta", "natureza", "water drop"), ("gor-ro", "roupa", "beanie"),
        ("jar-ra", "objeto", "jug"), ("ji-pe", "transporte", "jeep"), ("zí-per", "objeto", "zipper"),
        ("xí-ca-ra", "objeto", "teacup"), ("xam-pu", "objeto", "shampoo"), ("he-li-cóp-te-ro", "transporte", "helicopter"),
        ("quei-jo", "comida", "cheese"), ("qua-dro", "objeto", "painting"), ("ka-ra-tê", "esporte", "karate"),
        ("su-co", "comida", "juice"), ("ma-pa", "objeto", "map"), ("pe-na", "natureza", "feather"),
        ("bo-ta", "roupa", "boot"), ("fo-go", "natureza", "campfire"), ("cu-bo", "brinquedo", "cube"),
    ],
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

# Como a voz deve falar cada sílaba DENTRO da palavra (acento marca a vogal tônica
# e o timbre aberto/fechado). Referência: silabação usada na alfabetização e no
# GraphoGame Brasil — cada sílaba limpa, pausa curta, e depois a palavra inteira.
PRONUNCIA = {
    "baleia": "ba lêi a", "dinossauro": "di nos sáu ro", "elefante": "e le fân te",
    "hipopotamo": "i po pó ta mo", "iguana": "i guâ na", "kiwi": "quí ui", "leao": "le ão",
    "narval": "nar vál", "quati": "qua tí", "raposa": "ra pô sa", "tatu": "ta tú", "urso": "úr so",
    "wombat": "uôm bat", "xexeu": "xe xéu", "yak": "iák", "zebra": "zê bra",
    "anel": "a nél", "escada": "es cá da", "escova": "es cô va", "ilha": "í lha", "ioio": "i o iô",
    "iglu": "i glú", "ima": "í mã", "ovo": "ô vo", "olho": "ô lho", "onibus": "ô ni bus",
    "unha": "ú nha", "umbigo": "um bí go", "mesa": "mê sa", "moto": "mó to", "lapis": "lá pis",
    "lata": "lá ta", "tapete": "ta pê te", "tesoura": "te sôu ra", "fada": "fá da", "vela": "vé la",
    "vaso": "vá so", "violao": "vi o lão", "navio": "na ví o", "nuvem": "nú vem", "nariz": "na ríz",
    "sol": "sól", "saia": "sái a", "rosa": "ró sa", "roda": "ró da", "rei": "rêi", "cama": "câ ma",
    "gota": "gô ta", "gorro": "gôr ro", "jarra": "jár ra", "jipe": "jí pe", "ziper": "zí per",
    "xicara": "xí ca ra", "xampu": "xam pú", "helicoptero": "e li cóp te ro", "queijo": "quêi jo",
    "quadro": "quá dro", "karate": "ca ra tê", "suco": "sú co", "mapa": "má pa", "pena": "pê na",
    "bota": "bó ta", "fogo": "fô go", "cubo": "cú bo",
    "bola": "bó la", "casa": "cá sa", "dado": "dá do", "gato": "gá to",
    "pato": "pá to", "sapo": "sá po", "vaca": "vá ca", "faca": "fá ca",
    "bolo": "bô lo", "mala": "má la", "uva": "ú va", "dedo": "dê do",
    "foca": "fó ca", "rato": "rá to", "pipa": "pí pa", "lua": "lú a",
    "boneca": "bo né ca", "macaco": "ma cá co", "sapato": "sa pá to",
    "janela": "ja né la", "tomate": "to má te", "cavalo": "ca vá lo",
    "girafa": "gi rá fa", "banana": "ba nâ na", "panela": "pa né la",
    "peteca": "pe té ca", "caneca": "ca né ca", "coruja": "co rú ja",
    "camelo": "ca mê lo", "jacare": "ja ca ré", "pipoca": "pi pó ca",
    "menina": "me ní na",
    "galinha": "ga lí nha", "minhoca": "mi nhó ca", "abelha": "a bê lha",
    "ovelha": "o vê lha", "coelho": "co ê lho", "chave": "chá ve",
    "chinelo": "chi né lo", "joaninha": "jo a ní nha", "aranha": "a râ nha",
    "palhaco": "pa lhá ço", "folha": "fô lha", "ninho": "ní nho",
    "sorvete": "sor vê te", "porco": "pôr co", "prato": "prá to",
    "livro": "lí vro", "estrela": "es trê la", "flor": "flôr",
    "cachorro": "ca chôr ro", "aviao": "a vi ão", "dragao": "dra gão",
    "trem": "trem", "pao": "pão", "bicicleta": "bi ci clé ta",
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
    # ---- plataforma Vila das Letras ----
    ("ola_vila", "Oi! Eu sou a Pipoca! Bem-vindo ao Alfabicho, a Vila das Letras! Vamos fazer amizade com as letras?"),
    ("quem_joga", "Quem vai brincar hoje?"),
    ("novo_perfil", "Qual é o seu nome? Um adulto pode ajudar a escrever!"),
    ("vila_escolha", "Escolha um lugar da vila!"),
    ("regiao_escolha", "Com qual letra você quer brincar?"),
    ("casa_letra", "Escolha uma brincadeira!"),
    ("instr_conhecer", "Toque nas letras e nas figuras para ouvir!"),
    ("instr_tracar", "Passe o dedo por cima da letra, seguindo os pontinhos!"),
    ("instr_caca_som", "Qual figura começa com este som?"),
    ("instr_estoura", "Estoure só os balões com esta letra!"),
    ("instr_junta", "Junte as letras para formar a sílaba!"),
    ("instr_leitura", "Leia a palavra e toque na figura certa!"),
    ("instr_ditado", "Escute a palavra e monte com as letras!"),
    ("amizade", "Oba! Vocês agora são amigos! Ganhou uma figurinha nova!"),
    ("medalha", "Uau! Você ganhou uma medalha!"),
    ("missao", "Esta é a missão de hoje! Vamos lá?"),
    ("missao_fim", "Missão cumprida! Você é incrível!"),
    ("regiao_completa", "Você fez amizade com todos daqui! Vamos fazer uma festa!"),
    ("volte_amanha", "Que bom te ver de novo!"),
    ("dormindo", "Esse bichinho ainda está dormindo. Faça amizade com os outros primeiro!"),
    ("album", "Este é o seu álbum de figurinhas!"),
    ("sondagem", "Vamos ver o que você já sabe? É só uma brincadeira!"),
    ("sondagem_fim", "Pronto! Agora eu sei por onde começar!"),
    ("ilha", "Bem-vindo à Ilha das Sílabas!"),
    # ---- trilha da Pipoca, de A a Z (decidido em 15/12/2026) ----
    ("trilha_vamos", "Vamos seguir a nossa trilha! A próxima letra é..."),
    ("trilha_ainda", "Essa letra vem depois! Vamos seguir a trilha em ordem."),
    ("trilha_jogos", "Agora vamos brincar com as sílabas!"),
    ("trilha_letra_fim", "Parabéns! Você terminou esta letra da trilha!"),
    ("trilha_espera", "Muito bem por hoje! Na próxima aula, a gente continua a trilha."),
    ("trilha_fim", "Uau! Você percorreu o alfabeto inteiro, do A até o Z!"),
    # ---- volta 1: só se cobra o que já foi ensinado (voz ainda não gravada: aparece só o balão) ----
    ("instr_leitura_ouvir", "Escute e toque na palavra certa!"),
    ("instr_ditado_letra", "Qual letra está faltando? Toque na letra certa!"),
    ("vogais_inicio", "Vamos conhecer as cinco vogais? Toque em cada bichinho!"),
    ("vogais_fim", "Muito bem! Toda palavra tem vogal!"),
    # ---- versões em Libras ----
    # "_surdo": versão visual de uma fala, usada quando a criança é surda (Banco.Fala escolhe sozinho)
    ("erro_2_surdo", "Hmm, olhe outra vez."),
    ("dica_surdo", "Olhe bem a palavra, letra por letra."),
    ("ouca_surdo", "Veja:"),
    ("instr_conhecer_surdo", "Toque nas letras e nas figuras para ver o sinal!"),
    ("instr_caca_som_surdo", "Qual figura começa com esta letra?"),
    ("instr_ditado_surdo", "Veja o sinal e monte a palavra com as letras!"),
    ("instr_sinal", "Veja o sinal e toque na figura certa!"),
    ("instr_sinal_surdo", "Veja o sinal e toque na palavra certa!"),
    ("instr_maos", "Olhe as mãos e encontre a letra!"),
]


def slug(texto: str) -> str:
    sem_acento = unicodedata.normalize("NFD", texto)
    sem_acento = "".join(c for c in sem_acento if unicodedata.category(c) != "Mn")
    return sem_acento.lower().replace(" ", "_").replace("-", "")


# ------------------------------------------------------------------ grupos da volta 1
# Cada palavra tem um grupo, do mais simples ao mais difícil. O jogo só pede para a criança ler
# sozinha as palavras do grupo aberto para ela (Core/Regra.cs):
#   1 = duas sílabas simples (BO-LA) · 2 = três ou mais sílabas simples (BO-NE-CA)
#   3 = sílaba com mais de uma consoante, til ou vogal junta (PLA, SOL, PÃO)
#   4 = som ou grafia especial e letras visitantes (LH, NH, CH, RR, SS, CE, GI, S e R entre vogais, K, W, Y, H)
# A folha dos professores manda. Palavra que eles mudarem de grupo entra em EXCECOES_GRUPO, uma por linha,
# e a contagem de GRUPO_ESPERADO muda junto: se não bater, este gerador para.
EXCECOES_GRUPO = {"quati": 3}
GRUPO_ESPERADO = {1: 31, 2: 15, 3: 37, 4: 37}

# Figuras que a criança pode chamar por outro nome (unha = mão, vaso = flor...). O jogo só as usa como
# resposta do Caça-som e da Roleta quando não há outra palavra da letra.
FIGURAS_AMBIGUAS = {
    "cubo", "dedo", "gota", "gorro", "ilha", "jarra", "jipe", "karate", "navio", "sapato", "umbigo", "unha", "vaso",
}


def sem_acento(texto: str) -> str:
    t = unicodedata.normalize("NFD", texto)
    return "".join(c for c in t if unicodedata.category(c) != "Mn").lower()


def especiais(silabas: list) -> list:
    """Sim/não por sílaba: a grafia é da volta 3 (CE, CI, GE, GI, Ç, LH, NH, CH, RR, SS, S e R entre vogais).
    Essa sílaba nunca é pedida na volta 1: aparece pronta."""
    s = [sem_acento(x) for x in silabas]
    res = []
    for i, x in enumerate(s):
        antes = s[i - 1][-1] if i else ""
        e = "ç" in silabas[i].lower() or re.search("lh|nh|ch|c[ei]|g[ei]", x) is not None
        if i and x[0] in "rs" and (antes == x[0] or (antes in "aeiou" and len(x) > 1 and x[1] in "aeiou")):
            e = True  # goR-Ro, ca-Sa, co-Ru-ja
        if i + 1 < len(s) and x[-1] in "rs" and s[i + 1][0] == x[-1]:
            e = True  # goR-ro
        res.append(e)
    return res


def grupo(texto: str, silabas: list) -> int:
    t, n = texto.lower(), sem_acento(texto)
    if slug(texto) in EXCECOES_GRUPO:
        return EXCECOES_GRUPO[slug(texto)]
    if (re.search("lh|nh|ch|rr|ss|[kwyh]", n) or "ç" in t or re.search("[aeiou]s[aeiou]", n)
            or re.search("c[ei]|g[ei]", n) or re.search("[aeiou]r[aeiou]", n)):
        return 4
    for s in silabas:
        x = re.sub("^qu(?=[aeio])", "q", sem_acento(s))
        if "ã" in t or "õ" in t or not re.fullmatch("[b-df-hj-np-tv-xz]?[aeiou]", x):
            return 3
    return 1 if len(silabas) <= 2 else 2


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
                # os bichos da Bicharada usam a arte do personagem
                "imagem": f"Letras/{desc[-1]}" if desc.startswith("bicho ") else f"Palavras/{pid}",
                "audio": f"Voz/palavra_{pid}",
                # "pi · pó · ca... Pipoca!" (silabação + palavra)
                "audioSoletrar": f"Voz/soletrar_{pid}",
                # cada sílaba recortada do áudio de soletrar, na pronúncia da palavra
                "audioSilabas": [f"Voz/sil_{pid}_{i + 1}" for i in range(len(partes))],
                "falar": PRONUNCIA[pid].split(),
                "grupo": grupo(texto, partes),
                "especial": especiais(partes),
                "ambigua": pid in FIGURAS_AMBIGUAS,
            })
            assert len(PRONUNCIA[pid].split()) == len(partes), pid
            for s in partes:
                silabas.setdefault(s, slug(s))

    conta = {g: sum(p["grupo"] == g for p in palavras) for g in GRUPO_ESPERADO}
    if conta != GRUPO_ESPERADO:
        raise SystemExit(f"Grupos diferentes da folha aprovada: deu {conta}, esperado {GRUPO_ESPERADO}. "
                         "Confira a palavra nova (ou EXCECOES_GRUPO) e atualize GRUPO_ESPERADO junto com a folha.")
    sobrando = FIGURAS_AMBIGUAS - {p["id"] for p in palavras}
    if sobrando:
        raise SystemExit("FIGURAS_AMBIGUAS com palavra que não existe: " + ", ".join(sorted(sobrando)))

    dados = {
        "versao": 2,
        "niveis": [{"nivel": n, "nome": nome} for n, nome in NOMES_NIVEIS.items()],
        "palavras": palavras,
        "silabas": sorted(silabas),  # usadas como distratores
        "falas": [{"id": fid, "texto": t, "audio": f"Voz/fala_{fid}"} for fid, t in FALAS],
    }
    saida = RAIZ / "Assets/_Project/Resources/Data/palavras.json"
    saida.write_text(json.dumps(dados, ensure_ascii=False, indent=2), encoding="utf-8")

    with open(RAIZ / "Docs/lista_audios.csv", "w", newline="", encoding="utf-8") as f:
        w = csv.writer(f)
        w.writerow(["arquivo", "tipo", "texto_falado"])
        for p in palavras:
            w.writerow([f"palavra_{p['id']}", "palavra", p["texto"]])
            w.writerow([f"soletrar_{p['id']}", "soletrar", " · ".join(p["falar"]) + " ... " + p["texto"]])
        for fid, t in FALAS:
            w.writerow([f"fala_{fid}", "fala", t])

    with open(RAIZ / "Docs/lista_imagens.csv", "w", newline="", encoding="utf-8") as f:
        w = csv.writer(f)
        w.writerow(["arquivo", "nivel", "palavra", "descricao", "grupo"])
        for nivel, itens in PALAVRAS.items():
            for hifenizada, _, desc in itens:
                texto = hifenizada.replace("-", "")
                w.writerow([slug(texto), nivel, texto, desc, grupo(texto, hifenizada.split("-"))])

    print(f"{len(palavras)} palavras (+{len(palavras)} soletradas) · {len(FALAS)} falas "
          f"= {2 * len(palavras) + len(FALAS)} áudios de voz · "
          f"{sum(len(p['silabas']) for p in palavras)} recortes de sílaba")


if __name__ == "__main__":
    main()
