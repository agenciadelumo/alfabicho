# Elenco do Alfabicho em 3D de pelúcia: fichas para o Gemini

Decisão da Delumo em 14/12/2026: testar o estilo 3D de pelúcia, com personagens animados. A Delumo gera os personagens no Gemini, a partir dos prompts abaixo, e manda as imagens. O Claude usa essas imagens como referência para as animações e as interações no jogo.

## Como fazer no Gemini

1. Abra uma conversa nova para cada personagem e anexe o desenho 2D atual dele (em `Assets/_Project/Resources/Letras/<letra>.png`; da Pipoca, `Mascote/acenando.png` e `Art/_Fontes/ficha_pipoca.png`).
2. Cole o prompt 1 (ficha). Se o personagem sair diferente do desenho atual (cor, acessório, marcas), peça para corrigir só aquilo.
3. Na mesma conversa, cole os prompts seguintes, um de cada vez.
4. Baixe cada imagem no tamanho cheio (PNG), sem print de tela, e salve com o nome indicado.
5. Mande as imagens aqui no chat, de um personagem por vez ou em lote.

## Regras

- Não escreva nome de desenho, filme, canal ou marca no prompt (nem "estilo Cocomelon"). O estilo é descrito pelas características: 3D, pelúcia, proporções fofas.
- Libras nunca por IA: não peça personagens fazendo sinais, letras do alfabeto manual ou gestos de Libras.
- A Pipoca sempre com a flor amarela-clara de 5 pétalas junto da orelha.
- Fundo liso de uma cor só, sem cenário e sem chão. O Claude tira o fundo depois.
- Personagem centralizado e longe das bordas.

### Patas e letra no peito (decidido em 15/12/2026)

Estas duas regras valem para toda arte nova e passam na frente dos prompts antigos abaixo (onde eles dizem "mão no queixo", "mão aberta", "joinha" ou "dedinhos", vale esta regra).

- **Patas da frente:** cada pata é um toco arredondado e liso, como a ponta fechada de uma meia de pelúcia. É uma forma única e inteira: sem dedos, sem polegar, sem vincos, sem garras, sem almofadinhas e sem palma. Nada de pata no queixo ou no rosto, nem dedo apontando. Assim nenhuma pose lembra um sinal de Libras. Na pose "pensando", os bracinhos descem soltos ao lado do corpo. Casco fendido (ovelha, vaca) e asa com penas abertas não contam como dedos.
- **Letra do bicho:** no peito, preso no meio do lenço (ou logo abaixo do laço), um broche redondo de feltro branco com borda costurada e a letra maiúscula do bicho bordada em azul-escuro, grande e legível. Só essa letra. A Pipoca não tem letra. Prompt usado:
  > No peito, bem visível de frente, preso no meio do lenço (ou logo abaixo do laço, se o bicho usar laço), coloque um broche redondo de feltro branco com borda costurada e a letra maiúscula "X" bordada em azul-escuro, grande, centralizada e bem legível. Só essa letra; nenhuma outra letra, número ou texto.
- **Pose "pensando":** os bracinhos ficam atrás das costas, com as patas escondidas. Foi o único jeito de a ponta da pata não voltar com gomo de dedo.
- **Base e resolução:** imagens de base de 2048 px com mais de ~14 MB travam e falham no provedor. Use como base a prévia leve da geração (webp 1024 px), anexada pela URL. As edições saem em 1K e o processamento amplia para o tamanho do quadro original.

## Estilo (já está dentro do prompt 1 de cada personagem)

> Estilo: personagem 3D de animação infantil para crianças pequenas, com cara de brinquedo de pelúcia macio. Proporções fofas e arredondadas: cabeça grande (quase metade da altura), corpo pequeno e gordinho, patas curtas. Olhos grandes e brilhantes, com dois pontinhos de luz. Bochechas rosadas suaves. Textura de pelúcia aveludada, com pelinhos curtos visíveis de perto (nas partes lisas, como bico, chifre ou casco, um acabamento de borracha macia). Luz de estúdio suave vinda de cima e da esquerda, sombras leves, cores quentes e alegres, sem neon. Expressão simpática e acolhedora. Personagem original: não copie nenhum personagem de desenho, filme ou marca. Sem texto, sem letras, sem logotipo.

## O que cada bicho precisa ter

| Arquivo | Para que serve no jogo |
|---|---|
| `ficha` | Referência fixa do personagem (cores, proporções, todas as vistas). Base para novas poses e vídeos. |
| `oi` | Substitui o desenho atual da letra (`Letras/<letra>.png`). |
| `olhos` | Piscar: o jogo troca por um instante. |
| `boca` | Falar: o jogo alterna boca aberta e fechada no ritmo da voz. |
| `comemora` | Quando a criança acerta. |
| `pensando` | Quando é para tentar de novo, sem cara de erro. |

A Pipoca tem ficha, as 9 poses que o jogo já usa, `olhos` e `boca`.

## Pipoca, a capivara (mascote)

- **Região:** Mascote e guia · **cor:** `#C98A4B`
- **Aparência:** capivara menina cor de caramelo (#C98A4B), corpo de barril, focinho largo e quadradinho, nariz grande escuro, orelhas pequenas e redondas, olhos castanhos brilhantes, barriga mais clara, patas curtas.
- **Acessório:** lenço amarelo com estampa de pipoquinhas amarrado no pescoço, e uma flor amarela-clara de 5 pétalas redondas com miolo laranja presa junto da orelha direita dela (do lado esquerdo de quem olha).
- **Fundo:** branco.
- **Cuidado:** A flor vai em TODAS as imagens da Pipoca. Anexe a ficha final 2D (Art/_Fontes/ficha_pipoca.png) e uma pose atual.

**1. Ficha (4 vistas)** → `pipoca_ficha.png`

```text
Estilo: personagem 3D de animação infantil para crianças pequenas, com cara de brinquedo de pelúcia macio. Proporções fofas e arredondadas: cabeça grande (quase metade da altura), corpo pequeno e gordinho, patas curtas. Olhos grandes e brilhantes, com dois pontinhos de luz. Bochechas rosadas suaves. Textura de pelúcia aveludada, com pelinhos curtos visíveis de perto (nas partes lisas, como bico, chifre ou casco, um acabamento de borracha macia). Luz de estúdio suave vinda de cima e da esquerda, sombras leves, cores quentes e alegres, sem neon. Expressão simpática e acolhedora. Personagem original: não copie nenhum personagem de desenho, filme ou marca. Sem texto, sem letras, sem logotipo.

Personagem: capivara. Aparência: capivara menina cor de caramelo (#C98A4B), corpo de barril, focinho largo e quadradinho, nariz grande escuro, orelhas pequenas e redondas, olhos castanhos brilhantes, barriga mais clara, patas curtas. Acessório: lenço amarelo com estampa de pipoquinhas amarrado no pescoço, e uma flor amarela-clara de 5 pétalas redondas com miolo laranja presa junto da orelha direita dela (do lado esquerdo de quem olha).
Use os desenhos 2D anexados como referência de identidade: mesmas cores, a flor e o lenço. Mude só o estilo, para 3D de pelúcia.

Faça uma ficha de personagem em formato 16:9 com o personagem 4 vezes, lado a lado, do mesmo tamanho e na mesma altura: de frente, de três-quartos, de perfil e de costas. Corpo inteiro, em pé, braços relaxados, expressão simpática. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**2. Pose: acenando** → `pipoca_acenando.png`

```text
Usando a ficha que você acabou de fazer, crie só a Pipoca, corpo inteiro, acenando com a mão direita, sorrindo de boca aberta (pose principal). A flor junto da orelha e o lenço sempre aparecem. Formato quadrado 1:1, personagem centralizado, ocupando cerca de 85% da altura, longe das bordas. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**3. Pose: falando** → `pipoca_falando.png`

```text
Agora a mesma Pipoca, corpo inteiro, falando, com uma mão aberta para o lado, como quem explica. A flor junto da orelha e o lenço sempre aparecem. Formato quadrado 1:1, personagem centralizado, ocupando cerca de 85% da altura, longe das bordas. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**4. Pose: apontando** → `pipoca_apontando.png`

```text
Agora a mesma Pipoca, corpo inteiro, apontando para o lado direito da imagem com o braço esticado. A flor junto da orelha e o lenço sempre aparecem. Formato quadrado 1:1, personagem centralizado, ocupando cerca de 85% da altura, longe das bordas. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**5. Pose: comemorando** → `pipoca_comemorando.png`

```text
Agora a mesma Pipoca, corpo inteiro, os dois braços para cima, olhos fechados de alegria, boca aberta. A flor junto da orelha e o lenço sempre aparecem. Formato quadrado 1:1, personagem centralizado, ocupando cerca de 85% da altura, longe das bordas. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**6. Pose: joinha** → `pipoca_joinha.png`

```text
Agora a mesma Pipoca, corpo inteiro, fazendo joinha com uma mão, sorrindo. A flor junto da orelha e o lenço sempre aparecem. Formato quadrado 1:1, personagem centralizado, ocupando cerca de 85% da altura, longe das bordas. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**7. Pose: pensando** → `pipoca_pensando.png`

```text
Agora a mesma Pipoca, corpo inteiro, uma mão no queixo, olhando para cima, pensativa. A flor junto da orelha e o lenço sempre aparecem. Formato quadrado 1:1, personagem centralizado, ocupando cerca de 85% da altura, longe das bordas. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**8. Pose: pulando** → `pipoca_pulando.png`

```text
Agora a mesma Pipoca, corpo inteiro, dando um pulinho, com as pernas no ar e os braços abertos. A flor junto da orelha e o lenço sempre aparecem. Formato quadrado 1:1, personagem centralizado, ocupando cerca de 85% da altura, longe das bordas. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**9. Pose: surpresa** → `pipoca_surpresa.png`

```text
Agora a mesma Pipoca, corpo inteiro, as duas mãos no rosto, boca em O, surpresa e contente. A flor junto da orelha e o lenço sempre aparecem. Formato quadrado 1:1, personagem centralizado, ocupando cerca de 85% da altura, longe das bordas. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**10. Pose: festa** → `pipoca_festa.png`

```text
Agora a mesma Pipoca, corpo inteiro, com um chapeuzinho de festa listrado colorido, acenando. A flor junto da orelha e o lenço sempre aparecem. Formato quadrado 1:1, personagem centralizado, ocupando cerca de 85% da altura, longe das bordas. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**11. Piscar (olhos fechados)** → `pipoca_olhos.png`

```text
Mantenha a imagem da pose 'acenando' exatamente igual (mesma pose, enquadramento, luz e fundo). Mude só os olhos: fechados, num piscar tranquilo e feliz. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**12. Falar (boca fechada)** → `pipoca_boca.png`

```text
Mantenha a imagem da pose 'acenando' exatamente igual (mesma pose, enquadramento, luz e fundo). Mude só a boca: fechada, num sorriso suave. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

## A · Aninha, a abelha

- **Região:** Praça das Vogais · **cor da letra:** `#FF7A45`
- **Aparência:** abelhinha menina, corpo redondo com listras amarelo-ouro e marrom-escuro, cabeça amarela, duas antenas finas com bolinha na ponta, asas transparentes azuladas, cílios delicados, perninhas e bracinhos marrom-escuros.
- **Acessório:** lenço vermelho amarrado no pescoço.
- **Fundo:** branco.
- **Cuidado:** Sem ferrão aparente (fica mais amigável).

**1. Ficha (4 vistas)** → `A_abelha_ficha.png`

```text
Estilo: personagem 3D de animação infantil para crianças pequenas, com cara de brinquedo de pelúcia macio. Proporções fofas e arredondadas: cabeça grande (quase metade da altura), corpo pequeno e gordinho, patas curtas. Olhos grandes e brilhantes, com dois pontinhos de luz. Bochechas rosadas suaves. Textura de pelúcia aveludada, com pelinhos curtos visíveis de perto (nas partes lisas, como bico, chifre ou casco, um acabamento de borracha macia). Luz de estúdio suave vinda de cima e da esquerda, sombras leves, cores quentes e alegres, sem neon. Expressão simpática e acolhedora. Personagem original: não copie nenhum personagem de desenho, filme ou marca. Sem texto, sem letras, sem logotipo.

Personagem: a abelha. Aparência: abelhinha menina, corpo redondo com listras amarelo-ouro e marrom-escuro, cabeça amarela, duas antenas finas com bolinha na ponta, asas transparentes azuladas, cílios delicados, perninhas e bracinhos marrom-escuros. Acessório: lenço vermelho amarrado no pescoço.
Use o desenho 2D anexado como referência de identidade: mesmas cores, mesmas marcas e o mesmo acessório. Mude só o estilo, para 3D de pelúcia.

Faça uma ficha de personagem em formato 16:9 com o personagem 4 vezes, lado a lado, do mesmo tamanho e na mesma altura: de frente, de três-quartos, de perfil e de costas. Corpo inteiro, em pé, braços relaxados, expressão simpática. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**2. Pose principal: oi** → `A_abelha_oi.png`

```text
Usando a ficha que você acabou de fazer, crie só o personagem, de frente (levemente em três-quartos), corpo inteiro, acenando com uma mão e sorrindo com a boca aberta. Formato quadrado 1:1, personagem centralizado, ocupando cerca de 85% da altura, longe das bordas. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**3. Piscar (olhos fechados)** → `A_abelha_olhos.png`

```text
Mantenha a imagem anterior exatamente igual (mesma pose, enquadramento, luz e fundo). Mude só os olhos: fechados, num piscar tranquilo e feliz. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**4. Falar (boca fechada)** → `A_abelha_boca.png`

```text
Mantenha a imagem da pose 'oi' exatamente igual (mesma pose, enquadramento, luz e fundo). Mude só a boca: fechada, num sorriso suave. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**5. Acerto: comemorando** → `A_abelha_comemora.png`

```text
Agora o mesmo personagem comemorando: os dois braços para cima, olhos felizes, boca aberta. Mesmo formato quadrado, mesmo tamanho e mesmo fundo. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**6. Tentar de novo: pensando** → `A_abelha_pensando.png`

```text
Agora o mesmo personagem pensando: uma mão no queixo, olhando para cima, com um sorriso leve. Mesmo formato quadrado, mesmo tamanho e mesmo fundo. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

## E · Edu, o elefante

- **Região:** Praça das Vogais · **cor da letra:** `#4AA8FF`
- **Aparência:** elefantinho cinza-azulado, orelhas grandes e redondas com interior rosado, tromba curta e curvada para cima, unhas claras nas patas, rabinho fino com tufo na ponta, barriga um pouco mais clara.
- **Acessório:** lenço vermelho amarrado no pescoço.
- **Fundo:** branco.
- **Cuidado:** Sem presas (filhote).

**1. Ficha (4 vistas)** → `E_elefante_ficha.png`

```text
Estilo: personagem 3D de animação infantil para crianças pequenas, com cara de brinquedo de pelúcia macio. Proporções fofas e arredondadas: cabeça grande (quase metade da altura), corpo pequeno e gordinho, patas curtas. Olhos grandes e brilhantes, com dois pontinhos de luz. Bochechas rosadas suaves. Textura de pelúcia aveludada, com pelinhos curtos visíveis de perto (nas partes lisas, como bico, chifre ou casco, um acabamento de borracha macia). Luz de estúdio suave vinda de cima e da esquerda, sombras leves, cores quentes e alegres, sem neon. Expressão simpática e acolhedora. Personagem original: não copie nenhum personagem de desenho, filme ou marca. Sem texto, sem letras, sem logotipo.

Personagem: o elefante. Aparência: elefantinho cinza-azulado, orelhas grandes e redondas com interior rosado, tromba curta e curvada para cima, unhas claras nas patas, rabinho fino com tufo na ponta, barriga um pouco mais clara. Acessório: lenço vermelho amarrado no pescoço.
Use o desenho 2D anexado como referência de identidade: mesmas cores, mesmas marcas e o mesmo acessório. Mude só o estilo, para 3D de pelúcia.

Faça uma ficha de personagem em formato 16:9 com o personagem 4 vezes, lado a lado, do mesmo tamanho e na mesma altura: de frente, de três-quartos, de perfil e de costas. Corpo inteiro, em pé, braços relaxados, expressão simpática. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**2. Pose principal: oi** → `E_elefante_oi.png`

```text
Usando a ficha que você acabou de fazer, crie só o personagem, de frente (levemente em três-quartos), corpo inteiro, acenando com uma mão e sorrindo com a boca aberta. Formato quadrado 1:1, personagem centralizado, ocupando cerca de 85% da altura, longe das bordas. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**3. Piscar (olhos fechados)** → `E_elefante_olhos.png`

```text
Mantenha a imagem anterior exatamente igual (mesma pose, enquadramento, luz e fundo). Mude só os olhos: fechados, num piscar tranquilo e feliz. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**4. Falar (boca fechada)** → `E_elefante_boca.png`

```text
Mantenha a imagem da pose 'oi' exatamente igual (mesma pose, enquadramento, luz e fundo). Mude só a boca: fechada, num sorriso suave. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**5. Acerto: comemorando** → `E_elefante_comemora.png`

```text
Agora o mesmo personagem comemorando: os dois braços para cima, olhos felizes, boca aberta. Mesmo formato quadrado, mesmo tamanho e mesmo fundo. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**6. Tentar de novo: pensando** → `E_elefante_pensando.png`

```text
Agora o mesmo personagem pensando: uma mão no queixo, olhando para cima, com um sorriso leve. Mesmo formato quadrado, mesmo tamanho e mesmo fundo. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

## I · Iara, a iguana

- **Região:** Praça das Vogais · **cor da letra:** `#5DBB63`
- **Aparência:** iguana menina verde, crista de espinhos macios verde-escuros do alto da cabeça até a cauda, olhos cor de âmbar, papo (papada) verde-claro, cauda comprida com faixas verde-escuras, escamas suaves e arredondadas, patas com dedinhos.
- **Acessório:** lenço vermelho amarrado no pescoço.
- **Fundo:** branco.
- **Cuidado:** Espinhos arredondados e macios, nada pontudo ou assustador.

**1. Ficha (4 vistas)** → `I_iguana_ficha.png`

```text
Estilo: personagem 3D de animação infantil para crianças pequenas, com cara de brinquedo de pelúcia macio. Proporções fofas e arredondadas: cabeça grande (quase metade da altura), corpo pequeno e gordinho, patas curtas. Olhos grandes e brilhantes, com dois pontinhos de luz. Bochechas rosadas suaves. Textura de pelúcia aveludada, com pelinhos curtos visíveis de perto (nas partes lisas, como bico, chifre ou casco, um acabamento de borracha macia). Luz de estúdio suave vinda de cima e da esquerda, sombras leves, cores quentes e alegres, sem neon. Expressão simpática e acolhedora. Personagem original: não copie nenhum personagem de desenho, filme ou marca. Sem texto, sem letras, sem logotipo.

Personagem: a iguana. Aparência: iguana menina verde, crista de espinhos macios verde-escuros do alto da cabeça até a cauda, olhos cor de âmbar, papo (papada) verde-claro, cauda comprida com faixas verde-escuras, escamas suaves e arredondadas, patas com dedinhos. Acessório: lenço vermelho amarrado no pescoço.
Use o desenho 2D anexado como referência de identidade: mesmas cores, mesmas marcas e o mesmo acessório. Mude só o estilo, para 3D de pelúcia.

Faça uma ficha de personagem em formato 16:9 com o personagem 4 vezes, lado a lado, do mesmo tamanho e na mesma altura: de frente, de três-quartos, de perfil e de costas. Corpo inteiro, em pé, braços relaxados, expressão simpática. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**2. Pose principal: oi** → `I_iguana_oi.png`

```text
Usando a ficha que você acabou de fazer, crie só o personagem, de frente (levemente em três-quartos), corpo inteiro, acenando com uma mão e sorrindo com a boca aberta. Formato quadrado 1:1, personagem centralizado, ocupando cerca de 85% da altura, longe das bordas. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**3. Piscar (olhos fechados)** → `I_iguana_olhos.png`

```text
Mantenha a imagem anterior exatamente igual (mesma pose, enquadramento, luz e fundo). Mude só os olhos: fechados, num piscar tranquilo e feliz. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**4. Falar (boca fechada)** → `I_iguana_boca.png`

```text
Mantenha a imagem da pose 'oi' exatamente igual (mesma pose, enquadramento, luz e fundo). Mude só a boca: fechada, num sorriso suave. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**5. Acerto: comemorando** → `I_iguana_comemora.png`

```text
Agora o mesmo personagem comemorando: os dois braços para cima, olhos felizes, boca aberta. Mesmo formato quadrado, mesmo tamanho e mesmo fundo. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**6. Tentar de novo: pensando** → `I_iguana_pensando.png`

```text
Agora o mesmo personagem pensando: uma mão no queixo, olhando para cima, com um sorriso leve. Mesmo formato quadrado, mesmo tamanho e mesmo fundo. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

## O · Olívia, a ovelha

- **Região:** Praça das Vogais · **cor da letra:** `#A77BFF`
- **Aparência:** ovelhinha menina com lã creme bem encaracolada e fofa (como nuvem), rosto e orelhas rosa-claro sem lã, patinhas rosadas finas com cascos marrom-escuros.
- **Acessório:** laço grande lilás preso numa fitinha lilás no pescoço.
- **Fundo:** azul-claro.
- **Cuidado:** Use fundo azul-claro, porque a lã é quase branca.

**1. Ficha (4 vistas)** → `O_ovelha_ficha.png`

```text
Estilo: personagem 3D de animação infantil para crianças pequenas, com cara de brinquedo de pelúcia macio. Proporções fofas e arredondadas: cabeça grande (quase metade da altura), corpo pequeno e gordinho, patas curtas. Olhos grandes e brilhantes, com dois pontinhos de luz. Bochechas rosadas suaves. Textura de pelúcia aveludada, com pelinhos curtos visíveis de perto (nas partes lisas, como bico, chifre ou casco, um acabamento de borracha macia). Luz de estúdio suave vinda de cima e da esquerda, sombras leves, cores quentes e alegres, sem neon. Expressão simpática e acolhedora. Personagem original: não copie nenhum personagem de desenho, filme ou marca. Sem texto, sem letras, sem logotipo.

Personagem: a ovelha. Aparência: ovelhinha menina com lã creme bem encaracolada e fofa (como nuvem), rosto e orelhas rosa-claro sem lã, patinhas rosadas finas com cascos marrom-escuros. Acessório: laço grande lilás preso numa fitinha lilás no pescoço.
Use o desenho 2D anexado como referência de identidade: mesmas cores, mesmas marcas e o mesmo acessório. Mude só o estilo, para 3D de pelúcia.

Faça uma ficha de personagem em formato 16:9 com o personagem 4 vezes, lado a lado, do mesmo tamanho e na mesma altura: de frente, de três-quartos, de perfil e de costas. Corpo inteiro, em pé, braços relaxados, expressão simpática. Fundo liso de uma cor só, azul-claro (#BFE6FF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**2. Pose principal: oi** → `O_ovelha_oi.png`

```text
Usando a ficha que você acabou de fazer, crie só o personagem, de frente (levemente em três-quartos), corpo inteiro, acenando com uma mão e sorrindo com a boca aberta. Formato quadrado 1:1, personagem centralizado, ocupando cerca de 85% da altura, longe das bordas. Fundo liso de uma cor só, azul-claro (#BFE6FF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**3. Piscar (olhos fechados)** → `O_ovelha_olhos.png`

```text
Mantenha a imagem anterior exatamente igual (mesma pose, enquadramento, luz e fundo). Mude só os olhos: fechados, num piscar tranquilo e feliz. Fundo liso de uma cor só, azul-claro (#BFE6FF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**4. Falar (boca fechada)** → `O_ovelha_boca.png`

```text
Mantenha a imagem da pose 'oi' exatamente igual (mesma pose, enquadramento, luz e fundo). Mude só a boca: fechada, num sorriso suave. Fundo liso de uma cor só, azul-claro (#BFE6FF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**5. Acerto: comemorando** → `O_ovelha_comemora.png`

```text
Agora o mesmo personagem comemorando: os dois braços para cima, olhos felizes, boca aberta. Mesmo formato quadrado, mesmo tamanho e mesmo fundo. Fundo liso de uma cor só, azul-claro (#BFE6FF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**6. Tentar de novo: pensando** → `O_ovelha_pensando.png`

```text
Agora o mesmo personagem pensando: uma mão no queixo, olhando para cima, com um sorriso leve. Mesmo formato quadrado, mesmo tamanho e mesmo fundo. Fundo liso de uma cor só, azul-claro (#BFE6FF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

## U · Uli, o urso

- **Região:** Praça das Vogais · **cor da letra:** `#FF8FB8`
- **Aparência:** ursinho marrom-chocolate, orelhas redondas, focinho e barriga marrom-claro, nariz escuro em forma de triângulo arredondado, almofadinhas das patas mais claras.
- **Acessório:** gravata-borboleta amarela com bolinhas laranja.
- **Fundo:** branco.

**1. Ficha (4 vistas)** → `U_urso_ficha.png`

```text
Estilo: personagem 3D de animação infantil para crianças pequenas, com cara de brinquedo de pelúcia macio. Proporções fofas e arredondadas: cabeça grande (quase metade da altura), corpo pequeno e gordinho, patas curtas. Olhos grandes e brilhantes, com dois pontinhos de luz. Bochechas rosadas suaves. Textura de pelúcia aveludada, com pelinhos curtos visíveis de perto (nas partes lisas, como bico, chifre ou casco, um acabamento de borracha macia). Luz de estúdio suave vinda de cima e da esquerda, sombras leves, cores quentes e alegres, sem neon. Expressão simpática e acolhedora. Personagem original: não copie nenhum personagem de desenho, filme ou marca. Sem texto, sem letras, sem logotipo.

Personagem: o urso. Aparência: ursinho marrom-chocolate, orelhas redondas, focinho e barriga marrom-claro, nariz escuro em forma de triângulo arredondado, almofadinhas das patas mais claras. Acessório: gravata-borboleta amarela com bolinhas laranja.
Use o desenho 2D anexado como referência de identidade: mesmas cores, mesmas marcas e o mesmo acessório. Mude só o estilo, para 3D de pelúcia.

Faça uma ficha de personagem em formato 16:9 com o personagem 4 vezes, lado a lado, do mesmo tamanho e na mesma altura: de frente, de três-quartos, de perfil e de costas. Corpo inteiro, em pé, braços relaxados, expressão simpática. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**2. Pose principal: oi** → `U_urso_oi.png`

```text
Usando a ficha que você acabou de fazer, crie só o personagem, de frente (levemente em três-quartos), corpo inteiro, acenando com uma mão e sorrindo com a boca aberta. Formato quadrado 1:1, personagem centralizado, ocupando cerca de 85% da altura, longe das bordas. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**3. Piscar (olhos fechados)** → `U_urso_olhos.png`

```text
Mantenha a imagem anterior exatamente igual (mesma pose, enquadramento, luz e fundo). Mude só os olhos: fechados, num piscar tranquilo e feliz. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**4. Falar (boca fechada)** → `U_urso_boca.png`

```text
Mantenha a imagem da pose 'oi' exatamente igual (mesma pose, enquadramento, luz e fundo). Mude só a boca: fechada, num sorriso suave. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**5. Acerto: comemorando** → `U_urso_comemora.png`

```text
Agora o mesmo personagem comemorando: os dois braços para cima, olhos felizes, boca aberta. Mesmo formato quadrado, mesmo tamanho e mesmo fundo. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**6. Tentar de novo: pensando** → `U_urso_pensando.png`

```text
Agora o mesmo personagem pensando: uma mão no queixo, olhando para cima, com um sorriso leve. Mesmo formato quadrado, mesmo tamanho e mesmo fundo. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

## M · Miro, o macaco

- **Região:** Bosque Cantante · **cor da letra:** `#FFC93C`
- **Aparência:** macaquinho marrom, rosto em forma de coração e barriga cor de bege, orelhas redondas e grandes cor de bege, cauda longa e fina que se enrola na ponta, mãos e pés compridos bege.
- **Acessório:** lenço vermelho amarrado no pescoço.
- **Fundo:** branco.

**1. Ficha (4 vistas)** → `M_macaco_ficha.png`

```text
Estilo: personagem 3D de animação infantil para crianças pequenas, com cara de brinquedo de pelúcia macio. Proporções fofas e arredondadas: cabeça grande (quase metade da altura), corpo pequeno e gordinho, patas curtas. Olhos grandes e brilhantes, com dois pontinhos de luz. Bochechas rosadas suaves. Textura de pelúcia aveludada, com pelinhos curtos visíveis de perto (nas partes lisas, como bico, chifre ou casco, um acabamento de borracha macia). Luz de estúdio suave vinda de cima e da esquerda, sombras leves, cores quentes e alegres, sem neon. Expressão simpática e acolhedora. Personagem original: não copie nenhum personagem de desenho, filme ou marca. Sem texto, sem letras, sem logotipo.

Personagem: o macaco. Aparência: macaquinho marrom, rosto em forma de coração e barriga cor de bege, orelhas redondas e grandes cor de bege, cauda longa e fina que se enrola na ponta, mãos e pés compridos bege. Acessório: lenço vermelho amarrado no pescoço.
Use o desenho 2D anexado como referência de identidade: mesmas cores, mesmas marcas e o mesmo acessório. Mude só o estilo, para 3D de pelúcia.

Faça uma ficha de personagem em formato 16:9 com o personagem 4 vezes, lado a lado, do mesmo tamanho e na mesma altura: de frente, de três-quartos, de perfil e de costas. Corpo inteiro, em pé, braços relaxados, expressão simpática. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**2. Pose principal: oi** → `M_macaco_oi.png`

```text
Usando a ficha que você acabou de fazer, crie só o personagem, de frente (levemente em três-quartos), corpo inteiro, acenando com uma mão e sorrindo com a boca aberta. Formato quadrado 1:1, personagem centralizado, ocupando cerca de 85% da altura, longe das bordas. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**3. Piscar (olhos fechados)** → `M_macaco_olhos.png`

```text
Mantenha a imagem anterior exatamente igual (mesma pose, enquadramento, luz e fundo). Mude só os olhos: fechados, num piscar tranquilo e feliz. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**4. Falar (boca fechada)** → `M_macaco_boca.png`

```text
Mantenha a imagem da pose 'oi' exatamente igual (mesma pose, enquadramento, luz e fundo). Mude só a boca: fechada, num sorriso suave. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**5. Acerto: comemorando** → `M_macaco_comemora.png`

```text
Agora o mesmo personagem comemorando: os dois braços para cima, olhos felizes, boca aberta. Mesmo formato quadrado, mesmo tamanho e mesmo fundo. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**6. Tentar de novo: pensando** → `M_macaco_pensando.png`

```text
Agora o mesmo personagem pensando: uma mão no queixo, olhando para cima, com um sorriso leve. Mesmo formato quadrado, mesmo tamanho e mesmo fundo. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

## P · Pepeu, o pato

- **Região:** Bosque Cantante · **cor da letra:** `#2EC4B6`
- **Aparência:** patinho amarelo-gema bem fofinho, bico largo laranja, pés de pato laranja, asas pequenas e redondas, um tufinho de penas no alto da cabeça.
- **Acessório:** lenço verde com estampa de folhinhas, amarrado no pescoço.
- **Fundo:** branco.

**1. Ficha (4 vistas)** → `P_pato_ficha.png`

```text
Estilo: personagem 3D de animação infantil para crianças pequenas, com cara de brinquedo de pelúcia macio. Proporções fofas e arredondadas: cabeça grande (quase metade da altura), corpo pequeno e gordinho, patas curtas. Olhos grandes e brilhantes, com dois pontinhos de luz. Bochechas rosadas suaves. Textura de pelúcia aveludada, com pelinhos curtos visíveis de perto (nas partes lisas, como bico, chifre ou casco, um acabamento de borracha macia). Luz de estúdio suave vinda de cima e da esquerda, sombras leves, cores quentes e alegres, sem neon. Expressão simpática e acolhedora. Personagem original: não copie nenhum personagem de desenho, filme ou marca. Sem texto, sem letras, sem logotipo.

Personagem: o pato. Aparência: patinho amarelo-gema bem fofinho, bico largo laranja, pés de pato laranja, asas pequenas e redondas, um tufinho de penas no alto da cabeça. Acessório: lenço verde com estampa de folhinhas, amarrado no pescoço.
Use o desenho 2D anexado como referência de identidade: mesmas cores, mesmas marcas e o mesmo acessório. Mude só o estilo, para 3D de pelúcia.

Faça uma ficha de personagem em formato 16:9 com o personagem 4 vezes, lado a lado, do mesmo tamanho e na mesma altura: de frente, de três-quartos, de perfil e de costas. Corpo inteiro, em pé, braços relaxados, expressão simpática. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**2. Pose principal: oi** → `P_pato_oi.png`

```text
Usando a ficha que você acabou de fazer, crie só o personagem, de frente (levemente em três-quartos), corpo inteiro, acenando com uma mão e sorrindo com a boca aberta. Formato quadrado 1:1, personagem centralizado, ocupando cerca de 85% da altura, longe das bordas. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**3. Piscar (olhos fechados)** → `P_pato_olhos.png`

```text
Mantenha a imagem anterior exatamente igual (mesma pose, enquadramento, luz e fundo). Mude só os olhos: fechados, num piscar tranquilo e feliz. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**4. Falar (boca fechada)** → `P_pato_boca.png`

```text
Mantenha a imagem da pose 'oi' exatamente igual (mesma pose, enquadramento, luz e fundo). Mude só a boca: fechada, num sorriso suave. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**5. Acerto: comemorando** → `P_pato_comemora.png`

```text
Agora o mesmo personagem comemorando: os dois braços para cima, olhos felizes, boca aberta. Mesmo formato quadrado, mesmo tamanho e mesmo fundo. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**6. Tentar de novo: pensando** → `P_pato_pensando.png`

```text
Agora o mesmo personagem pensando: uma mão no queixo, olhando para cima, com um sorriso leve. Mesmo formato quadrado, mesmo tamanho e mesmo fundo. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

## L · Léo, o leão

- **Região:** Bosque Cantante · **cor da letra:** `#F25F5C`
- **Aparência:** leãozinho filhote amarelo-dourado, juba volumosa e fofa laranja-caramelo em volta do rosto, focinho claro, nariz marrom, rabo fino com tufo laranja na ponta, almofadinhas das patas rosadas.
- **Acessório:** lenço verde-água (turquesa) amarrado no pescoço.
- **Fundo:** branco.
- **Cuidado:** Sem dentes à mostra; filhote simpático, nada feroz.

**1. Ficha (4 vistas)** → `L_leao_ficha.png`

```text
Estilo: personagem 3D de animação infantil para crianças pequenas, com cara de brinquedo de pelúcia macio. Proporções fofas e arredondadas: cabeça grande (quase metade da altura), corpo pequeno e gordinho, patas curtas. Olhos grandes e brilhantes, com dois pontinhos de luz. Bochechas rosadas suaves. Textura de pelúcia aveludada, com pelinhos curtos visíveis de perto (nas partes lisas, como bico, chifre ou casco, um acabamento de borracha macia). Luz de estúdio suave vinda de cima e da esquerda, sombras leves, cores quentes e alegres, sem neon. Expressão simpática e acolhedora. Personagem original: não copie nenhum personagem de desenho, filme ou marca. Sem texto, sem letras, sem logotipo.

Personagem: o leão. Aparência: leãozinho filhote amarelo-dourado, juba volumosa e fofa laranja-caramelo em volta do rosto, focinho claro, nariz marrom, rabo fino com tufo laranja na ponta, almofadinhas das patas rosadas. Acessório: lenço verde-água (turquesa) amarrado no pescoço.
Use o desenho 2D anexado como referência de identidade: mesmas cores, mesmas marcas e o mesmo acessório. Mude só o estilo, para 3D de pelúcia.

Faça uma ficha de personagem em formato 16:9 com o personagem 4 vezes, lado a lado, do mesmo tamanho e na mesma altura: de frente, de três-quartos, de perfil e de costas. Corpo inteiro, em pé, braços relaxados, expressão simpática. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**2. Pose principal: oi** → `L_leao_oi.png`

```text
Usando a ficha que você acabou de fazer, crie só o personagem, de frente (levemente em três-quartos), corpo inteiro, acenando com uma mão e sorrindo com a boca aberta. Formato quadrado 1:1, personagem centralizado, ocupando cerca de 85% da altura, longe das bordas. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**3. Piscar (olhos fechados)** → `L_leao_olhos.png`

```text
Mantenha a imagem anterior exatamente igual (mesma pose, enquadramento, luz e fundo). Mude só os olhos: fechados, num piscar tranquilo e feliz. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**4. Falar (boca fechada)** → `L_leao_boca.png`

```text
Mantenha a imagem da pose 'oi' exatamente igual (mesma pose, enquadramento, luz e fundo). Mude só a boca: fechada, num sorriso suave. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**5. Acerto: comemorando** → `L_leao_comemora.png`

```text
Agora o mesmo personagem comemorando: os dois braços para cima, olhos felizes, boca aberta. Mesmo formato quadrado, mesmo tamanho e mesmo fundo. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**6. Tentar de novo: pensando** → `L_leao_pensando.png`

```text
Agora o mesmo personagem pensando: uma mão no queixo, olhando para cima, com um sorriso leve. Mesmo formato quadrado, mesmo tamanho e mesmo fundo. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

## T · Tito, o tatu

- **Região:** Bosque Cantante · **cor da letra:** `#FF7A45`
- **Aparência:** tatuzinho marrom-rosado, carapaça com faixas (cintas) bem marcadas nas costas e uma placa no alto da cabeça, orelhas grandes e pontudas com interior rosado, focinho comprido com ponta rosa, cauda com aneis, barriga clara e lisa.
- **Acessório:** lenço verde-água (turquesa) com nó na frente.
- **Fundo:** branco.
- **Cuidado:** O tatu-bola e o tatu-galinha são brasileiros: as faixas da carapaça são a marca dele.

**1. Ficha (4 vistas)** → `T_tatu_ficha.png`

```text
Estilo: personagem 3D de animação infantil para crianças pequenas, com cara de brinquedo de pelúcia macio. Proporções fofas e arredondadas: cabeça grande (quase metade da altura), corpo pequeno e gordinho, patas curtas. Olhos grandes e brilhantes, com dois pontinhos de luz. Bochechas rosadas suaves. Textura de pelúcia aveludada, com pelinhos curtos visíveis de perto (nas partes lisas, como bico, chifre ou casco, um acabamento de borracha macia). Luz de estúdio suave vinda de cima e da esquerda, sombras leves, cores quentes e alegres, sem neon. Expressão simpática e acolhedora. Personagem original: não copie nenhum personagem de desenho, filme ou marca. Sem texto, sem letras, sem logotipo.

Personagem: o tatu. Aparência: tatuzinho marrom-rosado, carapaça com faixas (cintas) bem marcadas nas costas e uma placa no alto da cabeça, orelhas grandes e pontudas com interior rosado, focinho comprido com ponta rosa, cauda com aneis, barriga clara e lisa. Acessório: lenço verde-água (turquesa) com nó na frente.
Use o desenho 2D anexado como referência de identidade: mesmas cores, mesmas marcas e o mesmo acessório. Mude só o estilo, para 3D de pelúcia.

Faça uma ficha de personagem em formato 16:9 com o personagem 4 vezes, lado a lado, do mesmo tamanho e na mesma altura: de frente, de três-quartos, de perfil e de costas. Corpo inteiro, em pé, braços relaxados, expressão simpática. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**2. Pose principal: oi** → `T_tatu_oi.png`

```text
Usando a ficha que você acabou de fazer, crie só o personagem, de frente (levemente em três-quartos), corpo inteiro, acenando com uma mão e sorrindo com a boca aberta. Formato quadrado 1:1, personagem centralizado, ocupando cerca de 85% da altura, longe das bordas. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**3. Piscar (olhos fechados)** → `T_tatu_olhos.png`

```text
Mantenha a imagem anterior exatamente igual (mesma pose, enquadramento, luz e fundo). Mude só os olhos: fechados, num piscar tranquilo e feliz. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**4. Falar (boca fechada)** → `T_tatu_boca.png`

```text
Mantenha a imagem da pose 'oi' exatamente igual (mesma pose, enquadramento, luz e fundo). Mude só a boca: fechada, num sorriso suave. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**5. Acerto: comemorando** → `T_tatu_comemora.png`

```text
Agora o mesmo personagem comemorando: os dois braços para cima, olhos felizes, boca aberta. Mesmo formato quadrado, mesmo tamanho e mesmo fundo. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**6. Tentar de novo: pensando** → `T_tatu_pensando.png`

```text
Agora o mesmo personagem pensando: uma mão no queixo, olhando para cima, com um sorriso leve. Mesmo formato quadrado, mesmo tamanho e mesmo fundo. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

## B · Bia, a baleia

- **Região:** Rio das Bolhas · **cor da letra:** `#4AA8FF`
- **Aparência:** baleia menina azul com barriga e queixo azul-claro, corpo em forma de gota, nadadeiras laterais pequenas, cauda em forma de leque, pintinhas claras nas costas, sorriso grande.
- **Acessório:** lenço amarelo com estampa de pipoquinhas, amarrado no pescoço.
- **Fundo:** branco.
- **Cuidado:** Já existe ficha final 2D da Bia (Art/_Fontes/ficha_bia.png): anexe ela também.

**1. Ficha (4 vistas)** → `B_baleia_ficha.png`

```text
Estilo: personagem 3D de animação infantil para crianças pequenas, com cara de brinquedo de pelúcia macio. Proporções fofas e arredondadas: cabeça grande (quase metade da altura), corpo pequeno e gordinho, patas curtas. Olhos grandes e brilhantes, com dois pontinhos de luz. Bochechas rosadas suaves. Textura de pelúcia aveludada, com pelinhos curtos visíveis de perto (nas partes lisas, como bico, chifre ou casco, um acabamento de borracha macia). Luz de estúdio suave vinda de cima e da esquerda, sombras leves, cores quentes e alegres, sem neon. Expressão simpática e acolhedora. Personagem original: não copie nenhum personagem de desenho, filme ou marca. Sem texto, sem letras, sem logotipo.

Personagem: a baleia. Aparência: baleia menina azul com barriga e queixo azul-claro, corpo em forma de gota, nadadeiras laterais pequenas, cauda em forma de leque, pintinhas claras nas costas, sorriso grande. Acessório: lenço amarelo com estampa de pipoquinhas, amarrado no pescoço.
Use o desenho 2D anexado como referência de identidade: mesmas cores, mesmas marcas e o mesmo acessório. Mude só o estilo, para 3D de pelúcia.

Faça uma ficha de personagem em formato 16:9 com o personagem 4 vezes, lado a lado, do mesmo tamanho e na mesma altura: de frente, de três-quartos, de perfil e de costas. Corpo inteiro, em pé, braços relaxados, expressão simpática. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**2. Pose principal: oi** → `B_baleia_oi.png`

```text
Usando a ficha que você acabou de fazer, crie só o personagem, de frente (levemente em três-quartos), corpo inteiro, acenando com uma mão e sorrindo com a boca aberta. Formato quadrado 1:1, personagem centralizado, ocupando cerca de 85% da altura, longe das bordas. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**3. Piscar (olhos fechados)** → `B_baleia_olhos.png`

```text
Mantenha a imagem anterior exatamente igual (mesma pose, enquadramento, luz e fundo). Mude só os olhos: fechados, num piscar tranquilo e feliz. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**4. Falar (boca fechada)** → `B_baleia_boca.png`

```text
Mantenha a imagem da pose 'oi' exatamente igual (mesma pose, enquadramento, luz e fundo). Mude só a boca: fechada, num sorriso suave. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**5. Acerto: comemorando** → `B_baleia_comemora.png`

```text
Agora o mesmo personagem comemorando: os dois braços para cima, olhos felizes, boca aberta. Mesmo formato quadrado, mesmo tamanho e mesmo fundo. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**6. Tentar de novo: pensando** → `B_baleia_pensando.png`

```text
Agora o mesmo personagem pensando: uma mão no queixo, olhando para cima, com um sorriso leve. Mesmo formato quadrado, mesmo tamanho e mesmo fundo. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

## D · Dino, o dinossauro

- **Região:** Rio das Bolhas · **cor da letra:** `#5DBB63`
- **Aparência:** dinossaurinho verde com pintinhas verde-escuras, barriga verde-clara, fileira de placas macias arredondadas nas costas, dentinhos brancos arredondados no sorriso, cauda grossa, braços curtinhos.
- **Acessório:** lenço laranja com bolinhas brancas, amarrado no pescoço.
- **Fundo:** branco.
- **Cuidado:** Dentes bem arredondados e pequenos, nada assustador.

**1. Ficha (4 vistas)** → `D_dinossauro_ficha.png`

```text
Estilo: personagem 3D de animação infantil para crianças pequenas, com cara de brinquedo de pelúcia macio. Proporções fofas e arredondadas: cabeça grande (quase metade da altura), corpo pequeno e gordinho, patas curtas. Olhos grandes e brilhantes, com dois pontinhos de luz. Bochechas rosadas suaves. Textura de pelúcia aveludada, com pelinhos curtos visíveis de perto (nas partes lisas, como bico, chifre ou casco, um acabamento de borracha macia). Luz de estúdio suave vinda de cima e da esquerda, sombras leves, cores quentes e alegres, sem neon. Expressão simpática e acolhedora. Personagem original: não copie nenhum personagem de desenho, filme ou marca. Sem texto, sem letras, sem logotipo.

Personagem: o dinossauro. Aparência: dinossaurinho verde com pintinhas verde-escuras, barriga verde-clara, fileira de placas macias arredondadas nas costas, dentinhos brancos arredondados no sorriso, cauda grossa, braços curtinhos. Acessório: lenço laranja com bolinhas brancas, amarrado no pescoço.
Use o desenho 2D anexado como referência de identidade: mesmas cores, mesmas marcas e o mesmo acessório. Mude só o estilo, para 3D de pelúcia.

Faça uma ficha de personagem em formato 16:9 com o personagem 4 vezes, lado a lado, do mesmo tamanho e na mesma altura: de frente, de três-quartos, de perfil e de costas. Corpo inteiro, em pé, braços relaxados, expressão simpática. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**2. Pose principal: oi** → `D_dinossauro_oi.png`

```text
Usando a ficha que você acabou de fazer, crie só o personagem, de frente (levemente em três-quartos), corpo inteiro, acenando com uma mão e sorrindo com a boca aberta. Formato quadrado 1:1, personagem centralizado, ocupando cerca de 85% da altura, longe das bordas. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**3. Piscar (olhos fechados)** → `D_dinossauro_olhos.png`

```text
Mantenha a imagem anterior exatamente igual (mesma pose, enquadramento, luz e fundo). Mude só os olhos: fechados, num piscar tranquilo e feliz. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**4. Falar (boca fechada)** → `D_dinossauro_boca.png`

```text
Mantenha a imagem da pose 'oi' exatamente igual (mesma pose, enquadramento, luz e fundo). Mude só a boca: fechada, num sorriso suave. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**5. Acerto: comemorando** → `D_dinossauro_comemora.png`

```text
Agora o mesmo personagem comemorando: os dois braços para cima, olhos felizes, boca aberta. Mesmo formato quadrado, mesmo tamanho e mesmo fundo. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**6. Tentar de novo: pensando** → `D_dinossauro_pensando.png`

```text
Agora o mesmo personagem pensando: uma mão no queixo, olhando para cima, com um sorriso leve. Mesmo formato quadrado, mesmo tamanho e mesmo fundo. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

## F · Fifi, a foca

- **Região:** Rio das Bolhas · **cor da letra:** `#A77BFF`
- **Aparência:** foquinha menina cinza, sem orelhas de fora (só um furinho), focinho com bigodes compridos, nariz escuro, barriga cinza-clara, nadadeiras dianteiras e cauda com nadadeiras.
- **Acessório:** lenço amarelo com bolinhas brancas, amarrado no pescoço.
- **Fundo:** branco.
- **Cuidado:** É foca (sem orelha externa), não leão-marinho.

**1. Ficha (4 vistas)** → `F_foca_ficha.png`

```text
Estilo: personagem 3D de animação infantil para crianças pequenas, com cara de brinquedo de pelúcia macio. Proporções fofas e arredondadas: cabeça grande (quase metade da altura), corpo pequeno e gordinho, patas curtas. Olhos grandes e brilhantes, com dois pontinhos de luz. Bochechas rosadas suaves. Textura de pelúcia aveludada, com pelinhos curtos visíveis de perto (nas partes lisas, como bico, chifre ou casco, um acabamento de borracha macia). Luz de estúdio suave vinda de cima e da esquerda, sombras leves, cores quentes e alegres, sem neon. Expressão simpática e acolhedora. Personagem original: não copie nenhum personagem de desenho, filme ou marca. Sem texto, sem letras, sem logotipo.

Personagem: a foca. Aparência: foquinha menina cinza, sem orelhas de fora (só um furinho), focinho com bigodes compridos, nariz escuro, barriga cinza-clara, nadadeiras dianteiras e cauda com nadadeiras. Acessório: lenço amarelo com bolinhas brancas, amarrado no pescoço.
Use o desenho 2D anexado como referência de identidade: mesmas cores, mesmas marcas e o mesmo acessório. Mude só o estilo, para 3D de pelúcia.

Faça uma ficha de personagem em formato 16:9 com o personagem 4 vezes, lado a lado, do mesmo tamanho e na mesma altura: de frente, de três-quartos, de perfil e de costas. Corpo inteiro, em pé, braços relaxados, expressão simpática. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**2. Pose principal: oi** → `F_foca_oi.png`

```text
Usando a ficha que você acabou de fazer, crie só o personagem, de frente (levemente em três-quartos), corpo inteiro, acenando com uma mão e sorrindo com a boca aberta. Formato quadrado 1:1, personagem centralizado, ocupando cerca de 85% da altura, longe das bordas. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**3. Piscar (olhos fechados)** → `F_foca_olhos.png`

```text
Mantenha a imagem anterior exatamente igual (mesma pose, enquadramento, luz e fundo). Mude só os olhos: fechados, num piscar tranquilo e feliz. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**4. Falar (boca fechada)** → `F_foca_boca.png`

```text
Mantenha a imagem da pose 'oi' exatamente igual (mesma pose, enquadramento, luz e fundo). Mude só a boca: fechada, num sorriso suave. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**5. Acerto: comemorando** → `F_foca_comemora.png`

```text
Agora o mesmo personagem comemorando: os dois braços para cima, olhos felizes, boca aberta. Mesmo formato quadrado, mesmo tamanho e mesmo fundo. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**6. Tentar de novo: pensando** → `F_foca_pensando.png`

```text
Agora o mesmo personagem pensando: uma mão no queixo, olhando para cima, com um sorriso leve. Mesmo formato quadrado, mesmo tamanho e mesmo fundo. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

## V · Valu, a vaca

- **Região:** Rio das Bolhas · **cor da letra:** `#FF8FB8`
- **Aparência:** vaquinha menina branca com manchas pretas, focinho grande rosa com narinas, orelhas pretas com interior rosado, chifrinhos curtos cor de creme, topete branco fofinho, cascos pretos, rabo com tufo preto.
- **Acessório:** lenço xadrez vermelho e branco amarrado no pescoço.
- **Fundo:** azul-claro.
- **Cuidado:** Já existe ficha final 2D da Valu (Art/_Fontes/ficha_valu.png): anexe ela também. Use fundo azul-claro.

**1. Ficha (4 vistas)** → `V_vaca_ficha.png`

```text
Estilo: personagem 3D de animação infantil para crianças pequenas, com cara de brinquedo de pelúcia macio. Proporções fofas e arredondadas: cabeça grande (quase metade da altura), corpo pequeno e gordinho, patas curtas. Olhos grandes e brilhantes, com dois pontinhos de luz. Bochechas rosadas suaves. Textura de pelúcia aveludada, com pelinhos curtos visíveis de perto (nas partes lisas, como bico, chifre ou casco, um acabamento de borracha macia). Luz de estúdio suave vinda de cima e da esquerda, sombras leves, cores quentes e alegres, sem neon. Expressão simpática e acolhedora. Personagem original: não copie nenhum personagem de desenho, filme ou marca. Sem texto, sem letras, sem logotipo.

Personagem: a vaca. Aparência: vaquinha menina branca com manchas pretas, focinho grande rosa com narinas, orelhas pretas com interior rosado, chifrinhos curtos cor de creme, topete branco fofinho, cascos pretos, rabo com tufo preto. Acessório: lenço xadrez vermelho e branco amarrado no pescoço.
Use o desenho 2D anexado como referência de identidade: mesmas cores, mesmas marcas e o mesmo acessório. Mude só o estilo, para 3D de pelúcia.

Faça uma ficha de personagem em formato 16:9 com o personagem 4 vezes, lado a lado, do mesmo tamanho e na mesma altura: de frente, de três-quartos, de perfil e de costas. Corpo inteiro, em pé, braços relaxados, expressão simpática. Fundo liso de uma cor só, azul-claro (#BFE6FF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**2. Pose principal: oi** → `V_vaca_oi.png`

```text
Usando a ficha que você acabou de fazer, crie só o personagem, de frente (levemente em três-quartos), corpo inteiro, acenando com uma mão e sorrindo com a boca aberta. Formato quadrado 1:1, personagem centralizado, ocupando cerca de 85% da altura, longe das bordas. Fundo liso de uma cor só, azul-claro (#BFE6FF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**3. Piscar (olhos fechados)** → `V_vaca_olhos.png`

```text
Mantenha a imagem anterior exatamente igual (mesma pose, enquadramento, luz e fundo). Mude só os olhos: fechados, num piscar tranquilo e feliz. Fundo liso de uma cor só, azul-claro (#BFE6FF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**4. Falar (boca fechada)** → `V_vaca_boca.png`

```text
Mantenha a imagem da pose 'oi' exatamente igual (mesma pose, enquadramento, luz e fundo). Mude só a boca: fechada, num sorriso suave. Fundo liso de uma cor só, azul-claro (#BFE6FF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**5. Acerto: comemorando** → `V_vaca_comemora.png`

```text
Agora o mesmo personagem comemorando: os dois braços para cima, olhos felizes, boca aberta. Mesmo formato quadrado, mesmo tamanho e mesmo fundo. Fundo liso de uma cor só, azul-claro (#BFE6FF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**6. Tentar de novo: pensando** → `V_vaca_pensando.png`

```text
Agora o mesmo personagem pensando: uma mão no queixo, olhando para cima, com um sorriso leve. Mesmo formato quadrado, mesmo tamanho e mesmo fundo. Fundo liso de uma cor só, azul-claro (#BFE6FF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

## N · Nino, o narval

- **Região:** Montanha do Eco · **cor da letra:** `#FFC93C`
- **Aparência:** narvalzinho azul-claro com pintinhas azul-escuras nas costas, barriga branca, corpo de baleiazinha, um dente longo em espiral cor de creme saindo da boca (do lábio de cima), nadadeiras pequenas e cauda em leque.
- **Acessório:** lenço amarelo amarrado no pescoço.
- **Fundo:** branco.
- **Cuidado:** No narval de verdade, o 'chifre' é um dente que sai da boca, não da testa. No desenho atual ele sai da testa: vale corrigir.

**1. Ficha (4 vistas)** → `N_narval_ficha.png`

```text
Estilo: personagem 3D de animação infantil para crianças pequenas, com cara de brinquedo de pelúcia macio. Proporções fofas e arredondadas: cabeça grande (quase metade da altura), corpo pequeno e gordinho, patas curtas. Olhos grandes e brilhantes, com dois pontinhos de luz. Bochechas rosadas suaves. Textura de pelúcia aveludada, com pelinhos curtos visíveis de perto (nas partes lisas, como bico, chifre ou casco, um acabamento de borracha macia). Luz de estúdio suave vinda de cima e da esquerda, sombras leves, cores quentes e alegres, sem neon. Expressão simpática e acolhedora. Personagem original: não copie nenhum personagem de desenho, filme ou marca. Sem texto, sem letras, sem logotipo.

Personagem: o narval. Aparência: narvalzinho azul-claro com pintinhas azul-escuras nas costas, barriga branca, corpo de baleiazinha, um dente longo em espiral cor de creme saindo da boca (do lábio de cima), nadadeiras pequenas e cauda em leque. Acessório: lenço amarelo amarrado no pescoço.
Use o desenho 2D anexado como referência de identidade: mesmas cores, mesmas marcas e o mesmo acessório. Mude só o estilo, para 3D de pelúcia.

Faça uma ficha de personagem em formato 16:9 com o personagem 4 vezes, lado a lado, do mesmo tamanho e na mesma altura: de frente, de três-quartos, de perfil e de costas. Corpo inteiro, em pé, braços relaxados, expressão simpática. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**2. Pose principal: oi** → `N_narval_oi.png`

```text
Usando a ficha que você acabou de fazer, crie só o personagem, de frente (levemente em três-quartos), corpo inteiro, acenando com uma mão e sorrindo com a boca aberta. Formato quadrado 1:1, personagem centralizado, ocupando cerca de 85% da altura, longe das bordas. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**3. Piscar (olhos fechados)** → `N_narval_olhos.png`

```text
Mantenha a imagem anterior exatamente igual (mesma pose, enquadramento, luz e fundo). Mude só os olhos: fechados, num piscar tranquilo e feliz. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**4. Falar (boca fechada)** → `N_narval_boca.png`

```text
Mantenha a imagem da pose 'oi' exatamente igual (mesma pose, enquadramento, luz e fundo). Mude só a boca: fechada, num sorriso suave. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**5. Acerto: comemorando** → `N_narval_comemora.png`

```text
Agora o mesmo personagem comemorando: os dois braços para cima, olhos felizes, boca aberta. Mesmo formato quadrado, mesmo tamanho e mesmo fundo. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**6. Tentar de novo: pensando** → `N_narval_pensando.png`

```text
Agora o mesmo personagem pensando: uma mão no queixo, olhando para cima, com um sorriso leve. Mesmo formato quadrado, mesmo tamanho e mesmo fundo. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

## S · Sami, o sapo

- **Região:** Montanha do Eco · **cor da letra:** `#2EC4B6`
- **Aparência:** sapinho verde com barriga verde-clara, olhos grandes e saltados no alto da cabeça com íris amarelada, boca larga sorridente, pintinhas verde-escuras, dedos compridos com pontas redondinhas.
- **Acessório:** lenço vermelho amarrado no pescoço.
- **Fundo:** branco.

**1. Ficha (4 vistas)** → `S_sapo_ficha.png`

```text
Estilo: personagem 3D de animação infantil para crianças pequenas, com cara de brinquedo de pelúcia macio. Proporções fofas e arredondadas: cabeça grande (quase metade da altura), corpo pequeno e gordinho, patas curtas. Olhos grandes e brilhantes, com dois pontinhos de luz. Bochechas rosadas suaves. Textura de pelúcia aveludada, com pelinhos curtos visíveis de perto (nas partes lisas, como bico, chifre ou casco, um acabamento de borracha macia). Luz de estúdio suave vinda de cima e da esquerda, sombras leves, cores quentes e alegres, sem neon. Expressão simpática e acolhedora. Personagem original: não copie nenhum personagem de desenho, filme ou marca. Sem texto, sem letras, sem logotipo.

Personagem: o sapo. Aparência: sapinho verde com barriga verde-clara, olhos grandes e saltados no alto da cabeça com íris amarelada, boca larga sorridente, pintinhas verde-escuras, dedos compridos com pontas redondinhas. Acessório: lenço vermelho amarrado no pescoço.
Use o desenho 2D anexado como referência de identidade: mesmas cores, mesmas marcas e o mesmo acessório. Mude só o estilo, para 3D de pelúcia.

Faça uma ficha de personagem em formato 16:9 com o personagem 4 vezes, lado a lado, do mesmo tamanho e na mesma altura: de frente, de três-quartos, de perfil e de costas. Corpo inteiro, em pé, braços relaxados, expressão simpática. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**2. Pose principal: oi** → `S_sapo_oi.png`

```text
Usando a ficha que você acabou de fazer, crie só o personagem, de frente (levemente em três-quartos), corpo inteiro, acenando com uma mão e sorrindo com a boca aberta. Formato quadrado 1:1, personagem centralizado, ocupando cerca de 85% da altura, longe das bordas. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**3. Piscar (olhos fechados)** → `S_sapo_olhos.png`

```text
Mantenha a imagem anterior exatamente igual (mesma pose, enquadramento, luz e fundo). Mude só os olhos: fechados, num piscar tranquilo e feliz. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**4. Falar (boca fechada)** → `S_sapo_boca.png`

```text
Mantenha a imagem da pose 'oi' exatamente igual (mesma pose, enquadramento, luz e fundo). Mude só a boca: fechada, num sorriso suave. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**5. Acerto: comemorando** → `S_sapo_comemora.png`

```text
Agora o mesmo personagem comemorando: os dois braços para cima, olhos felizes, boca aberta. Mesmo formato quadrado, mesmo tamanho e mesmo fundo. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**6. Tentar de novo: pensando** → `S_sapo_pensando.png`

```text
Agora o mesmo personagem pensando: uma mão no queixo, olhando para cima, com um sorriso leve. Mesmo formato quadrado, mesmo tamanho e mesmo fundo. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

## R · Rita, a raposa

- **Região:** Montanha do Eco · **cor da letra:** `#F25F5C`
- **Aparência:** raposinha menina laranja, peito, bochechas e ponta da cauda brancos, orelhas pontudas com pontas marrom-escuras, patas marrom-escuras como meias, cauda grande e peluda, focinho fino.
- **Acessório:** lenço azul-marinho com bolinhas brancas, com nó na frente.
- **Fundo:** branco.

**1. Ficha (4 vistas)** → `R_raposa_ficha.png`

```text
Estilo: personagem 3D de animação infantil para crianças pequenas, com cara de brinquedo de pelúcia macio. Proporções fofas e arredondadas: cabeça grande (quase metade da altura), corpo pequeno e gordinho, patas curtas. Olhos grandes e brilhantes, com dois pontinhos de luz. Bochechas rosadas suaves. Textura de pelúcia aveludada, com pelinhos curtos visíveis de perto (nas partes lisas, como bico, chifre ou casco, um acabamento de borracha macia). Luz de estúdio suave vinda de cima e da esquerda, sombras leves, cores quentes e alegres, sem neon. Expressão simpática e acolhedora. Personagem original: não copie nenhum personagem de desenho, filme ou marca. Sem texto, sem letras, sem logotipo.

Personagem: a raposa. Aparência: raposinha menina laranja, peito, bochechas e ponta da cauda brancos, orelhas pontudas com pontas marrom-escuras, patas marrom-escuras como meias, cauda grande e peluda, focinho fino. Acessório: lenço azul-marinho com bolinhas brancas, com nó na frente.
Use o desenho 2D anexado como referência de identidade: mesmas cores, mesmas marcas e o mesmo acessório. Mude só o estilo, para 3D de pelúcia.

Faça uma ficha de personagem em formato 16:9 com o personagem 4 vezes, lado a lado, do mesmo tamanho e na mesma altura: de frente, de três-quartos, de perfil e de costas. Corpo inteiro, em pé, braços relaxados, expressão simpática. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**2. Pose principal: oi** → `R_raposa_oi.png`

```text
Usando a ficha que você acabou de fazer, crie só o personagem, de frente (levemente em três-quartos), corpo inteiro, acenando com uma mão e sorrindo com a boca aberta. Formato quadrado 1:1, personagem centralizado, ocupando cerca de 85% da altura, longe das bordas. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**3. Piscar (olhos fechados)** → `R_raposa_olhos.png`

```text
Mantenha a imagem anterior exatamente igual (mesma pose, enquadramento, luz e fundo). Mude só os olhos: fechados, num piscar tranquilo e feliz. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**4. Falar (boca fechada)** → `R_raposa_boca.png`

```text
Mantenha a imagem da pose 'oi' exatamente igual (mesma pose, enquadramento, luz e fundo). Mude só a boca: fechada, num sorriso suave. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**5. Acerto: comemorando** → `R_raposa_comemora.png`

```text
Agora o mesmo personagem comemorando: os dois braços para cima, olhos felizes, boca aberta. Mesmo formato quadrado, mesmo tamanho e mesmo fundo. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**6. Tentar de novo: pensando** → `R_raposa_pensando.png`

```text
Agora o mesmo personagem pensando: uma mão no queixo, olhando para cima, com um sorriso leve. Mesmo formato quadrado, mesmo tamanho e mesmo fundo. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

## C · Cacá, o coelho

- **Região:** Montanha do Eco · **cor da letra:** `#FF7A45`
- **Aparência:** coelhinho branco, orelhas longas em pé com interior rosa, dois dentinhos da frente aparecendo, nariz rosa, bigodes finos, rabinho de algodão, patas grandes.
- **Acessório:** lenço verde-água amarrado no pescoço.
- **Fundo:** azul-claro.
- **Cuidado:** Use fundo azul-claro, porque ele é branco.

**1. Ficha (4 vistas)** → `C_coelho_ficha.png`

```text
Estilo: personagem 3D de animação infantil para crianças pequenas, com cara de brinquedo de pelúcia macio. Proporções fofas e arredondadas: cabeça grande (quase metade da altura), corpo pequeno e gordinho, patas curtas. Olhos grandes e brilhantes, com dois pontinhos de luz. Bochechas rosadas suaves. Textura de pelúcia aveludada, com pelinhos curtos visíveis de perto (nas partes lisas, como bico, chifre ou casco, um acabamento de borracha macia). Luz de estúdio suave vinda de cima e da esquerda, sombras leves, cores quentes e alegres, sem neon. Expressão simpática e acolhedora. Personagem original: não copie nenhum personagem de desenho, filme ou marca. Sem texto, sem letras, sem logotipo.

Personagem: o coelho. Aparência: coelhinho branco, orelhas longas em pé com interior rosa, dois dentinhos da frente aparecendo, nariz rosa, bigodes finos, rabinho de algodão, patas grandes. Acessório: lenço verde-água amarrado no pescoço.
Use o desenho 2D anexado como referência de identidade: mesmas cores, mesmas marcas e o mesmo acessório. Mude só o estilo, para 3D de pelúcia.

Faça uma ficha de personagem em formato 16:9 com o personagem 4 vezes, lado a lado, do mesmo tamanho e na mesma altura: de frente, de três-quartos, de perfil e de costas. Corpo inteiro, em pé, braços relaxados, expressão simpática. Fundo liso de uma cor só, azul-claro (#BFE6FF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**2. Pose principal: oi** → `C_coelho_oi.png`

```text
Usando a ficha que você acabou de fazer, crie só o personagem, de frente (levemente em três-quartos), corpo inteiro, acenando com uma mão e sorrindo com a boca aberta. Formato quadrado 1:1, personagem centralizado, ocupando cerca de 85% da altura, longe das bordas. Fundo liso de uma cor só, azul-claro (#BFE6FF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**3. Piscar (olhos fechados)** → `C_coelho_olhos.png`

```text
Mantenha a imagem anterior exatamente igual (mesma pose, enquadramento, luz e fundo). Mude só os olhos: fechados, num piscar tranquilo e feliz. Fundo liso de uma cor só, azul-claro (#BFE6FF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**4. Falar (boca fechada)** → `C_coelho_boca.png`

```text
Mantenha a imagem da pose 'oi' exatamente igual (mesma pose, enquadramento, luz e fundo). Mude só a boca: fechada, num sorriso suave. Fundo liso de uma cor só, azul-claro (#BFE6FF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**5. Acerto: comemorando** → `C_coelho_comemora.png`

```text
Agora o mesmo personagem comemorando: os dois braços para cima, olhos felizes, boca aberta. Mesmo formato quadrado, mesmo tamanho e mesmo fundo. Fundo liso de uma cor só, azul-claro (#BFE6FF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**6. Tentar de novo: pensando** → `C_coelho_pensando.png`

```text
Agora o mesmo personagem pensando: uma mão no queixo, olhando para cima, com um sorriso leve. Mesmo formato quadrado, mesmo tamanho e mesmo fundo. Fundo liso de uma cor só, azul-claro (#BFE6FF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

## G · Gugu, o gato

- **Região:** Praia do Vento · **cor da letra:** `#4AA8FF`
- **Aparência:** gatinho laranja rajado (listras laranja mais escuras na testa, nas costas e no rabo), peito claro, orelhas com interior rosa, nariz rosa, bigodes, rabo comprido.
- **Acessório:** lenço verde amarrado no pescoço.
- **Fundo:** branco.

**1. Ficha (4 vistas)** → `G_gato_ficha.png`

```text
Estilo: personagem 3D de animação infantil para crianças pequenas, com cara de brinquedo de pelúcia macio. Proporções fofas e arredondadas: cabeça grande (quase metade da altura), corpo pequeno e gordinho, patas curtas. Olhos grandes e brilhantes, com dois pontinhos de luz. Bochechas rosadas suaves. Textura de pelúcia aveludada, com pelinhos curtos visíveis de perto (nas partes lisas, como bico, chifre ou casco, um acabamento de borracha macia). Luz de estúdio suave vinda de cima e da esquerda, sombras leves, cores quentes e alegres, sem neon. Expressão simpática e acolhedora. Personagem original: não copie nenhum personagem de desenho, filme ou marca. Sem texto, sem letras, sem logotipo.

Personagem: o gato. Aparência: gatinho laranja rajado (listras laranja mais escuras na testa, nas costas e no rabo), peito claro, orelhas com interior rosa, nariz rosa, bigodes, rabo comprido. Acessório: lenço verde amarrado no pescoço.
Use o desenho 2D anexado como referência de identidade: mesmas cores, mesmas marcas e o mesmo acessório. Mude só o estilo, para 3D de pelúcia.

Faça uma ficha de personagem em formato 16:9 com o personagem 4 vezes, lado a lado, do mesmo tamanho e na mesma altura: de frente, de três-quartos, de perfil e de costas. Corpo inteiro, em pé, braços relaxados, expressão simpática. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**2. Pose principal: oi** → `G_gato_oi.png`

```text
Usando a ficha que você acabou de fazer, crie só o personagem, de frente (levemente em três-quartos), corpo inteiro, acenando com uma mão e sorrindo com a boca aberta. Formato quadrado 1:1, personagem centralizado, ocupando cerca de 85% da altura, longe das bordas. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**3. Piscar (olhos fechados)** → `G_gato_olhos.png`

```text
Mantenha a imagem anterior exatamente igual (mesma pose, enquadramento, luz e fundo). Mude só os olhos: fechados, num piscar tranquilo e feliz. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**4. Falar (boca fechada)** → `G_gato_boca.png`

```text
Mantenha a imagem da pose 'oi' exatamente igual (mesma pose, enquadramento, luz e fundo). Mude só a boca: fechada, num sorriso suave. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**5. Acerto: comemorando** → `G_gato_comemora.png`

```text
Agora o mesmo personagem comemorando: os dois braços para cima, olhos felizes, boca aberta. Mesmo formato quadrado, mesmo tamanho e mesmo fundo. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**6. Tentar de novo: pensando** → `G_gato_pensando.png`

```text
Agora o mesmo personagem pensando: uma mão no queixo, olhando para cima, com um sorriso leve. Mesmo formato quadrado, mesmo tamanho e mesmo fundo. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

## J · Juca, o jacaré

- **Região:** Praia do Vento · **cor da letra:** `#5DBB63`
- **Aparência:** jacarezinho verde, focinho comprido e largo com dentinhos brancos arredondados para fora, barriga verde-clara com faixas, escamas arredondadas nas costas, cauda comprida e grossa.
- **Acessório:** lenço amarelo com estampa de florzinhas, amarrado no pescoço.
- **Fundo:** branco.
- **Cuidado:** É jacaré brasileiro (focinho largo). Dentes bem arredondados, sorriso simpático.

**1. Ficha (4 vistas)** → `J_jacare_ficha.png`

```text
Estilo: personagem 3D de animação infantil para crianças pequenas, com cara de brinquedo de pelúcia macio. Proporções fofas e arredondadas: cabeça grande (quase metade da altura), corpo pequeno e gordinho, patas curtas. Olhos grandes e brilhantes, com dois pontinhos de luz. Bochechas rosadas suaves. Textura de pelúcia aveludada, com pelinhos curtos visíveis de perto (nas partes lisas, como bico, chifre ou casco, um acabamento de borracha macia). Luz de estúdio suave vinda de cima e da esquerda, sombras leves, cores quentes e alegres, sem neon. Expressão simpática e acolhedora. Personagem original: não copie nenhum personagem de desenho, filme ou marca. Sem texto, sem letras, sem logotipo.

Personagem: o jacaré. Aparência: jacarezinho verde, focinho comprido e largo com dentinhos brancos arredondados para fora, barriga verde-clara com faixas, escamas arredondadas nas costas, cauda comprida e grossa. Acessório: lenço amarelo com estampa de florzinhas, amarrado no pescoço.
Use o desenho 2D anexado como referência de identidade: mesmas cores, mesmas marcas e o mesmo acessório. Mude só o estilo, para 3D de pelúcia.

Faça uma ficha de personagem em formato 16:9 com o personagem 4 vezes, lado a lado, do mesmo tamanho e na mesma altura: de frente, de três-quartos, de perfil e de costas. Corpo inteiro, em pé, braços relaxados, expressão simpática. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**2. Pose principal: oi** → `J_jacare_oi.png`

```text
Usando a ficha que você acabou de fazer, crie só o personagem, de frente (levemente em três-quartos), corpo inteiro, acenando com uma mão e sorrindo com a boca aberta. Formato quadrado 1:1, personagem centralizado, ocupando cerca de 85% da altura, longe das bordas. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**3. Piscar (olhos fechados)** → `J_jacare_olhos.png`

```text
Mantenha a imagem anterior exatamente igual (mesma pose, enquadramento, luz e fundo). Mude só os olhos: fechados, num piscar tranquilo e feliz. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**4. Falar (boca fechada)** → `J_jacare_boca.png`

```text
Mantenha a imagem da pose 'oi' exatamente igual (mesma pose, enquadramento, luz e fundo). Mude só a boca: fechada, num sorriso suave. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**5. Acerto: comemorando** → `J_jacare_comemora.png`

```text
Agora o mesmo personagem comemorando: os dois braços para cima, olhos felizes, boca aberta. Mesmo formato quadrado, mesmo tamanho e mesmo fundo. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**6. Tentar de novo: pensando** → `J_jacare_pensando.png`

```text
Agora o mesmo personagem pensando: uma mão no queixo, olhando para cima, com um sorriso leve. Mesmo formato quadrado, mesmo tamanho e mesmo fundo. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

## Z · Zazá, a zebra

- **Região:** Praia do Vento · **cor da letra:** `#A77BFF`
- **Aparência:** zebrinha menina com listras pretas e brancas, crina preta arrepiada, focinho cinza-escuro arredondado, orelhas com interior rosa, rabo com tufo preto, cascos pretos.
- **Acessório:** lenço azul amarrado no pescoço.
- **Fundo:** azul-claro.
- **Cuidado:** Use fundo azul-claro, por causa do branco das listras.

**1. Ficha (4 vistas)** → `Z_zebra_ficha.png`

```text
Estilo: personagem 3D de animação infantil para crianças pequenas, com cara de brinquedo de pelúcia macio. Proporções fofas e arredondadas: cabeça grande (quase metade da altura), corpo pequeno e gordinho, patas curtas. Olhos grandes e brilhantes, com dois pontinhos de luz. Bochechas rosadas suaves. Textura de pelúcia aveludada, com pelinhos curtos visíveis de perto (nas partes lisas, como bico, chifre ou casco, um acabamento de borracha macia). Luz de estúdio suave vinda de cima e da esquerda, sombras leves, cores quentes e alegres, sem neon. Expressão simpática e acolhedora. Personagem original: não copie nenhum personagem de desenho, filme ou marca. Sem texto, sem letras, sem logotipo.

Personagem: a zebra. Aparência: zebrinha menina com listras pretas e brancas, crina preta arrepiada, focinho cinza-escuro arredondado, orelhas com interior rosa, rabo com tufo preto, cascos pretos. Acessório: lenço azul amarrado no pescoço.
Use o desenho 2D anexado como referência de identidade: mesmas cores, mesmas marcas e o mesmo acessório. Mude só o estilo, para 3D de pelúcia.

Faça uma ficha de personagem em formato 16:9 com o personagem 4 vezes, lado a lado, do mesmo tamanho e na mesma altura: de frente, de três-quartos, de perfil e de costas. Corpo inteiro, em pé, braços relaxados, expressão simpática. Fundo liso de uma cor só, azul-claro (#BFE6FF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**2. Pose principal: oi** → `Z_zebra_oi.png`

```text
Usando a ficha que você acabou de fazer, crie só o personagem, de frente (levemente em três-quartos), corpo inteiro, acenando com uma mão e sorrindo com a boca aberta. Formato quadrado 1:1, personagem centralizado, ocupando cerca de 85% da altura, longe das bordas. Fundo liso de uma cor só, azul-claro (#BFE6FF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**3. Piscar (olhos fechados)** → `Z_zebra_olhos.png`

```text
Mantenha a imagem anterior exatamente igual (mesma pose, enquadramento, luz e fundo). Mude só os olhos: fechados, num piscar tranquilo e feliz. Fundo liso de uma cor só, azul-claro (#BFE6FF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**4. Falar (boca fechada)** → `Z_zebra_boca.png`

```text
Mantenha a imagem da pose 'oi' exatamente igual (mesma pose, enquadramento, luz e fundo). Mude só a boca: fechada, num sorriso suave. Fundo liso de uma cor só, azul-claro (#BFE6FF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**5. Acerto: comemorando** → `Z_zebra_comemora.png`

```text
Agora o mesmo personagem comemorando: os dois braços para cima, olhos felizes, boca aberta. Mesmo formato quadrado, mesmo tamanho e mesmo fundo. Fundo liso de uma cor só, azul-claro (#BFE6FF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**6. Tentar de novo: pensando** → `Z_zebra_pensando.png`

```text
Agora o mesmo personagem pensando: uma mão no queixo, olhando para cima, com um sorriso leve. Mesmo formato quadrado, mesmo tamanho e mesmo fundo. Fundo liso de uma cor só, azul-claro (#BFE6FF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

## X · Xuxu, o xexéu

- **Região:** Praia do Vento · **cor da letra:** `#FF8FB8`
- **Aparência:** passarinho preto bem fofinho, manchas amarelo-ouro nas asas e na base da cauda, olhos azul-claros, bico pontudo cor de marfim, perninhas finas cinza.
- **Acessório:** lenço laranja amarrado no pescoço.
- **Fundo:** branco.
- **Cuidado:** O xexéu de verdade tem bico claro (marfim) e olho azul-claro. No desenho atual o bico é cinza: vale corrigir.

**1. Ficha (4 vistas)** → `X_xexeu_ficha.png`

```text
Estilo: personagem 3D de animação infantil para crianças pequenas, com cara de brinquedo de pelúcia macio. Proporções fofas e arredondadas: cabeça grande (quase metade da altura), corpo pequeno e gordinho, patas curtas. Olhos grandes e brilhantes, com dois pontinhos de luz. Bochechas rosadas suaves. Textura de pelúcia aveludada, com pelinhos curtos visíveis de perto (nas partes lisas, como bico, chifre ou casco, um acabamento de borracha macia). Luz de estúdio suave vinda de cima e da esquerda, sombras leves, cores quentes e alegres, sem neon. Expressão simpática e acolhedora. Personagem original: não copie nenhum personagem de desenho, filme ou marca. Sem texto, sem letras, sem logotipo.

Personagem: o xexéu. Aparência: passarinho preto bem fofinho, manchas amarelo-ouro nas asas e na base da cauda, olhos azul-claros, bico pontudo cor de marfim, perninhas finas cinza. Acessório: lenço laranja amarrado no pescoço.
Use o desenho 2D anexado como referência de identidade: mesmas cores, mesmas marcas e o mesmo acessório. Mude só o estilo, para 3D de pelúcia.

Faça uma ficha de personagem em formato 16:9 com o personagem 4 vezes, lado a lado, do mesmo tamanho e na mesma altura: de frente, de três-quartos, de perfil e de costas. Corpo inteiro, em pé, braços relaxados, expressão simpática. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**2. Pose principal: oi** → `X_xexeu_oi.png`

```text
Usando a ficha que você acabou de fazer, crie só o personagem, de frente (levemente em três-quartos), corpo inteiro, acenando com uma mão e sorrindo com a boca aberta. Formato quadrado 1:1, personagem centralizado, ocupando cerca de 85% da altura, longe das bordas. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**3. Piscar (olhos fechados)** → `X_xexeu_olhos.png`

```text
Mantenha a imagem anterior exatamente igual (mesma pose, enquadramento, luz e fundo). Mude só os olhos: fechados, num piscar tranquilo e feliz. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**4. Falar (boca fechada)** → `X_xexeu_boca.png`

```text
Mantenha a imagem da pose 'oi' exatamente igual (mesma pose, enquadramento, luz e fundo). Mude só a boca: fechada, num sorriso suave. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**5. Acerto: comemorando** → `X_xexeu_comemora.png`

```text
Agora o mesmo personagem comemorando: os dois braços para cima, olhos felizes, boca aberta. Mesmo formato quadrado, mesmo tamanho e mesmo fundo. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**6. Tentar de novo: pensando** → `X_xexeu_pensando.png`

```text
Agora o mesmo personagem pensando: uma mão no queixo, olhando para cima, com um sorriso leve. Mesmo formato quadrado, mesmo tamanho e mesmo fundo. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

## H · Hugo, o hipopótamo

- **Região:** Lago dos Visitantes · **cor da letra:** `#FFC93C`
- **Aparência:** hipopotamozinho lilás-acinzentado, barriga lilás bem clara, focinho largo e redondo com narinas, dois dentinhos brancos de baixo aparecendo, orelhas pequenas redondas, patas curtas e grossas.
- **Acessório:** lenço amarelo com estampa clara, amarrado no pescoço.
- **Fundo:** branco.

**1. Ficha (4 vistas)** → `H_hipopotamo_ficha.png`

```text
Estilo: personagem 3D de animação infantil para crianças pequenas, com cara de brinquedo de pelúcia macio. Proporções fofas e arredondadas: cabeça grande (quase metade da altura), corpo pequeno e gordinho, patas curtas. Olhos grandes e brilhantes, com dois pontinhos de luz. Bochechas rosadas suaves. Textura de pelúcia aveludada, com pelinhos curtos visíveis de perto (nas partes lisas, como bico, chifre ou casco, um acabamento de borracha macia). Luz de estúdio suave vinda de cima e da esquerda, sombras leves, cores quentes e alegres, sem neon. Expressão simpática e acolhedora. Personagem original: não copie nenhum personagem de desenho, filme ou marca. Sem texto, sem letras, sem logotipo.

Personagem: o hipopótamo. Aparência: hipopotamozinho lilás-acinzentado, barriga lilás bem clara, focinho largo e redondo com narinas, dois dentinhos brancos de baixo aparecendo, orelhas pequenas redondas, patas curtas e grossas. Acessório: lenço amarelo com estampa clara, amarrado no pescoço.
Use o desenho 2D anexado como referência de identidade: mesmas cores, mesmas marcas e o mesmo acessório. Mude só o estilo, para 3D de pelúcia.

Faça uma ficha de personagem em formato 16:9 com o personagem 4 vezes, lado a lado, do mesmo tamanho e na mesma altura: de frente, de três-quartos, de perfil e de costas. Corpo inteiro, em pé, braços relaxados, expressão simpática. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**2. Pose principal: oi** → `H_hipopotamo_oi.png`

```text
Usando a ficha que você acabou de fazer, crie só o personagem, de frente (levemente em três-quartos), corpo inteiro, acenando com uma mão e sorrindo com a boca aberta. Formato quadrado 1:1, personagem centralizado, ocupando cerca de 85% da altura, longe das bordas. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**3. Piscar (olhos fechados)** → `H_hipopotamo_olhos.png`

```text
Mantenha a imagem anterior exatamente igual (mesma pose, enquadramento, luz e fundo). Mude só os olhos: fechados, num piscar tranquilo e feliz. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**4. Falar (boca fechada)** → `H_hipopotamo_boca.png`

```text
Mantenha a imagem da pose 'oi' exatamente igual (mesma pose, enquadramento, luz e fundo). Mude só a boca: fechada, num sorriso suave. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**5. Acerto: comemorando** → `H_hipopotamo_comemora.png`

```text
Agora o mesmo personagem comemorando: os dois braços para cima, olhos felizes, boca aberta. Mesmo formato quadrado, mesmo tamanho e mesmo fundo. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**6. Tentar de novo: pensando** → `H_hipopotamo_pensando.png`

```text
Agora o mesmo personagem pensando: uma mão no queixo, olhando para cima, com um sorriso leve. Mesmo formato quadrado, mesmo tamanho e mesmo fundo. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

## Q · Quico (nome em decisão: Quadu recomendado), o quati

- **Região:** Lago dos Visitantes · **cor da letra:** `#2EC4B6`
- **Aparência:** quatizinho marrom-alaranjado, focinho comprido e fino com ponta escura, máscara marrom-escura em volta dos olhos, manchas claras no rosto, orelhas pequenas e redondas, cauda longa e em pé com anéis marrom-escuros e claros.
- **Acessório:** lenço vermelho com estampa, amarrado no pescoço.
- **Fundo:** branco.
- **Cuidado:** O nome ainda vai mudar; a imagem não depende dele.

**1. Ficha (4 vistas)** → `Q_quati_ficha.png`

```text
Estilo: personagem 3D de animação infantil para crianças pequenas, com cara de brinquedo de pelúcia macio. Proporções fofas e arredondadas: cabeça grande (quase metade da altura), corpo pequeno e gordinho, patas curtas. Olhos grandes e brilhantes, com dois pontinhos de luz. Bochechas rosadas suaves. Textura de pelúcia aveludada, com pelinhos curtos visíveis de perto (nas partes lisas, como bico, chifre ou casco, um acabamento de borracha macia). Luz de estúdio suave vinda de cima e da esquerda, sombras leves, cores quentes e alegres, sem neon. Expressão simpática e acolhedora. Personagem original: não copie nenhum personagem de desenho, filme ou marca. Sem texto, sem letras, sem logotipo.

Personagem: o quati. Aparência: quatizinho marrom-alaranjado, focinho comprido e fino com ponta escura, máscara marrom-escura em volta dos olhos, manchas claras no rosto, orelhas pequenas e redondas, cauda longa e em pé com anéis marrom-escuros e claros. Acessório: lenço vermelho com estampa, amarrado no pescoço.
Use o desenho 2D anexado como referência de identidade: mesmas cores, mesmas marcas e o mesmo acessório. Mude só o estilo, para 3D de pelúcia.

Faça uma ficha de personagem em formato 16:9 com o personagem 4 vezes, lado a lado, do mesmo tamanho e na mesma altura: de frente, de três-quartos, de perfil e de costas. Corpo inteiro, em pé, braços relaxados, expressão simpática. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**2. Pose principal: oi** → `Q_quati_oi.png`

```text
Usando a ficha que você acabou de fazer, crie só o personagem, de frente (levemente em três-quartos), corpo inteiro, acenando com uma mão e sorrindo com a boca aberta. Formato quadrado 1:1, personagem centralizado, ocupando cerca de 85% da altura, longe das bordas. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**3. Piscar (olhos fechados)** → `Q_quati_olhos.png`

```text
Mantenha a imagem anterior exatamente igual (mesma pose, enquadramento, luz e fundo). Mude só os olhos: fechados, num piscar tranquilo e feliz. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**4. Falar (boca fechada)** → `Q_quati_boca.png`

```text
Mantenha a imagem da pose 'oi' exatamente igual (mesma pose, enquadramento, luz e fundo). Mude só a boca: fechada, num sorriso suave. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**5. Acerto: comemorando** → `Q_quati_comemora.png`

```text
Agora o mesmo personagem comemorando: os dois braços para cima, olhos felizes, boca aberta. Mesmo formato quadrado, mesmo tamanho e mesmo fundo. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**6. Tentar de novo: pensando** → `Q_quati_pensando.png`

```text
Agora o mesmo personagem pensando: uma mão no queixo, olhando para cima, com um sorriso leve. Mesmo formato quadrado, mesmo tamanho e mesmo fundo. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

## K · Kiko, o kiwi

- **Região:** Lago dos Visitantes · **cor da letra:** `#F25F5C`
- **Aparência:** kiwizinho (o pássaro) redondo e marrom, penugem que parece pelo, sem asas aparentes, bico longo, fino e curvo cor de bege, perninhas grossas com dedos compridos.
- **Acessório:** gravata-borboleta vermelha.
- **Fundo:** branco.
- **Cuidado:** É o pássaro kiwi, não a fruta.

**1. Ficha (4 vistas)** → `K_kiwi_ficha.png`

```text
Estilo: personagem 3D de animação infantil para crianças pequenas, com cara de brinquedo de pelúcia macio. Proporções fofas e arredondadas: cabeça grande (quase metade da altura), corpo pequeno e gordinho, patas curtas. Olhos grandes e brilhantes, com dois pontinhos de luz. Bochechas rosadas suaves. Textura de pelúcia aveludada, com pelinhos curtos visíveis de perto (nas partes lisas, como bico, chifre ou casco, um acabamento de borracha macia). Luz de estúdio suave vinda de cima e da esquerda, sombras leves, cores quentes e alegres, sem neon. Expressão simpática e acolhedora. Personagem original: não copie nenhum personagem de desenho, filme ou marca. Sem texto, sem letras, sem logotipo.

Personagem: o kiwi. Aparência: kiwizinho (o pássaro) redondo e marrom, penugem que parece pelo, sem asas aparentes, bico longo, fino e curvo cor de bege, perninhas grossas com dedos compridos. Acessório: gravata-borboleta vermelha.
Use o desenho 2D anexado como referência de identidade: mesmas cores, mesmas marcas e o mesmo acessório. Mude só o estilo, para 3D de pelúcia.

Faça uma ficha de personagem em formato 16:9 com o personagem 4 vezes, lado a lado, do mesmo tamanho e na mesma altura: de frente, de três-quartos, de perfil e de costas. Corpo inteiro, em pé, braços relaxados, expressão simpática. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**2. Pose principal: oi** → `K_kiwi_oi.png`

```text
Usando a ficha que você acabou de fazer, crie só o personagem, de frente (levemente em três-quartos), corpo inteiro, acenando com uma mão e sorrindo com a boca aberta. Formato quadrado 1:1, personagem centralizado, ocupando cerca de 85% da altura, longe das bordas. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**3. Piscar (olhos fechados)** → `K_kiwi_olhos.png`

```text
Mantenha a imagem anterior exatamente igual (mesma pose, enquadramento, luz e fundo). Mude só os olhos: fechados, num piscar tranquilo e feliz. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**4. Falar (boca fechada)** → `K_kiwi_boca.png`

```text
Mantenha a imagem da pose 'oi' exatamente igual (mesma pose, enquadramento, luz e fundo). Mude só a boca: fechada, num sorriso suave. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**5. Acerto: comemorando** → `K_kiwi_comemora.png`

```text
Agora o mesmo personagem comemorando: os dois braços para cima, olhos felizes, boca aberta. Mesmo formato quadrado, mesmo tamanho e mesmo fundo. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**6. Tentar de novo: pensando** → `K_kiwi_pensando.png`

```text
Agora o mesmo personagem pensando: uma mão no queixo, olhando para cima, com um sorriso leve. Mesmo formato quadrado, mesmo tamanho e mesmo fundo. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

## W · Wil, o wombat

- **Região:** Lago dos Visitantes · **cor da letra:** `#FF7A45`
- **Aparência:** wombatzinho marrom e gordinho, focinho largo e quadradinho com nariz escuro grande, orelhas pequenas e redondas, patas curtas e fortes, quase sem rabo.
- **Acessório:** cachecol verde enrolado no pescoço.
- **Fundo:** branco.

**1. Ficha (4 vistas)** → `W_wombat_ficha.png`

```text
Estilo: personagem 3D de animação infantil para crianças pequenas, com cara de brinquedo de pelúcia macio. Proporções fofas e arredondadas: cabeça grande (quase metade da altura), corpo pequeno e gordinho, patas curtas. Olhos grandes e brilhantes, com dois pontinhos de luz. Bochechas rosadas suaves. Textura de pelúcia aveludada, com pelinhos curtos visíveis de perto (nas partes lisas, como bico, chifre ou casco, um acabamento de borracha macia). Luz de estúdio suave vinda de cima e da esquerda, sombras leves, cores quentes e alegres, sem neon. Expressão simpática e acolhedora. Personagem original: não copie nenhum personagem de desenho, filme ou marca. Sem texto, sem letras, sem logotipo.

Personagem: o wombat. Aparência: wombatzinho marrom e gordinho, focinho largo e quadradinho com nariz escuro grande, orelhas pequenas e redondas, patas curtas e fortes, quase sem rabo. Acessório: cachecol verde enrolado no pescoço.
Use o desenho 2D anexado como referência de identidade: mesmas cores, mesmas marcas e o mesmo acessório. Mude só o estilo, para 3D de pelúcia.

Faça uma ficha de personagem em formato 16:9 com o personagem 4 vezes, lado a lado, do mesmo tamanho e na mesma altura: de frente, de três-quartos, de perfil e de costas. Corpo inteiro, em pé, braços relaxados, expressão simpática. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**2. Pose principal: oi** → `W_wombat_oi.png`

```text
Usando a ficha que você acabou de fazer, crie só o personagem, de frente (levemente em três-quartos), corpo inteiro, acenando com uma mão e sorrindo com a boca aberta. Formato quadrado 1:1, personagem centralizado, ocupando cerca de 85% da altura, longe das bordas. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**3. Piscar (olhos fechados)** → `W_wombat_olhos.png`

```text
Mantenha a imagem anterior exatamente igual (mesma pose, enquadramento, luz e fundo). Mude só os olhos: fechados, num piscar tranquilo e feliz. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**4. Falar (boca fechada)** → `W_wombat_boca.png`

```text
Mantenha a imagem da pose 'oi' exatamente igual (mesma pose, enquadramento, luz e fundo). Mude só a boca: fechada, num sorriso suave. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**5. Acerto: comemorando** → `W_wombat_comemora.png`

```text
Agora o mesmo personagem comemorando: os dois braços para cima, olhos felizes, boca aberta. Mesmo formato quadrado, mesmo tamanho e mesmo fundo. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**6. Tentar de novo: pensando** → `W_wombat_pensando.png`

```text
Agora o mesmo personagem pensando: uma mão no queixo, olhando para cima, com um sorriso leve. Mesmo formato quadrado, mesmo tamanho e mesmo fundo. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

## Y · Yuki, a yak

- **Região:** Lago dos Visitantes · **cor da letra:** `#4AA8FF`
- **Aparência:** yak menina com pelo longo, desgrenhado e macio marrom-avermelhado, franja caindo na testa, chifres curvos cor de creme, focinho rosado, cascos escuros.
- **Acessório:** lenço vermelho com estampa de arabescos, amarrado no pescoço.
- **Fundo:** branco.

**1. Ficha (4 vistas)** → `Y_yak_ficha.png`

```text
Estilo: personagem 3D de animação infantil para crianças pequenas, com cara de brinquedo de pelúcia macio. Proporções fofas e arredondadas: cabeça grande (quase metade da altura), corpo pequeno e gordinho, patas curtas. Olhos grandes e brilhantes, com dois pontinhos de luz. Bochechas rosadas suaves. Textura de pelúcia aveludada, com pelinhos curtos visíveis de perto (nas partes lisas, como bico, chifre ou casco, um acabamento de borracha macia). Luz de estúdio suave vinda de cima e da esquerda, sombras leves, cores quentes e alegres, sem neon. Expressão simpática e acolhedora. Personagem original: não copie nenhum personagem de desenho, filme ou marca. Sem texto, sem letras, sem logotipo.

Personagem: a yak. Aparência: yak menina com pelo longo, desgrenhado e macio marrom-avermelhado, franja caindo na testa, chifres curvos cor de creme, focinho rosado, cascos escuros. Acessório: lenço vermelho com estampa de arabescos, amarrado no pescoço.
Use o desenho 2D anexado como referência de identidade: mesmas cores, mesmas marcas e o mesmo acessório. Mude só o estilo, para 3D de pelúcia.

Faça uma ficha de personagem em formato 16:9 com o personagem 4 vezes, lado a lado, do mesmo tamanho e na mesma altura: de frente, de três-quartos, de perfil e de costas. Corpo inteiro, em pé, braços relaxados, expressão simpática. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**2. Pose principal: oi** → `Y_yak_oi.png`

```text
Usando a ficha que você acabou de fazer, crie só o personagem, de frente (levemente em três-quartos), corpo inteiro, acenando com uma mão e sorrindo com a boca aberta. Formato quadrado 1:1, personagem centralizado, ocupando cerca de 85% da altura, longe das bordas. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**3. Piscar (olhos fechados)** → `Y_yak_olhos.png`

```text
Mantenha a imagem anterior exatamente igual (mesma pose, enquadramento, luz e fundo). Mude só os olhos: fechados, num piscar tranquilo e feliz. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**4. Falar (boca fechada)** → `Y_yak_boca.png`

```text
Mantenha a imagem da pose 'oi' exatamente igual (mesma pose, enquadramento, luz e fundo). Mude só a boca: fechada, num sorriso suave. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**5. Acerto: comemorando** → `Y_yak_comemora.png`

```text
Agora o mesmo personagem comemorando: os dois braços para cima, olhos felizes, boca aberta. Mesmo formato quadrado, mesmo tamanho e mesmo fundo. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```

**6. Tentar de novo: pensando** → `Y_yak_pensando.png`

```text
Agora o mesmo personagem pensando: uma mão no queixo, olhando para cima, com um sorriso leve. Mesmo formato quadrado, mesmo tamanho e mesmo fundo. Fundo liso de uma cor só, branco puro (#FFFFFF), sem cenário, sem chão, sem sombra no chão, sem moldura.
```
