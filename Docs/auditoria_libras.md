# Auditoria das glosas de Libras

Itens: 225 · gravados: 225 · sem gravação: 0
Palavras com alerta: 18 (soletradas por falta de sinal: 11)
Frases com alerta: 27

## O que a auditoria encontrou e corrigiu

O tradutor automático do VLibras (português → glosa) errava muito para um jogo de alfabetização,
por isso **nenhuma glosa passa mais por ele**: todas são fixas e conferidas no dicionário oficial.

| Problema do tradutor | Exemplos | Correção |
|---|---|---|
| Letra lida como algarismo romano | "letra I/V/X" → LETRA 1 / 5 / 10 | apresentações montadas de `letras.json` |
| Letra lida como artigo/conjunção | "letra A/E/D" → só LETRA | idem |
| Nome trocado por palavra parecida | Vivi (antigo nome da vaca) → MORAR, Miro → MIRAR, Gugu → apresentador famoso, Olívia → OLÍVIA&PAÍS | nomes soletrados (sem acento) após NOME |
| Nome omitido | Cacá, Zazá sumiam | idem |
| Substantivo virando verbo | roda → RODAR, foca → FOCAR, dado → DAR, escova → ESCOVAR | palavra = o próprio sinal do dicionário |
| Sentido errado | rosa, pena, saia, dado, vela, folha, quadro, chave, vaso, estrela, porco | sentido escolhido pela figura (ROSA&FLOR, PENA&AVE…) |
| Erro da API soletrado | sorvete → o texto de erro inteiro em datilologia (36 s) | glosa fixa |
| Falas com sinal errado | "toque" → TOCAR&MÚSICA, "veja o sinal" → 1S_VER_2S SINAL&VESTÍGIO, "monte" → MONTE, "álbum" → ÁLBUM&MÚSICA, "figurinha" → PESSOA | 53 falas reescritas em ordem de Libras (`glosas_manuais.json`) |
| Bicho com outro sentido | KIWI do dicionário é a fruta; o do jogo é o pássaro | soletrado K-I-W-I |
| Acento no alfabeto manual | ÍMÃ, IOIÔ, XEXÉU (o alfabeto do VLibras só tem Ç) | IMÃ (sinal existe), IOIO, XEXEU |
| Vídeo cortado | frases de >36 s paravam no limite de espera | limite de 5 min e erro se cortar |

Também: as letras com movimento (H, J, K, X, Z, Ç) aparecem em vídeo na brincadeira "Mãos que falam",
porque a foto parada não mostra o movimento. As 21 letras paradas foram conferidas uma a uma.

### Alertas que ficam (aceitos)
* **Soletradas por falta de sinal no dicionário** (é o que se faz em Libras quando não há sinal
  difundido): iguana, narval, quati, wombat, xexéu, yak, ioiô, umbigo, jipe, karatê, joaninha,
  os nomes dos bichinhos e ALFABICHO.
* **Sinal genérico** (sem PALAVRA&SENTIDO) em escada, bota, bola, macaco, janela, avião — a forma
  base é o sinal comum.
* **PIPOCA** é usado como sinal-nome da mascote (mesmo sinal da comida).

### O que só um humano pode validar
A auditoria garante a glosa certa e o sinal existente; **a execução do sinal pelo avatar e a
naturalidade das frases precisam ser validadas por um surdo fluente ou intérprete de Libras
(TILS)**, de preferência da região do público, porque há variação regional de sinais.

## Tabela completa (gerada por Tools/libras/auditar_libras.py)

| id | texto | glosa | s | alerta |
|---|---|---|---|---|
| `letra_a` | A | A | 3.2 |  |
| `letra_e` | E | E | 3.6 |  |
| `letra_i` | I | I | 3.4 |  |
| `letra_o` | O | O | 3.4 |  |
| `letra_u` | U | U | 3.4 |  |
| `letra_m` | M | M | 3.4 |  |
| `letra_p` | P | P | 3.2 |  |
| `letra_l` | L | L | 3.4 |  |
| `letra_t` | T | T | 3.4 |  |
| `letra_b` | B | B | 3.4 |  |
| `letra_d` | D | D | 3.2 |  |
| `letra_f` | F | F | 3.4 |  |
| `letra_v` | V | V | 3.4 |  |
| `letra_n` | N | N | 3.4 |  |
| `letra_s` | S | S | 3.2 |  |
| `letra_r` | R | R | 3.2 |  |
| `letra_c` | C | C | 3.2 |  |
| `letra_g` | G | G | 4.8 |  |
| `letra_j` | J | J | 4.4 |  |
| `letra_z` | Z | Z | 4.4 |  |
| `letra_x` | X | X | 3.4 |  |
| `letra_h` | H | H | 3.6 |  |
| `letra_q` | Q | Q | 3.2 |  |
| `letra_k` | K | K | 2.4 |  |
| `letra_w` | W | W | 3.2 |  |
| `letra_y` | Y | Y | 3.2 |  |
| `letra_a_ola` | Oi! Eu sou a Aninha, a abelha! Eu sou a letra A! | OI [EXCLAMAÇÃO] EU NOME ANINHA [PONTO] EU ABELHA [PONTO] EU LETRA A [EXCLAMAÇÃO] | 28.7 | soletrados: ANINHA |
| `letra_e_ola` | Oi! Eu sou o Edu, o elefante! Eu sou a letra E! | OI [EXCLAMAÇÃO] EU NOME EDU [PONTO] EU ELEFANTE [PONTO] EU LETRA E [EXCLAMAÇÃO] | 24.6 | soletrados: EDU |
| `letra_i_ola` | Oi! Eu sou a Iara, a iguana! Eu sou a letra I! | OI [EXCLAMAÇÃO] EU NOME IARA [PONTO] EU IGUANA [PONTO] EU LETRA I [EXCLAMAÇÃO] | 26.6 | soletrados: IARA IGUANA |
| `letra_o_ola` | Oi! Eu sou a Olívia, a ovelha! Eu sou a letra O! | OI [EXCLAMAÇÃO] EU NOME OLIVIA [PONTO] EU OVELHA [PONTO] EU LETRA O [EXCLAMAÇÃO] | 27.0 | soletrados: OLIVIA |
| `letra_u_ola` | Oi! Eu sou o Uli, o urso! Eu sou a letra U! | OI [EXCLAMAÇÃO] EU NOME ULI [PONTO] EU URSO [PONTO] EU LETRA U [EXCLAMAÇÃO] | 27.1 | soletrados: ULI |
| `letra_m_ola` | Oi! Eu sou o Miro, o macaco! Eu sou a letra M! | OI [EXCLAMAÇÃO] EU NOME MIRO [PONTO] EU MACACO [PONTO] EU LETRA M [EXCLAMAÇÃO] | 27.1 | soletrados: MIRO |
| `letra_p_ola` | Oi! Eu sou o Pepeu, o pato! Eu sou a letra P! | OI [EXCLAMAÇÃO] EU NOME PEPEU [PONTO] EU PATO [PONTO] EU LETRA P [EXCLAMAÇÃO] | 26.3 | soletrados: PEPEU |
| `letra_l_ola` | Oi! Eu sou o Léo, o leão! Eu sou a letra L! | OI [EXCLAMAÇÃO] EU NOME LEO [PONTO] EU LEÃO [PONTO] EU LETRA L [EXCLAMAÇÃO] | 25.7 | soletrados: LEO |
| `letra_t_ola` | Oi! Eu sou o Tito, o tatu! Eu sou a letra T! | OI [EXCLAMAÇÃO] EU NOME TITO [PONTO] EU TATU [PONTO] EU LETRA T [EXCLAMAÇÃO] | 26.2 | soletrados: TITO |
| `letra_b_ola` | Oi! Eu sou a Bia, a baleia! Eu sou a letra B! | OI [EXCLAMAÇÃO] EU NOME BIA [PONTO] EU BALEIA [PONTO] EU LETRA B [EXCLAMAÇÃO] | 25.1 | soletrados: BIA |
| `letra_d_ola` | Oi! Eu sou o Dino, o dinossauro! Eu sou a letra D! | OI [EXCLAMAÇÃO] EU NOME DINO [PONTO] EU DINOSSAURO [PONTO] EU LETRA D [EXCLAMAÇÃO] | 25.8 | soletrados: DINO |
| `letra_f_ola` | Oi! Eu sou a Fifi, a foca! Eu sou a letra F! | OI [EXCLAMAÇÃO] EU NOME FIFI [PONTO] EU FOCA [PONTO] EU LETRA F [EXCLAMAÇÃO] | 30.9 | soletrados: FIFI |
| `letra_v_ola` | Oi! Eu sou a Valu, a vaca! Eu sou a letra V! | OI [EXCLAMAÇÃO] EU NOME VALU [PONTO] EU VACA [PONTO] EU LETRA V [EXCLAMAÇÃO] | 27.2 | soletrados: VALU |
| `letra_n_ola` | Oi! Eu sou o Nino, o narval! Eu sou a letra N! | OI [EXCLAMAÇÃO] EU NOME NINO [PONTO] EU NARVAL [PONTO] EU LETRA N [EXCLAMAÇÃO] | 26.4 | soletrados: NINO NARVAL |
| `letra_s_ola` | Oi! Eu sou o Sami, o sapo! Eu sou a letra S! | OI [EXCLAMAÇÃO] EU NOME SAMI [PONTO] EU SAPO [PONTO] EU LETRA S [EXCLAMAÇÃO] | 26.6 | soletrados: SAMI |
| `letra_r_ola` | Oi! Eu sou a Rita, a raposa! Eu sou a letra R! | OI [EXCLAMAÇÃO] EU NOME RITA [PONTO] EU RAPOSA [PONTO] EU LETRA R [EXCLAMAÇÃO] | 26.1 | soletrados: RITA |
| `letra_c_ola` | Oi! Eu sou o Cacá, o coelho! Eu sou a letra C! | OI [EXCLAMAÇÃO] EU NOME CACA [PONTO] EU COELHO [PONTO] EU LETRA C [EXCLAMAÇÃO] | 25.7 | soletrados: CACA |
| `letra_g_ola` | Oi! Eu sou o Gugu, o gato! Eu sou a letra G! | OI [EXCLAMAÇÃO] EU NOME GUGU [PONTO] EU GATO [PONTO] EU LETRA G [EXCLAMAÇÃO] | 29.0 | soletrados: GUGU |
| `letra_j_ola` | Oi! Eu sou o Juca, o jacaré! Eu sou a letra J! | OI [EXCLAMAÇÃO] EU NOME JUCA [PONTO] EU JACARÉ [PONTO] EU LETRA J [EXCLAMAÇÃO] | 27.7 | soletrados: JUCA |
| `letra_z_ola` | Oi! Eu sou a Zazá, a zebra! Eu sou a letra Z! | OI [EXCLAMAÇÃO] EU NOME ZAZA [PONTO] EU ZEBRA [PONTO] EU LETRA Z [EXCLAMAÇÃO] | 29.4 | soletrados: ZAZA |
| `letra_x_ola` | Oi! Eu sou o Xuxu, o xexéu! Eu sou a letra X! | OI [EXCLAMAÇÃO] EU NOME XUXU [PONTO] EU XEXEU [PONTO] EU LETRA X [EXCLAMAÇÃO] | 26.0 | soletrados: XUXU XEXEU |
| `letra_h_ola` | Oi! Eu sou o Hugo, o hipopótamo! Eu sou a letra H! | OI [EXCLAMAÇÃO] EU NOME HUGO [PONTO] EU HIPOPÓTAMO [PONTO] EU LETRA H [EXCLAMAÇÃO] | 27.6 | soletrados: HUGO |
| `letra_q_ola` | Oi! Eu sou o Quico, o quati! Eu sou a letra Q! | OI [EXCLAMAÇÃO] EU NOME QUICO [PONTO] EU QUATI [PONTO] EU LETRA Q [EXCLAMAÇÃO] | 26.4 | soletrados: QUICO QUATI |
| `letra_k_ola` | Oi! Eu sou o Kiko, o kiwi! Eu sou a letra K! | OI [EXCLAMAÇÃO] EU NOME KIKO [PONTO] EU K I W I [PONTO] EU LETRA K [EXCLAMAÇÃO] | 28.7 | soletrados: KIKO |
| `letra_w_ola` | Oi! Eu sou o Wil, o wombat! Eu sou a letra W! | OI [EXCLAMAÇÃO] EU NOME WIL [PONTO] EU WOMBAT [PONTO] EU LETRA W [EXCLAMAÇÃO] | 25.9 | soletrados: WIL WOMBAT |
| `letra_y_ola` | Oi! Eu sou a Yuki, a yak! Eu sou a letra Y! | OI [EXCLAMAÇÃO] EU NOME YUKI [PONTO] EU YAK [PONTO] EU LETRA Y [EXCLAMAÇÃO] | 24.5 | soletrados: YUKI YAK |
| `palavra_baleia` | baleia | BALEIA | 3.8 |  |
| `palavra_dinossauro` | dinossauro | DINOSSAURO | 4.3 |  |
| `palavra_elefante` | elefante | ELEFANTE | 3.0 |  |
| `palavra_hipopotamo` | hipopótamo | HIPOPÓTAMO | 5.1 |  |
| `palavra_iguana` | iguana | IGUANA | 4.4 | SEM SINAL no dicionário → soletrada |
| `palavra_kiwi` | kiwi | K I W I | 8.2 |  |
| `palavra_leao` | leão | LEÃO | 4.3 |  |
| `palavra_narval` | narval | NARVAL | 4.0 | SEM SINAL no dicionário → soletrada |
| `palavra_quati` | quati | QUATI | 3.6 | SEM SINAL no dicionário → soletrada |
| `palavra_raposa` | raposa | RAPOSA | 4.2 |  |
| `palavra_tatu` | tatu | TATU | 4.5 |  |
| `palavra_urso` | urso | URSO | 5.8 |  |
| `palavra_wombat` | wombat | WOMBAT | 4.0 | SEM SINAL no dicionário → soletrada |
| `palavra_xexeu` | xexéu | XEXEU | 3.7 | SEM SINAL no dicionário → soletrada |
| `palavra_yak` | yak | YAK | 2.5 | SEM SINAL no dicionário → soletrada |
| `palavra_zebra` | zebra | ZEBRA | 6.0 |  |
| `palavra_anel` | anel | ANEL | 7.5 |  |
| `palavra_escada` | escada | ESCADA | 5.8 | sentido não escolhido; variantes: ESCADA, ESCADA&CARACOL, ESCADA&ESPIRAL, ESCADA&ROLANTE |
| `palavra_escova` | escova | ESCOVA&DENTE | 4.3 |  |
| `palavra_ilha` | ilha | ILHA | 3.8 |  |
| `palavra_ioio` | ioiô | IOIO | 3.1 | SEM SINAL no dicionário → soletrada |
| `palavra_iglu` | iglu | IGLU | 4.1 |  |
| `palavra_ima` | ímã | IMÃ | 4.7 | glosa difere de ÍMÃ |
| `palavra_ovo` | ovo | OVO | 3.8 |  |
| `palavra_olho` | olho | OLHO | 9.2 |  |
| `palavra_onibus` | ônibus | ÔNIBUS | 5.4 |  |
| `palavra_unha` | unha | UNHA | 4.0 |  |
| `palavra_umbigo` | umbigo | UMBIGO | 4.4 | SEM SINAL no dicionário → soletrada |
| `palavra_mesa` | mesa | MESA | 4.8 |  |
| `palavra_moto` | moto | MOTO | 4.8 |  |
| `palavra_lapis` | lápis | LÁPIS | 3.4 |  |
| `palavra_lata` | lata | LATA | 3.4 |  |
| `palavra_tapete` | tapete | TAPETE | 4.1 |  |
| `palavra_tesoura` | tesoura | TESOURA | 4.0 |  |
| `palavra_fada` | fada | FADA | 4.5 |  |
| `palavra_vela` | vela | VELA&LUZ | 3.4 |  |
| `palavra_vaso` | vaso | VASO&JARRO | 2.7 |  |
| `palavra_violao` | violão | VIOLÃO | 4.0 |  |
| `palavra_navio` | navio | NAVIO | 5.4 |  |
| `palavra_nuvem` | nuvem | NUVEM | 5.3 |  |
| `palavra_nariz` | nariz | NARIZ | 3.6 |  |
| `palavra_sol` | sol | SOL | 3.1 |  |
| `palavra_saia` | saia | SAIA&ROUPA | 3.3 |  |
| `palavra_rosa` | rosa | ROSA&FLOR | 4.7 |  |
| `palavra_roda` | roda | RODA | 11.3 |  |
| `palavra_rei` | rei | REI | 2.5 |  |
| `palavra_cama` | cama | CAMA | 6.0 |  |
| `palavra_gota` | gota | GOTA | 3.4 |  |
| `palavra_gorro` | gorro | GORRO | 4.8 |  |
| `palavra_jarra` | jarra | JARRA | 6.2 |  |
| `palavra_jipe` | jipe | JIPE | 3.5 | SEM SINAL no dicionário → soletrada |
| `palavra_ziper` | zíper | ZÍPER | 7.4 |  |
| `palavra_xicara` | xícara | XÍCARA | 10.4 |  |
| `palavra_xampu` | xampu | XAMPU | 5.2 |  |
| `palavra_helicoptero` | helicóptero | HELICÓPTERO | 5.6 |  |
| `palavra_queijo` | queijo | QUEIJO | 4.7 |  |
| `palavra_quadro` | quadro | QUADRO&MOLDURA | 2.6 |  |
| `palavra_karate` | karatê | KARATE | 3.8 | SEM SINAL no dicionário → soletrada |
| `palavra_suco` | suco | SUCO | 5.6 |  |
| `palavra_mapa` | mapa | MAPA | 5.4 |  |
| `palavra_pena` | pena | PENA&AVE | 9.7 |  |
| `palavra_bota` | bota | BOTA | 7.6 | sentido não escolhido; variantes: BOTA, BOTA&COMUM |
| `palavra_fogo` | fogo | FOGO | 4.8 |  |
| `palavra_cubo` | cubo | CUBO | 4.7 |  |
| `palavra_bola` | bola | BOLA | 3.4 | sentido não escolhido; variantes: BOLA, BOLA&CRISTAL, BOLA&GUDE, BOLA&OBJETO, BOLA&PINGUE_PONGUE, BOLA&SORVETE |
| `palavra_casa` | casa | CASA | 4.2 |  |
| `palavra_dado` | dado | DADO&OBJETO | 4.9 |  |
| `palavra_gato` | gato | GATO | 5.0 |  |
| `palavra_pato` | pato | PATO | 4.0 |  |
| `palavra_sapo` | sapo | SAPO | 4.6 |  |
| `palavra_vaca` | vaca | VACA | 4.9 |  |
| `palavra_faca` | faca | FACA | 7.1 |  |
| `palavra_bolo` | bolo | BOLO | 5.8 |  |
| `palavra_mala` | mala | MALA | 4.3 |  |
| `palavra_uva` | uva | UVA | 6.4 |  |
| `palavra_dedo` | dedo | DEDO | 3.2 |  |
| `palavra_foca` | foca | FOCA | 9.1 |  |
| `palavra_rato` | rato | RATO | 7.3 |  |
| `palavra_pipa` | pipa | PIPA | 4.7 |  |
| `palavra_lua` | lua | LUA | 2.9 |  |
| `palavra_boneca` | boneca | BONECA | 7.4 |  |
| `palavra_macaco` | macaco | MACACO | 5.3 | sentido não escolhido; variantes: MACACO, MACACO&BARRIGUDO, MACACO&CHIMPANZÉ, MACACO&MANDRIL, MACACO&MECÂNICO, MACACO&MICO_CHEIRO, MACACO&MICO_LEÃO_DOURADO, MACACO&MONO_CARVOEIRO, MACACO&ORANGOTANGO, MACACO&SAGUI |
| `palavra_sapato` | sapato | SAPATO | 4.9 |  |
| `palavra_janela` | janela | JANELA | 5.4 | sentido não escolhido; variantes: JANELA, JANELA&BATENTE, JANELA&CASA, JANELA&CORRER, JANELA&GUILHOTINA, JANELA&INFORMÁTICA, JANELA&LOCAL, JANELA&TAMANHO, JANELA&VÍDEO |
| `palavra_tomate` | tomate | TOMATE | 5.9 |  |
| `palavra_cavalo` | cavalo | CAVALO | 4.1 |  |
| `palavra_girafa` | girafa | GIRAFA | 4.4 |  |
| `palavra_banana` | banana | BANANA | 6.7 |  |
| `palavra_panela` | panela | PANELA | 5.6 |  |
| `palavra_peteca` | peteca | PETECA | 5.5 |  |
| `palavra_caneca` | caneca | CANECA | 9.7 |  |
| `palavra_coruja` | coruja | CORUJA | 4.4 |  |
| `palavra_camelo` | camelo | CAMELO | 9.0 |  |
| `palavra_jacare` | jacaré | JACARÉ | 4.6 |  |
| `palavra_pipoca` | pipoca | PIPOCA | 6.4 |  |
| `palavra_menina` | menina | MENINA | 6.3 |  |
| `palavra_galinha` | galinha | GALINHA | 4.4 |  |
| `palavra_minhoca` | minhoca | MINHOCA | 5.4 |  |
| `palavra_abelha` | abelha | ABELHA | 5.8 |  |
| `palavra_ovelha` | ovelha | OVELHA | 4.3 |  |
| `palavra_coelho` | coelho | COELHO | 3.9 |  |
| `palavra_chave` | chave | CHAVE&PORTA | 5.0 |  |
| `palavra_chinelo` | chinelo | CHINELO | 6.2 |  |
| `palavra_joaninha` | joaninha | JOANINHA | 5.3 | SEM SINAL no dicionário → soletrada |
| `palavra_aranha` | aranha | ARANHA | 3.8 |  |
| `palavra_palhaco` | palhaço | PALHAÇO | 4.4 |  |
| `palavra_folha` | folha | FOLHA&NATUREZA | 8.4 |  |
| `palavra_ninho` | ninho | NINHO | 4.9 |  |
| `palavra_sorvete` | sorvete | SORVETE | 8.6 |  |
| `palavra_porco` | porco | PORCO&ANIMAL | 5.5 |  |
| `palavra_prato` | prato | PRATO | 4.0 |  |
| `palavra_livro` | livro | LIVRO | 3.6 |  |
| `palavra_estrela` | estrela | ESTRELA&CÉU | 5.8 |  |
| `palavra_flor` | flor | FLOR | 4.7 |  |
| `palavra_cachorro` | cachorro | CACHORRO | 3.3 |  |
| `palavra_aviao` | avião | AVIÃO | 3.5 | sentido não escolhido; variantes: AVIÃO, AVIÃO&COMERCIAL, AVIÃO&JATO |
| `palavra_dragao` | dragão | DRAGÃO | 4.8 |  |
| `palavra_trem` | trem | TREM | 3.3 |  |
| `palavra_pao` | pão | PÃO | 3.9 |  |
| `palavra_bicicleta` | bicicleta | BICICLETA | 5.6 |  |
| `fala_ola` | Oi! Eu sou a Pipoca! Vamos brincar com as sílabas? | OI [EXCLAMAÇÃO] EU PIPOCA [EXCLAMAÇÃO] VAMOS BRINCAR SÍLABA [INTERROGAÇÃO] | 21.5 |  |
| `fala_escolha_jogo` | Escolha uma brincadeira! | VOCÊ ESCOLHER BRINCADEIRA [EXCLAMAÇÃO] | 9.5 |  |
| `fala_instr_completar` | Qual sílaba está faltando? Toque na sílaba certa! | SÍLABA FALTAR&COISA QUAL [INTERROGAÇÃO] VOCÊ TOCAR&TATO SÍLABA CERTO [EXCLAMAÇÃO] | 20.4 |  |
| `fala_instr_montar` | Arraste as sílabas na ordem certa para formar a palavra! | VOCÊ ARRASTAR SÍLABA ORDEM CERTO [PONTO] FORMAR PALAVRA [EXCLAMAÇÃO] | 22.2 |  |
| `fala_instr_toupeira` | Pegue as sílabas que aparecem na palavra! | PALAVRA SÍLABA APARECER&SURGIR [PONTO] VOCÊ PEGAR&CAPTURAR [EXCLAMAÇÃO] | 16.5 |  |
| `fala_instr_memoria` | Encontre os pares: a figura e a palavra! | VOCÊ ENCONTRAR PAR [PONTO] FIGURA PALAVRA [EXCLAMAÇÃO] | 24.1 |  |
| `fala_instr_roleta` | Gire a roleta! Depois toque na figura que começa com essa sílaba! | VOCÊ GIRAR ROLETA [EXCLAMAÇÃO] DEPOIS VOCÊ TOCAR&TATO FIGURA COMEÇAR SÍLABA ESSE [EXCLAMAÇÃO] | 40.8 |  |
| `fala_acerto_1` | Muito bem! | MUITO BEM [EXCLAMAÇÃO] | 8.8 |  |
| `fala_acerto_2` | Isso mesmo! | ISSO CERTO [EXCLAMAÇÃO] | 5.9 |  |
| `fala_acerto_3` | Você é demais! | VOCÊ INCRÍVEL [EXCLAMAÇÃO] | 6.3 |  |
| `fala_acerto_4` | Parabéns! | PARABÉNS [EXCLAMAÇÃO] | 7.0 |  |
| `fala_acerto_5` | Uau, que rápido! | UAU [EXCLAMAÇÃO] VOCÊ RÁPIDO [EXCLAMAÇÃO] | 12.1 |  |
| `fala_erro_1` | Quase! Tente de novo. | QUASE [EXCLAMAÇÃO] VOCÊ TENTAR DE_NOVO [PONTO] | 13.0 |  |
| `fala_erro_2` | Hmm, escute outra vez. | VOCÊ ESCUTAR DE_NOVO [PONTO] | 11.3 |  |
| `fala_erro_3` | Vamos tentar juntos? | NÓS TENTAR JUNTO [INTERROGAÇÃO] | 8.9 |  |
| `fala_dica` | Escute bem a palavra, sílaba por sílaba. | VOCÊ ESCUTAR ATENÇÃO PALAVRA [PONTO] SÍLABA CADA [PONTO] | 23.2 |  |
| `fala_ouca` | Ouça: | VOCÊ ESCUTAR | 6.7 |  |
| `fala_fim_fase` | Você terminou a fase! Ganhou estrelas! | VOCÊ TERMINAR FASE [EXCLAMAÇÃO] VOCÊ GANHAR ESTRELA [EXCLAMAÇÃO] | 22.3 |  |
| `fala_novo_nivel` | Um novo nível foi liberado! | NÍVEL NOVO LIBERAR [EXCLAMAÇÃO] | 13.5 |  |
| `fala_tchau` | Até a próxima! Tchau! | ATÉ PRÓXIMO [EXCLAMAÇÃO] TCHAU [EXCLAMAÇÃO] | 12.2 |  |
| `fala_ola_vila` | Oi! Eu sou a Pipoca! Bem-vindo ao Alfabicho, a Vila das Letras! Vamos fazer amizade com as letras? | OI [EXCLAMAÇÃO] EU PIPOCA [EXCLAMAÇÃO] BEM_VINDO ALFABICHO [PONTO] VILA LETRA [EXCLAMAÇÃO] VAMOS FAZER AMIZADE LETRA [INTERROGAÇÃO] | 40.3 | soletrados: ALFABICHO |
| `fala_quem_joga` | Quem vai brincar hoje? | HOJE BRINCAR QUEM [INTERROGAÇÃO] | 10.3 |  |
| `fala_novo_perfil` | Escolha um bichinho para ser você! | VOCÊ ESCOLHER BICHINHO SER VOCÊ [EXCLAMAÇÃO] | 15.2 |  |
| `fala_vila_escolha` | Escolha um lugar da vila! | VOCÊ ESCOLHER LUGAR VILA [EXCLAMAÇÃO] | 13.0 |  |
| `fala_regiao_escolha` | Com qual letra você quer brincar? | VOCÊ QUERER BRINCAR LETRA QUAL [INTERROGAÇÃO] | 13.8 |  |
| `fala_casa_letra` | Escolha uma brincadeira! | VOCÊ ESCOLHER BRINCADEIRA [EXCLAMAÇÃO] | 9.2 |  |
| `fala_instr_conhecer` | Toque nas letras e nas figuras para ouvir! | VOCÊ TOCAR&TATO LETRA FIGURA [PONTO] VOCÊ OUVIR [EXCLAMAÇÃO] | 23.7 |  |
| `fala_instr_tracar` | Passe o dedo por cima da letra, seguindo os pontinhos! | VOCÊ DEDO PASSAR CIMA LETRA [PONTO] SEGUIR PONTO&MARCA [EXCLAMAÇÃO] | 20.0 |  |
| `fala_instr_caca_som` | Qual figura começa com este som? | FIGURA COMEÇAR SOM ESTE QUAL [INTERROGAÇÃO] | 22.3 |  |
| `fala_instr_estoura` | Estoure só os balões com esta letra! | VOCÊ ESTOURAR BALÃO&BEXIGA LETRA ESTA SÓ&APENAS [EXCLAMAÇÃO] | 14.9 |  |
| `fala_instr_junta` | Junte as letras para formar a sílaba! | VOCÊ JUNTAR&UNIR LETRA [PONTO] FORMAR SÍLABA [EXCLAMAÇÃO] | 15.2 |  |
| `fala_instr_leitura` | Leia a palavra e toque na figura certa! | VOCÊ LER PALAVRA [PONTO] VOCÊ TOCAR&TATO FIGURA CERTO [EXCLAMAÇÃO] | 27.9 |  |
| `fala_instr_ditado` | Escute a palavra e monte com as letras! | VOCÊ ESCUTAR PALAVRA [PONTO] VOCÊ MONTAR&ENCAIXAR PALAVRA LETRA [EXCLAMAÇÃO] | 25.7 |  |
| `fala_amizade` | Oba! Vocês agora são amigos! Ganhou uma figurinha nova! | FELIZ [EXCLAMAÇÃO] VOCÊS AGORA AMIGO [EXCLAMAÇÃO] VOCÊ GANHAR FIGURINHA NOVO [EXCLAMAÇÃO] | 27.6 |  |
| `fala_medalha` | Uau! Você ganhou uma medalha! | UAU [EXCLAMAÇÃO] VOCÊ GANHAR MEDALHA [EXCLAMAÇÃO] | 14.8 |  |
| `fala_missao` | Esta é a missão de hoje! Vamos lá? | HOJE MISSÃO ESTA [EXCLAMAÇÃO] VAMOS [INTERROGAÇÃO] | 11.9 |  |
| `fala_missao_fim` | Missão cumprida! Você é incrível! | MISSÃO CUMPRIR [EXCLAMAÇÃO] VOCÊ INCRÍVEL [EXCLAMAÇÃO] | 14.0 |  |
| `fala_regiao_completa` | Você fez amizade com todos daqui! Vamos fazer uma festa! | VOCÊ FAZER AMIZADE TODOS AQUI [EXCLAMAÇÃO] VAMOS FAZER FESTA [EXCLAMAÇÃO] | 24.3 |  |
| `fala_volte_amanha` | Que bom te ver de novo! | EU FELIZ 1S_VER_2S DE_NOVO [EXCLAMAÇÃO] | 10.1 |  |
| `fala_dormindo` | Esse bichinho ainda está dormindo. Faça amizade com os outros primeiro! | BICHINHO ESSE AINDA DORMIR [PONTO] PRIMEIRO VOCÊ FAZER AMIZADE OUTRO [EXCLAMAÇÃO] | 21.4 |  |
| `fala_album` | Este é o seu álbum de figurinhas! | ESTE SEU ÁLBUM FIGURINHA [EXCLAMAÇÃO] | 13.5 |  |
| `fala_sondagem` | Vamos ver o que você já sabe? É só uma brincadeira! | VAMOS VER VOCÊ JÁ SABER QUE [INTERROGAÇÃO] SÓ&APENAS BRINCADEIRA [EXCLAMAÇÃO] | 17.7 |  |
| `fala_sondagem_fim` | Pronto! Agora eu sei por onde começar! | PRONTO [EXCLAMAÇÃO] AGORA EU SABER COMEÇAR ONDE [EXCLAMAÇÃO] | 19.5 |  |
| `fala_ilha` | Bem-vindo à Ilha das Sílabas! | BEM_VINDO ILHA SÍLABA [EXCLAMAÇÃO] | 12.3 |  |
| `fala_erro_2_surdo` | Hmm, olhe outra vez. | VOCÊ OLHAR DE_NOVO [PONTO] | 10.0 |  |
| `fala_dica_surdo` | Olhe bem a palavra, letra por letra. | VOCÊ OLHAR ATENÇÃO PALAVRA [PONTO] LETRA CADA [PONTO] | 21.1 |  |
| `fala_ouca_surdo` | Veja: | VOCÊ OLHAR | 5.4 |  |
| `fala_instr_conhecer_surdo` | Toque nas letras e nas figuras para ver o sinal! | VOCÊ TOCAR&TATO LETRA FIGURA [PONTO] VOCÊ VER SINAL&LIBRAS [EXCLAMAÇÃO] | 28.1 |  |
| `fala_instr_caca_som_surdo` | Qual figura começa com esta letra? | FIGURA COMEÇAR LETRA ESTA QUAL [INTERROGAÇÃO] | 18.7 |  |
| `fala_instr_ditado_surdo` | Veja o sinal e monte a palavra com as letras! | VOCÊ VER SINAL&LIBRAS [PONTO] VOCÊ MONTAR&ENCAIXAR PALAVRA LETRA [EXCLAMAÇÃO] | 24.4 |  |
| `fala_instr_sinal` | Veja o sinal e toque na figura certa! | VOCÊ VER SINAL&LIBRAS [PONTO] VOCÊ TOCAR&TATO FIGURA CERTO [EXCLAMAÇÃO] | 26.9 |  |
| `fala_instr_sinal_surdo` | Veja o sinal e toque na palavra certa! | VOCÊ VER SINAL&LIBRAS [PONTO] VOCÊ TOCAR&TATO PALAVRA CERTO [EXCLAMAÇÃO] | 21.2 |  |
| `fala_instr_maos` | Olhe as mãos e encontre a letra! | VOCÊ OLHAR MÃO [PONTO] VOCÊ ENCONTRAR LETRA [EXCLAMAÇÃO] | 16.8 |  |
