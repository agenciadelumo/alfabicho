# Jogo das Sílabas com a Pipoca: documento de design

## Resumo
Jogo de alfabetização para crianças de 5 a 8 anos que estão aprendendo a ler. A criança
ouve, vê e manipula sílabas em 5 brincadeiras curtas, guiada pela **Pipoca, uma capivara**
que fala, reage e comemora. Feito em Unity 6 (2D, URP) para navegador (WebGL), Android, PC e iOS.

Habilidades da BNCC: **EF01LP09** (segmentar palavras em sílabas) e **EF02LP08**
(correspondência entre fonemas e grafemas), com apoio para EF01LP06/07.

## Princípios (da pesquisa)
1. **Voz em primeiro lugar**: toda instrução é falada; a criança não precisa ler para jogar.
   Tocar em qualquer sílaba ou figura faz ouvir o som dela.
2. **Retorno imediato e gentil**: o acerto vem com som, partículas e a Pipoca comemorando;
   o erro tem som suave, a peça treme e volta. Nunca há "você perdeu".
3. **Dica depois de 2 erros**: a Pipoca fala a palavra sílaba por sílaba e destaca a resposta.
4. **Rodadas curtas**: 6 a 8 desafios por fase, de 3 a 5 minutos.
5. **Progressão**: nível 1 (CV, 2 sílabas) → 2 (CV, 3 sílabas) → 3 (NH, LH, CH) → 4 (CVC, CCV, ÃO).
6. **Modo calmo**: sem cronômetro, ligado por padrão; o modo desafio tem tempo e pontos extras.
7. **Toque grande**: alvos de pelo menos 120 px a 1080p, arrastar com tolerância e ímã.

## A mascote: Pipoca, a capivara
- O nome também ensina: **Pi-po-ca** tem 3 sílabas simples e aparece no jogo.
- Personalidade: curiosa, animada e paciente; adora pipoca e coleciona sílabas.
- Poses (sprites): acenando, feliz/pulando, pensando, apontando, comemorando, encorajando,
  surpresa, falando (boca aberta/fechada para lip-flap) e dormindo (tela de pausa).
- Animação no Unity: respiração (escala), piscar, pulo com squash e stretch, boca sincronizada
  com o volume do áudio de voz e troca de pose por evento.

## As 5 brincadeiras
| Modo | O que a criança faz | Habilidade |
|---|---|---|
| **Complete a palavra** | Vê a figura e a palavra com uma lacuna (`CA __`); toca na sílaba certa entre 3 ou 4 opções. | Identificar sílaba |
| **Monte a palavra** | Arrasta as sílabas embaralhadas para os espaços na ordem certa. | Segmentar e ordenar |
| **Pega-sílaba** | Sílabas saem de buracos no jardim; toca nas que formam a palavra-alvo, na ordem. | Atenção e sílaba-som |
| **Memória** | Vira cartas e junta figura com palavra (4 a 8 pares). | Leitura global |
| **Roleta silábica** | Gira a roleta e cai numa sílaba; toca na figura que começa com ela. | Sílaba inicial |

Cada fase vale de 1 a 3 estrelas (por erros). As estrelas abrem níveis e enfeites para a Pipoca.

## Telas
Abertura (logo e Pipoca acenando) → Mapa de níveis (trilha com 4 ilhas) → Escolha da brincadeira
→ Jogo → Resultado (estrelas e confete) → voltar. Também há Opções (música, efeitos, voz,
modo calmo) e uma Área do professor (palavras por nível e progresso), protegida por uma conta simples.

## Áudio
- **Música** (ElevenLabs Music pela Higgsfield): tema do menu (60 s, em loop), trilha calma
  das brincadeiras (90 s, em loop) e vinheta de vitória (8 s). A música abaixa durante as falas.
- **Efeitos** (Mirelo SFX pela Higgsfield), 16 sons: toque de botão, pegar e soltar peça,
  encaixe, acerto, erro suave, estrela, confete, carta virando, roleta girando e parando,
  sílaba saindo do buraco, sílaba pega, nível liberado, whoosh, pulo da Pipoca e risadinha.
- **Voz** (ElevenLabs): 142 áudios (66 sílabas, 56 palavras e 20 falas da Pipoca),
  listados em `Docs/lista_audios.csv`.

## Arte
Veja `Docs/BibliaDeArte.md`. Imagens feitas com Nano Banana 3 (Higgsfield) e, quando a conta
voltar, com ElevenLabs; animações por código no Unity e vídeo curto da abertura.

## Técnica (Unity)
- Unity 6, URP 2D, uGUI + TextMeshPro (fonte arredondada com acentos do português).
- Dados em `Resources/Data/palavras.json`, gerados por `Tools/gerar_dados.py`: o professor
  edita a lista e roda o script, sem mexer no código.
- Progresso salvo no aparelho (`PlayerPrefs` em JSON).
- Tudo funciona offline. Não coletamos dados de crianças (LGPD).
