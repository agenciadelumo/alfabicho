"""Gera Resources/Data/letras.json: a Bicharada das Letras.

Cada letra é um bichinho. Aqui ficam a ordem de ensino (vogais primeiro, depois
consoantes de som contínuo e as que se confundem separadas), as regiões da Vila
das Letras, o traçado de cada letra maiúscula (letra bastão) e as palavras de
cada letra.

Rode:  python3 Tools/gerar_letras.py   (depois de Tools/gerar_dados.py)
"""
import json
import math
import unicodedata
from pathlib import Path

RAIZ = Path(__file__).resolve().parent.parent
SAIDA = RAIZ / "Assets/_Project/Resources/Data/letras.json"
PALAVRAS_JSON = RAIZ / "Assets/_Project/Resources/Data/palavras.json"

# --------------------------------------------------------------------- regiões
# A ordem foi pensada para a instrução fônica: vogais → consoantes de som que
# pode ser prolongado (mmm, lll, fff) → pares que se confundem em regiões
# diferentes (P×B, T×D, F×V) → letras de vários sons → letras especiais.
REGIOES = [
    ("praca", "Praça das Vogais", ["A", "E", "I", "O", "U"]),
    ("bosque", "Bosque Cantante", ["M", "P", "L", "T"]),
    ("rio", "Rio das Bolhas", ["B", "D", "F", "V"]),
    ("montanha", "Montanha do Eco", ["N", "S", "R", "C"]),
    ("praia", "Praia do Vento", ["G", "J", "Z", "X"]),
    ("lago", "Lago dos Visitantes", ["H", "Q", "K", "W", "Y"]),
]

# posição (0..1, origem embaixo à esquerda) de cada região no mapa Cenarios/mapa_vila.png
POS_MAPA = {
    "praca": (0.21, 0.21), "bosque": (0.17, 0.53), "rio": (0.41, 0.33), "montanha": (0.51, 0.66),
    "praia": (0.69, 0.19), "lago": (0.82, 0.44), "ilha": (0.85, 0.73),
}

# vogais não têm família silábica: o Junta-junta usa encontros vocálicos
ENCONTROS = {"A": ["ai", "au"], "E": ["ei", "eu"], "I": ["ia", "io"], "O": ["oi", "ou"], "U": ["ui", "ua"]}

# --------------------------------------------------------------------- bicharada
# letra: (id da palavra do bicho, nome do personagem, artigo, como a letra soa, sílabas da família)
BICHOS = {
    "A": ("abelha", "Aninha", "a", "A! Aaaa, de abelha!", []),
    "E": ("elefante", "Edu", "o", "É! Ééé, de elefante!", []),
    "I": ("iguana", "Iara", "a", "I! Iiii, de iguana!", []),
    "O": ("ovelha", "Olívia", "a", "Ô! Ôôô, de ovelha!", []),
    "U": ("urso", "Uli", "o", "U! Uuuu, de urso!", []),
    "M": ("macaco", "Miro", "o", "O M faz mmmm, de macaco!", ["ma", "me", "mi", "mo", "mu"]),
    "P": ("pato", "Pepeu", "o", "O P faz pa, pe, pi, po, pu, de pato!", ["pa", "pe", "pi", "po", "pu"]),
    "L": ("leao", "Léo", "o", "O L faz llll, de leão!", ["la", "le", "li", "lo", "lu"]),
    "T": ("tatu", "Tito", "o", "O T faz ta, te, ti, to, tu, de tatu!", ["ta", "te", "ti", "to", "tu"]),
    "B": ("baleia", "Bia", "a", "O B faz ba, be, bi, bo, bu, de baleia!", ["ba", "be", "bi", "bo", "bu"]),
    "D": ("dinossauro", "Dino", "o", "O D faz da, de, di, do, du, de dinossauro!", ["da", "de", "di", "do", "du"]),
    "F": ("foca", "Fifi", "a", "O F faz ffff, de foca!", ["fa", "fe", "fi", "fo", "fu"]),
    "V": ("vaca", "Valu", "a", "O V faz vvvv, de vaca!", ["va", "ve", "vi", "vo", "vu"]),
    "N": ("narval", "Nino", "o", "O N faz nnnn, de narval!", ["na", "ne", "ni", "no", "nu"]),
    "S": ("sapo", "Sami", "o", "O S faz ssss, de sapo!", ["sa", "se", "si", "so", "su"]),
    "R": ("raposa", "Rita", "a", "O R faz ra, re, ri, ro, ru, de raposa!", ["ra", "re", "ri", "ro", "ru"]),
    "C": ("coelho", "Cacá", "o", "O C faz ca, co, cu, de coelho!", ["ca", "co", "cu"]),
    "G": ("gato", "Gugu", "o", "O G faz ga, go, gu, de gato!", ["ga", "go", "gu"]),
    "J": ("jacare", "Juca", "o", "O J faz jjjj, de jacaré!", ["ja", "je", "ji", "jo", "ju"]),
    "Z": ("zebra", "Zazá", "a", "O Z faz zzzz, de zebra!", ["za", "ze", "zi", "zo", "zu"]),
    "X": ("xexeu", "Xuxu", "o", "O X faz xxxx, de xexéu!", ["xa", "xe", "xi", "xo", "xu"]),
    "H": ("hipopotamo", "Hugo", "o", "O H é mudinho! Não faz som. Hipopótamo!", ["ha", "he", "hi", "ho", "hu"]),
    "Q": ("quati", "Quico", "o", "O Q anda sempre com o U: qua, que, qui, de quati!", ["qua", "que", "qui"]),
    "K": ("kiwi", "Kiko", "o", "O K veio de longe! Faz cá, de kiwi!", []),
    "W": ("wombat", "Wil", "o", "O W veio de longe! Faz u, de wombat!", []),
    "Y": ("yak", "Yuki", "a", "O Y veio de longe! Faz i, de yak!", []),
}

# Outras palavras para o som da letra (pedido da Delumo em 15/12/2026: ouvir sempre "A, de abelha"
# cansa). Palavras simples, fora das 120 do jogo, com o mesmo som inicial da frase do bicho.
# No jogo a frase varia; no Modo Calmo e na sondagem fica sempre a do bicho (previsível).
SONS_EXTRAS = {
    "A": ["A! Aaaa, de asa!", "A! Aaaa, de abacaxi!", "A! Aaaa, de árvore!"],
    "E": ["É! Ééé, de égua!"],
    "I": ["I! Iiii, de igreja!", "I! Iiii, de irmão!"],
    "O": ["Ô! Ôôô, de osso!", "Ô! Ôôô, de orelha!"],
    "U": ["U! Uuuu, de urubu!", "U! Uuuu, de unicórnio!"],
    "M": ["O M faz mmmm, de mamãe!", "O M faz mmmm, de melancia!", "O M faz mmmm, de morango!"],
    "P": ["O P faz pa, pe, pi, po, pu, de peixe!", "O P faz pa, pe, pi, po, pu, de pera!", "O P faz pa, pe, pi, po, pu, de pente!"],
    "L": ["O L faz llll, de limão!", "O L faz llll, de laranja!", "O L faz llll, de lobo!"],
    "T": ["O T faz ta, te, ti, to, tu, de tartaruga!", "O T faz ta, te, ti, to, tu, de tigre!", "O T faz ta, te, ti, to, tu, de telefone!"],
    "B": ["O B faz ba, be, bi, bo, bu, de barco!", "O B faz ba, be, bi, bo, bu, de boi!", "O B faz ba, be, bi, bo, bu, de beijo!"],
    "D": ["O D faz da, de, di, do, du, de dente!", "O D faz da, de, di, do, du, de doce!"],
    "F": ["O F faz ffff, de formiga!", "O F faz ffff, de festa!", "O F faz ffff, de feijão!"],
    "V": ["O V faz vvvv, de vovó!", "O V faz vvvv, de vento!"],
    "N": ["O N faz nnnn, de neve!", "O N faz nnnn, de noite!"],
    "S": ["O S faz ssss, de sino!", "O S faz ssss, de sorriso!", "O S faz ssss, de sacola!"],
    "R": ["O R faz ra, re, ri, ro, ru, de relógio!", "O R faz ra, re, ri, ro, ru, de rio!", "O R faz ra, re, ri, ro, ru, de rua!"],
    "C": ["O C faz ca, co, cu, de copo!", "O C faz ca, co, cu, de caju!", "O C faz ca, co, cu, de cabelo!"],
    "G": ["O G faz ga, go, gu, de garfo!", "O G faz ga, go, gu, de goiaba!"],
    "J": ["O J faz jjjj, de joelho!", "O J faz jjjj, de jabuti!"],
    "Z": ["O Z faz zzzz, de zero!"],
    "X": ["O X faz xxxx, de xarope!"],
    "H": ["O H é mudinho! Não faz som. Horta!"],
    "Q": ["O Q anda sempre com o U: qua, que, qui, de quatro!"],
}

CORES = ["FF7A45", "4AA8FF", "5DBB63", "A77BFF", "FF8FB8", "FFC93C", "2EC4B6", "F25F5C"]

# Palavras de cada letra (o som inicial precisa ser o som "principal" da letra:
# C só com ca/co/cu, G só com ga/go/gu). As figuras ficam em Resources/Palavras.
PALAVRAS_POR_LETRA = {
    "A": ["abelha", "aranha", "aviao", "anel"],
    "E": ["elefante", "escada", "escova", "estrela"],
    "I": ["iguana", "ilha", "ioio", "iglu", "ima"],
    "O": ["ovelha", "ovo", "olho", "onibus"],
    "U": ["urso", "uva", "unha", "umbigo"],
    "M": ["macaco", "mala", "menina", "minhoca", "mesa", "moto", "mapa"],
    "P": ["pato", "pipa", "pipoca", "panela", "peteca", "porco", "pena", "pao"],
    "L": ["leao", "lua", "livro", "lapis", "lata"],
    "T": ["tatu", "tomate", "tapete", "tesoura", "trem"],
    "B": ["baleia", "bola", "bolo", "boneca", "banana", "bota", "bicicleta"],
    "D": ["dinossauro", "dado", "dedo", "dragao"],
    "F": ["foca", "faca", "folha", "fada", "fogo", "flor"],
    "V": ["vaca", "vela", "vaso", "violao"],
    "N": ["narval", "ninho", "navio", "nuvem", "nariz"],
    "S": ["sapo", "sapato", "sorvete", "sol", "saia", "suco"],
    "R": ["raposa", "rato", "rosa", "roda", "rei"],
    "C": ["coelho", "casa", "cavalo", "caneca", "camelo", "coruja", "cama", "cubo"],
    "G": ["gato", "galinha", "gota", "gorro"],
    "J": ["jacare", "janela", "joaninha", "jarra", "jipe"],
    "Z": ["zebra", "ziper"],
    "X": ["xexeu", "xicara", "xampu"],
    "H": ["hipopotamo", "helicoptero"],
    "Q": ["quati", "queijo", "quadro"],
    "K": ["kiwi", "karate"],
    "W": ["wombat"],
    "Y": ["yak"],
}

# --------------------------------------------------------------------- regra da volta 1
# O que cada letra pede de diferente (Core/Regra.cs e Core/Plano.cs):
# H não tem som, e K, W e Y são visitantes: nelas a pergunta é pela letra ("Qual figura começa com esta letra?").
PERGUNTA_PELA_LETRA = "HKWY"
VISITANTES = "KWY"
PECAS = {"Q": "qu"}  # no Junta-junta, a peça do Q é QU
# "O K veio de longe! Faz cá, de kiwi!" não serve (KIWI não começa com CÁ). Até gravar a fala nova,
# o jogo toca o nome da letra e a palavra KIWI. Quando a fala nova existir, tirar o K daqui.
SOM_PULADO = "K"
# Letras parecidas: só entram como opção errada quando a criança já acerta bem (4 opções).
# Vêm do "só no fim" das fichas das 26 letras.
PARECIDAS_SOM = {
    "A": "OUI", "B": "PD", "C": "GT", "D": "TB", "E": "AOU", "F": "VS", "G": "CD", "H": "NM", "I": "UOA",
    "J": "XZ", "K": "GT", "L": "RN", "M": "N", "N": "ML", "O": "AE", "P": "BT", "Q": "G", "R": "LG", "S": "ZFX",
    "T": "DP", "U": "AE", "V": "F", "W": "L", "X": "SJ", "Y": "A", "Z": "SJ",
}
PARECIDAS_FORMA = {
    "A": "EO", "B": "DP", "C": "OG", "D": "BO", "E": "FC", "F": "ET", "G": "CQ", "H": "NK", "I": "JT",
    "J": "IU", "K": "HX", "L": "T", "M": "NW", "N": "MH", "O": "CQ", "P": "BQ", "Q": "OG", "R": "PN", "S": "Z",
    "T": "FL", "U": "VN", "V": "UW", "W": "VM", "X": "KY", "Y": "VX", "Z": "SN",
}

# --------------------------------------------------------------------- traçado
# Coordenadas 0..1 (x → direita, y → cima). Cada traço é uma lista de pontos, na
# direção em que a criança deve traçar (de cima para baixo, da esquerda para a direita).


def arco(cx, cy, rx, ry, a0, a1, passos=None):
    """Arco de elipse de a0 a a1 (graus; a1 < a0 = sentido horário)."""
    passos = passos or max(6, int(abs(a1 - a0) / 12))
    return [(cx + rx * math.cos(math.radians(a0 + (a1 - a0) * i / passos)),
             cy + ry * math.sin(math.radians(a0 + (a1 - a0) * i / passos))) for i in range(passos + 1)]


O_ = arco(0.5, 0.5, 0.42, 0.5, 90, 450)

TRACOS = {
    "A": [[(0.5, 1), (0.1, 0)], [(0.5, 1), (0.9, 0)], [(0.27, 0.38), (0.73, 0.38)]],
    "B": [[(0.2, 1), (0.2, 0)],
          [(0.2, 1), (0.5, 1)] + arco(0.5, 0.76, 0.26, 0.24, 90, -90) + [(0.2, 0.52)],
          [(0.2, 0.52), (0.54, 0.52)] + arco(0.54, 0.26, 0.28, 0.26, 90, -90) + [(0.2, 0)]],
    "C": [arco(0.52, 0.5, 0.42, 0.5, 40, 320)],
    "D": [[(0.2, 1), (0.2, 0)], [(0.2, 1), (0.4, 1)] + arco(0.4, 0.5, 0.42, 0.5, 90, -90) + [(0.2, 0)]],
    "E": [[(0.8, 1), (0.22, 1), (0.22, 0), (0.8, 0)], [(0.22, 0.5), (0.7, 0.5)]],
    "F": [[(0.8, 1), (0.22, 1), (0.22, 0)], [(0.22, 0.5), (0.7, 0.5)]],
    "G": [arco(0.5, 0.5, 0.42, 0.5, 40, 340) + [(0.9, 0.45), (0.58, 0.45)]],
    "H": [[(0.2, 1), (0.2, 0)], [(0.8, 1), (0.8, 0)], [(0.2, 0.5), (0.8, 0.5)]],
    "I": [[(0.5, 1), (0.5, 0)]],
    "J": [[(0.72, 1), (0.72, 0.3)] + arco(0.46, 0.3, 0.26, 0.3, 0, -180)],
    "K": [[(0.22, 1), (0.22, 0)], [(0.8, 1), (0.22, 0.42)], [(0.4, 0.58), (0.82, 0)]],
    "L": [[(0.25, 1), (0.25, 0), (0.8, 0)]],
    "M": [[(0.12, 0), (0.12, 1), (0.5, 0.3), (0.88, 1), (0.88, 0)]],
    "N": [[(0.18, 0), (0.18, 1), (0.82, 0), (0.82, 1)]],
    "O": [O_],
    "P": [[(0.22, 1), (0.22, 0)], [(0.22, 1), (0.52, 1)] + arco(0.52, 0.74, 0.27, 0.26, 90, -90) + [(0.22, 0.48)]],
    "Q": [O_, [(0.6, 0.28), (0.9, 0)]],
    "R": [[(0.22, 1), (0.22, 0)], [(0.22, 1), (0.52, 1)] + arco(0.52, 0.74, 0.27, 0.26, 90, -90) + [(0.22, 0.48)],
          [(0.48, 0.48), (0.84, 0)]],
    "S": [arco(0.5, 0.75, 0.32, 0.25, 20, 270) + arco(0.5, 0.25, 0.32, 0.25, 90, -160)],
    "T": [[(0.1, 1), (0.9, 1)], [(0.5, 1), (0.5, 0)]],
    "U": [[(0.2, 1), (0.2, 0.32)] + arco(0.5, 0.32, 0.3, 0.32, 180, 360) + [(0.8, 1)]],
    "V": [[(0.1, 1), (0.5, 0), (0.9, 1)]],
    "W": [[(0.04, 1), (0.27, 0), (0.5, 0.62), (0.73, 0), (0.96, 1)]],
    "X": [[(0.15, 1), (0.85, 0)], [(0.85, 1), (0.15, 0)]],
    "Y": [[(0.15, 1), (0.5, 0.5)], [(0.85, 1), (0.5, 0.5), (0.5, 0)]],
    "Z": [[(0.15, 1), (0.85, 1), (0.15, 0), (0.85, 0)]],
}


def reamostrar(pontos, passo=0.045):
    """Pontos igualmente espaçados ao longo do traço (o jogo segue o dedo de ponto em ponto)."""
    res = [pontos[0]]
    resto = 0.0
    for (x0, y0), (x1, y1) in zip(pontos, pontos[1:]):
        seg = math.hypot(x1 - x0, y1 - y0)
        d = passo - resto
        while d <= seg:
            t = d / seg
            res.append((x0 + (x1 - x0) * t, y0 + (y1 - y0) * t))
            d += passo
        resto = seg - (d - passo)
    if math.hypot(res[-1][0] - pontos[-1][0], res[-1][1] - pontos[-1][1]) > passo * 0.3:
        res.append(pontos[-1])
    return [round(v, 3) for p in res for v in p]  # achatado: x0,y0,x1,y1…


def sem_acento(t):
    t = unicodedata.normalize("NFD", t)
    return "".join(c for c in t if unicodedata.category(c) != "Mn")


def main():
    banco = json.loads(PALAVRAS_JSON.read_text(encoding="utf-8"))
    ids = {p["id"] for p in banco["palavras"]}
    faltando = set()
    letras = []
    ordem = 0
    for r_i, (rid, rnome, rletras) in enumerate(REGIOES):
        for L in rletras:
            animal, nome, artigo, som, familia = BICHOS[L]
            if not familia and L in ENCONTROS:
                familia = ENCONTROS[L]
            palavras = PALAVRAS_POR_LETRA[L]
            for p in palavras + [animal]:
                if p not in ids:
                    faltando.add(p)
                elif not sem_acento(next(x["texto"] for x in banco["palavras"] if x["id"] == p)).upper().startswith(L):
                    raise SystemExit(f"{p} não começa com {L}")
            letras.append({
                "letra": L,
                "minuscula": L.lower(),
                "ordem": ordem,
                "regiao": rid,
                "animal": animal,
                "nome": nome,
                "artigo": artigo,
                "cor": CORES[ordem % len(CORES)],
                "vogal": L in "AEIOU",
                "estrangeira": L in "KWY",
                "pergunta": "letra" if L in PERGUNTA_PELA_LETRA else "som",
                "visitante": L in VISITANTES,
                "peca": PECAS.get(L, L.lower()),
                "somPulado": L in SOM_PULADO,
                "parecidasSom": PARECIDAS_SOM[L],
                "parecidasForma": PARECIDAS_FORMA[L],
                "imagem": f"Letras/{L}",
                # quem fala é sempre a Pipoca (decidido em 15/12/2026): ela apresenta o bichinho
                "apresentacao": f"Olha só! {'Esta' if artigo == 'a' else 'Este'} é {artigo} {nome}, {'a' if artigo == 'a' else 'o'} {next(x['texto'] for x in banco['palavras'] if x['id'] == animal) if animal in ids else animal}! {'Ela' if artigo == 'a' else 'Ele'} é a letra {L}!",
                "som": som,
                "audioApresentacao": f"Voz/letra_{L.lower()}_ola",
                "audioSom": f"Voz/letra_{L.lower()}_som",
                "audioNome": f"Voz/letra_{L.lower()}_nome",
                "sonsExtras": SONS_EXTRAS.get(L, []),
                "audioSonsExtras": [f"Voz/letra_{L.lower()}_som_{i + 2}" for i in range(len(SONS_EXTRAS.get(L, [])))],
                "familia": familia,
                "audioFamilia": [f"Voz/familia_{s}" for s in familia],
                "palavras": palavras,
                "tracos": [{"p": reamostrar(t)} for t in TRACOS[L]],
            })
            ordem += 1
    if faltando:
        raise SystemExit("Palavras faltando em gerar_dados.py: " + ", ".join(sorted(faltando)))
    dados = {
        "versao": 2,
        "regioes": [{"id": rid, "nome": rnome, "letras": rl, "cenario": f"Cenarios/{rid}",
                     "mapa": list(POS_MAPA[rid])} for rid, rnome, rl in REGIOES],
        "ilha": {"nome": "Ilha das Sílabas", "cenario": "Cenarios/ilha", "mapa": list(POS_MAPA["ilha"])},
        "letras": letras,
    }
    SAIDA.write_text(json.dumps(dados, ensure_ascii=False, indent=1), encoding="utf-8")
    pts = sum(len(t["p"]) // 2 for l in letras for t in l["tracos"])
    print(f"{len(letras)} letras em {len(REGIOES)} regiões · {pts} pontos de traçado → {SAIDA.relative_to(RAIZ)}")


if __name__ == "__main__":
    main()
