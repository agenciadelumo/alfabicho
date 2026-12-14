# Pesquisas de 14/12/2026 (quati, músicas, Libras, Modo Calmo)

Resultado bruto das pesquisas pedidas pela Delumo em 14/12/2026, com a checagem de um verificador. As decisões estão em `Docs/PROPOSTA_v2.md` (Decisões da Delumo em 14/12/2026). Marcas: "conferida" = fonte aberta; "nao_conferida" = só resultado de busca.

## 1. Nome do quati

Hoje o quati (Q) se chama "Quico" (letras.json, gerar_letras.py linha 66). O nome soa igual ao "Kiko", o kiwi do K. Os dois moram no Lago dos Visitantes. Pelo letras.json, a família do Q é qua, que e qui. "Qui" tem o mesmo som /ki/ do Kiko, por isso ficou de fora. Usei só "qua" e "que". "Qua" é a sílaba que só o Q tem: o U é falado. Ela é também o começo de "quati", como Valu/vaca e Tito/tatu. Mantive o artigo masculino "o" ("Eu sou o X, o quati!"). Assim o artigo não muda e o caso não cai na mesma dúvida da Yuki. Nenhum nome proposto repete outro nome do jogo. Os 26 nomes atuais: Aninha, Edu, Iara, Olívia, Uli, Miro, Pepeu, Léo, Tito, Bia, Dino, Fifi, Valu, Nino, Sami, Rita, Cacá, Gugu, Juca, Zazá, Xuxu, Hugo, Quico, Kiko, Wil, Yuki.

Teste no VLibras (feito hoje, 14/12/2026). Usei o tradutor do mesmo jeito do Tools/libras/gravar_libras.js: POST em https://traducao2.vlibras.gov.br/translate, Content-Type application/json, corpo {"text": ...}. Para comparar: Quico deu "OI [EXCLAMAÇÃO] QUICO QUATI [EXCLAMAÇÃO] EU LETRA Q [EXCLAMAÇÃO]". Kiko deu "OI [EXCLAMAÇÃO] EU KIKO KIWI [EXCLAMAÇÃO] ...". Também baixei o dicionário (https://dicionario2.vlibras.gov.br/bundles, 24.220 entradas) para ver se o nome vira um sinal em vez de ser soletrado. QUADU, QUELU, QUANA, QUEQUE e QUEQUÉ não estão no dicionário, então são soletrados.

Nomes descartados no teste:
- Quaquá, Quatu, Quaju e Quaqui: o tradutor troca por QUATI. Quaquá também é o som do pato (Pepeu).
- Queco: vira QUECÃO.
- Quebi: vira QUEBRA_QUATI.
- Quela: tem sinal próprio no dicionário (QUELA).
- Quató e Quaté: viram QUATÁ. Quatá é parecido demais com "quati".
- Quaru: vira QUARUÍ.
- Quelé: era o apelido da cantora Clementina de Jesus ("Rainha Quelé"; vi só no resultado da busca).
- Quedo: é uma palavra do português ("quieto").
- Quinho: começa com /ki/.
- Evitar também "Queca" (gíria sexual em Portugal) e "Quenga" (palavrão; está no dicionário do VLibras).

Lembrete: no jogo, a glosa da apresentação não vem do tradutor. O Tools/libras/lista_libras.py monta a glosa à mão: "OI [EXCLAMAÇÃO] EU NOME <NOME SEM ACENTO> [PONTO] EU QUATI [PONTO] EU LETRA Q [EXCLAMAÇÃO]". O nome é soletrado no alfabeto manual. Por exemplo, para Quadu: Q-U-A-D-U.

A palavra final sobre o nome é de um consultor surdo e do teste de nomeação com crianças, como diz a PROPOSTA_v2. Nenhum nome passou por busca no INPI.

### Quadu (masculino (o Quadu, o quati))

- Frase: Oi! Eu sou o Quadu, o quati! Eu sou a letra Q!
- Por quê: Começa com "qua", o som que só o Q tem, e é o mesmo começo de "quati" (padrão Valu/vaca, Tito/tatu). Tem 2 sílabas e é oxítono terminado em U (qua-DU), como a Valu. No tradutor, o VLibras manteve o "EU" antes do nome, como fez com Kiko e Valu. Isso indica que leu a palavra como nome. Não virou QUADRO, mesmo QUADRO estando no dicionário. Não achei personagem famoso com esse nome (busca na web).
- Diferença do Kiko: Bem diferente de ouvido. O começo é /kwa/ (Kiko é /ki/). As vogais são a-u (Kiko: i-o). A sílaba forte é a última (qua-DU); no Kiko é a primeira (KI-ko).
- VLibras: OI [EXCLAMAÇÃO] EU QUADU QUATI [EXCLAMAÇÃO] EU LETRA Q [EXCLAMAÇÃO] (testado em 14/12/2026; QUADU não está no dicionário e é soletrado)
- Riscos: Rima com Edu (elefante, Praça das Vogais), que fica em outro bairro. Parece "Kadu", apelido comum de Carlos Eduardo (o ator Kadu Moliterno apareceu na busca). Não é personagem de criança, mas a professora pode achar que é Kadu escrito errado. Na soletração Q-U-A-D-U, o U fica no fim. U e V se parecem no alfabeto manual, o mesmo aviso dado para a Valu.

### Quelu (masculino (o Quelu, o quati))

- Frase: Oi! Eu sou o Quelu, o quati! Eu sou a letra Q!
- Por quê: Usa a sílaba "que", com o U mudo, que o jogo também ensina. Tem 2 sílabas, é oxítono e termina em -lu, no padrão da Valu. É fácil de falar. O tradutor leu como nome e não trocou por outra palavra. Não achei personagem famoso ou palavra com esse nome.
- Diferença do Kiko: Diferença média. /ke/ e /ki/ são vogais vizinhas. O que separa os dois é a sílaba forte no fim (que-LU contra KI-ko) e o L no meio (Kiko tem K).
- VLibras: OI [EXCLAMAÇÃO] QUELU QUATI [EXCLAMAÇÃO] EU LETRA Q [EXCLAMAÇÃO] (testado em 14/12/2026; sumiu o "EU" antes do nome, como acontecia com Quico; QUELU não está no dicionário)
- Riscos: Rima com Valu, a personagem-piloto, que mora em outro bairro. Crianças podem trocar os dois. O som /ke/ ainda fica mais perto de /ki/ que o /kwa/. Também lembra "Quel"/"Raquel". Foi descartado o "Quela", que tem sinal no VLibras.

### Quaná (masculino (o Quaná, o quati))

- Frase: Oi! Eu sou o Quaná, o quati! Eu sou a letra Q!
- Por quê: Começa com "qua", como quati. Tem 2 sílabas, termina em -á tônico e soa alegre, no padrão de Cacá e Zazá. Combina com bicho brasileiro da mata. O tradutor leu como nome sem trocar a palavra.
- Diferença do Kiko: Bem diferente. Começa com /kwa/, as vogais são a-a e a sílaba forte é a última (qua-NÁ).
- VLibras: OI [EXCLAMAÇÃO] QUANÁ QUATI [EXCLAMAÇÃO] EU LETRA Q [EXCLAMAÇÃO] (testado em 14/12/2026; sem "EU" antes do nome; QUANA não está no dicionário)
- Riscos: A terminação -á deixa o gênero ambíguo: a Zazá é menina e o Cacá é menino. Tem o mesmo padrão sonoro do Cacá (coelho, C, Montanha do Eco): /kwa'na/ contra /ka'ka/. Pode parecer nome indígena inventado. Isso pede cuidado de representação, que não foi pesquisado. O acento some na soletração (Q-U-A-N-A).

### Quequé (masculino (o Quequé, o quati))

- Frase: Oi! Eu sou o Quequé, o quati! Eu sou a letra Q!
- Por quê: É nome repetido, como Gugu, Xuxu, Fifi, Zazá e Cacá, que crianças de 4 anos guardam fácil. Repete a sílaba "que" da família do Q. O tradutor leu como nome.
- Diferença do Kiko: Diferença média. As vogais são é-é (abertas), contra i-o. A sílaba forte é a última. A repetição ajuda a separar de ouvido, mas /ke/ fica perto de /ki/.
- VLibras: OI [EXCLAMAÇÃO] QUEQUÉ QUATI [EXCLAMAÇÃO] EU LETRA Q [EXCLAMAÇÃO] (testado em 14/12/2026; QUEQUE/QUEQUÉ não estão no dicionário; soletra Q-U-E-Q-U-E)
- Riscos: Em Portugal, "queque" é bolinho (muffin) e, como gíria, quer dizer "esnobe". Isso só aparece no resumo da busca, não abri a fonte. Há um personagem "Quequé" na novela Lado a Lado (só pelo resultado da busca). Tem o mesmo padrão repetido do Cacá (C). A soletração é longa e repete Q-U-E duas vezes.

**Recomendado:** Quadu. É a opção mais distante do Kiko de ouvido: /kwa/ contra /ki/, vogais e sílaba forte diferentes. Começa com o mesmo "qua" de quati e mostra que no Q o U é falado. É curto e oxítono em -u, como a Valu. No VLibras foi lido como nome ("EU QUADU QUATI") e não virou QUADRO. O artigo "o" fica igual. A segunda opção é Quelu, se a equipe preferir ensinar o "que" com U mudo. Antes de gravar voz e Libras, vale levar Quadu e Quelu ao teste de nomeação com crianças e ao consultor surdo.

Arquivos que mudam com a troca: Tools/gerar_letras.py (linha 66: tupla do Q em BICHOS, trocar "Quico"; depois rodar o script para regerar o letras.json); Assets/_Project/Resources/Data/letras.json (letra Q: campos "nome" e "apresentacao", linhas 3629 e 3635; gerado pelo gerar_letras.py); Docs/lista_voz.json (item letra_q_ola, linha 1783: texto da fala; regerar com Tools/gerar_lista_voz.py); Assets/_Project/Resources/Voz/letra_q_ola.mp3 (regravar a fala de apresentação no ElevenLabs com a mesma voz; gasta crédito e precisa de aprovação; passar por Tools/recortar_voz.py / montar_voz.py como as outras); Tools/libras/glosas_manuais.json (hoje não tem entrada para letra_q_ola; só mexer se a glosa automática do lista_libras.py não servir); Docs/lista_libras.json (item letra_q_ola, linhas 293-294: texto e glosa "EU NOME QUICO"; regerar com Tools/libras/lista_libras.py); Assets/_Project/Resources/Data/libras.json (item letra_q_ola, linhas 524-525: texto e glosa; gerado pelo Tools/libras/montar_libras.py); Assets/StreamingAssets/Libras/letra_q_ola.mp4 (regravar o clipe do avatar do VLibras com node Tools/libras/gravar_libras.js <unity> <saída> guga letra_q_ola e montar com montar_libras.py; a soletração muda de Q-U-I-C-O para o nome novo); Docs/auditoria_libras.md (linha 94: linha de letra_q_ola com texto, glosa e "soletrados: QUICO QUATI"; regerar com Tools/libras/auditar_libras.py); Docs/GDD.md (linha 36: "Q Quati Quico (anda com o U)"); Docs/CidadeAlfabicho.md (linha 96: "Quico, quati"); Docs/GAMEBOOK_Alfabicho.txt (linhas 190, 247, 253, 838, 1017-1018); Docs/PROPOSTA_v2.md (linhas 14, 338, 360, 367, 374, 388, 472, 748: marcar a troca como feita e registrar o teste do VLibras, como foi feito com a Valu); Depois da troca: ficha de personagem (Nano Banana 3) e folha de 8 bocas do quati, se já tiverem sido feitas com o nome antigo (hoje a PROPOSTA diz que as fichas esperam o nome fechado); Não precisa mudar: letra_q_som ("O Q anda sempre com o U: qua, que, qui, de quati!"), letra_q_nome ("quê.") e letra_q.mp4 (datilologia da letra), porque não citam o nome

### Checagem do verificador

Refiz o teste no VLibras com curl hoje (14/12/2026). As glosas da pesquisa batem, e o dicionário tem 24.220 entradas (conferida). QUATI também é soletrado. Quadu passa e pode seguir como recomendado. Riscos: rima com Edu e soa perto de Cadu/Kadu. O campo da glosa deve mostrar a glosa manual do jogo (\"EU NOME QUADU [PONTO] EU QUATI ...\"). Quelu cai: rima com a Valu (-LU) e o /ke/ fica perto do /ki/ do Kiko. Quaná cai: soa como Guaná, povo indígena (só busca, nao_conferida), e o gênero fica ambíguo. Quequé cai: repete o molde do Cacá (k-k oxítono) e fica perto do Kiko. Sugiro Quabé como segunda opção: testado hoje no VLibras, não está no dicionário e é soletrado Q-U-A-B-E. Ainda falta mais um nome \"qua-\" para chegar às 3 opções prometidas na PROPOSTA. A lista de arquivos a mudar está certa e completa. Ajuste pequeno: Tito/tatu não é exemplo do padrão de sílaba. A palavra final segue com o teste com crianças e o consultor surdo. Não fiz busca no INPI e não alterei nenhum arquivo do repositório.

- **Quelu**: Tem dois problemas juntos. Rima com a Valu: os dois são oxítonos em -LU (va-LU / que-LU). A Valu é a personagem-piloto e a mais vista. E o /ke/ fica perto do /ki/ do Kiko, justo o problema que a troca quer resolver. Para crianças de 4 a 7 anos, autistas e surdas com resto auditivo, isso pesa. Não serve como segunda opção. O teste do VLibras está certo (conferida). Não achei personagem nem gíria com esse nome (busca; nao_conferida). Correção: Tirar Quelu. Como segunda opção, sugiro testar "Quabé" (o Quabé, o quati). Começa com "qua", como quati. É oxítono em -é, o que não repete nenhum dos 26 finais (Valu -lu, Edu -du, Cacá/Zazá -á). Fica longe de Kiko. No VLibras: "OI [EXCLAMAÇÃO] QUABÉ QUATI [EXCLAMAÇÃO] EU LETRA Q [EXCLAMAÇÃO]". QUABE não está no dicionário, então é soletrado Q-U-A-B-E (conferida hoje). Não achei personagem nem gíria com esse nome (busca; nao_conferida). Risco: "bé" pode lembrar Bia ou "bebê". Precisa ir ao teste com crianças e ao consultor surdo.
- **Quaná**: O risco de representação é concreto. "Quaná" soa quase igual a "Guaná", povo indígena do Pantanal, ligado aos Terena e aos Kinikinau (só o resultado da busca, páginas pib.socioambiental.org e endangeredlanguages.com não abertas; nao_conferida). Além disso, o -á deixa o gênero ambíguo (Zazá é menina, Cacá é menino). O padrão oxítono em -á é o mesmo do Cacá, que também começa com /k/. O teste do VLibras está certo (conferida). Correção: Descartar Quaná. Na lista de descartados, registrar: "Quaná: soa como Guaná, povo indígena (não conferido); também é parecido com Cacá."
- **Quequé**: Fica perto demais do Cacá (coelho, C). Os dois são nomes repetidos, oxítonos, com /k/ nas duas sílabas. Só a vogal muda (/ka'ka/ contra /kɛ'kɛ/). O /ke/ também fica perto do /ki/ do Kiko. Também há "queque", gíria de Portugal, e um personagem Quequé em Lado a Lado (só busca; nao_conferida). O teste do VLibras está certo (conferida). Correção: Descartar Quequé. Motivo: "repete o molde do Cacá (k-k oxítono) e o /ke/ fica perto do /ki/ do Kiko".

## 2. Músicas das 26 letras sobre cantigas de domínio público

### O ElevenLabs Music e a melodia

Resumo: o eleven_music_v2_5 não segue uma melodia dada. Ele compõe uma melodia nova a partir de texto. Dá para chegar perto do jeito da cantiga (compasso, andamento, forma, instrumentos e métrica da letra), mas não das notas.

O que conferi:
1. Guia do modelo, lido pelo conector (creative_get_model_guide). O prompt descreve o som em 1 a 3 frases: gênero, clima, instrumentos, andamento e produção. Não fala em melodia de referência. (conferida)
2. Esquema do nó Music no conector (creative_get_model_schema e creative_get_flow_node_types). Os parâmetros são duration_seconds (3 a 600 s), lyrics_type (auto, custom ou instrumental), instrumental e lyrics. As portas de entrada são prompt, lyrics, audio e voice. A porta voice faz a música ser cantada com uma voz escolhida, que pode ser uma voz de personagem desenhada no ElevenLabs. A porta audio não é explicada. A nota do conector só diz que a voz é ignorada "quando uma faixa de origem é ligada em audio". Não testei essa porta. O conector não tem campo de plano de composição. (conferida)
3. Documentação do ElevenLabs (elevenlabs.io/docs, aberta por curl):
- Plano de composição: existe para music_v2_5, pela API (plano pago) e pelo site. São até 30 trechos ("chunks"), cada um com texto (seção, letra e indicações entre chaves), duração de 3 a 120 s, estilos positivos e negativos (em inglês) e context_adherence. Plano e prompt de texto não se misturam. (conferida)
- Audio Reference: um áudio de até cerca de 30 s orienta som, produção, instrumentos, andamento e clima. Isso só existe no site (botão "+ Reference") e nos planos pagos. A página de boas práticas diz que o modelo copia "o clima, o balanço e a paleta, sem copiar as notas". Todo áudio passa por uma checagem de direitos autorais. (conferida)
- Inpainting e condicionamento (API): dá para guardar uma música e reusar um trecho igualzinho (audio reference chunk) ou condicionar um trecho novo num áudio de até 30 s (conditioning_ref, força de low a xhigh). Isso "fica perto das características musicais", sem garantia de seguir as notas. (conferida)
- Termos do Eleven Music (atualizados em 09/10/2026), item 2.1: é proibido pôr no prompt ou no Input o nome de artista ou compositor, o **título de qualquer música**, o nome de álbum ou gravadora, ou um trecho marcante de letra existente. Item 2.2: quem envia garante ter os direitos do que envia. Na prática: **nunca escrever "Ciranda Cirandinha" (ou outro título) no prompt** e nunca enviar a letra antiga. (conferida)
- Para quem usa a API, prompt com material protegido dá erro bad_prompt ou bad_composition_plan. (conferida)

Estratégia proposta, em 3 níveis:
A) Padrão para as 26 músicas, só pelo conector. A letra nova é escrita na métrica da cantiga, com o mesmo número de sílabas por verso, a mesma forma de estrofe e refrão e a sílaba forte no tempo forte. O prompt em inglês descreve o estilo sem dizer o título. Exemplo para o B: "Gentle Brazilian children's circle-song (cantiga de roda) style, 2/4 time, 84 BPM, D major, simple singable melody moving mostly by step within one octave, one syllable per note, stressed syllables on the downbeat, call-and-response chorus repeated identically three times; nylon-string guitar, ukulele, soft shaker, glockenspiel; one warm female vocal in Brazilian Portuguese with very clear diction; no drums, no sudden sounds, no crescendo, soft ending." Use lyrics_type custom, 60 a 75 s (K, W e Y com 20 a 30 s). Resultado esperado: uma música nova "com cara de cantiga de roda". Do ponto de vista jurídico, é a opção mais segura.
B) Teste opcional de aproximação, no site ou pela API, com plano pago. Uma pessoa da Delumo grava 20 a 30 s da melodia tradicional no violão, no piano ou cantarolando. A melodia é de domínio público e a gravação é da Delumo. Esse áudio entra como Audio Reference, ou como conditioning_ref com força xhigh. Compare de ouvido. A própria documentação avisa que as notas não são copiadas, e a checagem de direitos pode barrar o áudio por engano. Nunca use uma gravação comercial (Galinha Pintadinha, Palavra Cantada etc.).
C) Para a melodia certa, só com gente. Um músico faz o arranjo próprio da melodia tradicional e grava. A voz pode ser de cantora humana. O ElevenLabs entra só onde não precisa criar a melodia. O Voice Changer (eleven_multilingual_sts_v2) poderia pôr uma voz de personagem sobre o canto humano, mas não foi testado e não está na lista de modelos aprovados (CLAUDE.md), então depende de autorização da Delumo.

Extra útil: com plano de composição e inpainting pela API, dá para gerar o refrão uma vez e repetir o mesmo trecho de áudio 3 vezes (audio reference chunk). O refrão fica idêntico, mais previsível para crianças autistas, e as durações fixas por trecho ajudam no karaokê. Isso é recurso documentado, mas não testado neste projeto.

### Domínio público no Brasil

Texto da Lei 9.610/98 lido numa cópia do texto do Planalto no GitHub (repositório Licitei/leis). O planalto.gov.br e o senado.leg.br não abriram nesta sessão. Confira no Planalto antes de citar no site.

1. Prazo geral (art. 41): os direitos patrimoniais duram 70 anos, contados de 1º de janeiro do ano seguinte à morte do autor. Exemplo: autor morto em 1955 está em domínio público desde 1º/01/2026. Com coautoria indivisível, conta a morte do último coautor (art. 42). (conferida)
2. Obra anônima ou com pseudônimo (art. 43): 70 anos desde 1º de janeiro do ano seguinte à primeira publicação. Se o autor se revelar antes, vale o art. 41. (conferida)
3. Domínio público direto (art. 45): obras de autores mortos sem sucessores e obras "de autor desconhecido, ressalvada a proteção legal aos conhecimentos étnicos e tradicionais". As cantigas de roda de autor desconhecido entram aqui. (conferida) A ressalva dos conhecimentos tradicionais não tem regra própria na lei. Mesmo assim, canto ligado a um povo indígena, a um terreiro ou a uma comunidade específica pede consulta e respeito, mesmo sem dono "registrado". As 26 escolhas abaixo são cantigas de roda gerais. (análise; estudo do Senado citado na busca: nao_conferida)
4. Integridade (art. 24, § 2º): o Estado defende a integridade e a autoria da obra em domínio público. Não apresente a música nova como se fosse "a Ciranda Cirandinha". Crédito sugerido: "letra de [autor], inspirada em cantiga de roda tradicional". Se a melodia for a tradicional (rota humana), use "sobre melodia tradicional". (conferida, a lei; a redação do crédito é sugestão)

Cuidado com arranjos e gravações:
- Art. 14: quem arranja, adapta ou orquestra uma obra em domínio público é autor do seu arranjo, mas não impede outros arranjos, "salvo se for cópia da sua". Pode usar a melodia, mas não pode copiar o arranjo de outra pessoa (harmonia, introdução, versos novos). (conferida)
- Art. 7º, XI: adaptações apresentadas como criação nova são obras protegidas. Muitas versões "populares" têm versos acrescentados por autores com direitos vivos. (conferida)
- Arts. 89, 90, 93 e 96: intérpretes e produtores de fonogramas têm direitos próprios por 70 anos desde a fixação. Nenhuma gravação existente pode ser usada, nem como referência no ElevenLabs. (conferida)
- Art. 29, III e V: arranjo e inclusão em fonograma dependem de autorização quando a obra não está em domínio público. (conferida)
- Exemplo de arranjo ainda protegido: o "Guia Prático" de Villa-Lobos, que harmoniza cantigas. Villa-Lobos morreu em 1959, então esse arranjo só entra em domínio público em 1º/01/2030. (data de morte: nao_conferida)

O que é seguro: melodia e estrutura de cantiga de autor desconhecido, na versão mais antiga e simples, mais letra 100% nova escrita por uma pessoa (cedida à Delumo, art. 11) e arranjo próprio ou gerado no ElevenLabs.

O que não é seguro:
- copiar gravações ou arranjos (Galinha Pintadinha, Palavra Cantada, Villa-Lobos, discos);
- usar versos novos dessas versões;
- usar músicas com autor conhecido e direitos vivos ("O Pato", de Vinicius e Toquinho; "Meu Pintinho Amarelinho", cuja autoria não consegui confirmar; a versão de Zé do Norte de "Mulher Rendeira");
- pôr títulos ou letras antigas no prompt do ElevenLabs, que os Termos proíbem.

Execução pública: melodia em domínio público não gera direito de autor a pagar ao ECAD. A letra nova é da Delumo. Confirme isso com um advogado, porque não foi conferido.

### Cantiga por letra

| Letra e bicho | Cantiga base | Situação dos direitos | Conteúdo sensível | Alternativa | Confiança |
|---|---|---|---|---|---|
| A · Aninha, a abelha (Praça das Vogais) | Alecrim Dourado | Cantiga de roda tradicional, de autor desconhecido. Domínio público (art. 45, II). Status: nao_conferida, porque as fontes de folclore não abriram. | nenhum na cantiga. No banco do A, 'aranha' pode assustar algumas crianças; fica a critério da pedagogia. | Pombinha Branca (tema suave) | alta |
| E · Edu, o elefante (Praça das Vogais) | Um Elefante Se Balançava (cantiga de contar) | Tradicional, de autor desconhecido, com versões em espanhol e português. Domínio público provável. Status: nao_conferida. | Leve: a cantiga fala em teia de aranha. A letra nova não fala. Pronúncia: 'escada', 'escova' e 'estrela' começam com som de 'is' em muitos sotaques; precisa de revisão da fonoaudióloga. | O Pião Entrou na Roda ou Marcha Soldado (ver a nota do D) | media |
| I · Iara, a iguana (Praça das Vogais) | Fui no Itororó | Cantiga de roda tradicional, de autor desconhecido. Domínio público. Status: nao_conferida. | Leve: o original termina com 'ficarás sozinha', uma ideia de exclusão. A letra nova não usa isso. | Capelinha de Melão | alta |
| O · Olívia, a ovelha (Praça das Vogais) | Pombinha Branca | Cantiga de roda tradicional, de autor desconhecido. Domínio público. Status: nao_conferida. | nenhum (o original fala de namoro, mas sem perigo) | Sapo Cururu | alta |
| U · Uli, o urso (Praça das Vogais) | Sapo Cururu | Cantiga tradicional, de autor desconhecido, também cantada como canção de ninar. Domínio público. Status: nao_conferida. | nenhum (o original fala de frio e de casamento do sapo). Pronúncia: 'umbigo' tem U nasal; precisa de revisão da fonoaudióloga. | O Pastorzinho (tradicional português) | alta |
| M · Miro, o macaco (Bosque Cantante) | Meu Limão, Meu Limoeiro | Cantiga de roda tradicional, de autor desconhecido. Domínio público. Status: nao_conferida. | nenhum | Ciranda Cirandinha | alta |
| P · Pepeu, o pato (Bosque Cantante) | Pirulito Que Bate Bate | Cantiga tradicional, de autor desconhecido. Domínio público. Status: nao_conferida. | nenhum ('bate' quer dizer bater o doce, não é violência) | A Galinha do Vizinho | alta |
| L · Léo, o leão (Bosque Cantante) | Se Essa Rua Fosse Minha | Cantiga tradicional, de autor desconhecido. Domínio público. Status: nao_conferida. | Leve: o original fala em 'solidão' e em 'roubou meu coração', um tom melancólico. A letra nova não usa isso. | Peixe Vivo | alta |
| T · Tito, o tatu (Bosque Cantante) | Teresinha de Jesus | Cantiga de roda tradicional, de origem portuguesa e autor desconhecido. Domínio público. Status: nao_conferida. | Leve: no original, Teresinha 'de uma queda foi ao chão', e depois três cavalheiros a ajudam. A letra nova não fala em queda. A palavra 'tesoura' (do banco) é objeto cortante; pode ficar de fora. | Capelinha de Melão | alta |
| B · Bia, a baleia (Rio das Bolhas) | Peixe Vivo | Cantiga tradicional mineira, de autor desconhecido. Domínio público. Status: nao_conferida. | Leve: o original fala de saudade ('como poderei viver sem a tua companhia'). A letra nova não usa isso. | Sapo Cururu (beira do rio) | alta |
| D · Dino, o dinossauro (Rio das Bolhas) | Marcha Soldado | Cantiga tradicional, de autor desconhecido. Domínio público. Status: nao_conferida. | Sim, leve: o original fala em 'vai preso pro quartel' e 'o quartel pegou fogo'. A letra nova não usa nada disso, mas adultos podem lembrar do texto antigo. 'Dragão' (do banco) pode assustar algumas crianças. | Mariana Conta Um (cantiga de contar, combina com 'dado'), sem nada de prisão ou fogo | media |
| F · Fifi, a foca (Rio das Bolhas) | Cai, Cai, Balão | Cantiga junina tradicional, de autor desconhecido. Domínio público. Status: nao_conferida. | Leve: o original fala de balão, e soltar balão é perigoso e proibido (a lei ambiental não foi conferida). A letra nova não fala em balão. Do banco, 'faca' e 'fogo' ficam de fora: cortar e fogo não combinam com o tom. | Ciranda Cirandinha | alta |
| V · Valu, a vaca (Rio das Bolhas) | Capelinha de Melão | Cantiga junina tradicional, de autor desconhecido. Domínio público. Status: nao_conferida. | nenhum (o original cita São João, uma referência religiosa leve da festa junina) | Fui no Itororó | alta |
| N · Nino, o narval (Montanha do Eco) | Marinheiro Só (samba de roda) | Tradicional baiana, de autor desconhecido. A melodia é de domínio público, mas os arranjos gravados (anos 1960 e 70) são protegidos. Status: nao_conferida. | Leve: o original diz 'eu não tenho amor'. A letra nova não usa isso. | Peixe Vivo | media |
| S · Sami, o sapo (Montanha do Eco) | O Sapo Não Lava o Pé | Cantiga tradicional, de autor desconhecido. Domínio público. Status: nao_conferida. | nenhum (o original fala de chulé, é engraçado) | Sapo Cururu | alta |
| R · Rita, a raposa (Montanha do Eco) | O Pião Entrou na Roda (Roda, Pião) | Cantiga de roda tradicional, de autor desconhecido. Domínio público. Status: nao_conferida. | nenhum | Ciranda Cirandinha | alta |
| C · Cacá, o coelho (Montanha do Eco) | Caranguejo Não É Peixe | Cantiga de roda tradicional, de autor desconhecido. Domínio público. Status: nao_conferida. | nenhum | A Galinha do Vizinho | alta |
| G · Gugu, o gato (Praia do Vento) | A Galinha do Vizinho | Cantiga de contar tradicional, de autor desconhecido. Domínio público. Status: nao_conferida. | nenhum. IMPORTANTE: para o gato, NÃO usar 'Atirei o Pau no Gato', que tem violência contra animal. | Pirulito Que Bate Bate | alta |
| J · Juca, o jacaré (Praia do Vento) | Pezinho (cantiga gaúcha de roda) | Tradicional, de origem açoriana e gaúcha, de autor desconhecido. Domínio público. Status: nao_conferida. | nenhum | Sapo Cururu (beira do rio) | media |
| Z · Zazá, a zebra (Praia do Vento) | Ciranda Cirandinha | Cantiga de roda tradicional, de autor desconhecido. Domínio público. Status: nao_conferida. | Leve: o original fala de anel de vidro que se quebrou e de amor que acabou. A letra nova não usa isso. | Escravos de Jó tem 'zigue-zigue-zá', mas NÃO é recomendada (ver riscos). Outra alternativa: O Pião Entrou na Roda. | alta |
| X · Xuxu, o xexéu (Praia do Vento) | Passa, Passa, Gavião | Cantiga de roda tradicional, de autor desconhecido. Domínio público provável. Status: nao_conferida. | nenhum. Pronúncia: o X tem vários sons; aqui só o som 'xxxx' que o jogo ensina. | Borboletinha (só a parte tradicional; ver riscos sobre os créditos) | media |
| H · Hugo, o hipopótamo (Lago dos Visitantes) | O Meu Chapéu Tem Três Pontas | Cantiga tradicional europeia, cantada no Brasil, de autor desconhecido. Domínio público. Status: nao_conferida. | nenhum | Capelinha de Melão | media |
| Q · Quico, o quati (Lago dos Visitantes; nome ainda pode mudar) | A Barata Diz Que Tem | Cantiga tradicional, de autor desconhecido. Domínio público. Status: nao_conferida. | Leve: a barata pode dar nojo, e o original fala em 'mentira'. A letra nova não usa nada disso. | Fui no Itororó | media |
| K · Kiko, o kiwi (Lago dos Visitantes; jingle curto) | Seu Lobato Tinha um Sítio (melodia de 'Old MacDonald', tradicional) | Melodia tradicional anglo-americana, de autor desconhecido, com publicação antiga. Domínio público. A letra em português também circula sem autor certo, mas não usamos essa letra. Status: nao_conferida. | nenhum | Pirulito Que Bate Bate (curta e brasileira) | alta |
| W · Wil, o wombat (Lago dos Visitantes; jingle curto) | Frère Jacques ('Sino do Convento'), tradicional francesa | Melodia tradicional francesa do século XVIII, de autor desconhecido. Domínio público. Status: nao_conferida. | nenhum | Sapo Cururu (lento) | alta |
| Y · Yuki, a yak (Lago dos Visitantes; jingle curto) | Brilha, Brilha, Estrelinha (melodia de 'Ah! vous dirai-je, maman', tradicional francesa) | Melodia tradicional francesa do século XVIII. Domínio público. As versões em português circulam sem autor certo, mas não as usamos. Status: nao_conferida. | nenhum. Atenção ao artigo: o jogo diz 'a yak'; a sugestão 'o iaque/yak' ainda não foi decidida. A letra muda só o artigo. | Se Essa Rua Fosse Minha (valsa lenta) | alta |

### Rascunhos de letra (para revisão humana)

#### A · Aninha, a abelha (Praça das Vogais)

```
[Verso 1]
Aninha, Aninha abelha,
eu sou a letra A!
Oi! Eu sou a Aninha,
vem comigo cantar!

[Refrão]
A! Aaaa, de abelha!
A, A, A, vem cantar!
Ai e au, ai e au,
A de abelha, A!

[Verso 2]
A-be-lha, a-ra-nha,
a-vi-ão e a-nel,
tudo isso começa com A,
A da Aninha, A!

[Refrão]

[Final]
Eu sou a Aninha, a abelha!
Eu sou a letra A!

[Refrão]
```

#### E · Edu, o elefante (Praça das Vogais)

```
[Verso 1]
Oi! Eu sou o Edu,
o Edu elefante!
Eu sou a letra E,
é, é, é, elefante!

[Refrão]
É! Ééé, de elefante!
Ei e eu, ei e eu,
o E faz é, é, é,
E de elefante, é!

[Verso 2]
E-le-fan-te, es-ca-da,
es-co-va, es-tre-la,
tudo isso começa com E,
E do Edu, é!

[Refrão]

[Final]
Eu sou o Edu, o elefante!
Eu sou a letra E!

[Refrão]
```

#### I · Iara, a iguana (Praça das Vogais)

```
[Verso 1]
Oi! Eu sou a Iara,
a Iara iguana!
Eu sou a letra I,
I de iguana!

[Refrão]
I! Iiii, de iguana!
Ia e io, ia e io,
I, I, I, de iguana,
vem cantar o I!

[Verso 2]
I-gua-na, i-lha, i-o-iô,
i-glu e í-mã também,
tudo isso começa com I,
I da Iara, I!

[Refrão]

[Final]
Eu sou a Iara, a iguana!
Eu sou a letra I!

[Refrão]
```

#### O · Olívia, a ovelha (Praça das Vogais)

```
[Verso 1]
Olívia ovelha,
quem é você?
Oi! Eu sou a Olívia,
eu sou a letra O!

[Refrão]
Ô! Ôôô, de ovelha!
Oi e ou, oi e ou,
Ô, Ô, Ô, de ovelha,
vem cantar o O!

[Verso 2]
O-ve-lha, o-vo, o-lho,
ô-ni-bus também,
tudo isso começa com O,
O da Olívia, Ô!

[Refrão]

[Final]
Eu sou a Olívia, a ovelha!
Eu sou a letra O!

[Refrão]
```

#### U · Uli, o urso (Praça das Vogais)

```
[Verso 1]
Uli, Uli urso,
eu sou a letra U!
Oi! Eu sou o Uli,
U, U, U, de urso!

[Refrão]
U! Uuuu, de urso!
Ui e ua, ui e ua,
U, U, U, de urso,
vem cantar o U!

[Verso 2]
Ur-so, u-va, u-nha,
um-bi-go também,
tudo isso começa com U,
U do Uli, U!

[Refrão]

[Final]
Eu sou o Uli, o urso!
Eu sou a letra U!

[Refrão]
```

#### M · Miro, o macaco (Bosque Cantante)

```
[Verso 1]
Oi! Eu sou o Miro,
o Miro macaco!
Eu sou a letra M,
M de macaco!

[Refrão]
O M faz mmmm, de macaco!
Ma, me, mi, mo, mu!
Uma vez faz ma, me, mi,
outra vez faz mo e mu!

[Verso 2]
Ma-ca-co, ma-la, ma-pa,
me-sa, mo-to, me-ni-na,
mi-nho-ca também,
tudo isso começa com M,
M do Miro, M!

[Refrão]

[Final]
Eu sou o Miro, o macaco!
Eu sou a letra M!

[Refrão]
```

#### P · Pepeu, o pato (Bosque Cantante)

```
[Verso 1]
Oi! Eu sou o Pepeu, o pato!
Eu sou a letra P!
Pepeu, Pepeu, o pato,
vem cantar o P!

[Refrão]
O P faz pa, pe, pi, po, pu!
Pa, pe, pi, po, pu!
O P faz pa, pe, pi, po, pu,
de pato, o P!

[Verso 2]
Pi-pa, pi-po-ca, pe-te-ca,
pa-ne-la, pe-na e pão,
tudo isso começa com P,
P de pato, P!

[Refrão]

[Final]
Eu sou o Pepeu, o pato!
Eu sou a letra P!

[Refrão]
```

#### L · Léo, o leão (Bosque Cantante)

```
[Verso 1]
Oi! Eu sou o Léo,
eu sou o Léo leão!
Eu sou a letra L,
L de leão!

[Refrão]
O L faz llll, de leão!
La, le, li, lo, lu!
O L faz la, le, li, lo, lu,
L de leão!

[Verso 2]
Lu-a, lu-a, li-vro, li-vro,
lá-pis e la-ta também,
tudo isso começa com L,
L do Léo, L!

[Refrão]

[Final]
Eu sou o Léo, o leão!
Eu sou a letra L!

[Refrão]
```

#### T · Tito, o tatu (Bosque Cantante)

```
[Verso 1]
Oi! Eu sou o Tito,
o Tito tatu!
Eu sou a letra T,
T de tatu!

[Refrão]
O T faz ta, te, ti, to, tu!
Ta, te, ti, to, tu!
O T faz ta, te, ti, to, tu,
de tatu!

[Verso 2]
Ta-tu, to-ma-te, ta-pe-te,
te-sou-ra e o trem,
começa com T, com T,
T do Tito, T!

[Refrão]

[Final]
Eu sou o Tito, o tatu!
Eu sou a letra T!

[Refrão]

(Nota: nesta letra não entram 'tudo' nem 'também', que começam com T e não estão no banco.)
```

#### B · Bia, a baleia (Rio das Bolhas)

```
[Verso 1]
Oi! Eu sou a Bia, a baleia,
eu sou a letra B!
Bia, Bia, a baleia,
vem cantar o B!

[Refrão]
O B faz ba, be, bi, bo, bu!
Ba, be, bi, bo, bu!
O B faz ba, be, bi, bo, bu,
de baleia!

[Verso 2]
Bo-la, bo-lo, bo-ne-ca,
ba-na-na e bo-ta também,
bi-ci-cle-ta, tudo com B,
B de Bia, de baleia, B!

[Refrão]

[Final]
Eu sou a Bia, a baleia!
Eu sou a letra B!

[Refrão]
```

#### D · Dino, o dinossauro (Rio das Bolhas)

```
[Verso 1]
Oi! Eu sou o Dino,
o Dino dinossauro!
Eu sou a letra D,
D de dinossauro!

[Refrão]
O D faz da, de, di, do, du!
Da, de, di, do, du!
O D faz da, de, di, do, du,
de dinossauro!

[Verso 2]
Da-do, de-do, dra-gão,
di-nos-sau-ro também,
tudo isso começa com D,
D do Dino, D!

[Refrão]

[Final]
Eu sou o Dino, o dinossauro!
Eu sou a letra D!

[Refrão]
```

#### F · Fifi, a foca (Rio das Bolhas)

```
[Verso 1]
Fifi, Fifi, a foca,
eu sou a letra F!
Oi! Eu sou a Fifi, a foca!
Eu sou a letra F!

[Refrão]
O F faz ffff, de foca!
Fa, fe, fi, fo, fu!
O F faz fa, fe, fi, fo, fu,
de foca!

[Verso 2]
Fo-lha, fa-da, flor,
fo-ca na pe-dra, ffff!
tudo isso começa com F,
F da Fifi, F!

[Refrão]

[Final]
Eu sou a Fifi, a foca!
Eu sou a letra F!

[Refrão]
```

#### V · Valu, a vaca (Rio das Bolhas)

```
[Verso 1]
Oi! Eu sou a Valu, a vaca!
Eu sou a letra V!
Valu, Valu, a vaca,
canta o V comigo!

[Refrão]
O V faz vvvv, de vaca!
Va, ve, vi, vo, vu!
O V faz va, ve, vi, vo, vu,
de vaca!

[Verso 2]
É de va-ca, é de ve-la,
é de va-so e vi-o-lão,
tudo isso começa com V,
V da Valu, V!

[Refrão]

[Final]
Eu sou a Valu, a vaca!
Eu sou a letra V!

[Refrão]

(Nota: nesta letra não entram 'vem', 'voa' nem 'vamos', que começam com V e não estão no banco.)
```

#### N · Nino, o narval (Montanha do Eco)

```
[Verso 1]
Oi! Eu sou o Nino, Nino narval!
Eu sou a letra N, Nino narval!

[Refrão]
O N faz nnnn, de narval!
Na, ne, ni, no, nu!
O N faz na, ne, ni, no, nu,
de narval!

[Verso 2]
Na-vi-o e ni-nho, Nino narval!
Nu-vem e na-riz, Nino narval!
tudo isso começa com N,
N do Nino, N!

[Refrão]

[Final]
Eu sou o Nino, o narval!
Eu sou a letra N!

[Refrão]
```

#### S · Sami, o sapo (Montanha do Eco)

```
[Verso 1]
Oi! Eu sou o Sami, o sapo!
Eu sou a letra S!
Sami, Sami, o sapo,
canta o S com a gente!

[Refrão]
O S faz ssss, de sapo!
Sa, se, si, so, su!
O S faz sa, se, si, so, su,
de sapo!

[Verso 2]
Sa-po, sa-pa-to, sa-i-a,
su-co, sol e sor-ve-te,
tudo isso começa com S,
S do Sami, S!

[Refrão]

[Final]
Eu sou o Sami, o sapo!
Eu sou a letra S!

[Refrão]
```

#### R · Rita, a raposa (Montanha do Eco)

```
[Verso 1]
Oi! Eu sou a Rita, a raposa!
Eu sou a letra R!
Rita, Rita raposa,
dança na roda, ó Rita!

[Refrão]
O R faz ra, re, ri, ro, ru!
Ra, re, ri, ro, ru!
O R faz ra, re, ri, ro, ru,
de raposa!

[Verso 2]
Ro-da, ro-da, ro-sa, ra-to,
ra-po-sa e o rei,
tudo isso começa com R,
R da Rita, R!

[Refrão]

[Final]
Eu sou a Rita, a raposa!
Eu sou a letra R!

[Refrão]

(Nota: a letra nova evita copiar 'entrou na roda', que é trecho do original.)
```

#### C · Cacá, o coelho (Montanha do Eco)

```
[Verso 1]
Oi! Eu sou o Cacá, o coelho!
Eu sou a letra C!
Cacá, Cacá, coelho,
pula, pula, ó Cacá!

[Refrão]
O C faz ca, co, cu!
Ca, co, cu! Ca, co, cu!
O C faz ca, co, cu,
de coelho!

[Verso 2]
Ca-sa, ca-ma, ca-ne-ca,
ca-va-lo e ca-me-lo,
co-ru-ja e cu-bo,
é tudo do C!

[Refrão]

[Final]
Eu sou o Cacá, o coelho!
Eu sou a letra C!

[Refrão]

(Nota: o jogo ensina só ca, co e cu. Nesta letra não entram 'com', 'canta' nem 'começa'.)
```

#### G · Gugu, o gato (Praia do Vento)

```
[Verso 1]
Oi! Eu sou o Gugu, o gato!
Eu sou a letra G!
Gugu, Gugu, o gato,
mia e canta o G!

[Refrão]
O G faz ga, go, gu!
Ga, go, gu! Ga, go, gu!
O G faz ga, go, gu,
de gato!

[Verso 2]
Ga-to, ga-li-nha, go-ta, gor-ro,
um, dois, três, quatro!
tudo isso começa com G,
G do Gugu, G!

[Refrão]

[Final]
Eu sou o Gugu, o gato!
Eu sou a letra G!

[Refrão]
```

#### J · Juca, o jacaré (Praia do Vento)

```
[Verso 1]
Oi! Eu sou o Juca, o jacaré!
Eu sou a letra J!
Juca, Juca jacaré,
mexe aqui, mexe ali o pé!

[Refrão]
O J faz jjjj, de jacaré!
Ja, je, ji, jo, ju!
O J faz ja, je, ji, jo, ju,
de jacaré!

[Verso 2]
Ja-ne-la, jar-ra, ji-pe,
jo-a-ni-nha e ja-ca-ré,
tudo isso começa com J,
J do Juca, J!

[Refrão]

[Final]
Eu sou o Juca, o jacaré!
Eu sou a letra J!

[Refrão]
```

#### Z · Zazá, a zebra (Praia do Vento)

```
[Verso 1]
Oi! Eu sou a Zazá, a zebra!
Eu sou a letra Z!
Zazá, Zazá, a zebra,
gira, gira na roda!

[Refrão]
O Z faz zzzz, de zebra!
Za, ze, zi, zo, zu!
O Z faz za, ze, zi, zo, zu,
de zebra!

[Verso 2]
Ze-bra, ze-bra, zí-per, zí-per,
zzzz faz o zí-per, zzzz!
tudo isso começa com Z,
Z da Zazá, Z!

[Refrão]

[Final]
Eu sou a Zazá, a zebra!
Eu sou a letra Z!

[Refrão]
```

#### X · Xuxu, o xexéu (Praia do Vento)

```
[Verso 1]
Oi! Eu sou o Xuxu, o xexéu!
Eu sou a letra X!
Voa, voa, Xuxu,
canta o X comigo!

[Refrão]
O X faz xxxx, de xexéu!
Xa, xe, xi, xo, xu!
O X faz xa, xe, xi, xo, xu,
de xexéu!

[Verso 2]
Xe-xéu, xí-ca-ra, xam-pu,
xxxx, xxxx, faz o X!
tudo isso começa com X,
X do Xuxu, X!

[Refrão]

[Final]
Eu sou o Xuxu, o xexéu!
Eu sou a letra X!

[Refrão]
```

#### H · Hugo, o hipopótamo (Lago dos Visitantes)

```
[Verso 1]
Oi! Eu sou o Hugo, o hipopótamo!
Eu sou a letra H!
O H é mudinho,
não faz som nenhum!

[Refrão]
O H é mudinho! {short instrumental pause}
Ha, he, hi, ho, hu:
a, e, i, o, u!
O H não faz som!

[Verso 2]
Hi-po-pó-ta-mo,
he-li-cóp-te-ro,
tudo isso começa com H,
H do Hugo! {short instrumental pause}

[Refrão]

[Brincadeira do silêncio]
Na repetição, a voz para no H e a criança faz o sinal (a pausa é instrumental).

[Final]
Eu sou o Hugo, o hipopótamo!
Eu sou a letra H!

[Refrão]
```

#### Q · Quico, o quati (Lago dos Visitantes; nome ainda pode mudar)

```
[Verso 1]
Oi! Eu sou o Quico, o quati!
Eu sou a letra Q!
O Q anda sempre com o U,
Q e U, Q e U!

[Refrão]
O Q faz qua, que, qui!
Qua, que, qui! Qua, que, qui!
O Q com o U faz qua, que, qui,
de quati!

[Verso 2]
Qua-ti, quei-jo, qua-dro,
qua, que, qui, que bom!
tudo isso começa com Q,
Q do Quico, Q!

[Refrão]

[Final]
Eu sou o Quico, o quati!
Eu sou a letra Q!

[Refrão]

(Se o nome do quati mudar, trocar só 'Quico' em 4 lugares. O nome novo precisa começar com 'qui', 'que' ou 'qua'.)
```

#### K · Kiko, o kiwi (Lago dos Visitantes; jingle curto)

```
[Jingle, 20 a 30 s]
Oi! Eu sou o Kiko, o kiwi!
Eu sou a letra K!
O K veio de longe,
faz cá, cá, cá!
Ki-wi, ka-ra-tê,
cá, cá, cá, de kiwi!
Eu sou o Kiko, o kiwi!
Eu sou a letra K!
```

#### W · Wil, o wombat (Lago dos Visitantes; jingle curto)

```
[Jingle, 20 a 30 s]
Oi! Eu sou o Wil,
o Wil wombat!
Eu sou a letra W,
eu sou a letra W!
O W veio de longe,
faz u, faz u!
U, u, u, de wombat,
u, u, u, de wombat!
```

#### Y · Yuki, a yak (Lago dos Visitantes; jingle curto)

```
[Jingle, 20 a 30 s]
Oi! Eu sou a Yuki, a yak!
Eu sou a letra Y!
O Y veio de longe,
faz i, faz i, de yak!
I, i, i, de yak,
Yuki, a yak, faz i!
```

### Modelo de letra

Modelo (60 a 75 s; K, W e Y com jingle de 20 a 30 s):
[Verso 1] Apresentação, com a frase do jogo: "Oi! Eu sou {artigo} {Nome}, {artigo} {bicho}! / Eu sou a letra X!" e um verso de convite.
[Refrão] O som da fase, igual ao do jogo:
- consoantes: "O X faz xa, xe, xi, xo, xu!";
- consoantes de som contínuo (M, L, F, V, N, S, J, Z, X): "O X faz xxxx, de {bicho}!" e depois a família;
- vogais: "A! Aaaa, de abelha!" e a família (ai, au);
- casos especiais: C e G só com ca/co/cu e ga/go/gu; Q com qua/que/qui e "o Q anda sempre com o U"; H "mudinho" com pausa; K "cá", W "u", Y "i".
[Verso 2] Palavras do banco da letra, separadas em sílabas ("bo-la, bo-lo"), terminando em "tudo isso começa com X, X do {Nome}, X!".
[Refrão] [Final] (repete a apresentação) [Refrão]. O refrão aparece 3 vezes, sempre igual.

Regras:
1. Toda palavra que começa com a letra-alvo vem do banco (letras.json) ou é o nome do bicho. As palavras de ligação não começam com a letra-alvo. Exemplos: no T, sem "tudo" nem "também"; no V, sem "vem"; no C, sem "com" nem "canta". As frases fixas do jogo ("Eu sou", "faz") ficam.
2. Uma sílaba por nota e sílaba forte no tempo forte.
3. A letra é escrita na métrica da cantiga base, com o mesmo número de sílabas por verso (quase sempre 7) e a mesma forma de estrofe e refrão. Assim serve tanto para o ElevenLabs quanto para cantar a melodia de verdade.
4. Nenhum verso ou trecho marcante da letra antiga é copiado. Também não entram os versos acrescentados em versões modernas.
5. Ficam de fora palavras do banco que assustam ou machucam (faca, fogo e, a critério da pedagogia, tesoura, aranha e dragão).
6. Rima e aliteração simples (BNCC EI03EF02).
7. A letra é escrita por uma pessoa, com contrato de cessão. No ElevenLabs não vai o título nem a letra da cantiga, só o estilo em inglês.

Prompt base (em inglês, sem título): "[gênero: Brazilian children's circle-song style], [compasso e BPM], [tom], simple stepwise melody within one octave, one syllable per note, chorus repeated identically three times, [instrumentos acústicos], one warm clear vocal in Brazilian Portuguese, no drums, no sudden sounds, soft ending."

### Piloto da Bia

Como refazer "Bia, a baleia" na linha das cantigas:

1. Cantiga base: Peixe Vivo. É de água, lenta e carinhosa, em versos de 7 sílabas. Alternativa: Sapo Cururu.
2. Letra: a do item B acima. Ela mantém o modelo do piloto ("Eu sou a letra B!", "O B faz ba, be, bi, bo, bu", só palavras do banco) e troca "B, B, B, de baleia" por "Bia, Bia, a baleia". A revisão já tinha apontado esse verso, que repete o nome da letra em série. Uma pessoa assina a letra e cede os direitos à Delumo.
3. Antes de gerar, uma pessoa canta a letra sobre a melodia tradicional, para checar se cada verso cabe na métrica (uma sílaba por nota, sílaba forte no tempo forte: "ba-LEI-a"). Se couber, a letra serve tanto para o ElevenLabs quanto para uma futura gravação humana.
4. Geração (rota A, pelo conector): nó Music, eleven_music_v2_5, lyrics_type custom, cerca de 70 s. Prompt em inglês sem título de música, por exemplo: "Gentle Brazilian children's circle-song style, 2/4, 84 BPM, D major, simple stepwise melody within one octave, one syllable per note, stressed syllables on the downbeat, chorus repeated identically three times; nylon guitar, ukulele, soft shaker, glockenspiel; one warm female vocal in Brazilian Portuguese, very clear diction; no drums, no sudden sounds, soft ending." Se a Delumo quiser a voz da própria Bia, ligue uma voz desenhada na porta voice. Versão calma: mesma letra, cerca de 70 BPM, só violão e voz, sem chocalho e sem final forte.
5. Teste opcional de melodia (rota B, site ou API, plano pago): alguém da Delumo grava 20 a 30 s da melodia de Peixe Vivo no violão ou cantarolando. Essa gravação, e não um disco, entra como Audio Reference ou condicionamento com força xhigh. Compare de ouvido com a rota A. Esperado, pela documentação: o clima fica parecido, mas as notas não são as mesmas.
6. Refrão idêntico (pela API, se houver acesso): gere com store_for_inpainting, escolha o melhor refrão e monte um plano que repita esse mesmo trecho 3 vezes. Os trechos com duração fixa também facilitam o karaokê.
7. Conferência: transcrição do ElevenLabs com o tempo de cada palavra (palavra trocada ou engolida) e depois ficha da fonoaudióloga (ba-LEI-a, "ão", vogais abertas e fechadas). Faça um teste A/B de ouvido com o piloto atual (Docs/Pilotos/musica_B_bia_baleia.mp3).
8. Bloqueios antes de gerar: o plano pago precisa estar ativo, e o pedido de aprovação ao ElevenLabs para produto infantil precisa ter resposta. Em Docs/Pedido_aprovacao_ElevenLabs.md ele ainda está como "rascunho, ainda não enviado". O CLAUDE.md proíbe gerar conteúdo novo sem essa aprovação. Custo de referência: cerca de 1.125 créditos por 75 s, medido no piloto, vezes 3 ou 4 tentativas, mais a versão calma e o teste B.
9. Crédito no jogo: "Letra de [autor]. Música gerada no estilo de cantiga de roda". Se usar a melodia tradicional gravada por pessoa: "Letra de [autor], sobre melodia tradicional (Peixe Vivo)".

### Riscos

- O ElevenLabs não reproduz a melodia da cantiga. O Audio Reference copia o clima 'sem copiar as notas' (documentação conferida). Resultado: músicas novas 'no estilo de cantiga'. A criança pode não reconhecer a melodia. Para ter a melodia certa, só com músico ou cantora humana (custo à parte).
- Termos do Eleven Music, item 2.1 (conferido): é proibido pôr título de música ou trecho marcante de letra no prompt ou no Input. Nunca escrever o nome da cantiga no prompt e nunca subir gravação comercial como referência.
- Arranjos e gravações têm direito próprio (arts. 7º XI, 14, 89 a 96, conferidos). Não copiar Galinha Pintadinha, Palavra Cantada, discos, nem o 'Guia Prático' de Villa-Lobos (protegido até 31/12/2029, data de morte nao_conferida). Usar a versão mais antiga e simples da cantiga.
- Créditos que parecem de autor em cantigas 'populares': no Deezer, 'Borboletinha' (Galinha Pintadinha) aparece só com o compositor Marcos Luporini, sem 'domínio público' (via busca, nao_conferida). A autoria de 'Meu Pintinho Amarelinho' não foi encontrada. 'Mulher Rendeira' tem a versão conhecida organizada por Zé do Norte (1953). Evitar as três, ou checar no ECAD e com advogado antes.
- Cantigas descartadas por violência, medo ou tema sensível: Atirei o Pau no Gato (violência contra animal; NÃO usar no G), Samba Lelê (cabeça quebrada, palmadas), O Cravo Brigou com a Rosa (ferido, despedaçada), A Canoa Virou (afogamento e culpa), Pai Francisco (prisão), Boi da Cara Preta, Nana Neném e Tutu Marambá (medo de monstro), Escravos de Jó (escravidão no título). A melodia lembra a letra antiga aos adultos, mesmo com a letra nova.
- Escolhas com ressalva leve: Marcha Soldado (prisão e fogo no original; alternativa: Mariana Conta Um), Teresinha de Jesus (queda), Cai Cai Balão (balão), Ciranda (anel quebrado), A Barata Diz Que Tem (nojo). O profissional de TEA decide.
- Ressalva dos conhecimentos tradicionais (art. 45, II): não usar cantos ligados a povos indígenas, terreiros ou comunidades específicas sem consulta. As escolhas aqui são cantigas de roda gerais.
- Gerar está bloqueado: o pedido de aprovação ao ElevenLabs para produto infantil está como 'rascunho, ainda não enviado' (Docs/Pedido_aprovacao_ElevenLabs.md), e o CLAUDE.md proíbe gerar conteúdo novo sem ele. O plano pago também é obrigatório para uso comercial.
- Recursos não testados neste projeto: Audio Reference e Finetunes só existem no site; plano de composição, inpainting e condicionamento só pela API; a porta 'audio' do nó Music no conector não está documentada. Testar no piloto do B antes de prometer refrão idêntico ou karaokê com tempo exato.
- Pronúncia a revisar com a fonoaudióloga: escada, escova e estrela (E inicial soa 'is' em muitos sotaques), umbigo (U nasal), X com vários sons (aqui só 'xxxx'), H mudo, kiwi ('kiui'), yak ('iák') e o artigo 'a yak' contra 'o iaque' ainda em aberto.
- Nomes ainda em aberto: o nome do quati (Quico) pode mudar. A letra do Q foi feita para trocar só o nome, que precisa começar com qui, que ou qua.
- Fontes de folclore (todamateria, cartilha da UFAM, IMSLP) e o site do Planalto não abriram nesta sessão. A autoria 'desconhecida' de cada cantiga está marcada como nao_conferida e precisa de confirmação humana antes de ir para o site.
- Libras das músicas: 'ba, be, bi, bo, bu' cantado não tem tradução direta. A versão em Libras precisa de roteiro próprio (sinal do bicho, palavra escrita, datilologia). O H (pausa com sinal) e o C e o X (gestos) já foram pensados para isso.

### Checagem do verificador

Verifiquei o ElevenLabs e as 26 cantigas. A afirmação sobre o eleven_music_v2_5 está correta (conferida no guia, no esquema, nas boas práticas e nos Termos). O modelo não segue a melodia dada. Só a nota sobre a voz ser ignorada com a porta audio ligada não aparece no esquema que eu li.

Achei 3 problemas reais de direitos:
1. Capelinha de Melão (V): a lista do ECAD, vista pela busca, credita Braguinha e Alberto Ribeiro.
2. Pezinho (J): veio da pesquisa de Paixão Côrtes e Barbosa Lessa, que pode estar registrada.
3. Meu Limão, Meu Limoeiro (M): tem arranjo de José Carlos Burle (1937), segundo a Wikipedia. A letra nova também copia o 'uma vez... outra vez' do original.

Fiz duas ressalvas:
- Cai, Cai, Balão (F): o título se confunde com a marcha de Assis Valente (1933), protegida até 2029. A melodia de roda é outra, mas uma pessoa precisa confirmar.
- Q: a letra usa 'que bom', que fere a regra do banco de palavras.

As outras cantigas ficam ok. Nenhum autor foi encontrado, mas todas estão nao_conferida, porque só tive resultados de busca. O site do ECAD não abriu (host não liberado). Antes de publicar, uma pessoa deve consultar cada título no ECAD. Arquivos que usei: /home/user/JogoDasSilabas/Assets/_Project/Resources/Data/letras.json e as páginas do ElevenLabs salvas em /tmp/claude-0/-home-user/a24e889a-b958-539d-a1fb-d6c652153194/scratchpad/el/. Não alterei nada no repositório e não gastei créditos.

- **M · Meu Limão, Meu Limoeiro**: Há indício de arranjo protegido. A Wikipedia em inglês (artigo 'Lemon Tree', via busca, nao_conferida) diz que a canção folclórica foi arranjada por José Carlos Burle em 1937 e popularizada por Wilson Simonal. Burle morreu em 1983 (data nao_conferida). Se a versão que todos conhecem for a de Burle, ela fica protegida até 2053. Também há um problema na letra nova: 'Uma vez faz ma, me, mi, / outra vez faz mo e mu' copia a forma do verso marcante do original ('uma vez... outra vez...'). Isso fere a regra 4 do próprio modelo de letra. Correção: Trocar a base do M por 'Mariana Conta Um', que começa com M e é de contar (autoria nao_conferida; confirmar). Se manter Meu Limão, conferir o registro no ECAD antes. Em qualquer caso, reescrever o refrão sem 'uma vez... outra vez'.
- **V · Capelinha de Melão**: Uma lista de músicas juninas do próprio ECAD, vista na busca, credita 'Capelinha de Melão' a Alberto Ribeiro e Braguinha (João de Barro). Um site de festa junina diz o mesmo. A página do ECAD não abriu: o host não está liberado nesta sessão. Braguinha morreu em 2006 (data nao_conferida). Se o registro valer, a obra fica protegida até cerca de 2076. Pode ser uma cantiga tradicional registrada como obra, mas o registro no ECAD já é risco de cobrança. A letra nova também copia a lista 'é de..., é de...' do original. Correção: Trocar a base do V. Sugestões a conferir: 'Bela Pastora' ou 'Carneirinho, Carneirão' (tradicionais, nao_conferida). Tirar 'Capelinha de Melão' também das alternativas do I e do H.
- **J · Pezinho**: O 'Pezinho' que se canta hoje vem da pesquisa de Paixão Côrtes e Barbosa Lessa. Uma biografia diz que Inezita Barroso gravou em 1962 'Tatu' e 'Pezinho', 'recolhidas' pelos dois (via busca, nao_conferida). Um estudo da UFRGS fala em 'organização e resgate' das danças. Isso sugere uma reconstrução registrada. Paixão Côrtes morreu em 2018 (nao_conferida). Se a obra estiver no nome deles, fica protegida até cerca de 2088. Não achei o registro no ECAD. Correção: Trocar a base do J por uma cantiga de gestos sem pesquisador com autoria. Exemplo: 'Carneirinho, Carneirão' (nao_conferida). Ou conferir no ECAD antes de manter.

## 3. Libras: fontes gratuitas

Hoje o jogo usa só o VLibras, gravado como vídeo e tocado offline (conferida, li o código e os dados do repositório).
- Ferramentas em Tools/libras:
  - lista_libras.py gera Docs/lista_libras.json com 225 itens: 120 palavras, 53 falas e 52 letras (apresentações e alfabeto manual).
  - gravar_libras.js abre no Chromium (Playwright) o player Unity WebGL do repositório vlibras-web-browsers (public/unity). Os sinais vêm de dicionario2.vlibras.gov.br. O avatar é o Guga, e cada glosa vira um vídeo webm.
  - montar_libras.py recorta e converte para MP4 quadrado de 360 px, H.264, sem áudio. Também gera as mãos das letras (Resources/Libras/Maos) e o avatar parado (avatar.png).
  - auditar_libras.py gera Docs/auditoria_libras.md.
- O que está no jogo:
  - Assets/StreamingAssets/Libras tem 225 MP4 (cerca de 20 MB).
  - O manifesto Assets/_Project/Resources/Data/libras.json traz avatar "guga", a origem "Suíte VLibras (UFPB / Governo Federal), LGPL-3.0" e os 225 clipes com id, texto, glosa e duração.
  - O Libras.cs toca os vídeos sem internet.
- As glosas são todas fixas. As 225 têm glosa, e 0 ficam sem. As palavras usam o sinal do dicionário ou PALAVRA&SENTIDO. As 53 falas foram reescritas à mão em glosas_manuais.json.
- O tradutor automático não é mais usado. Mas o gravar_libras.js, linha 112, ainda chama traduzir() se um item vier sem glosa. É uma porta aberta contra a regra.
- Limitações conhecidas (Docs/PROPOSTA_v2.md):
  - A gravação sai a cerca de 14 quadros por segundo, em câmera lenta, e depois é acelerada 2,5 vezes.
  - Ainda falta a revisão por uma pessoa surda (Fase 0).
  - A licença do VLibras para uso comercial não foi analisada.
- Cobertura no dicionário do VLibras (conferida, baixei https://dicionario2.vlibras.gov.br/bundles, com 24.220 entradas):
  - Palavras: 109 das 120 de palavras.json têm sinal. As 11 sem sinal são soletradas: iguana, narval, quati, wombat, xexéu, yak, ioiô, umbigo, jipe, karatê e joaninha.
  - Bichos: 20 dos 26 têm sinal. Não têm: iguana, narval, xexéu, quati, wombat e yak. O KIWI do dicionário é a fruta, por isso o pássaro é soletrado.
  - FLOR e BICHO existem.

| Opção | Tipo | Gratuito | Uso comercial | IA generativa | Melhor que o VLibras em |
|---|---|---|---|---|---|
| VLibras gravado com glosas fixas (o que o jogo faz hoje) (https://github.com/spbgovbr-vlibras/vlibras-web-browsers) | avatar 3D (Ícaro, Hosana, Guga), gravado como vídeo | Sim | O código é LGPL-3.0, conferido no LICENSE e no package.json ("LGPL-3.0-or-later"). A LGPL permite uso comercial do software. Mas nenhum repositório dá licença explícita para as animações dos sinais, que vêm do servidor dicionario2. A documentação diz só "© Direitos autorais 2026, Suíte VLibras". A personalização do avatar é exclusiva de instituições parceiras. Falta uma confirmação escrita para vender os vídeos gravados. | Não cria sinal por IA generativa. Toca animações prontas do dicionário, feitas pela equipe. O tradutor automático português para glosa existe, mas o jogo não o usa: as glosas são fixas. | É a base de comparação. |
| VLibras Widget ou plugin ao vivo no jogo (https://www.vlibras.gov.br/doc/widget/) | avatar 3D em tempo real | Sim | Código LGPL-3.0. Os termos de uso do serviço não foram lidos. | Faz tradução automática de português para Libras. Isso é proibido pela regra do projeto (PROPOSTA_v2, seção 2). | Em nada para o jogo |
| Dicionário da Libras do INES (https://www.gov.br/ines/pt-br/) | vídeo de pessoa sinalizante | Sim para consultar | Não encontrada. O site gov.br está bloqueado nesta sessão. O CC da revista do INES vale só para os artigos, não para os vídeos. | Não. São pessoas filmadas. | Sinalizante humano, referência nacional e mais natural |
| Signbank da Libras (UFSC) (https://signbank.libras.ufsc.br) | dicionário com vídeo de pessoa sinalizante | Sim para consultar | Catálogos dizem que é Creative Commons, sem dizer a versão. O padrão do repositório UFSC é CC BY-NC 3.0 BR, que proíbe uso comercial. O site não abriu nesta sessão. | Não | Sinalizantes surdos de referência e base linguística séria. É bom para validar glosas e sinais. |
| Corpus de Libras / Inventário Nacional de Libras (UFSC) (https://corpuslibras.ufsc.br/) | vídeo de pessoa sinalizante (conversas e entrevistas) | Sim, acesso aberto | Não confirmada. É de uso em pesquisa. | Não | Libras real e espontânea, boa como referência linguística |
| V-LIBRASIL (UFPE, CIn) (https://libras.cin.ufpe.br/pages/conditions-of-use,3) | vídeo de pessoa sinalizante (3 articuladores, 4.089 vídeos) | Sim para pesquisa e ensino | Não. Segundo a busca, o uso comercial e a redistribuição exigem permissão explícita. O site não abriu nesta sessão. | Não | Pessoas reais |
| Spread the Sign (https://spreadthesign.com/en.us/about/) | vídeo de pessoa sinalizante (várias línguas de sinais, inclui Libras) | Sim para uso pessoal | Não. Segundo a busca, o conteúdo é só para uso pessoal. Uso comercial ou download exige licença do centro. | Não | Pessoas reais |
| Hand Talk (avatar Hugo) (https://api-docs.handtalk.me/v1/en/introduction) | avatar 3D com tradutor automático | O app tem plano gratuito e assinatura. API e plugin são pagos (preço pelo tráfego). | Só com contrato comercial | Tradução automática por IA, proibida pela regra do projeto | Avatar mais expressivo (impressão, não conferida) |
| Rybená (https://docs.rybena.com.br/manual/api/traducao) | avatar com tradutor automático | Não. Planos pagos por assinatura. | Só com contrato | Tradução automática, proibida pela regra | Nada relevante para o jogo |
| Giulia () | Não encontrado | Não encontrado | Não encontrado | Não encontrado | Não avaliado |
| MINDS-Libras e LIBRAS-UFOP (datasets acadêmicos) (https://zenodo.org/record/2667329) | vídeo de pessoa (feito para reconhecimento de sinais) | Sim | Um espelho diz CC 4.0 para o MINDS, sem a versão. Para o LIBRAS-UFOP não achei licença. | Não | Nada para o jogo |
| Sinalizante surdo humano contratado (Fase 1 da PROPOSTA_v2) () | vídeo de pessoa sinalizante (chroma) | Não. Estimativa de R$ 35 a 90 mil, mais R$ 8 a 26 mil para as 26 músicas (PROPOSTA_v2). | Sim, com cessão de imagem e de direitos por escrito | Não | Compreensão de frases, expressão facial, sinais-nome, músicas e naturalidade para crianças surdas |

**Recomendação:** Manter o VLibras como fonte gratuita, do jeito que o jogo já faz. São glosas fixas revisadas, gravadas em vídeo e tocadas offline. Não achei opção gratuita melhor que permita uso comercial.
- As bases com pessoas reais (INES, Signbank UFSC, V-LIBRASIL, Spread the Sign) não têm licença clara para uso comercial. Ou a licença proíbe, ou não consegui confirmar.
- Hand Talk e Rybená são pagos, precisam de internet e traduzem automaticamente. Isso fere a regra do projeto.
- O VLibras é o único gratuito, oficial (.gov.br), com código LGPL-3.0, alta cobertura (109 das 120 palavras) e que funciona offline depois de gravado.

O que fazer para usar melhor o VLibras:
1. Fase 0: regravar na taxa de quadros nativa e fazer a revisão surda.
2. Pedir por escrito à equipe VLibras (cgpsp@economia.gov.br) permissão para usar os vídeos gravados num jogo vendido.
3. Usar o Signbank da UFSC e o dicionário do INES só para conferir os sinais, sem copiar vídeos.

Para as 26 músicas e os sinais-nome dos bichos (incluindo o Quati), o caminho certo continua sendo o sinalizante surdo humano (Fase 1). O VLibras fica como reserva.

Quati: não tem sinal no VLibras. Até existir um sinal-nome criado pela consultoria surda, fica soletrado Q-U-A-T-I. A flor na cabeça pode virar a base visual desse sinal-nome, mas quem decide é a consultoria surda.

Próximos passos:

- Enviar e-mail à equipe VLibras (cgpsp@economia.gov.br) pedindo autorização escrita para gravar e distribuir vídeos do avatar num jogo comercial e na edição gratuita. Perguntar também que crédito usar. Guardar a resposta em Docs/.
- Fechar a porta do tradutor automático em Tools/libras/gravar_libras.js (linha 112). Se um item vier sem glosa fixa, o script deve parar com erro, e não chamar traduzir(). Isso precisa de autorização para mexer no código.
- Fase 0: regravar os 225 vídeos na taxa de quadros nativa, em velocidade normal. Se possível, usar uma máquina com GPU, para não precisar da câmera lenta de 2,5 vezes.
- Contratar a revisão surda dos 225 vídeos e registrar quem revisou, a data e se aprovou, em Docs/auditoria_libras.md.
- Com a consultoria surda, criar sinais-nome para os 26 bichos. A prioridade são os que o VLibras não tem: quati, iguana, narval, xexéu, wombat e yak. O kiwi também, porque o sinal do VLibras é a fruta.
- Liberar na rede desta sessão signbank.libras.ufsc.br, corpuslibras.ufsc.br, libras.cin.ufpe.br, spreadthesign.com e www.gov.br. Depois ler as licenças de verdade, porque hoje elas não estão conferidas.
- Escrever ao INES e à UFSC (Signbank) perguntando se os vídeos podem ser usados num jogo comercial. Se não, usar as bases só como referência para conferir sinais.
- Músicas (26): orçar a tradução artística por artista surdo junto com a Fase 1. Enquanto isso, deixar o VLibras só como reserva nas músicas, com legenda da letra.
- Pedir pelo menos 3 cotações para a Fase 1 (tradutor-ator surdo em chroma) e fechar o roteiro e os nomes antes de filmar.

### Checagem do verificador

A pesquisa se sustenta no geral. A recomendação se mantém: VLibras gravado com glosas fixas e tocado offline como fonte gratuita, e sinalizante surdo para os sinais-nome e as 26 músicas. Conferi: os LICENSE LGPL-3.0 dos quatro repositórios VLibras, pelo raw.githubusercontent; o package.json; os endpoints no config; a página que diz que a personalização é exclusiva de parceiros; o /bundles com 24.220 entradas; os 225 clipes sem glosa vazia; a linha 112 do gravar_libras.js. Problemas reais: (1) karatê tem sinal no VLibras, como CARATÊ, mas o jogo usa a glosa KARATE e soletra sem necessidade. São 10 palavras sem sinal, não 11. (2) O Giulia existe: app da Map Technologies, com IA e tradução automática, que não serve ao jogo. (3) 'Signbank provavelmente NC' e 'V-LIBRASIL proíbe uso comercial' aparecem como fato sem fonte aberta. (4) Falta a fonte .org.br que o usuário pediu: o dicionário da Acessibilidade Brasil. (5) O e-mail cgpsp@economia.gov.br pode estar desatualizado; mandar também à equipe LAViD/UFPB. A licença das animações do VLibras para uso comercial continua sem confirmação escrita. Os sites gov.br, UFSC, UFPE, Spread the Sign, Zenodo e acessibilidadebrasil.org.br estão bloqueados nesta sessão. Nenhum arquivo do repositório foi alterado. Arquivo de apoio: /tmp/claude-0/-home-user/a24e889a-b958-539d-a1fb-d6c652153194/scratchpad/vb/bundles.json.

- **situacao_atual**: Quase tudo bate (conferida). Achei 225 MP4 e 20 MB. O manifesto traz avatar guga e origem LGPL-3.0. Há 225 clipes e 0 sem glosa. A lista tem 120 palavras, 53 falas e 52 letras. O gravar_libras.js, linha 112, chama traduzir() quando falta glosa. O bundles tem 24.220 entradas. Os bichos têm 20 de 26 com sinal. Erro: karatê está entre as 11 palavras sem sinal, mas o dicionário tem CARATÊ, escrito com C (conferida no /bundles). O jogo usa a glosa KARATE, que não existe no dicionário. Por isso o avatar soletra sem necessidade. Só 10 palavras ficam de fato sem sinal. O KIWI ser a fruta é nao_conferida: o bundles traz só o nome da entrada, sem o sentido. Correção: Trocar 'As 11 sem sinal' por: 10 sem sinal (iguana, narval, quati, wombat, xexéu, yak, ioiô, umbigo, jipe, joaninha). Karatê tem sinal: CARATÊ. Mudar a glosa de palavra_karate de KARATE para CARATÊ e regravar o vídeo, depois da revisão surda. Marcar 'KIWI é a fruta' como nao_conferida, até alguém ver a animação.
- **Signbank da Libras (UFSC)**: A frase 'provavelmente NC' não tem base. O CC BY-NC 3.0 BR é a licença padrão do repositório institucional da UFSC, segundo um documento da UFS. Não vale para o Signbank. Os catálogos de Hamburgo dizem só 'Creative Commons', sem versão nem variante. O site não abriu (proxy). Correção: Escrever: 'Licença Creative Commons sem versão informada. Não dá para dizer se permite uso comercial.' Tirar 'provavelmente NC'. Manter o Signbank como referência para conferir sinais.
- **V-LIBRASIL (UFPE)**: A coluna pior_em diz 'Proíbe uso comercial' como fato, mas a fonte não abriu. Minha busca não achou as condições de uso, e libras.cin.ufpe.br está bloqueado no proxy. Os números (4.089 vídeos, 1.364 termos) também são nao_conferida. Correção: Trocar por: 'O uso comercial parece exigir permissão (nao_conferida).' Os números ficam como nao_conferida.
- **Giulia**: 'Não encontrado' está errado. A busca acha o Giulia, app brasileiro da Map Technologies (CEO Manuel Cardoso). Ele reconhece Libras com IA e converte em voz. No outro sentido, mostra a fala em texto ou com uma figura animada sinalizando. As notícias são de 2017 a 2020, e não há sinal de que ainda seja mantido. Não abri o site (nao_conferida). Correção: Preencher: Map Technologies (empresa privada), app de tradução Libras e voz com IA, online, licença comercial só por contrato, manutenção atual não confirmada. Não serve para o jogo: usa IA, faz tradução automática e não tem vídeos para licenciar.

## 4. Agenda visual, Cantinho da Calma e chegada calma

### O que já existe no código

O que já existe (tudo conferido nos arquivos do repositório):

- Calmo.cs (Assets/_Project/Scripts/Core/Calmo.cs). A classe ConfigCalmo guarda 7 chaves por criança: menosMovimento, sonsSuaves, musicaDeFundo, comemoracaoSimples, avisarVideos, semPressa e dicaNoPrimeiroErro. Também tem os utilitários Dur (×1,4), Forca (×0,35), Suave (troca OutBack/Bounce/Elastic por OutCubic), Tempo e Qtd, e a lista de sons bloqueados. Faltam as chaves agendaVisual, botaoPausa e chegadaCalma. Elas entram no ConfigCalmo e ganham uma linha cada no PainelProfessor.cs.
- Cinema.cs. Tocar() abre uma camada preta com VideoPlayer. No calmo, o fade é de 0,8 s e o "Pular" aparece desde o início. TocarSePermitido() mostra o cartão "Vamos ver um filminho?" (Assistir / Agora não). Jogo.VideoAntes() e TocarEntao() decidem se o vídeo toca. A chegada no bairro é chamada em TelasVila.cs, MostrarRegiao(): VideoAntes(Cinema.Fase(r.id)). Logo depois, Cenario.I.Definir(r.cenario, 0f) põe a imagem do bairro como fundo. É aqui que entra o passeio calmo.
- Vídeos de chegada (StreamingAssets/Videos/fase_*.mp4): 7 arquivos, todos com 5,04 s, 1920×1080 e 24 fps (medidos com ffprobe).
- Cenários (Resources/Cenarios): bosque, ilha, lago, mapa_vila, montanha, praca, praia e rio. Todos são uma imagem só, de 2720×1530, sem camadas. Por isso, hoje não dá para fazer parallax de verdade.
- Cenario.cs. No calmo (MenosMovimento), Update() já deixa nuvens e sol parados. O fundo é uma Image com AspectRatioFitter EnvelopeParent dentro de arteGrupo. Dá para animar escala e posição dessa camada.
- Anim.cs. Já existe Ease.InOutSine, a curva certa para o movimento lento.
- Pele.cs. Pele.Icone(nome, reserva) carrega Resources/UI/Icones/<nome>.png. Existem 16 ícones de 256 px: album, cadeado, casa, certo, coracao, engrenagem, estrela, estrela_vazia, mao, mapa, medalha, play, semente, som, trofeu e voltar. O traço é marrom-escuro (#3B2A20), com formas gordinhas, sombreado suave e um brilho branco, no estilo adesivo. O ícone "calmo" já é chamado em TelasVila.cs, no botão "Iniciar Modo Calmo (TEA)", mas o arquivo não existe. Hoje aparece um círculo no lugar (Formas.Circulo).
- ui_kit.json. Guarda só as bordas 9-slice de botões e painéis. Ícones novos não precisam de entrada nele.
- Missão do Dia (TelasVila.cs, IniciarMissao e ProximaDaMissao). Dominio.Missao() monta a lista uma vez: 6 pares (letra, atividade). A tela mostra cada passo com o bicho e o nome da atividade. Durante a atividade aparece só o texto "Missão n/N", no topo e no centro. A agenda visual entra nesses dois lugares e na tela "Muito bem!" (MostrarResultadoAtividade). Ela só lê a lista e não muda nada nela.
- Layout atual: o Voltar fica no canto de cima à esquerda (95,−95). O Ouvir fica no canto de cima à direita (−95,−95). Na Vila, o contador de sementes também fica em cima à direita (−175,−95, com 250 px). A Pipoca fica embaixo à esquerda, e a janela de Libras embaixo à direita (Interprete.cs, pivô (1,0)).
- Tempo: atividades, modos, Som e Pipoca usam Time.unscaledDeltaTime e WaitForSecondsRealtime. Por isso, Time.timeScale = 0 não pausa o jogo. ModoBase.SegundosRodada = Time.unscaledTime − inicioRodada vai para o Dominio.Registrar. Lá, um acerto com mais de 10 s vira evidência mais fraca (Dominio.cs, linha 60).
- Onde a pausa entra: um "relógio do jogo" (por exemplo, Relogio.Dt, que vale 0 durante a pausa). Ele precisa ser usado nos laços que contam tempo: AtividadeEstoura (balões e geração), ModoPegaSilaba, ModoBase, Som.FalarEEsperar e Pipoca. Além disso: AudioListener.pause = true, o VideoPlayer do intérprete pausado e inicioRodada += tempo da pausa na volta. Isso mexe em arquivos de atividade só para congelar o tempo. A pedagogia e o motor continuam iguais, mas precisa do OK da Delumo.

### Agenda visual

Faixa "Primeiro → Depois" com desenhos. Ela só mostra a Missão do Dia que o jogo já montou e não muda a ordem nem as atividades. Cada passo tem o bicho da letra (já existe) e o ícone da atividade (novo). O passo de agora é grande e tem moldura amarela. O próximo é médio. Os outros são pequenos. Os passos feitos ganham o ícone 'certo', que já existe. O último lugar é sempre a bandeirinha de 'missão cumprida', para a criança saber onde a missão acaba. Os ícones são os mesmos no jogo normal e no calmo, para não haver dois visuais. A Pipoca não aparece nos ícones, e nenhum ícone tem mãos, texto ou peça de quebra-cabeça.

Como gerar (sem gerar agora): modelo gemini-nano-banana-3; aspect_ratio 1:1; resolution 2K (depois reduzir para 256 e 512 px, como os ícones atuais); background transparent; thinking_level medium. Na porta images, ligar 3 ícones atuais (casa.png, estrela.png, som.png) só como referência de estilo. O texto de cada prompt já explica isso. Conferir o custo no primeiro ícone antes de gerar o resto. Ícones que já existem e serão reaproveitados, sem gerar: casa (Vila), certo (feito), mapa (Missão) e calmo (Cantinho, ver icone_calmo).

Onde aparece (só com Calmo.Ativo e a nova chave ConfigCalmo.agendaVisual, ligada por padrão):
1. Tela da Missão do Dia (IniciarMissao). Os 6 passos viram uma faixa da esquerda para a direita: bicho da letra em cima e ícone da atividade embaixo, com o nome escrito (texto da UI, não da imagem). No fim vem a bandeirinha agenda_missao_fim. O primeiro passo fica grande, com moldura amarela e o rótulo 'Primeiro'. O segundo tem o rótulo 'Depois'. Nada pulsa. O PulsarDepois do botão 'Vamos!' fica desligado no calmo.
2. Durante a atividade, no lugar do texto 'Missão n/N' (topo, no centro), entra uma faixa curta: [ícone de agora, grande] → [ícone de depois, médio], mais 6 bolinhas de progresso (feitas com o ícone 'certo'). Ela não cobre a área de jogo, que já começa 170 px abaixo do topo.
3. Tela 'Muito bem!' (MostrarResultadoAtividade). O passo que acabou ganha o 'certo' num fade de 0,4 s, sem pop. A moldura amarela passa para o próximo passo antes de a criança tocar em 'Seguir'. Assim ela vê o que vem antes de ir.
4. Fora da missão (jogo livre na Casa da Letra), a faixa mostra só 'Agora: [atividade] → Depois: [casa]'.

Regras:
- A faixa só lê a lista de Dominio.Missao(), que é montada uma vez no início. Ela não reordena, não pula e não acrescenta passos. O toque num ícone só repete o nome dele. A pedagogia e o motor não mudam.
- A faixa é sempre igual: mesmo lugar, mesmas cores, mesma ordem. Sem animação além de fades de 0,4 s (Calmo.Dur).
- Se a criança abrir o Cantinho da Calma, a faixa continua igual na volta e mostra onde ela estava.
- Falas novas da Nandinha (lidas pela Pipoca): fala_agenda_primeiro ('Primeiro…'), fala_agenda_depois ('Depois…') e o nome de cada atividade: fala_nome_conhecer ('Conhecer.'), fala_nome_tracar ('Traçar.'), fala_nome_caca_som ('Caça-som.'), fala_nome_caca_letra ('Caça-letra.'), fala_nome_estoura ('Estoura-letra.'), fala_nome_junta ('Junta-junta.'), fala_nome_leitura ('Leitura mágica.'), fala_nome_ditado ('Ditado.'), fala_nome_sinal ('Qual é o sinal?') e fala_nome_maos ('Mãos que falam.'). Na tela da missão, ao entrar, a Pipoca diz uma vez 'Primeiro…' + nome e 'Depois…' + nome. Depois disso, só fala se a criança tocar num ícone.
- Libras: cada fala nova ganha uma glosa fixa no lista_libras.json, revisada por pessoa surda. PRIMEIRO e DEPOIS existem no dicionário VLibras (conferida). Os nomes inventados (Junta-junta, Estoura-letra) precisam de glosa manual em Tools/libras/glosas_manuais.json.
- Painel do Professor: nova chave 'Agenda visual' (ligada por padrão no calmo).

- **agenda_conhecer**: Atividade Conhecer: olhar de perto e conhecer a letra e o bicho.
  - Prompt: Using the attached references: references 1 to 3 provide only the drawing style (outline weight, shading, glossy highlight); do not copy their objects. Generate a single game UI icon for a Brazilian children's literacy game: a cream rounded card (#FFF6E5) with a small yellow star (#FFC93C) printed in its centre, and a round magnifying glass with a warm wooden-brown handle in front of it, tilted slightly, looking at the star. Style: chunky rounded shapes, thick smooth dark-brown outline (#3B2A20, never black), flat warm colours with soft gradient shading, light from the top-left, one small white glossy highlight, cute sticker look. Centered, front view, filling about 85% of a square canvas with an even margin. No text, no letters, no numbers, no hands, no people, no puzzle pieces. Transparent background.
- **agenda_tracar**: Atividade Traçar: passar o dedo seguindo os pontinhos.
  - Prompt: Using the attached references: references 1 to 3 provide only the drawing style (outline weight, shading, glossy highlight); do not copy their objects. Generate a single game UI icon for a Brazilian children's literacy game: a short chunky yellow pencil (#FFC93C body, cream wood tip, dark-brown lead) drawing a gentle curved dotted line made of round coral dots (#FF7A45) on a small cream rounded card (#FFF6E5). Style: chunky rounded shapes, thick smooth dark-brown outline (#3B2A20, never black), flat warm colours with soft gradient shading, light from the top-left, one small white glossy highlight, cute sticker look. Centered, filling about 85% of a square canvas. No text, no letters, no numbers, no hands, no people, no puzzle pieces. Transparent background.
- **agenda_cacar**: Atividade Caça-som (ou Caça-letra, na versão Libras): caçar a figura certa. A rede serve para os dois: não depende de ouvir.
  - Prompt: Using the attached references: references 1 to 3 provide only the drawing style (outline weight, shading, glossy highlight); do not copy their objects. Generate a single game UI icon for a Brazilian children's literacy game: a small butterfly net with a rounded wooden-brown handle and a soft light-green mesh (#5DBB63 rim), with a cream rounded card (#FFF6E5) caught inside the net. Style: chunky rounded shapes, thick smooth dark-brown outline (#3B2A20, never black), flat warm colours with soft gradient shading, light from the top-left, one small white glossy highlight, cute sticker look. Centered, filling about 85% of a square canvas. No text, no letters, no numbers, no hands, no people, no insects, no puzzle pieces. Transparent background.
- **agenda_estoura**: Atividade Estoura-letra: estourar os balões da letra.
  - Prompt: Using the attached references: references 1 to 3 provide only the drawing style (outline weight, shading, glossy highlight); do not copy their objects. Generate a single game UI icon for a Brazilian children's literacy game: three round party balloons grouped together, one coral (#FF7A45), one sky blue (#4AA8FF) and one green (#5DBB63), each with a short curly string; the right balloon is gently turning into three tiny soft yellow stars (#FFC93C). Calm and soft, no burst lines, no explosion shapes. Style: chunky rounded shapes, thick smooth dark-brown outline (#3B2A20, never black), flat warm colours with soft gradient shading, light from the top-left, one small white glossy highlight per balloon, cute sticker look. Centered, filling about 85% of a square canvas. No text, no letters, no numbers, no hands, no people, no pins or needles. Transparent background.
- **agenda_junta**: Atividade Junta-junta: juntar letras para formar a sílaba. Duas cartas unidas por um laço, nunca peça de quebra-cabeça (símbolo evitado no Modo Calmo).
  - Prompt: Using the attached references: references 1 to 3 provide only the drawing style (outline weight, shading, glossy highlight); do not copy their objects. Generate a single game UI icon for a Brazilian children's literacy game: two blank cream rounded cards (#FFF6E5) standing side by side and touching, tied together by a soft yellow ribbon bow (#FFC93C) at the middle. Style: chunky rounded shapes, thick smooth dark-brown outline (#3B2A20, never black), flat warm colours with soft gradient shading, light from the top-left, one small white glossy highlight, cute sticker look. Centered, filling about 85% of a square canvas. No text, no letters, no numbers, no hands, no people, no puzzle pieces, no jigsaw shapes. Transparent background.
- **agenda_leitura**: Atividade Leitura mágica: ler a palavra. É diferente do ícone 'album', que é um livro com figuras.
  - Prompt: Using the attached references: references 1 to 3 provide only the drawing style (outline weight, shading, glossy highlight); do not copy their objects. Generate a single game UI icon for a Brazilian children's literacy game: an open book seen from the front with plain cream pages (#FFF6E5) and a soft blue cover (#4AA8FF), with three small soft yellow stars (#FFC93C) floating calmly just above the pages. The pages are blank, no pictures and no writing. Style: chunky rounded shapes, thick smooth dark-brown outline (#3B2A20, never black), flat warm colours with soft gradient shading, light from the top-left, one small white glossy highlight, cute sticker look. Centered, filling about 85% of a square canvas. No text, no letters, no numbers, no hands, no people, no sparkle bursts. Transparent background.
- **agenda_ditado**: Atividade Ditado: montar a palavra com as letras. O ícone não depende de som, então serve também para a criança surda.
  - Prompt: Using the attached references: references 1 to 3 provide only the drawing style (outline weight, shading, glossy highlight); do not copy their objects. Generate a single game UI icon for a Brazilian children's literacy game: a neat horizontal row of three small cream rounded cards (#FFF6E5); the first two cards each have one soft coral dot (#FF7A45) in the centre, and the third card is an empty slot drawn with a dashed dark-brown outline, waiting to be filled. Style: chunky rounded shapes, thick smooth dark-brown outline (#3B2A20, never black), flat warm colours with soft gradient shading, light from the top-left, one small white glossy highlight, cute sticker look. Centered, filling about 85% of a square canvas. No text, no letters, no numbers, no hands, no people, no puzzle pieces. Transparent background.
- **agenda_sinal**: Atividade Qual é o sinal? (versões Libras): ver o vídeo do sinal. Uma janela de vídeo vazia, sem pessoa e sem mãos (Libras nunca por IA).
  - Prompt: Using the attached references: references 1 to 3 provide only the drawing style (outline weight, shading, glossy highlight); do not copy their objects. Generate a single game UI icon for a Brazilian children's literacy game: a rounded video window like a small TV screen with a thick purple frame (#A77BFF), a calm light sky-blue empty screen (#BFE6FF) and a cream play triangle (#FFF6E5) in the middle. The screen is empty: no person, no character, no face. Style: chunky rounded shapes, thick smooth dark-brown outline (#3B2A20, never black), flat warm colours with soft gradient shading, light from the top-left, one small white glossy highlight, cute sticker look. Centered, filling about 85% of a square canvas. No text, no letters, no numbers, no hands, no fingers, no arms, no people. Transparent background.
- **agenda_maos**: Atividade Mãos que falam (versões Libras): alfabeto manual. Também sem mãos: janela de vídeo verde e três cartinhas embaixo. Se a Delumo preferir, o ícone pode ser um quadro tirado de um clipe humano de datilologia, com autorização. Nunca gerado por IA.
  - Prompt: Using the attached references: references 1 to 3 provide only the drawing style (outline weight, shading, glossy highlight); do not copy their objects. Generate a single game UI icon for a Brazilian children's literacy game: a rounded video window like a small TV screen with a thick green frame (#5DBB63), an empty light sky-blue screen (#BFE6FF) with a cream play triangle, and below it a short row of three tiny blank cream rounded cards (#FFF6E5). The screen is empty: no person, no character. Style: chunky rounded shapes, thick smooth dark-brown outline (#3B2A20, never black), flat warm colours with soft gradient shading, light from the top-left, one small white glossy highlight, cute sticker look. Centered, filling about 85% of a square canvas. No text, no letters, no numbers, no hands, no fingers, no arms, no people. Transparent background.
- **agenda_missao_fim**: Último passo, sempre no fim da faixa: missão cumprida. Mostra à criança onde a missão termina.
  - Prompt: Using the attached references: references 1 to 3 provide only the drawing style (outline weight, shading, glossy highlight); do not copy their objects. Generate a single game UI icon for a Brazilian children's literacy game: a small round green hill (#5DBB63) with a short wooden pole on top holding a soft yellow pennant flag (#FFC93C) with a coral edge (#FF7A45). The flag hangs still, no wind lines. Style: chunky rounded shapes, thick smooth dark-brown outline (#3B2A20, never black), flat warm colours with soft gradient shading, light from the top-left, one small white glossy highlight, cute sticker look. Centered, filling about 85% of a square canvas. No text, no letters, no numbers, no hands, no people. Transparent background.
- **agenda_agua**: Momento de pausa longe da tela (beber água com um adulto). Aparece no Cantinho da Calma e, se o adulto quiser, como passo 'pausa' na faixa.
  - Prompt: Using the attached references: references 1 to 3 provide only the drawing style (outline weight, shading, glossy highlight); do not copy their objects. Generate a single game UI icon for a Brazilian children's literacy game: a short rounded glass of calm light-blue water (#BFE6FF to #4AA8FF) with a simple bendy cream-and-coral striped straw. Still water, no splashes, no ice. Style: chunky rounded shapes, thick smooth dark-brown outline (#3B2A20, never black), flat warm colours with soft gradient shading, light from the top-left, one small white glossy highlight, cute sticker look. Centered, filling about 85% of a square canvas. No text, no letters, no numbers, no hands, no people. Transparent background.
- **agenda_tchau**: Acabou por hoje: hora de guardar. Aparece depois da missão cumprida, se o adulto marcar o fim da sessão no Painel, ou na tela de saída.
  - Prompt: Using the attached references: references 1 to 3 provide only the drawing style (outline weight, shading, glossy highlight); do not copy their objects. Generate a single game UI icon for a Brazilian children's literacy game: a small closed child's backpack in coral (#FF7A45) with a cream front pocket (#FFF6E5), a yellow zipper pull (#FFC93C) and two short straps, standing upright, front view. Style: chunky rounded shapes, thick smooth dark-brown outline (#3B2A20, never black), flat warm colours with soft gradient shading, light from the top-left, one small white glossy highlight, cute sticker look. Centered, filling about 85% of a square canvas. No text, no letters, no numbers, no logos, no hands, no people. Transparent background.

### Cantinho da Calma

O Cantinho da Calma é um lugar de verdade na cidade: a beira d'água da Ilha das Sílabas, onde a Pipoca mora (CidadeAlfabicho.md, conferida). É fim de tarde. A água está parada. A Pipoca está deitada na grama, de olhos fechados, com a flor na orelha. Ela não pula, não pisca e não reage ao toque.

Três ideias guiam tudo:
1. Sempre igual: a mesma imagem, o mesmo lugar dos botões, as mesmas falas e a mesma ordem, toda vez.
2. Uma coisa só se mexe: o balão da respiração, e só se a criança pedir. A barriga da Pipoca sobe e desce junto com o balão, bem pouco.
3. A criança manda: ela abre, escolhe respirar ou não e decide quando voltar. Nada acontece com o tempo. Não aparecem avisos novos, não há cronômetro e o jogo não volta sozinho.

O Cantinho não dá estrelas nem sementes e não conta nada. Ele não é prêmio nem castigo. Um cartãozinho fixo sugere ao adulto uma pausa longe da tela. Esse cartão está sempre lá, desde a primeira vez, e não surge de surpresa.

Fluxo, sempre igual:
(1) No calmo, o botão do Cantinho (ícone 'calmo', 130×130, redondo, azul) fica sempre no canto de cima à direita, em todas as telas. O Voltar fica no canto oposto, para a criança não confundir 'descansar' com 'sair'.
(2) Ao tocar, tudo atrás congela: relógio do jogo, sons (AudioListener.pause) e vídeo do intérprete. O Cantinho aparece num fade de 0,6 s, sem corte.
(3) A Pipoca diz uma vez: 'Este é o Cantinho da Calma.' e 'Quando quiser, toque em Voltar.'
(4) Embaixo ficam dois botões grandes, sempre no mesmo lugar: 'Respirar' (com o balão) e 'Voltar'. No canto de cima à esquerda fica o cartão do adulto (ícone do copo d'água + imagem cantinho_pausa_adulto).
(5) 'Respirar' liga o balão. Ele enche em 3 s e esvazia em 4 s (Ease.InOutSine, escala de 0,6 a 1,0, a mesma cor o tempo todo). A Pipoca diz 'Enche…' e 'Esvazia…' só nos 3 primeiros ciclos. Depois, o balão segue em silêncio até a criança tocar em 'Parar' (o mesmo botão). A respiração é convite: não há certo nem errado.
(6) 'Voltar': a Pipoca diz 'Vamos continuar de onde paramos.', e um fade de 0,6 s leva à mesma tela, na mesma pergunta. O tempo parado não conta. A faixa da agenda mostra onde a criança está.

- Fundo fixo (cantinho_fundo): beira d'água da Ilha das Sílabas no fim da tarde, cores pastel com pouco contraste, poucos detalhes, sem bolhas, sem cachoeira, sem arco-íris e sem outros bichos.
- Pipoca deitada (cantinho_pipoca), sprite separado para a barriga poder 'respirar' (escala Y de 1,00 a 1,02, junto com o balão). Ela não reage ao toque e não ri, porque no Cantinho o toque nela fica desligado.
- Balão da respiração (cantinho_balao). Pode ser só a forma procedural Formas.Circulo em azul-céu #BFE6FF com contorno #3B2A20, sem gastar créditos. Aparece só quando a criança toca em 'Respirar'.
- Botão 'Respirar' / 'Parar' (o mesmo botão, rótulo trocado) e botão 'Voltar', grandes (400×180, como o BotaoGrande do Cinema), embaixo, sempre no mesmo lugar e fora da janela de Libras.
- Cartão do adulto, fixo, no canto de cima à esquerda: copo d'água (agenda_agua) + imagem cantinho_pausa_adulto + texto pequeno para o adulto: 'Sugestão: uma pausa longe da tela, com um adulto (beber água, alongar, olhar pela janela).' Ao tocar, a Pipoca lê a fala do adulto.
- Silêncio por padrão: sem música, sem som do rio e sem efeitos. O toque nos botões não faz som no Cantinho.
- Janela de Libras no lugar de sempre, com os clipes das falas (glosas fixas do VLibras ou sinalizante humano).
- Botão do Cantinho nas outras telas: ícone 'calmo', canto de cima à direita, só no calmo (nova chave ConfigCalmo.botaoPausa, ligada por padrão). O Ouvir desce para (−245,−95) e o contador de sementes para (−325,−95) quando o botão existe.
- Nada de cronômetro, estrelas, sementes, contagem de respirações ou aviso que aparece com o tempo.

Imagens:

- **ficha_pipoca_flor (pré-requisito: editar a ficha antes de tudo)**: Edit the provided character sheet (reference 1: ficha_pipoca_nb3.jpg). Reference 2 (crop of the Alfabicho logo) shows only the flower to add. Change: add a small pale-yellow five-petal flower with a soft orange centre, outlined in dark brown (#3B2A20), tucked at the base of the capybara's right ear (the viewer's left), exactly like reference 2, in all four views (front, three-quarter, side and back; in the back view it peeks out beside the ear). Keep: the capybara's body, face, proportions, fur colour (#C98A4B), yellow popcorn-print bandana, poses, line weight, framing, white background and spacing exactly the same. Do not change the input aspect ratio. Match the original image seamlessly. Do not add text. (Ferramenta de edição, não de geração; gemini-nano-banana-3, resolution 2K.)
- **cantinho_fundo**: Using the attached references: reference 1 (Cenarios/rio.png) and reference 2 (Cenarios/ilha.png) provide the storybook illustration style, line quality and palette of the game's scenery; do not copy their layout. Generate a calm, quiet background scene for a children's game 'calm corner': a grassy riverbank on a small tropical island at soft late afternoon, with a wide still river with almost no ripples, a few rounded stones, low reeds and one leafy tree on the right giving gentle shade. The lower-left-centre has an empty patch of soft short grass where a character will later lie down. The upper third is a plain, softly graded peach-to-pale-blue sky with one or two still clouds, left mostly empty for interface. Muted pastel palette, low contrast, fewer details than a normal game scene, soft warm light from the top-left, thin dark-brown outlines (#3B2A20). Empty scene: no animals, no people, no bubbles, no waterfall, no rainbow, no flowers in bloom, no sparkles, no sun glare, no text. (aspect_ratio 16:9, resolution 4K, background opaque, thinking_level medium.)
- **cantinho_pipoca**: Using the attached references: reference 1 (the approved Pipoca character sheet with the flower) provides the exact character identity: a chubby cartoon capybara with caramel fur (#C98A4B), rosy cheeks, a yellow bandana with a popcorn print and a small pale-yellow five-petal flower with an orange centre at the base of her right ear. Keep her identity, colours, bandana and flower exactly. Generate Pipoca lying down on her tummy, seen in three-quarter view, relaxed and peaceful, eyes softly closed, gentle closed-mouth smile, chin resting on her two front paws, which lie flat and still on the ground (no gesture, no pointing, no raised paw, no fingers spread). Her body is low and rounded, like a resting capybara. Same storybook style as the game: chunky rounded shapes, thick smooth dark-brown outline (#3B2A20), soft gradient shading, light from the top-left. Just the character, nothing else. No text, no grass, no shadow plate. (aspect_ratio 3:2, resolution 2K, background transparent, thinking_level medium.)
- **cantinho_balao (opcional: dá para fazer no código, sem créditos)**: Using the attached references: references 1 to 3 (existing game icons) provide only the drawing style. Generate a single round balloon, soft pale sky blue (#BFE6FF) with a slightly deeper blue lower edge, one small cream highlight at the top-left, a tiny tied knot and a short, gently curved string. Calm and simple, perfectly round so it can be scaled up and down smoothly. Thick smooth dark-brown outline (#3B2A20), soft gradient shading. Centered, filling about 80% of a square canvas. No face, no text, no sparkles, no shine bursts. (aspect_ratio 1:1, resolution 2K, background transparent.)
- **cantinho_pausa_adulto**: Using the attached references: reference 1 (the approved Pipoca character sheet with the flower) provides Pipoca's exact identity; keep her colours, popcorn-print yellow bandana and flower. Generate a small calm scene card: Pipoca sitting on a wooden log beside a bigger grown-up capybara with slightly greyer caramel fur and a plain green bandana (#5DBB63). They sit close, side by side, both relaxed with eyes half-closed and soft smiles, front paws resting still on their laps (no gestures, no waving, no pointing). On the log between them are two simple glasses of water. No screens, tablets or phones anywhere. Same storybook style as the game: chunky rounded shapes, thick smooth dark-brown outline (#3B2A20), soft gradient shading, warm late-afternoon light from the top-left, muted pastel colours. No text, no background scenery beyond the log and a little grass. (aspect_ratio 4:3, resolution 2K, background transparent, thinking_level medium.)

Falas da Nandinha:

- `fala_pausa_aviso`: Se quiser descansar, toque aqui.
- `fala_cantinho_ola`: Este é o Cantinho da Calma.
- `fala_cantinho_voltar`: Quando quiser, toque em Voltar.
- `fala_cantinho_respirar`: Vamos respirar com o balão?
- `fala_cantinho_enche`: Enche…
- `fala_cantinho_esvazia`: Esvazia…
- `fala_cantinho_adulto`: Que tal descansar longe da tela, com um adulto?
- `fala_cantinho_volta`: Vamos continuar de onde paramos.

Cuidados de TEA: Previsibilidade: tudo no Cantinho é sempre igual (imagem, posição dos botões, falas e ordem). O botão que abre o Cantinho fica sempre no mesmo canto, em todas as telas do calmo. A fala_pausa_aviso toca só uma vez por criança, na primeira vez que o botão aparece. Depois, nunca mais.

Sem surpresa: nada acontece com o tempo. Não há aviso que surge depois de X minutos, nem volta automática, nem som de fundo. O cartão do adulto está lá desde o começo. A entrada e a saída são fades de 0,6 s, sem corte nem flash. A Pipoca não ri, não pula e não reage ao toque no Cantinho.

Controle pela criança: ela abre, escolhe 'Respirar' ou só olhar, para quando quiser e volta quando quiser. 'Voltar' retoma a mesma tela, a mesma pergunta e o mesmo progresso. O tempo parado não conta como tempo de resposta (desconto em inicioRodada). Assim, a pausa não faz o motor achar que a criança sabe menos. Usar o Cantinho não dá nem tira nada: nada de estrelas, sementes ou registro de 'quantas vezes pausou' para a criança ver.

Respiração como convite: os números (3 s enche, 4 s esvazia, voz só nos 3 primeiros ciclos) são regra de projeto, sem fonte. Precisam ser validados por profissional de TEA. Algumas crianças não gostam de instrução de respiração, por isso ela só começa se a criança tocar em 'Respirar'.

Pausa longe da tela, com um adulto: o cartão fixo e a fala_cantinho_adulto lembram que o Cantinho não substitui um adulto. A PROPOSTA_v2 cita o alerta da SBP contra usar a tela para acalmar a criança (não conferida nesta rodada). Por isso o Cantinho é curto, simples e aponta para fora da tela.

Acessibilidade surda: o balão mostra a respiração só pelo tamanho, sem depender de som. Cada fala tem clipe de Libras com glosa fixa revisada. CANTINHO, CALMA, RESPIRAR, BALÃO&BEXIGA, ENCHER, ESVAZIAR, DESCANSAR, LONGE, TELA, ADULTO, JUNTO, VOLTAR e CONTINUAR existem no dicionário VLibras (conferida). Nada de Libras por IA: nenhuma imagem mostra mãos sinalizando.

Ajuste por criança: novas chaves no Painel do Professor ('Botão do Cantinho da Calma', ligada por padrão no calmo). Sem diagnóstico guardado. Sem frase de 'validado' antes da validação com adultos autistas e profissionais.

### Chegada calma (imagem com movimento suave)

Decisão da Delumo: a versão calma da chegada é a própria imagem do bairro com movimento suave. Não há vídeo novo e o custo é zero.

Ideia central (conferida no código): depois da chegada, a tela da região usa a mesma imagem como fundo (Cenario.I.Definir(r.cenario)). Então o passeio deve TERMINAR exatamente nessa imagem, parada e em escala 1,0. Assim não existe corte. O movimento acaba e a interface do bairro aparece por cima, num fade.

Como fica no jogo:
1. Na chegada (MostrarRegiao → VideoAntes → TocarEntao), se Calmo.Ativo e a nova chave ConfigCalmo.chegadaCalma estiver ligada (padrão no calmo), entra o passeio no lugar do VideoPlayer.
2. A regra já decidida continua: antes, o cartão pergunta. Reaproveita o cartão de TocarSePermitido com o título 'Vamos passear pelo bairro?' e os botões 'Passear' / 'Agora não'. 'Agora não' segue a lógica atual de MarcarRecusado.
3. O passeio roda na própria camada de arte do Cenario (novo método, por exemplo Cenario.Passeio(Sprite spr, Vector2 foco, float dur)). Ele anima a escala e a anchoredPosition do RectTransform 'Imagem' dentro de arteGrupo. Não usa a camada preta do Cinema.

Parâmetros seguros (regra de projeto, sem fonte; validar com profissional de TEA):
- Duração: 8 s. Os vídeos atuais têm 5,04 s (medido), e o calmo é mais lento.
- Zoom: de 1,06 para 1,00 (afastando, para terminar igual ao fundo da tela). Dá cerca de 0,75% por segundo.
- Deslocamento: começa no máximo 2% da largura (cerca de 38 px em 1920) na direção de um ponto de interesse de cada bairro (praça: chafariz; ilha: casa na árvore; rio: margem) e termina no centro. Dá cerca de 5 px por segundo.
- Curva: Ease.InOutSine (já existe em Anim.cs). Nunca OutBack, Bounce ou Elastic.
- Entrada: véu creme #FFF6E5 sumindo em 0,8 s (mesmo fade calmo do Cinema). Saída: sem fade da imagem. Ela fica, e a interface do bairro entra em 0,4 s.
- Proibido: rotação, tremor, troca de brilho ou cor, corte, piscar, zoom de aproximação rápida, nuvens andando (o Cenario.Update já as congela no calmo). Como só a geometria muda e o brilho fica constante, não há flash. Mesmo assim, segue a regra WCAG 2.3.1 (até 3 flashes por segundo, conferida).
- 'Pular' desde o início (como o Cinema faz com AvisarVideos): leva direto ao estado final num fade de 0,4 s. Só o botão pula. O toque na tela não pula, para evitar toque sem querer.
- Tempo: usar Time.unscaledDeltaTime, como o resto do jogo.
- Nitidez: a imagem tem 2720×1530 (conferida). Com zoom de 1,06 numa tela de 1920, cada pixel da arte ainda é menor que um pixel da tela, então não borra. Se aparecer tremido em linhas finas com o deslocamento lento (subpixel), zerar o deslocamento e manter só o zoom.
- Sem som novo: na chegada calma, só silêncio ou a fala que a região já tem depois.

Parallax: hoje não dá, porque cada cenário é uma camada só. O esquema do Nano Banana 3 no conector lista um parâmetro 'layer_decomposition' (conferida no esquema, ainda não testado). Ele pode separar fundo, meio e frente no futuro, ou isso vem da rota C (Blender). Mesmo com camadas, no calmo recomendo deixar o parallax desligado por padrão: o texto oficial da WCAG 2.3.3 cita o parallax como movimento não essencial que pode causar tontura e náusea (conferida). Se a Delumo quiser, o parallax fica opcional no Painel, com fatores 0,3 / 0,6 / 1,0 e no máximo 24 px na camada da frente.

Extra recomendado: seguir o 'reduzir movimento' do aparelho. No WebGL isso exige um pequeno .jslib que lê prefers-reduced-motion (não conferido). Com ele ligado, o passeio vira só a imagem parada com o fade.

Libras: os vídeos de chegada não têm fala, então não há o que sinalizar. A janela do intérprete continua como está.

### Ícone "calmo"

Arquivo: Resources/UI/Icones/calmo.png. O código já o chama (Pele.Icone("calmo")) no botão 'Iniciar Modo Calmo (TEA)' e passará a chamar no botão do Cantinho da Calma. Ideia: a mesma flor da Pipoca, pousada numa folha de vitória-régia sobre água parada. Liga o calmo à mascote, se lê como 'calma' e evita símbolos de diagnóstico (nada de quebra-cabeça, infinito, cérebro ou coração médico).

Parâmetros: gemini-nano-banana-3; aspect_ratio 1:1; resolution 2K; background transparent; thinking_level medium. Na porta images: casa.png, estrela.png e som.png (estilo) + o recorte da flor do logo.

Prompt:
"Using the attached references: references 1 to 3 (existing game icons) provide only the drawing style (outline weight, shading, glossy highlight); do not copy their objects. Reference 4 shows the exact flower to use: a small pale-yellow five-petal flower with a soft orange centre. Generate a single game UI icon for a Brazilian children's literacy game, meaning 'calm': that flower resting on a round green lily pad (#5DBB63) floating on a small oval of perfectly still light-blue water (#BFE6FF), with two thin, gentle curved ripple lines around the lily pad. Peaceful and simple. Style: chunky rounded shapes, thick smooth dark-brown outline (#3B2A20, never black), flat warm colours with soft gradient shading, light from the top-left, one small white glossy highlight, cute sticker look. Centered, front three-quarter view from slightly above, filling about 85% of a square canvas with an even margin. No text, no letters, no numbers, no face, no hands, no people, no puzzle pieces, no infinity symbol, no sparkles. Transparent background."

Alternativa, se a Delumo preferir algo mais simples de reconhecer: 'a soft round cream cloud (#FFF6E5) with a gentle closed-eye smile, resting on a small pale-blue cushion', no mesmo estilo e com as mesmas restrições. Ela pode ser lida como 'dormir', então fica como segunda opção. Conferir no botão azul (#4AA8FF) da tela inicial: o ícone precisa ter contraste com o fundo azul.

### Riscos

- Aprovação do ElevenLabs: o pedido para produto infantil ainda está em rascunho e não foi enviado (Docs/Pedido_aprovacao_ElevenLabs.md, conferida). A política exige aprovação por escrito (elevenlabs.io/use-policy, conferida). Pela regra do CLAUDE.md, sem essa aprovação não se gera nada novo: ícones, imagens do Cantinho e falas novas. Dá para começar sem créditos pelo passeio calmo (Ken Burns), pelo balão procedural e pela lógica de pausa e agenda com ícones provisórios (os atuais ou Formas.*).
- A Pipoca não tem flor na ficha nem nas 9 poses do jogo (ficha_pipoca_nb3.jpg e Resources/Mascote, conferida). A flor só aparece no logo. Se as imagens do Cantinho saírem com flor, a Pipoca fica diferente entre as telas. Primeiro é preciso editar e aprovar a ficha com a flor, depois refazer as poses. Isso tem custo de créditos.
- A pausa mexe em arquivos de atividade (ModoBase, AtividadeEstoura, ModoPegaSilaba, Som, Pipoca) para congelar o relógio, porque tudo usa unscaledDeltaTime e o timeScale não pausa. A pedagogia e o motor não mudam, mas atividades são área protegida: precisa do OK da Delumo.
- Se o tempo da pausa não for descontado, um acerto depois do Cantinho passa de 10 s e o motor registra evidência mais fraca (Dominio.cs, linha 60, conferida). É obrigatório somar o tempo da pausa ao inicioRodada na volta.
- AudioListener.pause congela todos os sons e os agendados (fonte da Unity, conferida), mas o comportamento no WebGL não foi testado aqui. Testar no navegador e no tablet antes de publicar.
- Os números da respiração (3 s / 4 s) e do passeio (8 s, zoom de 6%, 2% de deslocamento) são regra de projeto, sem fonte. Validar com profissional de TEA. Sem validação, nenhuma frase de 'validado'.
- O Cantinho não pode virar fuga nem prêmio de tela. Por isso não tem estrelas nem contagem, aponta para uma pausa com adulto e não fica mais 'gostoso' que o jogo. Se o adulto vir abuso, pode desligar o botão no Painel.
- Ícones das atividades em Libras sem mãos são menos claros. O nome escrito embaixo e a fala ajudam. A alternativa é um quadro de clipe humano, com autorização. Nunca gerar mãos por IA.
- O Nano Banana 3 pode colocar letras, números ou mãos nos ícones e deixar halo claro no contorno marrom com fundo transparente. Revisar cada ícone com zoom antes de importar.
- Layout: o botão do Cantinho no canto de cima à direita disputa espaço com o Ouvir e o contador de sementes. No calmo, os dois precisam andar para a esquerda. Conferir em 4:3 (projetor) e 16:9.
- O deslocamento lento do passeio pode tremer em linhas finas (subpixel) em placas fracas. O plano B é manter só o zoom.
- O parallax, se um dia existir, pode causar tontura. No calmo, ele fica desligado por padrão.
- As fontes NCAEP 2020 e AFIRM não abriram (rede bloqueada), e a da SBP não foi aberta nesta rodada. Uma pessoa precisa conferi-las antes de citá-las no site ou no app.
