# Como abrir a Vila das Letras no Unity

1. Instale o **Unity Hub** e o **Unity 6** (6000.x LTS) com os módulos **WebGL**, **Android**, **iOS** e **Windows Build Support**.
2. No Unity Hub: **New project → Universal 2D**, com o nome `JogoDasSilabas`, criado numa pasta vazia.
3. Feche o Unity. Copie a pasta `Assets/_Project` deste repositório para dentro de `Assets/` do projeto novo.
4. Abra o projeto. Na primeira vez, o Unity pede para importar o **TMP Essentials**: aceite.
5. No menu, clique em **Jogo das Sílabas → Criar cena principal** e depois em **Play**.

> Mesmo sem criar a cena, apertar Play em qualquer cena abre o jogo, porque ele se monta sozinho.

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

## Áudio de voz
Cada palavra tem:
- `Voz/soletrar_<id>`: "pi · pó · ca... Pipoca!" (separa as sílabas e depois fala a palavra);
- `Voz/palavra_<id>`: só a palavra, recortada do áudio acima;
- `Voz/sil_<id>_<n>`: cada sílaba, recortada do mesmo áudio, com a pronúncia que ela tem dentro da palavra.

Enquanto um áudio não existir, o jogo funciona do mesmo jeito: mostra o texto no balão da Pipoca e estima o tempo da fala.
