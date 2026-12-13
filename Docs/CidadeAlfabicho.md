# Cidade Alfabicho: proposta para aprovação (fase 1)

> Documento de proposta. Nada aqui muda textos, dados ou código do jogo antes da sua decisão.
> Base: `Docs/GAMEBOOK_Alfabicho.txt` (estado atual) e o prompt "da Vila das Letras à Cidade Alfabicho em 3D".

## (a) Fase 0: publicação no ar

**Causa da falha confirmada** pelas annotations do workflow (execução de 12/12, 02:14 UTC):
`Falta o segredo VERCEL_TOKEN / UNITY_PASSWORD / UNITY_EMAIL / UNITY_LICENSE`. O passo "Conferir segredos"
parou o workflow de propósito, antes de baixar o Unity.

| Passo | Situação |
|---|---|
| DNS no Registro.br (A 216.150.1.1, A 216.150.16.1, CNAME www) | **feito**; a Vercel confirma os dois domínios como configurados e verificados |
| `VERCEL_TOKEN` | **feito** |
| Licença Unity Personal no Hub | **feita** (ativa desde 26/01/2025) |
| `UNITY_LICENSE`, `UNITY_EMAIL`, `UNITY_PASSWORD` | **falta** |
| Primeira compilação até abrir em alfabicho.com.br/jogar | depois dos 3 segredos |
| Logo da Delumo em `Resources/Marca/delumo.png` | **feito** (já estava no projeto) |
| E-mail contato@alfabicho.com.br citado no site | **falta** (criar a caixa ou um redirecionamento) |

**Ordem recomendada: segredos antes de mexer no jogo.** A primeira compilação valida o caminho de publicação
com o jogo atual, que já funciona. Se der erro, sabemos que é da publicação, não do código novo. A partir daí,
cada fase da Cidade Alfabicho sai no ar sozinha a cada push.

## (b) Rota técnica do 3D: comparativo e recomendação

Ponto de partida do peso: cerca de 115 MB de Resources (arte 2D, 924 vozes, música), 20 MB de sinais e 38 MB de vídeos.
O jogo no navegador já fica na faixa de 60 a 100 MB de download. Os números abaixo são **estimativas** para validar no piloto.

| Critério | A: tempo real | B: pré-renderizado | C: híbrido (recomendado) |
|---|---|---|---|
| Cidade e habitats | malha 3D no Unity | imagens e vídeos do Blender | imagens do Blender em camadas (parallax) |
| Personagens | 3D no Unity | sequências de imagens ou vídeo | 3D no Unity |
| Peso por habitat | 5 a 15 MB (malhas e texturas) | 1 a 3 MB por imagem; 5 a 10 MB por vídeo | 1 a 3 MB |
| Peso por personagem | 1 a 2 MB | 10 a 30 MB (cada animação vira quadros) | 1 a 2 MB |
| Visual pelúcia/Pixar | limitado (pelo e luz custam caro no WebGL) | máximo (render do Cycles) | cenário no máximo; personagem com shader de veludo leve |
| PC de escola e projetor | risco alto (placa integrada, memória do WebGL) | ótimo | bom (desenha só os personagens em 3D) |
| Boca no ritmo da voz, reações, dança | sim | não (só o que foi renderizado) | sim |
| Evolução do habitat (flores, cor) | por objetos | 1 render por estágio | camadas extras por estágio (sobrepostas) |
| Esforço por habitat | alto (modelar para tempo real, otimizar) | médio | médio |
| Atualizar depois | médio | caro (re-renderizar) | fácil (trocar uma camada ou o personagem) |

**Recomendação: rota C.**
- **Cenários** pré-renderizados no Blender, em 3 camadas (fundo, meio, frente) e com camadas de evolução
  ("mais flores", "mais cor"), compostos no Unity como hoje.
- **Personagens** em 3D em tempo real.
- **Mapa** renderizado como diorama visto de cima, com marcadores e anéis de domínio interativos por cima, como hoje.
- **Vídeos de região** renderizados no Blender.

Assim a qualidade de pelúcia fica no cenário, onde ela pesa mais. Os personagens continuam vivos (boca, reações,
dança) e leves para o computador da escola. O pipeline de render atual (Built-in) é mantido, sem migrar para URP no piloto.

**Sinal de alerta no piloto:** se um personagem em tempo real passar de 2 MB ou ficar abaixo de 30 quadros por segundo
num notebook com vídeo integrado, o plano B é personagem pré-renderizado só nas animações longas (história, dança)
e tempo real nas curtas.

## (c) A cidade: nome, habitats e onde cada bichinho mora

### Nome (para sua decisão; nenhum texto muda antes)
| Opção | Jogo | Mundo | Assinatura |
|---|---|---|---|
| 1 (recomendada) | Alfabicho | **Cidade Alfabicho** (a antiga Vila das Letras cresceu) | "Cada letra é um amigo!" |
| 2 | Alfabicho | Cidade Alfabicho, com a **Vila das Letras** como o bairro da praça | "Cada letra é um amigo!" |
| 3 | Alfabicho | Vila das Letras (só o visual vira 3D) | "Cada letra é um amigo!" |

Na opção 1 a história fica: "Na véspera da Festa do Alfabeto, as letras se espalharam pela Cidade Alfabicho".
As regiões viram **bairros-habitat**, e cada bichinho mora dentro do bairro, no cantinho que é o habitat de verdade dele.
**A ordem pedagógica das regiões não muda.**

### Bairros-habitat e casas
| Bairro (ordem atual) | Bichinho | Onde mora (habitat de verdade) |
|---|---|---|
| **Praça das Vogais** (coração da cidade) | Aninha, abelha | colmeia no canteiro florido da praça |
| | Edu, elefante | ao lado do chafariz, onde toma banho de tromba |
| | Iara, iguana | muro de pedra ensolarado da estufa tropical |
| | Olívia, ovelha | gramado do jardim, com cerquinha |
| | Uli, urso | casa no tronco oco da árvore grande do parque |
| **Bosque Cantante** | Miro, macaco | copa das árvores, com balanço de cipó |
| | Pepeu, pato | laguinho do bosque |
| | Léo, leão | clareira de capim alto na beira do bosque |
| | Tito, tatu | toca no chão do bosque, entre raízes |
| **Rio das Bolhas** (o rio que corre para o mar) | Bia, baleia | foz do rio, onde ele encontra o mar |
| | Dino, dinossauro | barranco de fósseis do rio (é o único bicho que "acordou" do passado) |
| | Fifi, foca | pedras molhadas da foz |
| | Valu, vaca | pasto verde na beira do rio |
| **Montanha do Eco** | Nino, narval | lago gelado ao pé da montanha |
| | Sami, sapo | riacho da cachoeira na encosta |
| | Rita, raposa | toca entre as pedras do caminho |
| | Cacá, coelho | campo de altitude, com tocas e flores |
| **Praia do Vento** | Gugu, gato | casinha do farol |
| | Juca, jacaré | manguezal da ponta da praia |
| | Zazá, zebra | campo de capim atrás das dunas |
| | Xuxu, xexéu | coqueiral, num ninho pendurado (o xexéu é ave brasileira e costura o próprio ninho) |
| **Lago dos Visitantes** (porto de quem veio de longe) | Hugo, hipopótamo | dentro do lago, com só os olhos de fora (o H é "mudinho") |
| | Quico, quati | mata da margem, sempre de mãos dadas com o U |
| | Kiko, kiwi | jardim de samambaias da Nova Zelândia |
| | Wil, wombat | toca de terra vermelha da Austrália |
| | Yuki, yak | pradaria fria com neve, do Himalaia |
| **Ilha das Sílabas** | **Pipoca**, capivara | casa na árvore da ilha, na beira d'água (habitat real da capivara) |

O mapa e o Álbum mostram a coleção de A a Z. A jornada segue a ordem dos bairros.
Os habitats evoluem em 3 estágios: chegada, amizades pela metade e bairro completo. As sementes continuam enfeitando a casa de cada bichinho.

### Tom das histórias e das músicas
- **Histórias:** 5 a 8 pedaços curtos de até 2 frases cada, contados pelo bichinho entre as atividades.
  Cada uma tem: origem, onde mora e por quê, o que ama, um probleminha simpático, ligação com a letra, bordão,
  um vizinho amigo e uma curiosidade real.
- **Músicas:** cerca de 1 minuto, com refrão de cantar junto. O bichinho canta a parte dele, a tutora soletra,
  o karaokê acende as letras e o intérprete de Libras acompanha.

## (e) Vozes dos bichinhos-piloto (descrição; as amostras vêm na próxima etapa)

**A tutora continua sendo a Nandinha** (os 924 áudios atuais). As vozes abaixo são só de personagem.

| Bichinho | Personalidade | Voz (desenho no ElevenLabs) |
|---|---|---|
| **Aninha**, abelha (A) | trabalhadeira, animada, faz tudo zunindo | menina, aguda e leve, fala rápido e ri fácil; alonga o "aaa" de alegria |
| **Bia**, baleia (B) | calma, carinhosa, a maior e a mais gentil | grave e redonda para uma criança, devagar, um pouco aveludada; parece falar "dentro d'água" |
| **Valu**, vaca (V) | tranquila, sonhadora, ama música e o violão | média, doce e preguiçosa, sotaque leve do interior; alonga o "vvvv" como um ventinho |

**Regra de ouro (em toda fala):** quando o bichinho diz a letra ou a palavra do jeito dele,
a tutora repete logo em seguida no modelo correto.

## (f) Música-piloto: "Bia, a baleia do B" (dueto)

**Vozes:** BIA = voz da Bia · PIPOCA = tutora (Nandinha) · TODOS = as duas juntas, com as crianças.
Os **[colchetes]** marcam a sílaba que acende no karaokê.

```
(Ondas, bolhas, um violão de praia)

BIA:     Lá na foz do rio, onde o rio vira mar,
         mora uma baleia que adora cantar!
PIPOCA:  Quem é? Quem é?
BIA:     Sou a Bia, a baleia! Eu sou o B!

REFRÃO
TODOS:   B, B, B, bolha pra lá,
         B, B, B, bolha pra cá!
PIPOCA:  O B com o A faz…        TODOS: [BA]!
PIPOCA:  O B com o E faz…        TODOS: [BE]!
PIPOCA:  [BA] - [BE] - [BI] - [BO] - [BU]!
TODOS:   Cantando com a Bia, aprendo o B!

BIA:     Eu solto uma bolha, ela sobe e faz "plop"…
         e cada bolhinha tem um nome, olha só!
PIPOCA:  [BA]-[LEI]-[A]… BALEIA!
BIA:     [BO]-[LA]… BOLA!
PIPOCA:  [BO]-[LO]… BOLO!
BIA:     [BA]-[NA]-[NA]… BANANA!

REFRÃO

PIPOCA:  Agora soletra comigo, devagar:
TODOS:   B - I - A… BIA!
BIA:     Tchau, tchau, até mais! Vem nadar de novo!
TODOS:   B, B, B… bolha! (plop)
```

**Pedagogia:** o B não tem som sozinho, então a música ensina pelas sílabas (como a fala atual,
"O B faz ba, be, bi, bo, bu"). Quem dá o modelo de cada sílaba e de cada soletrado é sempre a Pipoca.
A Bia canta "bolha" e "Bia" com o jeito dela, e a Pipoca confirma. As palavras saem da lista da Bia em `letras.json`:
baleia, bola, bolo, banana.

**Libras:** toda a letra entra no fluxo atual de glosa fixa conferida e vídeo de sinal.
"Bia" é soletrado B-I-A, que já é o padrão para os nomes dos bichos.

## Próximas etapas depois da sua aprovação
1. **(d) Concepts no Higgsfield:** Pipoca e os 3 pilotos como pelúcia 3D com camiseta da letra, de frente e de 3/4, mais o habitat-piloto (Rio das Bolhas, foz).
   Estimativa: 8 a 12 imagens.
2. **(e) Amostras de voz no ElevenLabs:** desenho de voz das 3 personagens (3 prévias cada) e 2 falas por personagem com a Pipoca confirmando.
3. **Piloto técnico da rota C:** base 3D (Higgsfield generate_3d a partir do concept), limpeza e rig no Blender,
   personagem no Unity sobre o cenário renderizado. Medimos peso, quadros por segundo, tempo e custo.
   Blender: no seu PC, pela ponte do Higgsfield, ou em modo automático num servidor. Este ambiente não roda Blender com interface.
