# Como abrir o Alfabicho no Unity

## Caminho recomendado: Unity CLI (um comando)
A **Unity CLI** é melhor que o Hub para este projeto: cria o projeto, copia o jogo, importa o TMP,
cria a cena e confere o console sem nenhum clique, e dá para repetir sempre que o jogo for atualizado.
O **Unity Hub** continua útil para instalar Editors e módulos e para abrir o projeto no dia a dia.

1. Instale o **Unity 6** pelo Hub com os módulos **WebGL**, **Android**, **iOS** e **Windows Build Support**
   (a versão usada aqui é a `6000.6.4f1`, a que está no seu Hub).
2. Confira a CLI num PowerShell novo: `unity --version` (deve mostrar 1.3.0 ou mais nova).
3. Descompacte o Alfabicho (por exemplo em `C:\game\Alfabicho_fonte`) e, dentro dessa pasta, rode:

```powershell
powershell -ExecutionPolicy Bypass -File .\Tools\instalar_no_unity.ps1 -Destino C:\game -Abrir
```

O script faz, nesta ordem:

| Passo | Comando da CLI |
|---|---|
| Cria o projeto Universal 2D sem nuvem | `unity projects create Alfabicho --output-dir C:\game --editor-version 6000.6.4f1 --template com.unity.template.universal-2d --no-cloud` |
| Copia `Assets/_Project` e `Assets/StreamingAssets` (vídeos) | `robocopy` |
| Garante o pacote que liga a CLI ao Editor | `unity pipeline install --project-path C:\game\Alfabicho` |
| Importa TMP Essentials, define nome Alfabicho, empresa Delumo, ícone, paisagem e cria a cena | `unity run C:\game\Alfabicho -- -executeMethod JogoDasSilabas.EditorTools.MenuJogo.PrepararProjeto` |
| Abre o Editor e mostra se há erros no console | `unity open ... --until-ready` e `unity command console status` |

Para atualizar o jogo depois (arte, voz, código novos), rode o mesmo script de novo: ele só recopia os arquivos.

## Caminho manual (só pelo Hub)
1. No Unity Hub: **New project → Universal 2D**, com o nome `Alfabicho`.
2. Feche o Unity. Copie `Assets/_Project` e `Assets/StreamingAssets` para dentro de `Assets/` do projeto novo.
3. Abra o projeto e clique em **Alfabicho → Preparar projeto (tudo)**. Depois aperte **Play**.

> Mesmo sem criar a cena, apertar Play em qualquer cena abre o jogo, porque ele se monta sozinho.

## Vídeos (HappyWan)
Ficam em `Assets/StreamingAssets/Videos/` (precisa ser essa pasta para tocar no WebGL):

| Arquivo | Quando toca |
|---|---|
| `abertura.mp4` | Ao abrir o jogo, antes da tela de título (botão **Pular**) |
| `fase_<regiao>.mp4` | Na primeira visita de cada criança a cada região (`praca`, `bosque`, `rio`, `montanha`, `praia`, `lago`) |
| `fase_ilha.mp4` | Na primeira visita à Ilha das Sílabas |
| `encerramento.mp4` | Quando as 26 letras viram amigas; depois vêm os créditos com a Delumo |

Os originais em 1080p ficam em `Art/_Fontes/videos/`. Para recomprimir: `bash Tools/comprimir_videos.sh`.
Se um vídeo faltar ou der erro, o jogo segue sem ele.

## Marca
- Logotipo: `Resources/Marca/logo_alfabicho.png` (fundo transparente); ícone do app: `Resources/Marca/icone_alfabicho.png`.
- **Logotipo da Delumo**: coloque o PNG (fundo transparente) em `Assets/_Project/Resources/Marca/delumo.png`.
  Ele aparece no fim dos créditos ("Desenvolvido por"). Sem o arquivo, aparece o nome DELUMO numa placa.
- Créditos: em **Opções → Créditos**, e automaticamente no fim do jogo. Guia completo em `Docs/Marca_Alfabicho.md`.

## Estrutura
| Pasta | O que tem |
|---|---|
| `Scripts/Core` | `Jogo` (entrada e telas), `Perfis` (até 6 crianças), `Dominio` (motor adaptativo: BKT, revisão espaçada, pares de confusão, Missão do Dia), `Conquistas` (medalhas), `Progresso`, `Anim` |
| `Scripts/Data` | `Banco` (palavras) e `Alfabeto` (26 bichos e regiões, de `Resources/Data/letras.json`) |
| `Scripts/Atividades` | As 7 atividades da Casa da Letra (Conhecer, Traçar, Caça-som, Estoura, Junta, Leitura, Ditado) e a Sondagem inicial |
| `Scripts/Modes` | Os 5 modos da Ilha das Sílabas (Complete, Monte, Pega-sílaba, Memória e Roleta) |
| `Scripts/UI` | `Pele` (kit de interface), `UIKit`, `Formas` (reserva desenhada por código), `Cenario`, `Telas`, `TelasVila`, `PainelProfessor` |
| `Scripts/Mascot` | `Pipoca`: poses, respiração, boca no ritmo da voz e balão de fala |
| `Resources/UI` | Kit de interface: botões, painéis, molduras, balão, cartas, faixa e `Icones/`. As bordas 9-slice ficam em `ui_kit.json` e o importador do Editor as aplica sozinho |
| `Resources/` | Letras (26 bichos), Cenarios (praça, regiões, mapa, ilha), Palavras, Mascote, Musica, SFX, Voz, Fontes |

## Kit de interface
As folhas originais ficam em `Art/_Fontes/ui_kit/`. Para recortar de novo depois de gerar uma folha nova:

```
python3 Tools/extrair_ui.py Art/_Fontes/ui_kit/folha_botoes.png Assets/_Project/Resources/UI botao_verde botao_azul ...
```

Se uma peça do kit faltar, o jogo usa a forma desenhada por código no lugar dela.

## Letras e regiões
Os bichos, as regiões, a posição no mapa e os traçados ficam em `Tools/gerar_letras.py`. Depois de editar, rode:

```
python3 Tools/gerar_letras.py
```

## Banco de palavras
Para trocar ou adicionar palavras, edite `Tools/gerar_dados.py` (a lista `PALAVRAS` e a pronúncia em `PRONUNCIA`) e rode:

```
python3 Tools/gerar_dados.py
```

## Áudio de voz (Nandinha, ElevenLabs)
Toda a narração usa a voz **Nandinha** (`eleven_multilingual_v2`). Ela venceu a Juliana no teste de sílabas
isoladas: vogais sustentadas e regulares (Juliana cortava sílabas curtas como "pó"). O teste está em
`Docs/TesteDeVoz/comparacao_silabas_Nandinha_depois_Juliana.mp3`.

**Cada sílaba é gravada sozinha, num áudio próprio**, e depois as sílabas são unidas:
- `Voz/silaba_<forma>`: a sílaba falada isolada ("bá", "lêi", "pó"...), uma gravação para cada forma;
- `Voz/sil_<id>_<n>` e `Voz/familia_<s>`: cópias da sílaba certa;
- `Voz/palavra_<id>`: a palavra inteira;
- `Voz/soletrar_<id>`: montado juntando as sílabas com pausas e a palavra no fim ("pi · pó · ca... pipoca").

A lista do que gravar sai de `python3 Tools/gerar_lista_voz.py` (gera `Docs/lista_voz.json`), e a montagem de
`python3 Tools/montar_voz.py <pasta com os mp3>`.

Enquanto um áudio não existir, o jogo funciona do mesmo jeito: mostra o texto no balão da Pipoca e estima o tempo da fala.
