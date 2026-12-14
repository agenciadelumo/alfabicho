# Pilotos de produção (13/12/2026)

Testes pequenos para decidir ferramentas antes de produzir as 26 letras.

## 1. Fichas de personagem (Higgsfield)

| Arquivo | Modelo | Custo |
|---|---|---|
| `fichas/ficha_valu_nb3.jpg` | Nano Banana 3, 2K | 0,75 crédito |
| `fichas/ficha_bia_nb3.jpg` | Nano Banana 3, 2K | 0,75 crédito |
| `fichas/ficha_pipoca_nb3.jpg` | Nano Banana 3, 2K | 0,75 crédito |
| `fichas/bocas_valu_nb3.jpg` | Nano Banana 3, 2K (8 bocas para sincronia labial) | 0,75 crédito |
| `fichas/comparacao_modelos_valu.jpg` | NB3 × Nano Banana Pro (2) × Seedream 5 Pro (2,5) | 4,5 créditos |

Cada ficha partiu da arte atual do jogo como referência (frente, 3/4, perfil e costas).

**Resultado:** o Nano Banana 3 foi o melhor e o mais barato. Manteve o estilo de livro ilustrado,
acertou as costas (nó do lenço atrás) e deixou o fundo branco puro. O Nano Banana Pro pôs a ponta
do lenço nas costas, e o Seedream deixou o fundo levemente acinzentado.

Os originais em 2720×1530 ficam em `Art/_Fontes/` (ficha_*.png, bocas_valu.png).

## 2. Animação com voz no mapa (`valu_fala_mapa.mp4`)

A Valu fala a apresentação dela ("Oi! Eu sou a Valu, a vaca! Eu sou a letra V!"), na voz da
Nandinha, trocando só a boca, com as 8 bocas da folha acima. A sincronia usa o tempo de cada
palavra que o ElevenLabs devolve, e cada letra vira uma boca (o português escrito é quase
fonético). Com o áudio em silêncio, a boca fecha.

Por que assim, e não vídeo gerado: custa 0,75 crédito por bicho (uma folha de bocas), serve para
todas as falas sem gerar nada de novo, pesa quase nada no WebGL, funciona offline e pode ficar
parado no Modo Calmo. Este piloto foi um vídeo de teste: no jogo não há componente de 8 bocas.

Atualização de 14/12/2026: com a arte 3D de pelúcia, cada bicho tem dois quadros de boca (aberta e
fechada) e um de olhos fechados. No jogo, o `Vivo` (em `AtividadeBase.cs`) e a `Pipoca` trocam esses
quadros pelo volume da voz, piscam de vez em quando e mostram comemora/pensando no acerto e no erro.

## 3. Música da letra B (`musica_B_bia_baleia.mp3`)

ElevenLabs Music v2.5, 75 s, letra própria no modelo do jogo ("O B faz ba, be, bi, bo, bu";
"Eu sou a letra B!") e só palavras do banco do B (baleia, bola, bolo, boneca, banana, bota).
Arranjo calmo: violão, ukulele, chocalho e glockenspiel, cerca de 92 BPM. O volume é estável
(LRA 3,2 LU), sem sustos, bom também para o Modo Calmo.

Custo: 1.125 créditos do ElevenLabs (cerca de US$ 0,41). A 2ª versão falhou por **falta de saldo
no ElevenLabs**.

**Precisa de ouvido humano:** confira se a letra está cantada inteira e com dicção clara antes de
aprovar o modelo para as 26 letras.

Letra:

```
[Verso 1]
Oi! Eu sou a Bia, a baleia!
Eu sou a letra B!
B, B, B, de baleia,
vem cantar com a Bia, vem!

[Refrão]
O B faz ba, be, bi, bo, bu!
Ba, be, bi, bo, bu!
O B faz ba, be, bi, bo, bu,
de baleia!

[Verso 2]
Bo-la, bo-lo, bo-ne-ca,
ba-na-na e bo-ta também!
Tudo isso começa com B,
B de Bia, de baleia, B!

[Refrão]

[Final]
Eu sou a Bia, a baleia!
Eu sou a letra B!
```

## Decisão depois dos pilotos (13/12/2026)

A produção passa a ser toda no ElevenLabs: Nano Banana 3 para imagens e animações, HappyWan para vídeos, Music v2.5, Nandinha e Sound Effects. Os pilotos de arte foram feitos no Higgsfield e servem de referência de estilo. Orçamento em `Docs/PROPOSTA_v2.md` ("Orçamento de créditos do ElevenLabs").
