# Como abrir o Jogo das Sílabas no Unity

1. Instale o **Unity Hub** e o **Unity 6** (6000.x LTS) com os módulos **WebGL**, **Android**, **iOS** e **Windows Build Support**.
2. No Unity Hub: **New project → Universal 2D**, com o nome `JogoDasSilabas`, criado numa pasta vazia.
3. Feche o Unity. Copie a pasta `Assets/_Project` deste repositório para dentro de `Assets/` do projeto novo.
4. Abra o projeto. Na primeira vez, o Unity pede para importar o **TMP Essentials**: aceite.
5. No menu, clique em **Jogo das Sílabas → Criar cena principal** e depois em **Play**.

> Mesmo sem criar a cena, apertar Play em qualquer cena abre o jogo, porque ele se monta sozinho.

## Estrutura
| Pasta | O que tem |
|---|---|
| `Scripts/Core` | `Jogo` (entrada e troca de telas), `Progresso` (estrelas e opções, salvos no aparelho), `Anim` (animações) |
| `Scripts/Data` | `Banco`: lê `Resources/Data/palavras.json` |
| `Scripts/Audio` | `Som`: música com volume reduzido enquanto a Pipoca fala, efeitos e voz |
| `Scripts/Mascot` | `Pipoca`: poses, respiração, boca no ritmo da voz e balão de fala |
| `Scripts/UI` | `UIKit`, `Formas` (ícones gerados por código), `Cenario`, `Telas` |
| `Scripts/Modes` | Os 5 modos: Complete, Monte, Pega-sílaba, Memória e Roleta |
| `Resources/` | Palavras (56 figuras), Mascote (8 poses), Musica, SFX, Voz, Fontes (Baloo 2) |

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
