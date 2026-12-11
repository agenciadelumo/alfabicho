# Bíblia de arte

**Estilo:** ilustração infantil 2D em formas arredondadas, cores chapadas com sombreado suave
em gradiente e contorno marrom-escuro fino (não preto). Visual de livro ilustrado brasileiro,
caloroso e limpo. Sem texto dentro das imagens.

**Paleta fixa**
| Papel | Cor | Hex |
|---|---|---|
| Céu / fundo | azul-claro | `#BFE6FF` |
| Natureza | verde-folha | `#5DBB63` |
| Destaque principal | amarelo-sol | `#FFC93C` |
| Acerto | verde-vivo | `#3BB273` |
| Atenção / botão principal | laranja-coral | `#FF7A45` |
| Sílabas (cartas) | creme | `#FFF6E5` |
| Contorno / texto | marrom-escuro | `#3B2A20` |
| Pipoca | caramelo | `#C98A4B` |

**Regras**
- Objetos das palavras: um objeto por célula, centralizado, de frente, fundo transparente,
  mesmo peso de contorno e a mesma luz (vinda de cima à esquerda).
- Sílabas: cartas creme de cantos bem redondos, texto marrom-escuro em fonte arredondada
  (Baloo 2 ou Fredoka) e cor de destaque por posição da sílaba (1ª amarelo, 2ª coral, 3ª verde).
- Cenários: ilha-jardim brasileira (ipê, coqueiro, rio), em 3 camadas para efeito parallax.
- Movimento: tudo "respira" e quica; nada pisca rápido (sem flashes, por acessibilidade).

**Kit de interface** (`Resources/UI`)
- Botões em pílula com base mais escura embaixo (efeito de botão "fofo" que afunda ao tocar), em 7 cores: verde, azul, coral, amarelo, roxo, cinza e creme.
- Botões redondos para ícones (voltar, som, opções), cartas de letra em 6 cores, painel de madeira com moldura, painel simples, balão de fala, contador e faixa de título.
- Ícones em traço marrom-escuro: estrela, semente, cadeado, casa, coração, álbum, troféu, medalha, mapa, mão, play, certo, som, engrenagem e voltar.
- Tudo com 9-slice: o miolo estica e os cantos ficam intactos, em qualquer tamanho de tela.

**Cenários**
- `mapa_vila`: mapa ilustrado com a praça e o chafariz, o bosque, o rio com a ponte, a montanha de neve, a praia, o lago e a ilha com a casa na árvore. Cada região tem uma clareira onde fica o marcador.
- `lago` e `ilha`: fundos das telas dessas regiões.
