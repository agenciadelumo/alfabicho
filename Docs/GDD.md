# Alfabicho: plataforma de alfabetização (GDD v2)

> O "Jogo das Sílabas" virou uma plataforma: **cada letra é um bichinho** que mora na Vila das Letras, o mundo do **Alfabicho**.
> A criança faz amizade com a bicharada aprendendo o som, o traçado e as sílabas de cada letra.
> No fim, ela chega à **Ilha das Sílabas**, que é o jogo de sílabas original (5 modos; ver `GDD_v1_JogoDasSilabas.md`).

## 1. Pesquisa e referências

| Referência | O que aproveitamos |
|---|---|
| **GraphoGame Brasil** (MEC + Instituto do Cérebro/PUCRS) | Ensina a ligação letra-som e sílabas com sons do português brasileiro e repetição curta. Aproveitamos a voz clara e o retorno imediato. |
| **Escribo Play** | Jogos curtos e muito sonoros. É o produto com mais evidência quantitativa entre os brasileiros (em estudos com o próprio fabricante): ganhos de leitura e escrita em escolas públicas. |
| **Elefante Letrado** | Plataforma com painel do professor e acompanhamento por aluno. Aproveitamos o painel e o mapa de domínio. |
| **PNA (Decreto 9.765/2019)** | Componentes: consciência fonêmica, instrução fônica sistemática, fluência, vocabulário, compreensão e produção escrita. Cada atividade se liga a um deles. Esse decreto foi revogado em 2023 pelo Decreto 11.556 (Compromisso Nacional Criança Alfabetizada); os componentes seguem como referência técnica. |
| **BNCC** (EF01LP02, EF01LP05–EF01LP09, EF02LP08) | Escrever palavras, reconhecer o sistema de escrita, segmentar oralmente, identificar fonemas e sílabas. |
| **Ferreiro & Teberosky** | Níveis pré-silábico, silábico, silábico-alfabético e alfabético. A sondagem inicial estima o nível. |
| **Crítica da Revista Brasileira de Alfabetização** | Muitos jogos ensinam o código sem uso real da língua. Por isso cada letra tem palavras com figura, e cada região termina numa historinha lida com a Pipoca. |

Fontes:
- GraphoGame Brasil: <https://apps.apple.com/BR/app/id1540637587>
- Escribo Play: <https://escribo.com/evidencias/> e <https://seer.ufrgs.br/index.php/renote/article/download/134353/89308/579880>
- Elefante Letrado: <https://editora.pucrs.br/anais/1559/assets/edicoes/2023/arquivos/26.pdf>
- PNA: <https://legis.senado.leg.br/norma/30902116/publicacao/30905492>
- Revista Brasileira de Alfabetização: <https://www.revistaabalf.com.br/index.html/index.php/rabalf/article/download/503/384/1421>

## 2. Fantasia e personagens
A Pipoca (capivara) é a guia. As letras se espalharam pela vila na véspera da **Festa do Alfabeto**. A criança ajuda a Pipoca a fazer amizade com cada bichinho-letra; cada amizade vira uma figurinha no **Álbum**.

| Região | Letras (bicho · nome) |
|---|---|
| Praça das Vogais | A Abelha Aninha · E Elefante Edu · I Iguana Iara · O Ovelha Olívia · U Urso Uli |
| Bosque Cantante | M Macaco Miro · P Pato Pepeu · L Leão Léo · T Tatu Tito |
| Rio das Bolhas | B Baleia Bia · D Dinossauro Dino · F Foca Fifi · V Vaca Valu |
| Montanha do Eco | N Narval Nino · S Sapo Sami · R Raposa Rita · C Coelho Cacá |
| Praia do Vento | G Gato Gugu · J Jacaré Juca · Z Zebra Zazá · X Xexéu Xuxu |
| Lago dos Visitantes | H Hipopótamo Hugo (o "mudinho") · Q Quati Quico (anda com o U) · K Kiwi Kiko · W Wombat Wil · Y Yak Yuki (as três "vieram de longe") |
| Ilha das Sílabas | NH, LH, CH e sílabas complexas: os 5 modos do jogo original |

**Por que essa ordem:** as vogais vêm primeiro. Depois vêm as consoantes de som que dá para prolongar (mmm, lll), mais fáceis de ouvir. Os pares que se confundem (P×B, T×D, F×V) ficam em regiões diferentes. Por fim, as letras com mais de um som e as letras especiais.

## 3. Ciclo de cada letra (a "casa" do bichinho)
| # | Atividade | Componente PNA | Mecânica |
|---|---|---|---|
| 1 | **Conhecer** | instrução fônica | O bicho se apresenta, mostra a letra maiúscula e a minúscula, faz o som. A criança toca na letra para ouvir. |
| 2 | **Traçar** | produção escrita | Segue com o dedo o traçado da letra bastão, com pontos-guia, número de cada traço e direção. |
| 3 | **Caça-som** | consciência fonêmica | "Qual começa com o som do M?": escolher entre figuras. Em H, K, W e Y a pergunta é pela letra, com o nome escrito à vista. |
| 4 | **Estoura-letra** | reconhecimento | Balões com letras sobem; estourar só os da letra do bicho (maiúsculas e minúsculas). |
| 5 | **Junta-junta** | síntese | Consoante + vogal = sílaba (M + A = MA). Os bichos se dão as mãos e a sílaba é falada. Numa das rodadas falta a consoante. |
| 6 | **Leitura mágica** | decodificação | Ouve e acha a palavra escrita. Quando as letras já estão firmes, lê sozinha e escolhe a figura. |
| 7 | **Ditado** | escrita (codificação) | Em degraus: falta uma letra, depois uma sílaba, depois a palavra inteira. |

Para ganhar a amizade do bicho, a criança precisa de: Conhecer + Traçar + 2 outras atividades com pelo menos 1 estrela cada. A amizade libera a figurinha e a próxima letra.

## 4. Mecânica inteligente (motor adaptativo)
- **Modelo de domínio (Bayesian Knowledge Tracing)** para cada habilidade: `som:M`, `forma:M`, `silaba:ma`, `palavra:mapa`. Só a primeira tentativa de cada pergunta atualiza P(domina), levando em conta a chance de chutar e de errar sem querer. Responder devagar não conta contra.
- **Revisão espaçada (caixas de Leitner):** um item dominado volta para revisão depois de 1, 2, 4, 8 e 16 dias. Um item errado volta para a caixa 1.
- **Dificuldade dinâmica (zona de ~80% de acerto):** o número de opções (2 → 3 → 4) sobe ou desce conforme os acertos recentes, separado por tipo de habilidade. Ir bem nos balões não deixa a leitura mais difícil. Letras muito parecidas só aparecem juntas com 4 opções.
- **Pares de confusão:** o motor registra trocas como b×d, p×b, f×v e m×n e gera atividades de contraste para elas.
- **Só se cobra o que já foi ensinado (volta 1):** uma palavra só é pedida sem ajuda quando todas as letras dela estão firmes (P ≥ 0,70) e nenhuma sílaba pedida tem grafia especial (CE, GE, Ç, LH, NH, CH, RR, SS, S e R entre vogais). Senão ela vem com voz ou com modelo. Vale em todas as brincadeiras e nos 5 jogos de sílabas.
- **Grupos de palavras:** 1 simples; 2 e 3 maiores (abrem com 6 palavras simples lidas sem ajuda ou com a marca do adulto); 4 com grafias especiais, sempre com apoio na volta 1.
- **Missão do Dia:** 6 brincadeiras montadas pelo motor, só com letras que a criança já viu: parte da letra atual, parte de revisões vencidas.
- **"Já conhece" e sondagem opcional (Painel do professor):** o adulto marca as letras que a criança já conhece ou faz com ela uma sondagem curta. O jogo mostra só fatos ("Reconheceu 5 vogais. Leu a sílaba."), nunca um nível de escrita. Não dá estrelas; só muda o que é pedido sem ajuda.

## 5. Gamificação
- **Estrelas** (1 a 3) por atividade. Nunca zero: toda tentativa é valorizada.
- **Sementes** (moeda): servem para enfeitar a casa de cada bichinho (chapéus, flores, móveis). Não existe compra com dinheiro real.
- **Álbum da Bicharada:** figurinhas das amizades, com som ao tocar.
- **Medalhas:** primeira letra, primeira palavra lida, 10 palavras, região completa e outras.
- **Festa da Região:** desfile e confete ao completar uma região.
- **Volte amanhã:** a Pipoca comemora os dias seguidos, mas sem castigo por faltar.
- **Perfis:** até 6 crianças por aparelho, cada uma com um bichinho como avatar e um apelido. Nada sai do aparelho (LGPD).

## 6. Telas
Perfis → Vila (mapa das regiões, com o anel de domínio de cada letra) → Casa da Letra (bicho + 7 atividades) → Atividade → Resultado. Também: Missão do Dia, Álbum, Ilha das Sílabas, Opções e Painel do Professor.

O **Painel do Professor** (segurar 3 segundos para abrir) mostra o mapa de calor de domínio por letra e por criança, as trocas mais frequentes, o tempo de uso, as palavras lidas sem ajuda e quais letras pedem apoio no traçado.

## 7. Arte e áudio
- Arte (Nano Banana 3; as primeiras no Higgsfield, as novas no ElevenLabs): 26 bichos, Pipoca, 104 figuras de palavras, cenários das regiões e um kit de interface (painéis, botões, molduras, ícones). O kit segue o método da skill SpriteCook: conceito da tela → folhas de componentes → recorte e 9-slice.
- Animação: no Unity, respiração, pulo, piscar, achatar e esticar, boca no ritmo da voz, confete e desfile. Mais um vídeo de abertura gerado por IA.
- Voz (ElevenLabs, pt-BR): apresentação e som de cada letra, famílias silábicas (ma-me-mi-mo-mu) e palavras soletradas ("pi · pó · ca... Pipoca!").
- Música e efeitos: ElevenLabs (Music v2.5 e Sound Effects). Os efeitos atuais vieram do Mirelo, via Higgsfield.
- Vídeos: HappyWan, no ElevenLabs (os atuais e os novos). Tudo o que é gerado daqui em diante sai do ElevenLabs (ver `CLAUDE.md`).

## 8. Versões em Libras (inclusão de crianças surdas)
Cada criança escolhe a versão do jogo ao criar o perfil (dá para trocar nas Opções; o Painel do Professor mostra qual é):

| Versão | Para quem | Como funciona |
|---|---|---|
| **Português** | criança ouvinte | a alfabetização de sempre, com a voz da Pipoca |
| **Libras** | criança surda | Libras é a 1ª língua (L1) e o português escrito a 2ª (L2): tudo é sinalizado, a legenda mostra o português escrito, os retornos são visuais (borda da tela acende, "certo" grande) e as falas que pedem para "escutar" viram "olhe/veja o sinal" |
| **Aprender Libras** | criança ouvinte | aprende a ler em português e aprende Libras junto (voz + intérprete + brincadeiras de sinal e de alfabeto manual) |

**Intérprete no canto inferior direito** (UI/Interprete.cs), em todas as telas das versões em Libras:
- tudo o que a Pipoca e os bichinhos falam passa por ele (Som.Falar): se o sinal está gravado, sinaliza; letras e sílabas são soletradas com as mãos (datilologia), destacando na legenda a letra da vez;
- legenda em português escrito embaixo (a ponte L1 → L2);
- botões: repetir, devagar (0,6×) e esconder (vira uma bolinha com a mão); tocar no avatar também repete;
- na versão Libras, quem espera a fala espera também o sinal terminar.

**Brincadeiras novas na casa de cada letra** (só nas versões em Libras; contam para a amizade):
- **Qual é o sinal?** — o avatar faz o sinal de uma palavra da letra; a criança surda escolhe a palavra escrita (distratores com a mesma inicial, para ler a palavra toda), a ouvinte escolhe a figura.
- **Mãos que falam** — alfabeto manual: mão → letra, letra → mão (distratores com mãos parecidas: A/E/S, M/N, R/U/V...) e palavra soletrada → palavra/figura.
- **Conhecer** ganha a mão da letra embaixo do bichinho.

**Os dois objetivos, brincadeira por brincadeira**
- *Criança surda aprendendo português (Libras → português escrito):* toda palavra aparece como figura + sinal + palavra escrita. O **Caça-som vira Caça-letra** (a pista é a letra escrita e a mão, sempre à vista; ao errar, aparece o nome escrito da figura tocada). No **Ditado** a palavra é sinalizada e, depois de dois erros, o intérprete mostra a mão da letra que falta (datilologia → letra escrita). Leitura mágica e Qual é o sinal? treinam ler a palavra escrita.
- *Criança ouvinte acompanhando o avatar:* a voz e o sinal saem juntos e a Pipoca espera o sinal terminar; quando a tela já mostra um sinal grande, o canto não repete (sem dois avatares ao mesmo tempo).
- **Meus sinais** (aba do Álbum): dicionário com as palavras das letras já abertas — figura, sinal grande, palavra escrita com a letra destacada, voz, e botões "Sinal" e "Soletrar". Caderno de vocabulário para a criança surda e de revisão de sinais para a ouvinte.

**De onde vêm os sinais.** Pesquisa do que existe de aberto no Brasil:
- **Suíte VLibras** (UFPB / Governo Federal) — o melhor disponível e livre (LGPL-3.0): tradutor português → glosa, dicionário com cerca de 21 mil sinais e avatares 3D (Ícaro, Hosana, Guga). É o que usamos: `github.com/spbgovbr-vlibras`.
- V-LIBRASIL (UFPE) e MINDS-Libras (UFMG): bases de vídeo de sinais para pesquisa (licença de pesquisa, não podem ir num produto).
- Hand Talk (Hugo e Maya): o mais conhecido, mas é proprietário.
- Alfalibras, Casa dos Bichos (INES) e outros: referências pedagógicas de alfabetização bilíngue.

Os sinais **não** são gerados por IA de vídeo (ela inventa mãos e erra a configuração de mão). O avatar do VLibras é gravado sinalizando cada item e vira vídeo: funciona sem internet em WebGL, Android, iOS e Windows.

**Pipeline** (`Tools/libras/`):
1. `python3 Tools/libras/lista_libras.py bundles.json` → `Docs/lista_libras.json` (225 itens: 26 letras, 26 apresentações, 120 palavras, 53 falas; os ids são os mesmos dos áudios de voz). `bundles.json` é a lista oficial de sinais do VLibras (`https://dicionario2.vlibras.gov.br/bundles`, ~24 mil). **Toda glosa é fixa, nenhuma passa pelo tradutor automático**: palavra = o próprio sinal (ou soletrada sem acento, se não existe), apresentações montadas a partir de `letras.json`, falas e sentidos ambíguos em `Tools/libras/glosas_manuais.json` (ver a auditoria em `Docs/auditoria_libras.md`).
2. `NODE_USE_ENV_PROXY=1 node Tools/libras/gravar_libras.js <vlibras-web-browsers/public/unity> <saída> guga [regex de ids]` → o player oficial do VLibras roda no Chromium (com `Tools/libras/player.html` e `playerweb.json`, que liga o preserveDrawingBuffer); cada item é traduzido para glosa e gravado sobre o creme do jogo. Sem placa de vídeo o avatar sai com ~14 quadros/s, por isso grava em câmera lenta (controle de velocidade 0,25) e o vídeo é acelerado 2,5× na montagem (≈30 quadros/s, um pouco mais calmo que o original). `NODE_USE_ENV_PROXY=1` só é preciso atrás de proxy.
3. `python3 Tools/libras/auditar_libras.py <saída> bundles.json Docs/auditoria_libras.md` → confere cada glosa gravada contra o dicionário (sinal inexistente → soletrado, sentido ambíguo não escolhido, verbo no lugar de substantivo, duração estranha, regravação pendente). O gravador regrava sozinho o item cuja glosa manual mudou.
4. `python3 Tools/libras/montar_libras.py <saída> guga` → recorta o tronco do avatar e gera `StreamingAssets/Libras/<id>.mp4` (360×360, H.264), `Resources/Data/libras.json` (manifesto com duração), `Resources/Libras/Maos/<L>.png` (a mão de cada letra, recortada no meio do sinal) e `Resources/Libras/avatar.png`.

Sem os vídeos o jogo continua funcionando: o intérprete soletra com as mãos o que puder e mostra a legenda; as brincadeiras de Libras só aparecem quando os sinais/mãos existem.
