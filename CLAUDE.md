# Alfabicho: regras do projeto

Jogo de alfabetização em pt-BR da Delumo. Unity 6.6 (6000.6.4f1), Built-in, uGUI por código.
Publicado em alfabicho.com.br/jogar. Um push na `main` que mexa em `Assets/`, `Packages/`,
`ProjectSettings/` ou `site/` compila no GitHub Actions e publica na Vercel na hora.

## Ferramentas de geração (definido pela Delumo em 13/12/2026)

**Tudo é gerado no ElevenLabs** (conector "ElevenLabs Completo"): imagens, animações, vídeos, trilha, locução e efeitos. O Higgsfield não é mais usado para produzir. Os créditos saem de uma conta só, que precisa de plano pago para uso comercial.

| O quê | Modelo no ElevenLabs | Observações |
|---|---|---|
| Imagens e animações | Nano Banana 3, `gemini-nano-banana-3` | Fichas, poses, folhas de bocas e quadros de animação (animados no Unity). Também cenários, figuras de palavras, ícones e kit de interface. Padrão 2K, cenários em 4K. Sprites com `background: transparent`. Sempre ligar a ficha aprovada na porta `images`. |
| Vídeos | HappyWan, `happy-wan` (a Delumo pediu o MAGI-2 em 14/12/2026, mas ele não existe no ElevenLabs; até nova decisão, fica o HappyWan) | 1080p, 16:9, o mesmo modelo dos vídeos que já estão no jogo. `generate_audio: false`, porque música, efeitos e voz vêm do jogo. O primeiro quadro (`start_frame`) não combina com `reference_images`. Por isso o Nano Banana 3 faz o primeiro quadro (o bicho na cena, a partir da ficha), e o HappyWan anima a partir dele. No prompt, só movimento e câmera, com "no voice lines, no background music, one continuous take". |
| Músicas | ElevenLabs Music v2.5, `eleven_music_v2_5` | Letra escrita por pessoa (`lyrics_type: custom`). |
| Locução | Nandinha (`2X9Z76WMMBAwEqPIZQjd`), Eleven v4 (`eleven_v4`), `language_code: pt-BR` | Em 16/12/2026 a Delumo pediu todas as falas no v4 ("gerar tudo na versão 4"). As 477 foram regeradas no ramo `voz-v4`, que só vai para a `main` depois da revisão dela. Áudio processado como em `montar_voz` (loudnorm −16 LUFS, MP3 mono 96k). O texto falado pode ser diferente do mostrado: `para_voz` (`Tools/gerar_lista_voz.py`) acentua as sílabas da família ("dá, dê, dí, dô, dú") e lê "Í!" no lugar de "I!". O nome do N é escrito "êne". Pontos fracos do v4: "s" entre vogais (casa, vaso) e "unha". Conferir de ouvido e, se preciso, gerar de novo. O `eleven_multilingual_v2` só serve para comparar. |
| Efeitos | ElevenLabs Sound Effects v3, `eleven_text_to_sound_v3` | No Modo Calmo, sons suaves. |

- Outro modelo só com autorização da Delumo.
- **Arte em 3D de pelúcia (decidido em 14/12/2026):** personagens, cenários e o resto da arte passam para o estilo 3D de pelúcia (diorama de feltro e pelúcia). Tudo é gerado no ElevenLabs com o Nano Banana 3 (a Delumo pediu em 14/12/2026; antes o plano era ela gerar no Gemini). Cada bicho tem ficha + oi, boca fechada, olhos fechados, comemora e pensando; a Pipoca tem 9 poses + olhos e boca. Prompts em `Docs/Personagens_3D_Gemini.md` e no gerador de produção. Os quadros viram animação no Unity (`Vivo`: piscar e reação; `Pipoca`: piscar, boca com a voz e reação). Com o elenco completo, a arte 3D foi publicada na `main` em 15/12/2026, com autorização da Delumo. Nova arte em lote pode ser preparada no ramo `arte-3d` antes de publicar. Nunca escrever nome de marca ou desenho existente em prompt, arquivo, commit ou divulgação; o estilo é descrito pelas características.
- **Patas e letra (decidido em 15/12/2026):** patas da frente são tocos lisos, como ponta de meia de pelúcia (sem dedos, polegar, palma ou pata no rosto). Cada bicho leva no peito um broche redondo de feltro branco com a sua letra maiúscula bordada em azul-escuro (a Pipoca, não). Detalhes e prompt em `Docs/Personagens_3D_Gemini.md`. Para editar no Nano Banana 3, usar como base a prévia leve (webp 1024 px, anexada pela URL) e não o PNG de 2048 px: bases acima de ~14 MB travam e falham no provedor. Edições saem em 1K.
- **Voz das sílabas e som da letra (decidido em 15/12/2026):** sílabas 15% mais lentas (sem mudar o tom), 0,75 s entre sílabas e 0,9 s antes da palavra na soletração, 0,7 s entre sílabas lidas no jogo (`Tools/montar_voz.py`). O som da letra varia a palavra de exemplo ("A, de abelha / de asa / de abacaxi"; lista em `SONS_EXTRAS`, `Tools/gerar_letras.py`, só palavras fora das 120 do jogo). No Modo Calmo e na sondagem fica sempre a frase do bicho.
- **Só a Pipoca fala (decidido em 15/12/2026):** os bichinhos não têm voz própria. A Pipoca é a interlocutora: apresenta cada bicho na terceira pessoa ("Olha só! Esta é a Aninha, a abelha! Ela é a letra A!", em `Tools/gerar_letras.py`) e comanda o jogo. O bicho não mexe a boca (só pisca e reage); a boca da Pipoca mexe com qualquer voz que toque. Na casa da letra a Pipoca aparece no canto. Nenhuma fala nova pode estar na primeira pessoa de um bicho.
- **Figuras 3D no navegador (decidido em 15/12/2026):** toda figura nova ou refeita em `Bichos/`, `Letras/`, `Mascote/` ou `Palavras/` passa por `python3 Tools/preparar_texturas.py` antes do commit. Ele põe a figura numa tela transparente quadrada em potência de 2 e registra o recorte em `Resources/Data/recortes.json`; no jogo, essas figuras se carregam com `Arte.Carregar` (nunca `Resources.Load<Sprite>`). Sem isso o WebGL não comprime a textura e o download passa de 180 MB.
- **Trilha da Pipoca (decidido em 15/12/2026, autorizado pela Delumo):** a criança não escolhe a região nem a ordem das letras. Ela escolhe um bichinho só como avatar (16/12/2026, pedido da Delumo): ele aparece no cartão do perfil e no selo do canto de cima, e troca tocando no selo (`Crianca.Avatar`, `TelasVila.GradeBichos`). A Pipoca conduz as letras em ordem alfabética (A → Z, `Dominio.Trilha`). Cada letra é uma etapa com todas as brincadeiras da casa (`Dominio.Atividades`) e depois os 5 jogos de sílabas (Memória, Roleta, Monte, Complete, Pega-sílaba) com palavras da letra (`Dominio.Passos`). Terminada a etapa, a próxima letra é liberada na hora. Com "Uma letra por aula" (Painel do professor), ela espera o adulto liberar. As letras feitas podem ser repetidas. A sondagem saiu do começo. O motor adaptativo (BKT, Leitner, Missão do Dia, amizade) continua igual.
- **Vídeos 3D (15/12/2026):** cada vídeo de fase é o cenário 3D de `Art/_Fontes/cenarios_3d` animado no HappyWan (5 s, sem personagens). Os originais ficam em `Art/_Fontes/videos` (fora do git) e vão para `Assets/StreamingAssets/Videos` com `bash Tools/comprimir_videos.sh`. A abertura voa do mapa até a Pipoca na praça, com o logotipo novo sobreposto no ffmpeg (CRF 25). Todos os vídeos estão em 3D (16/12/2026): abertura, as 7 fases e o encerramento. O encerramento (10 s) mostra a Pipoca comemorando e acenando na praça com fogos, comprimido com CRF 25 como a abertura. O encerramento provisório antigo (zoom na imagem) ficou em `Art/_Fontes/videos/_antigos`, fora do que o script comprime.
- **Tela de carregamento:** `Assets/WebGLTemplates/Alfabicho` mostra o mapa da cidade com os 26 bichos se mexendo em CSS, o logotipo e "Bem-vindos, amiguinhos, à Cidade Alfabichos!". Tudo leve (~0,6 MB), porque aparece antes do jogo baixar.
- A Pipoca tem uma flor amarela-clara de 5 pétalas, com miolo laranja, junto da orelha (decidido em 14/12/2026). Toda arte nova da Pipoca leva a flor.
- Músicas: o ElevenLabs Music não segue melodia dada. Nunca escrever o nome da cantiga nem trechos da letra original no prompt (termos do Eleven Music). Não ligar áudio na porta `audio` do nó de música: em 14/12/2026 as 4 gerações com áudio ligado falharam.
- Antes de gerar em lote, confira o custo no primeiro item. O app mostra o preço antes de gerar.
- **Libras nunca por IA.** Nenhum gerador (HappyWan, Nano Banana 3 ou qualquer outro) cria, anima ou corrige sinais, mãos ou rosto de intérprete. Libras só com VLibras (glosas fixas revisadas) ou sinalizante surdo humano. Exceção autorizada pela Delumo em 14/12/2026: as figuras das palavras "dedo" e "unha" e o ícone da mão da interface, refeitos em 3D nos mesmos gestos dos desenhos antigos (não são sinais nem ensinam Libras).
- **Não usar HeyGen**, nem os avatares da HeyGen que aparecem dentro do ElevenLabs.
- **Modo Calmo: agenda visual e Cantinho da Calma (16/12/2026, pedido da Delumo):** com o Modo Calmo, antes de cada passo da trilha aparece a agenda "Agora → Depois" com a fileira dos passos da letra (`TelasVila.MostrarAgenda`). O Cantinho da Calma (`UI/CantinhoCalma.cs`) abre por um botão nas telas da Vila, da casa e da agenda: respirar com o balão, apertar a almofada e contar estrelinhas, sem tempo e sem pontos. Não abre no meio das brincadeiras. As duas têm chave nos ajustes do Modo Calmo (`ConfigCalmo.agendaVisual`, `cantinho`).
- **Libras na terceira pessoa (aprovado pela Delumo em 16/12/2026):** como é a Pipoca quem apresenta, a glosa das apresentações é `OLHAR [EXCLAMAÇÃO] NOME <nome> [PONTO] <animal> [PONTO] LETRA <x> [EXCLAMAÇÃO]` (`Tools/libras/lista_libras.py`). As falas da trilha têm glosas fixas em `Tools/libras/glosas_manuais.json`. Karatê usa o sinal CARATÊ. Toda glosa nova é conferida no dicionário do VLibras. A validação por surdo fluente ou intérprete continua recomendada. Atenção: `montar_libras.py` reescreve `Data/libras.json` só com o que foi gravado; ao regravar parte dos sinais, junte com o manifesto antigo.
- **Peso do download (16/12/2026):** imagem nova da interface (`Resources/UI`, `Resources/Marca`) precisa de largura e altura múltiplas de 4, senão o navegador recebe a imagem crua: rode `python3 Tools/ajustar_ui_multiplo4.py`, que também corrige o `ui_kit.json`. Efeito sonoro novo passa por `python3 Tools/nivelar_efeitos.py --aplicar` (mesmo volume para todos). A tela "Made with Unity" está desligada no `BuildWeb.cs`. Resultado na compilação de 16/12/2026: os dados caíram de 74,3 para 64,4 MB (menos memória no navegador), mas o download seguiu em ~57 MB, porque o gzip já encolhia as imagens cruas. Para baixar mais, o que pesa é a voz (~25 MB); baixar a qualidade dela só com cuidado, porque a criança precisa ouvir bem os sons das letras.
- **Produto para crianças:** a Política de Uso do ElevenLabs proíbe produtos para menores de 18 anos sem aprovação por escrito. O pedido está em `Docs/Pedido_aprovacao_ElevenLabs.md` (enviado? ver o arquivo). Em 14/12/2026 a Delumo decidiu seguir a produção antes da resposta (registrado no arquivo). Em 16/12/2026 o texto foi atualizado e ficou como rascunho no Gmail da Delumo. Ainda falta enviar, e quem envia é a Delumo.

## O que não muda sem autorização da Delumo

Não mexer, sem autorização, em:
- pedagogia e ordem das letras;
- motor adaptativo (`Dominio`, `Progresso`, BKT, `Banco`);
- atividades;
- regras de Libras;
- voz Nandinha;
- privacidade e funcionamento offline.

O Modo Calmo (TEA) muda só a apresentação.

## Como trabalhar

- Commits pequenos, com mensagem em português.
- Plano antes de mudanças grandes.
- Gamebook regenerado no fim de cada fase.
- Unity 6.6: API obsoleta é erro de compilação.
  - Usar `TryGetComponent`, nunca `GetComponent<T>() ?? AddComponent<T>()` (fake-null da Unity).
  - Dentro das subclasses de `ModoBase`, escrever `global::JogoDasSilabas.Calmo`, porque o nome colide com `ModoBase.Calmo(float)`.
