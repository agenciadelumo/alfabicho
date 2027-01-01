# Alfabicho — Proposta v2 (13/12/2026)

Este documento junta três coisas: a pesquisa feita por área, com as fontes de cada afirmação; as decisões já tomadas; e os pilotos de produção feitos hoje (em `Docs/Pilotos/`). Ele substitui as propostas separadas de cada área. A regra do projeto é esta: toda música, todo jogo e todo ensinamento do Alfabicho deve se apoiar em fontes confiáveis listadas aqui. Uma fonte marcada como "não conferida" só pode ser citada no site, no app ou na divulgação depois que uma pessoa abrir a fonte e confirmar o conteúdo (ver "Nota sobre as fontes", no fim).

> **Atualização de 13/12/2026: tudo é gerado no ElevenLabs.** Imagens e animações saem do Nano Banana 3, os vídeos do HappyWan (o mesmo modelo dos vídeos que já estão no jogo), e as músicas, a locução da Nandinha e os efeitos também. O Higgsfield não é mais usado para produzir. Onde este documento ainda fala em Higgsfield, Kling, Seedance ou 3D Jutsu, vale esta decisão. Os créditos do projeto estão em "Orçamento de créditos do ElevenLabs", logo depois da tabela de compras. As regras para quem gera estão em `CLAUDE.md`.

> **Decisões da Delumo em 14/12/2026** (resposta ao plano de produção):
> 1. **Produção no ElevenLabs:** a Delumo assinou o plano pago e mandou seguir a produção. A aprovação por escrito para produto infantil continua pedida (ver `Docs/Pedido_aprovacao_ElevenLabs.md`).
> 2. **Fica como está:** os 9 vídeos, as 924 falas, os 225 clipes de Libras, a arte atual, as 3 músicas e os 16 efeitos.
> 3. **Quati:** trocar o nome "Quico". A Delumo pediu sugestões. A pesquisa recomenda **Quadu** ("o Quadu, o quati": começa com "qua", como quati, e soa bem diferente de Kiko) e **Quabé** como segunda opção. Foram descartados Quelu (rima com Valu e fica perto do Kiko), Quaná (soa como Guaná, povo indígena, não conferido) e Quequé (molde igual ao do Cacá). Os dois nomes foram testados no VLibras em 14/12/2026 e são soletrados. Falta a escolha da Delumo.
> 4. **[Decidido] A Pipoca tem flor na cabeça:** flor amarela-clara de 5 pétalas e miolo laranja, junto da orelha, como no ícone do app. A ficha final e as 9 poses passam a ter a flor.
> 5. **[Decidido] Versão calma da chegada nos bairros:** a imagem do bairro com movimento suave, feito no Unity (sem vídeo novo).
> 6. **[Decidido] Agenda visual e Cantinho da Calma:** aprovados, com liberdade criativa. O desenho está na seção 1 (Modo Calmo).
> 7. **[Decidido] 26 músicas:** usar cantigas de uso comum e domínio público como base. Atenção: o ElevenLabs Music não segue uma melodia dada; ele compõe uma melodia nova. Com ele, a música fica "no estilo" da cantiga (compasso, andamento, forma e métrica da letra), não com as notas dela. Os termos do Eleven Music também proíbem pôr o nome da cantiga ou trechos da letra original no prompt. Para a melodia exata, seria preciso músico ou cantora humana. Cantigas trocadas por risco de direitos: Meu Limão, Meu Limoeiro (arranjo de 1937), Capelinha de Melão (o ECAD credita Braguinha e Alberto Ribeiro) e Pezinho (pesquisa de Paixão Côrtes e Barbosa Lessa). Descartadas por violência ou medo: Atirei o Pau no Gato, Samba Lelê, O Cravo Brigou com a Rosa, A Canoa Virou, Boi da Cara Preta, Escravos de Jó e outras. Cada título precisa ser conferido no ECAD por uma pessoa antes de publicar.
> 8. **[Decidido] Libras:** VLibras ou outro sistema online gratuito, se houver um melhor. A pesquisa não achou opção gratuita melhor que permita uso comercial: os dicionários com pessoas sinalizando (INES, Signbank da UFSC, V-LIBRASIL, Spread the Sign) não têm licença clara para jogo vendido, e Hand Talk, Rybená e Giulia são pagos e traduzem por IA. Fica o VLibras com glosas fixas. Próximos passos: pedir por escrito à equipe do VLibras (UFPB) a autorização para usar os vídeos num jogo vendido, e usar INES e Signbank só para conferir sinais. A glosa de "karatê" pode usar o sinal CARATÊ, que existe no VLibras (hoje é soletrada).
> 9. **Modelos:** o MAGI-2 não existe no ElevenLabs, então os vídeos continuam no HappyWan. O Eleven v4 entra só para refazer uma fala ruim, se ficar melhor.

> **Atualização de 31/12/2026: novo planejamento.** A Delumo autorizou um plano novo, que muda a pedagogia, o motor adaptativo e as atividades. Onde este documento diz que essas três coisas "não mudam", vale a "Regra da volta 1" do `CLAUDE.md`: só se cobra o que já foi ensinado. As 26 músicas ficam para o final do projeto, cada uma com composição própria. O roteiro para testar a fase 1 está em `Docs/Roteiro_de_teste_fase_1.md`.

**Como ler as marcas:** **[Feito]** já está no jogo ou nos pilotos · **[Decidido]** não volta à discussão · **[A fazer]** decidido, falta executar · **[Recomendado]** proposta da pesquisa, aguarda sua aprovação · **[A decidir]** depende de uma das "Perguntas em aberto".

## Resumo em 10 linhas

1. O jogo é um só, com 3 botões na tela inicial ("Iniciar", "Iniciar Libras", "Iniciar Modo Calmo (TEA)"). A ordem das letras, o motor adaptativo, as atividades e as regras de Libras não mudam.
2. O Modo Calmo muda só a apresentação e é ajustado por criança no Painel do Professor. O cartão da criança mostra só "Calmo": nada de diagnóstico guardado (LGPD), alegação terapêutica ou símbolo de quebra-cabeça.
3. A vaca se chama Valu, com voz e sinal regravados. O bordão "Valeu, Valu" fica de fora, porque o VLibras o traduz como VALER.
4. Mantemos 25 dos 26 bichos e o yak no Y. Sugerimos "o iaque/yak" e um novo nome para o quati Quico. Nenhuma troca acontece antes do teste de nomeação de figuras com crianças.
5. A Libras nunca usa sinais gerados por IA. Fase 0 já (revisão surda e VLibras regravado), Fase 1 com tradutor-ator surdo (R$ 35–90 mil, ainda sem orçamento) e Fase 2 opcional com captura de movimento (R$ 100–300 mil).
6. Imagens e animações saem do Nano Banana 3, que venceu o Nano Banana Pro e o Seedream 5 Pro no piloto. Os vídeos saem do HappyWan. Os dois rodam no ElevenLabs.
7. O bicho fala no mapa com uma folha de 8 bocas e sincronia labial no próprio jogo, usando o tempo das palavras que o ElevenLabs devolve. É barato, funciona offline, é leve e pode ficar parado no Modo Calmo.
8. As 26 músicas saem do ElevenLabs Music v2.5 com plano pago: o saldo acabou no piloto, e o plano pago é exigido para uso comercial. O Suno serve só para teste A/B, e as letras têm autor humano.
9. Tudo é gerado numa conta só, a do ElevenLabs. O projeto todo pede cerca de 600 mil créditos, ou seja, 1 mês do plano Pro (US$ 99). O Higgsfield não precisa de recarga.
10. O jogo fica no Unity 6.6 com Built-in, na versão travada, sem plugin pago, offline e sem chamadas externas. O Blender entra só se for necessário. A voz da tutora é a Nandinha, e a HeyGen fica de fora.

## O que já foi feito

- **Tela inicial com 3 botões:** "Iniciar", "Iniciar Libras" e "Iniciar Modo Calmo (TEA)", com o destaque "pensado para crianças com Transtorno do Espectro Autista (TEA)".
- **Modo Calmo por criança:** é ligado na ficha da criança, e os ajustes ficam no Painel do Professor (menos movimento, sons suaves, música de fundo desligada, comemoração simples, pergunta antes dos vídeos, sem pressa). O cartão mostra só "Calmo". No código (`Calmo.cs`), o modo já combina com Português, Libras e Aprender Libras.
- **Modo Calmo aplicado no jogo todo (só apresentação):**
  - fundo parado, sem confete e sem estrelinhas;
  - a Pipoca comemora com "joinha", sem pulo;
  - antes de cada vídeo aparece o cartão "Vamos ver um filminho?" (Assistir / Agora não), e o "Pular" fica visível desde o início;
  - no Pega-Sílaba, Memória, Roleta, Completar e Montar tudo fica mais lento e suave, e a sílaba fica pelo menos 6 s fora do buraco;
  - no Estoura-letra os balões sobem devagar, no máximo 3 na tela;
  - as conquistas viram um cartão parado com "Toque para continuar".

  Com o modo desligado, o jogo fica igual. O motor, o número de opções e o Libras não mudaram.
- **Vaca Valu:** o nome foi conferido no VLibras (soletra V-A-L-U; "Vivi" virava MORAR), e a fala e o vídeo de Libras foram regravados.
- **Pilotos em `Docs/Pilotos/`** (ver `LEIA.md`):
  - fichas da Valu, da Bia e da Pipoca no Nano Banana 3, com a comparação contra o Nano Banana Pro e o Seedream 5 Pro;
  - folha de 8 bocas da Valu e o vídeo dela falando no mapa (`valu_fala_mapa.mp4`);
  - a música "Bia, a baleia" (`musica_B_bia_baleia.mp3`).

## O que precisa ser comprado ou assinado

Esta tabela junta as tabelas das sete áreas. Os valores são estimativas da pesquisa ou cotações vistas pelos conectores. Nenhum preço de site foi conferido, porque os sites estavam bloqueados, então confira a página de preços antes de assinar. O detalhe de cada custo está na seção da área.

| Item | Para quê | Custo | Quando | Obrigatório? |
|---|---|---|---|---|
| **ElevenLabs, plano pago.** Recomendado: 1 mês de Pro para a produção pesada, depois Creator (ou cancelar). | Tudo o que é gerado: as 26 músicas e as versões calmas, as imagens e animações (Nano Banana 3), os vídeos (HappyWan), as falas novas da Nandinha, os efeitos suaves e o **uso comercial**. A conta está em "Orçamento de créditos do ElevenLabs". | Pro: US$ 99/mês (600 mil créditos). Creator: US$ 22/mês (121 mil). | Primeiro 1 mês de Creator para medir o custo real de 1 imagem, 1 vídeo e 1 música; o Pro quando letras e roteiro estiverem congelados | **Sim** |
| **Libras humana, Fase 0** | Revisão surda dos 225 vídeos atuais; regravar o VLibras na taxa de quadros nativa | Sem valor confirmado. Referência: ~R$ 144/h por profissional (Febrapils, abr/2025). O VLibras é gratuito. | Já | **Sim** |
| **Libras humana, Fase 1** | Tradutor-ator surdo filmado em chroma para todas as falas, com equipe surda (inclui os sinais-nome dos 26 personagens), cessão de imagem, estúdio, edição, revisor e teste com crianças surdas | R$ 35–90 mil (estimativa; pedir 3 cotações) | Depois de congelar nomes e roteiro | **Sim** (decidido; falta orçamento) |
| Libras humana, músicas | Tradução artística das 26 músicas por artista surdo, gravada junto com a Fase 1 | R$ 8–26 mil, à parte da Fase 1 | Junto com a Fase 1 | A decidir. Sem ela, as músicas ficam com o VLibras como reserva. |
| Libras humana, Fase 2 | Avatar 3D animado pela captura de movimento do mesmo sinalizante surdo | R$ 100–300 mil, ou parceria acadêmica (UNICAMP, sob consulta). Sem parceria, equipamento próprio de US$ 7–11 mil, mais frete e impostos. | Depois, se fizer sentido | Não (opcional) |
| Validação do Modo Calmo | 3 a 5 adultos autistas (por exemplo, via ABRAÇA), famílias, fonoaudiólogo, terapeuta ocupacional, psicopedagogo e professor de AEE; depois, 5 a 8 crianças. Inclui um profissional de TEA ou musicoterapeuta para a versão calma das músicas. | Sem valor confirmado (honorários a orçar) | Antes do lançamento. Sem verba, logo depois, e sem nenhuma frase de "validado". | **Sim**, antes de dizer "validado" ou "revisado com autistas" |
| Revisão pedagógica e de dicção | Pedagoga alfabetizadora e fonoaudióloga: dicção de cada música, fichas de fundamentação, som-modelo do E | Sem valor confirmado | Antes das 26 músicas | **Sim** |
| Contrato de cessão das letras | A letra é escrita por uma pessoa e cedida à Delumo | Sem valor confirmado | Antes de publicar as músicas | **Sim** |
| Ferramenta de checagem de flashes | Todo vídeo: chegada, fala no mapa, clipes do Higgsfield, janela de Libras | Sem valor confirmado (pode haver opção gratuita) | Antes de publicar qualquer vídeo | **Sim** |
| Busca de marca no INPI | Nomes dos personagens (Valu, o novo nome do quati, Xuxu etc.) | Sem valor confirmado | Antes do uso comercial | Sim, antes do uso comercial |
| Auditoria de acessibilidade e compra da norma ABNT NBR 17225:2025 | Declaração de acessibilidade do site e do jogo | Sem valor confirmado | Antes do site | Recomendado |
| Suno Pro, 1 mês | Teste A/B da música do B | US$ 10/mês | No piloto da música | Não |
| Historinhas por região | Narração no ElevenLabs, se você aprovar | Sem valor confirmado | Depende da pergunta 8 | A decidir |
| Registro das letras na Biblioteca Nacional | Proteção extra das letras | Sem valor confirmado (taxa por obra ou por coletânea) | Quando quiser | Não |
| Guia pedagógico em PDF (diagramação) | Material para escolas | Sem valor confirmado | Depois do piloto | Não |
| Selo de Acessibilidade Digital da Prefeitura de SP | Só para o site | Sem valor confirmado (taxa municipal) | — | Não |
| Cantora ou produtor humano | Alternativa à IA nas músicas | Sem valor confirmado | — | Não |
| Ferramentas grátis: Unity Personal, Animator, Timeline, Cinemachine, Unity Recorder, Shader Graph, o programa oficial "unity", Blender e Rigify | Jogo, cenas e, se houver, 3D | Grátis (o limite de receita da Unity Personal não foi confirmado) | Animator e Timeline já; o resto só se for necessário | Animator e Timeline, sim; o resto, não |
| **Plugins opcionais** | Auto-Rig Pro (~US$ 50, preço não conferido, licença por pessoa); Faceit e Auto-Rig Pro para a Fase 2 (~US$ 110–150 no total); uLipSync, lilToon, Unity Toon Shader, Higgsfield Bridge, BlenderMCP e Rokoko (grátis); SALSA, Animancer, Amplify Shader Editor e Geo-Scatter (sem valor, dispensáveis) | Ver a coluna ao lado | Só se for necessário | Não. Nenhum plugin pago é obrigatório. |
| Geração de modelos 3D (Hyper3D Low Poly ou Meshy) | Só se houver bicho em 3D | Créditos do Higgsfield, sem valor confirmado | Medir no piloto | Não |

**Sem compra (trabalho interno, grátis):** os ajustes do Modo Calmo no jogo, a correção da política e dos códigos BNCC, as fichas de fundamentação, a página "Fundamentação", o teste de nomeação de figuras, o teste de nomes no VLibras e uma nova rodada de conferência das fontes.

**Descartados:**
- Hand Talk e Rybená: traduzem por IA e precisam de internet.
- Intone, para a fala no mapa: ~5.600 créditos, ~US$ 450. Foi trocado pela folha de bocas.
- Udio: os downloads estão desligados desde outubro de 2025.
- HeyGen, inclusive os avatares dela que aparecem dentro do ElevenLabs.
- Suno Premier (US$ 30/mês): a produção fica no ElevenLabs, e o Suno serve só para o teste A/B.
- Certificação IBCCES: é para organizações, não para jogos.
- Higgsfield (recarga, PLUS e ULTRA), Kling, Seedance e MAGI-2: tudo agora é gerado no ElevenLabs. Os ~154 créditos que sobraram no Higgsfield não precisam ser usados.

### Orçamento de créditos do ElevenLabs (projeto todo)

O ElevenLabs não publica tabela de preço para imagem e vídeo: o app mostra o custo antes de cada geração. Por isso, música e locução usam o que medimos no piloto, e imagem e vídeo usam faixas tiradas de fontes externas que discordam entre si. Antes de gerar em lote, confira o custo do primeiro item.

| Item | Quantidade | Custo unitário | Créditos |
|---|---|---|---|
| Músicas por letra | 26 × 75 s, versão normal + calma, cerca de 3 tentativas cada | 15 créditos/s (**medido**: 75 s = 1.125) | ~175 mil |
| Falas novas da Nandinha | ~100 falas (filminho, yak, novo nome do quati, Modo Calmo, refações) | ~1 crédito por caractere (**medido**: uma fala = 44) | ~15 mil |
| Efeitos suaves | ~30 efeitos, cerca de 3 tentativas cada | estimado | ~20 mil |
| Imagens e animações (Nano Banana 3) | 27 fichas, 27 folhas de bocas, 9 primeiros quadros de vídeo, ~10 ícones da agenda visual e 8 cenários: ~80 imagens, cerca de 3 tentativas cada | ~300 a 1.000 créditos por imagem (estimado) | ~75 a 240 mil |
| Vídeos novos (HappyWan, 1080p) | refazer os 9 vídeos atuais (60 s no total) com a arte nova, cerca de 3 tentativas cada | ~500 a 2.500 créditos/s (estimado; as fontes discordam muito) | ~90 a 450 mil |
| **Total** | | | **~375 a 900 mil; conta central: ~600 mil** |

- **O que comprar:** 1 mês de Pro (US$ 99, 600 mil créditos) cobre a conta central. Se os vídeos saírem no custo mais alto, são 2 meses de Pro (US$ 198).
- **Sem refazer os vídeos:** os 9 vídeos atuais já são do HappyWan. Se a arte nova não mudar o visual, o total cai para ~285 a 450 mil, e 1 mês de Pro sobra.
- **Para não perder créditos:** pela pesquisa, créditos não usados se perdem ao cancelar ou baixar de plano. Assine o Pro só quando letras, falas e roteiro estiverem prontos para gerar de uma vez.
- **Não entra nesta conta:** a Libras, que é feita por pessoas (Fases 0 e 1), e as revisões humanas (fonoaudióloga, pedagoga, validação do Modo Calmo).

Fontes do orçamento:
- Piloto do Alfabicho (13/12/2026): música e fala medidas no ElevenLabs. Conferida.
- Planos (Creator 121 mil créditos, Pro 600 mil, Scale 1,8 milhão) — https://elevenlabs.io/sv/pricing — não conferida (veio de resultado de busca).
- Faixas de custo de imagem e vídeo, de fontes externas que discordam entre si:
  - https://www.therundown.ai/tools/elevenlabs-image-video — não conferida;
  - https://stratara.ai/agent-notes/what-a-seedance-2-5-take-cost-in-elevenlabs-image-video-oct-nov-2026-720p-moved-in-an-evening-480p-held-at-0-21-a-second/ — não conferida;
  - https://ai.plainenglish.io/elevenlabs-in-2026-the-shared-credit-pool-that-turns-121-000-credits-into-one-afternoon-0511c5c35081 — não conferida.

### Onde comprar os créditos (pesquisa de 13/12/2026)

Procuramos promoções de 500 mil a 1 milhão de créditos no site oficial, em parceiros e em sites de revenda. As páginas não puderam ser abertas desta sessão (rede bloqueada), então tudo vem de resultados de busca: conferir o preço na tela antes de pagar.

- **Não existe hoje promoção oficial grande.** A Black Friday (até 55% no plano anual do Creator e do Pro) acabou em 01/12/2026. Antes houve créditos em triplo no lançamento do Eleven v4 (30/09 a 12/10/2026). A próxima oferta forte provável é a Black Friday de 2027.
- **Melhor caminho oficial agora:** assinar o Creator com o 1º mês a US$ 11 (vale até 15/12/2026, uma vez por conta, só em conta no plano grátis). Quando o conteúdo estiver fechado, fazer upgrade para o Pro: o upgrade cobra o Pro cheio, começa um ciclo novo e soma os créditos que sobraram. Fica cerca de US$ 110 por cerca de 721 mil créditos, ou US$ 209 por cerca de 1,32 milhão com um 2º mês de Pro. Mais 3,5% de IOF.
- **Plano anual:** só compensa se for usar 12 meses (Pro anual US$ 990).
- **Créditos extras (Pay As You Go):** não são mais baratos que o plano. Sem 2FA, o teto é de US$ 200 por mês no Pro.
- **Programas gratuitos (página oficial aberta em 13/12/2026):**
  - A Startup Grant dá 12 meses de plano Scale com 33 milhões de créditos. Aceita startups com menos de 25 funcionários: a Delumo, incubada no CIT de Erechim, cumpre esse requisito. Mas a regra diz: "No projects for minors: We are unable to award grants to companies that are building projects for children aged 18 or under." O Alfabicho é para crianças, então não pode receber a bolsa.
  - O Impact Program dá 12 meses de Pro grátis só a ONG registrada (verificada pela Goodstack).
  - Os "perks" de bancos e plataformas (Mercury, Brex, HubSpot, JoinSecret) levam à mesma Startup Grant.
- **Atenção, vale para o projeto todo:** a Política de Uso do ElevenLabs (atualizada em 09/10/2026) diz: "Apps, products, or experiences directed at individuals under 18 are prohibited unless we have assessed and approved them in writing." O Alfabicho precisa de aprovação por escrito do ElevenLabs. O pedido está em `Docs/Pedido_aprovacao_ElevenLabs.md`. Até a resposta, não gerar conteúdo novo nem assinar o Pro.
- **Parceiros com desconto pequeno:** NachoNacho, 15% de cashback em conta nova (não conferido).
- **Revenda não oficial (G2A, Driffle, GamsGo, Plati, GGSel, FunPay e outros):** os itens baratos são contas ou cupons do Creator, de 121 mil créditos por mês cada, e seriam precisas de 5 a 9 contas. No volume do Pro, a revenda custa igual ou mais que o oficial. Os Termos do ElevenLabs proíbem vender ou transferir créditos e compartilhar login, com perda dos créditos e da conta. A licença comercial fica com o titular da conta. **Não recomendado.**
- **Licença das músicas em jogo:** nos planos self-serve, os Termos do Eleven Music excluem "Studio Games". Jogo "indie" é permitido: menos de US$ 500 mil de receita desde o lançamento, e o desenvolvedor com menos de US$ 1 milhão de receita de jogos no último ano fiscal. O Alfabicho se encaixa hoje. Se passar desses limites, há 60 dias para mudar para um plano Enterprise.

Fontes:
- https://elevenlabs.io/music-terms — não conferida (trechos de busca).
- https://help.elevenlabs.io/hc/en-us/articles/13416127759121-What-happens-to-my-credits-when-I-upgrade-or-downgrade-my-subscription — não conferida (trechos de busca).
- https://aliteq.com/elevenlabs-pricing — não conferida.

---

## 1. Modo Calmo (TEA)

### O que decidimos / recomendamos

1. **[Feito] Três botões e um jogo só.** A tela inicial tem "Iniciar", "Iniciar Libras" e "Iniciar Modo Calmo (TEA)", com o destaque "pensado para crianças com Transtorno do Espectro Autista (TEA)". O Modo Calmo muda só a apresentação. A ordem das letras, o motor adaptativo, as atividades e a pedagogia continuam iguais. *Por quê:* uma versão separada só para TEA duplicaria o conteúdo, se afastaria do jogo principal com o tempo e separaria as crianças.

2. **[Feito] Ajustes por criança no Painel do Professor, sem guardar diagnóstico.** Cada ajuste é ligado na ficha da criança, e no cartão dela aparece só "Calmo". O modo vale também para as crianças das versões Libras e Aprender Libras (ver pergunta 2). **[A fazer]** A chave antiga "Modo calmo (sem pressa)" das Opções deve passar a fazer parte deste modo, para não existirem dois "modos calmos". *Por quê:* o autismo é muito diverso (algumas crianças buscam estímulo, outras se incomodam com ele), e informação de saúde de criança é dado sensível pela LGPD. A pesquisa propunha um painel novo para o adulto; vale a decisão de usar o Painel do Professor, que já existe.

3. **[Decidido] Menos movimento e nada piscando.**
   - As animações ficam mais lentas e contidas: sem fundo em camadas que se move, sem tremor, sem zoom e sem confete em tela cheia.
   - Na Roleta, o giro vira um destaque lento.
   - Todo vídeo (chegada da região, animação com voz do bicho, clipes do Higgsfield) passa por uma checagem de flashes antes de ser publicado, e o trecho que falhar é cortado.
   - **[Recomendado]** Seguir também a opção "reduzir movimento" do próprio aparelho.

   *Por quê:* flashes podem causar crises convulsivas, enxaqueca e náusea (regra internacional WCAG 2.3.1), e giros e redemoinhos estão entre os movimentos que a Apple pede para desligar.

4. **[Decidido] Som calmo. [Recomendado] Músicas por letra só quando a criança pede.**
   - A música de fundo fica desligada.
   - Os efeitos fortes (risada, roleta, confete, erro) viram 3 ou 4 tons suaves.
   - Fala, efeitos, músicas e vídeos seguem um único padrão de volume, testado no tablet, no PC e no projetor.
   - As músicas por letra só tocam quando a criança pede, com aviso antes e em arranjo calmo (ver Músicas, item 5).

   *Por quê:* sensibilidade a sons é comum em crianças autistas. Num estudo de 2025, a música de fundo atrapalhou a compreensão da fala. O estudo foi feito com adultos, então a evidência é indireta.

5. **[Decidido] Sem pressa e sem surpresa.**
   - **[Feito]** Antes de cada vídeo aparece o cartão "Vamos ver um filminho?" (Assistir / Agora não). Recusar não marca o vídeo como visto. As conquistas viram um cartão parado com "Toque para continuar".
   - **[Feito em parte]** No Pega-sílaba, a sílaba fica pelo menos 6 s fora do buraco. No Estoura-letra, os balões sobem mais devagar, no máximo 3 na tela.
   - **[A fazer]** Nada some nem avança sozinho: as sílabas e os balões deveriam ficar na tela até serem tocados. Isso depende da pergunta 1, porque o motor desconta a resposta certa que demora.
   - **[A fazer]** Uma seta "Seguir" depois do acerto.
   - **[A fazer]** O mesmo cartão antes da animação com voz do bicho e antes das músicas. Nada toca sozinho, e a animação pode ficar parada.
   - **[A fazer]** Uma fala da Pipoca no cartão do filminho, para quem ainda não lê.

   *Por quê:* em pessoas autistas, não saber o que vem a seguir anda junto com a ansiedade (meta-análise de 10 estudos). As regras de acessibilidade também pedem que a pessoa controle o tempo e os sons que tocam sozinhos.

6. **[Decidido] Comemoração simples e erro sem castigo.** No acerto, um som suave e uma frase específica ("Você achou o M!"), sem confete. A Festa da Região fica opcional e é avisada antes. No erro não há som de erro, nada fica vermelho e nada treme. *Por quê:* o elogio funciona como reforço, mas precisa combinar com a criança, e sustos pesam mais para quem é sensível. A pesquisa também sugeria mostrar a resposta já no 1º erro, contar estrelas por conclusão, reduzir o número de opções e encurtar a sessão. Tudo isso mexe no motor adaptativo e ficou de fora, como foi decidido.

7. **[Recomendado] Agenda visual e botão de pausa.**
   - Uma faixa "Primeiro → Depois" mostra com desenhos as atividades da Missão do Dia, sem mudar a missão.
   - Um botão de pausa, sempre no mesmo canto, abre o Cantinho da Calma: imagem parada, silêncio e "Voltar", que retoma de onde parou.
   - Essa tela também sugere uma pausa longe da tela, com um adulto.

   *Por quê:* agendas e apoios visuais estão entre as práticas com mais evidência para crianças autistas (NCAEP 2020). A pausa faz o papel de encurtar a sessão sem mexer no motor. E a SBP alerta contra usar a tela para acalmar a criança.

8. **[Decidido] Sem promessa de tratamento. [Recomendado] Validar antes de lançar.** Já está decidido que não haverá alegação terapêutica nem símbolo de quebra-cabeça. Recomendamos ainda:
   - incluir o aviso "O Alfabicho é um jogo educativo de alfabetização. Não é tratamento nem terapia e não substitui o acompanhamento de profissionais.";
   - evitar "portador", "sofre de" e "leve/grave";
   - falar com os adultos na divulgação;
   - antes do lançamento, revisar o modo com 3 a 5 adultos autistas (por exemplo, via ABRAÇA), famílias, fonoaudiólogo, terapeuta ocupacional, psicopedagogo e professor de AEE;
   - depois, testar com 5 a 8 crianças, com consentimento dos responsáveis;
   - só então dizer "revisado com autistas e especialistas".

   *Por quê:* a evidência sobre jogos para crianças autistas vem de estudos pequenos e espalhados. Prometer efeito pode ser publicidade enganosa (Código de Defesa do Consumidor) e pode até levar a Anvisa a tratar o jogo como dispositivo médico.

### Custos

Os itens pagos desta área estão na tabela de compras: plano pago do ElevenLabs (sons suaves, tema calmo do menu, arranjos calmos), ícones próprios da agenda visual no Higgsfield (próprios porque bancos gratuitos comuns podem proibir uso comercial), checagem de flashes, validação, auditoria e norma NBR 17225. O selo da Prefeitura de SP e a certificação IBCCES não são necessários. Os ajustes no jogo são trabalho interno.

- **Divergência:** a pesquisa contava com créditos do ElevenLabs "já disponíveis". O piloto de música mostrou que o saldo acabou. Por isso, os sons e os arranjos calmos dependem do plano pago, que também é exigido para uso comercial.
- **Selo:** não existe selo oficial brasileiro de "jogo amigo do autista". A pesquisa sugeria declarar que o jogo cumpre a ABNT NBR 17225 / WCAG 2.2 AA, mas a verificação mostrou que isso só é realista para o site. O jogo deve ganhar uma declaração de acessibilidade que diga o que ele cumpre e o que ainda não cumpre.

### Riscos

1. **Promessa de tratamento.** Frases como "melhora o autismo", "terapia" ou "tratamento" podem ser publicidade enganosa (CDC, art. 37) e levar a Anvisa a tratar o jogo como dispositivo médico (RDC 657/2022). Anúncios com bichos animados e músicas dirigidos à criança também são considerados abusivos (Resolução Conanda 163/2014), por isso a divulgação deve falar com os adultos.
2. **O motor pode achar que a criança sabe menos do que sabe.** Hoje o motor trata a resposta certa, mas muito demorada, como sinal de que a letra ainda não foi aprendida. No Modo Calmo damos mais tempo de propósito, então essas duas regras se chocam (ver pergunta 1).
3. **Um padrão só não serve para todos, e a evidência é fraca.** Algumas crianças autistas buscam estímulo e podem achar o modo parado demais. Além disso, quase tudo se apoia em diretrizes e estudos pequenos, não em testes que provem ganho na alfabetização. Por isso os ajustes são por criança, a validação é necessária e não se alega eficácia.
4. **Vídeos feitos com IA e a janela de Libras.** Clipes do Higgsfield podem ter flashes, câmera tremida ou cortes bruscos. Na versão Libras, o intérprete se move o tempo todo, e os avisos visuais (como a borda da tela que acende) precisam ser suaves. Tudo isso passa pela checagem antes de publicar.

**Perguntas desta área:** 1, 2 e 3 (em "Perguntas em aberto").

### Fontes

1. W3C WAI (2023). WCAG 2.2, critério 2.3.1: Três flashes — https://www.w3.org/WAI/WCAG22/Understanding/three-flashes-or-below-threshold.html — não conferida (site bloqueado na pesquisa)
2. Apple (2025). Critérios de Movimento Reduzido (App Store Connect) — https://developer.apple.com/help/app-store-connect/manage-app-accessibility/reduced-motion-evaluation-criteria — não conferida (site bloqueado na pesquisa)
3. NCAEP/UNC, Steinbrenner et al. (2020). Lista das 28 práticas com evidência para autismo — https://ncaep.fpg.unc.edu/wp-content/uploads/NCAEP-Report-Table-3.1-EBP-list.pdf — não conferida (site bloqueado na pesquisa)
4. Jenkinson, Milne & Thompson (2020). Intolerância à incerteza e ansiedade no autismo, meta-análise (revista Autism) — https://www.ncbi.nlm.nih.gov/pmc/articles/PMC7539603/ — não conferida (site bloqueado na pesquisa)
5. Li et al. (2025). Música de fundo e compreensão da fala no autismo (revista Autism) — https://www.ncbi.nlm.nih.gov/pmc/articles/PMC12717287/ — não conferida (site bloqueado na pesquisa)
6. Audiology Research (2021). Hiperacusia nos transtornos do espectro autista — https://pmc.ncbi.nlm.nih.gov/articles/PMC8544234 — não conferida (site bloqueado na pesquisa)
7. Sociedade Brasileira de Pediatria (2023). Nota de Alerta "Transtorno do Espectro Autista e Telas" — https://www.sbp.com.br/fileadmin/user_upload/sbp/2023/novembro/29/24244f-NA-TranstornoEspectroAutista_e_Telas.pdf — não conferida (site bloqueado na pesquisa)
8. Presidência da República (2018). Lei 13.709/2018, LGPD — https://planalto.gov.br/ccivil_03/_ato2015-2018/2018/lei/l13709compilado.htm — não conferida (site bloqueado na pesquisa)
9. Anvisa (2022). RDC 657/2022: software como dispositivo médico — https://antigo.anvisa.gov.br/documents/10181/5141677/RDC_657_2022_COMP.pdf/d2da154d-bd76-40ba-87ee-3d9baadb5dd3 — não conferida (site bloqueado na pesquisa)
10. Gernsbacher et al. (2018). Peças de quebra-cabeça e associações negativas (revista Autism) — https://pmc.ncbi.nlm.nih.gov/articles/PMC6085079 — não conferida (site bloqueado na pesquisa)

*Nenhuma fonte desta área pôde ser aberta: os sites estavam bloqueados e a cota de buscas acabou. O conteúdo veio de trechos de resultados de busca e do conhecimento prévio do verificador.*

---

## 2. Libras: o melhor sinalizante

Hoje nenhum avatar faz Libras com movimentos perfeitos. O padrão de qualidade é uma pessoa surda filmada. Por isso o plano tem três etapas: melhorar já o que existe (Fase 0), filmar um tradutor-ator surdo (Fase 1) e, só se fizer sentido mais tarde, criar um avatar 3D animado a partir de um surdo real (Fase 2). Já estão feitos o botão "Iniciar Libras" na tela inicial e a vaca Valu, com voz e sinal regravados.

### O que decidimos / recomendamos

1. **[Decidido] Nunca usar sinais gerados por IA. Hand Talk e Rybená estão descartados.**
   - Fica proibido usar tradução automática de português para Libras, geradores de sinais a partir de texto e ferramentas de vídeo ou imagem por IA para criar ou "corrigir" mãos e rosto (HeyGen, Higgsfield, Veo, Kling, Nano Banana, HappyWan e qualquer gerador do ElevenLabs).
   - Pode: cortar, corrigir cor e recortar o fundo verde do jeito tradicional.

   *Por quê:* a IA inventa ou deforma as configurações de mão e as expressões do rosto, que fazem parte da gramática da Libras. Hand Talk e Rybená traduzem por IA e precisam de internet, o que fere as regras de funcionamento offline e de privacidade.

2. **[Decidido, a fazer] Fase 0, já: revisão surda dos 225 vídeos atuais e VLibras regravado na taxa de quadros nativa.** Uma pessoa surda revisa os 225 vídeos. Os vídeos do VLibras são regravados na taxa de quadros nativa, em velocidade normal. O avatar Guga (VLibras) fica só como reserva, até cada vídeo ser substituído. *Por quê:* custa pouco e melhora já o que a criança vê. Hoje a gravação sai a cerca de 14 quadros por segundo, em câmera lenta, e depois é acelerada 2,5 vezes. A revisão surda também acha erros antes de pagarmos uma filmagem. A pesquisa original começava direto pela Fase 1; a Fase 0 entrou na checagem por ser barata e imediata.

3. **[Recomendado; Valu feita] Congelar o roteiro antes de filmar e criar sinais-nome para os personagens.**
   - Fechar a lista de bichos e as falas do mapa, do Modo Calmo e da tela inicial.
   - Depois, o consultor surdo cria o sinal-nome da Pipoca, da Valu e de cada bicho.
   - A Valu já foi regravada, e o VLibras soletra V-A-L-U. Mesmo assim, o consultor deve confirmar que a soletração fica legível, porque U e V se parecem no alfabeto manual.

   *Por quê:* cada fala que muda depois da filmagem obriga a regravar. Além disso, cada apresentação de bicho dura hoje cerca de 27 s porque soletra o nome, e uma criança de 4 a 7 anos que ainda não lê tem dificuldade de acompanhar a soletração. O sinal-nome é costume da cultura surda, encurta o vídeo e ajuda a memorizar.

   *Divergência:* a pesquisa sugeria trocar bichos raros (narval, wombat, yak, xexéu, quati, kiwi) para soletrar menos. Vale a decisão de manter 25 dos 26 bichos e não trocar o Y. A soletração fica a cargo do consultor surdo, com sinais-nome e descrições visuais.

4. **[Decidido; sem orçamento real] Fase 1: filmar um tradutor-ator surdo em fundo verde (chroma) para todas as falas.** A estimativa é de R$ 35 a 90 mil. Pedir pelo menos 3 cotações reais. *Por quê:* nos estudos, sinais isolados são entendidos quase igualmente no avatar e na pessoa, mas frases inteiras são bem menos compreendidas no avatar. Crianças surdas pequenas estão aprendendo Libras como primeira língua e precisam do melhor modelo possível.

5. **[Recomendado] Montar a equipe certa e fazer o contrato por escrito.**
   - **Equipe:**
     - consultor(a) surdo(a) liderando a tradução;
     - tradutor(a)-ator/atriz surdo(a) diante da câmera;
     - tradutor-intérprete de Libras (TILS) com a formação exigida pela Lei 14.704/2023, como ponte com o português;
     - revisor(a) surdo(a) de outra região.
   - **Contrato:**
     - cessão escrita da imagem e da tradução, com prazo explícito;
     - cláusula que proíbe usar as gravações para treinar ou gerar sinais por IA;
     - nome dos profissionais na tela de créditos;
     - sinalizantes adultos.

   *Por quê:* a qualidade depende de pessoas surdas em todas as etapas. Sem cessão escrita e com prazo, o jogo pode ter que tirar os vídeos do ar; quando o contrato não diz o prazo, a lei presume 5 anos.

6. **[Recomendado] Gravar e entregar do jeito certo para o jogo.**
   - **Na gravação:**
     - estúdio com fundo verde, luz uniforme e roupa lisa;
     - enquadramento da cabeça à cintura, sem cortar mãos nem cotovelos, inclusive no recorte quadrado da janela atual;
     - filmar a 50 ou 60 quadros por segundo, com obturador rápido;
     - filmar também as 26 letras do alfabeto manual, com H, J, K, X, Z e Ç em vídeo.
   - **Na entrega:**
     - montar o vídeo já sobre o fundo creme do jogo e entregar vídeo comum, sem transparência;
     - no modo Libras, aumentar a janela do intérprete e oferecer um botão de ampliar.

   *Por quê:* com câmera lenta ou pouca luz, os dedos borram na soletração. Vale testar a entrega a 30 quadros por segundo nos PCs e projetores das escolas, que são mais fracos.

   *Divergência:* a pesquisa dizia que bastava trocar os arquivos. A checagem mostrou que a janela maior e o crédito de quem sinaliza em cada vídeo exigem um ajuste no jogo.

7. **[Recomendado] Uma só pessoa sinalizando, sempre no mesmo lugar, e validação com crianças surdas.**
   - Não misturar avatar e pessoa na mesma tela sem aviso.
   - Registrar na auditoria de Libras quem traduziu, quem revisou, a data, a versão e se o vídeo foi aprovado.
   - Testar com crianças surdas e professores de uma escola ou classe bilíngue, com termo de consentimento dos responsáveis e sem coletar dado pessoal no jogo.

   *Por quê:* trocar de sinalizante confunde a criança, e a janela fixa ajuda a previsibilidade do Modo Calmo. Nenhum estudo citado foi feito com crianças surdas brasileiras, então só o teste real confirma o resultado.

8. **[Decidido como opcional] Fase 2, depois: avatar 3D animado pela captura de movimento do mesmo sinalizante surdo.**
   - Capturar corpo, dedos e rosto, limpar à mão e aprovar sinal por sinal com uma pessoa surda.
   - Entregar como vídeo pronto, feito no Blender, e não animado ao vivo no jogo.
   - O melhor caminho é uma parceria com a UNICAMP, que já captura Libras dessa forma.

   *Por quê:* um avatar feito a partir de uma pessoa real é bem mais aceito que um animado por programa, mas ainda é menos compreendido em frases do que a pessoa filmada. O personagem também precisaria de mãos humanas de 5 dedos e de rosto expressivo: com patas de capivara, a Pipoca não consegue fazer as configurações de mão.

### Custos

Os totais das fases estão na tabela de compras. A Fase 1 se divide assim (estimativas da pesquisa, sem cotação):

| Parte da Fase 1 | Estimativa |
|---|---|
| Consultoria surda (tradução, sinais-nome, validação) | R$ 7 a 20 mil |
| Tradutor-ator surdo + TILS de apoio | R$ 9 a 20 mil |
| Cessão de imagem (contrato) | R$ 3 a 10 mil (ou cerca de 30% sobre os honorários de gravação) |
| Estúdio, fundo verde, luz, câmera e operador (3 a 4 diárias) | R$ 6 a 16 mil |
| Edição de cerca de 300 vídeos sobre o fundo creme | R$ 6 a 14 mil |
| Revisor surdo independente + teste com crianças surdas | R$ 3 a 8 mil |
| **Soma** | **R$ 34 a 88 mil** (arredondada para R$ 35 a 90 mil, a faixa do resumo da pesquisa) |

- O custo da Fase 1 é de pessoas e estúdio. Não é preciso comprar programa, assinatura ou plugin.
- Os créditos do Higgsfield e do ElevenLabs não servem para sinais e não devem ser usados para Libras.
- Hand Talk (sob consulta) e Rybená (assinatura sem preço publicado) estão descartados.

### Riscos

1. **Mudar falas depois de filmar custa caro.** Cada fala nova ou bicho trocado obriga a chamar a equipe de novo. *Como evitar:* fazer o teste de nomeação de figuras com crianças e fechar o roteiro antes, filmar em lotes e usar o VLibras como reserva temporária.
2. **Números e fontes frágeis.** Os valores são estimativas, e quase nenhuma fonte pôde ser aberta: a checagem deu confiança geral "baixa". Os estudos são com adultos e com outras línguas de sinais, não com crianças surdas brasileiras. A posição da WFD foi lida só em trechos de busca, e ela parece aceitar avatar em conteúdo pré-gravado, que é o caso do jogo. A escolha pelo vídeo humano se apoia mesmo na compreensão de frases e no modelo de primeira língua. *Como evitar:* pedir 3 cotações reais, refazer a checagem com os sites liberados e fazer o teste com crianças surdas.
3. **Direitos e licenças.** Sem cessão escrita e com prazo, o jogo pode ter que retirar os vídeos, e a tradução em Libras também é obra protegida. Ninguém analisou ainda se os vídeos do avatar do VLibras podem ser usados num produto comercial, nem que crédito eles exigem. *Como evitar:* assinar o contrato antes da filmagem e conferir a licença do VLibras enquanto ele for a reserva.
4. **Variação regional.** Os sinais mudam de região para região, o que pode gerar rejeição de professores e famílias. *Como evitar:* consultor da região do público principal, revisor surdo de outra região e registro das variantes na auditoria.

**Perguntas desta área:** 3, 4 e 5.

### Fontes

1. WFD e WASLI (2018). WFD and WASLI Statement on Use of Signing Avatars — https://wfdeaf.org/wp-content/uploads/WFD-and-WASLI-Statement-on-Avatar-FINAL-14032018-Updated-14042018.pdf — não conferida (site bloqueado na pesquisa)
2. Quandt et al., Frontiers in Psychology (2022). Attitudes Toward Signing Avatars… (avatar por captura de movimento × sintetizado) — https://www.frontiersin.org/articles/10.3389/fpsyg.2022.730917 — não conferida (site bloqueado na pesquisa)
3. Esselink et al., Universal Access in the Information Society (2023/2024). Exploring automatic text-to-sign translation in a healthcare setting — https://dspace.library.uu.nl/bitstream/handle/1874/437854/s10209-023-01042-6.pdf?sequence=1 — não conferida (site bloqueado na pesquisa)
4. Wolfe et al., Information/MDPI (2022). Sign Language Avatars: A Question of Representation — https://mdpi.com/2078-2489/13/4/206 — não conferida (site bloqueado na pesquisa)
5. VLibras / Software Público Brasileiro (sem data). Repositório oficial vlibras-web-browsers (avatares Ícaro, Hosana e Guga) — https://github.com/spbgovbr-vlibras/vlibras-web-browsers — conferida
6. Brasil, Planalto (2023). Lei 14.704/2023 (profissão de tradutor-intérprete de Libras) — https://www.planalto.gov.br/ccivil_03/_Ato2023-2026/2023/Lei/L14704.htm — não conferida (site bloqueado na pesquisa)
7. Brasil, Planalto (2021). Lei 14.191/2021 (educação bilíngue de surdos) — https://www.planalto.gov.br/ccivil_03/_ato2019-2022/2021/lei/l14191.htm — não conferida (site bloqueado na pesquisa)
8. EBC (2018). NOR 704, norma de formato padrão em alta definição (janela de Libras) — https://www.ebc.com.br/sites/_institucional/files/atoms/files/nor_704_-_norma_de_formato_padrao_em_alta_definicao_-direx_18.12.18.pdf — não conferida (site bloqueado na pesquisa)
9. Fiocruz Brasília (2025). Termo de Referência Libras (gravação de janela em fundo verde) — https://www.fiocruzbrasilia.fiocruz.br/wp-content/uploads/2025/07/Termo-de-Referencia-Libras.pdf — não conferida (site bloqueado na pesquisa)
10. TRE-TO (2025). Tabela de honorários de tradutor de Libras (cópia da lista Febrapils) — https://www.tre-to.jus.br/transparencia-e-prestacao-de-contas/licitacoes/credenciamanto-tradutor-de-libras/tabela-de-honorarios — não conferida (site bloqueado na pesquisa)

*Das 52 fontes da pesquisa, só uma (o repositório do VLibras) foi aberta e conferida; as outras estavam em sites bloqueados. A NOR 704 e a NBR 15290 são normas de TV: servem de referência, mas não são obrigação para jogos.*

---

## 3. Bichos e nomes

### O que decidimos / recomendamos

1. **[Feito] A vaca se chama Valu.** No VLibras, "Vivi" virava o verbo MORAR. "Valu" continua sendo lido como nome ("OI EU VALU VACA"), começa com "va", como "vaca", e a fala e o vídeo de Libras (soletrando V-A-L-U) já foram regravados. Não usar o bordão "Valeu, Valu", porque o VLibras traduz como o verbo VALER.

2. **[Decidido] Manter 25 dos 26 bichos como estão; a vaca continua e só mudou de nome.** Os bichos atuais têm som inicial claro e sílabas simples (ta-tu, fo-ca), e 19 deles têm sinal no dicionário do VLibras. Para os 7 que são soletrados (iguana, narval, xexéu, quati, kiwi, wombat e yak), não há opção claramente melhor: a naja assusta, o quero-quero vira o verbo QUERO no VLibras e "coala" se escreve com C.

3. **[Decidido] Y: manter o yak e não trocar por yorkshire.** A pesquisa recomendava o yorkshire, mas a conferência mostrou um problema: com uma palavra de 9 letras, o Y perderia a atividade Ditado, que exige palavra de até 6 letras. Além disso, a criança diria "cachorro", que é palavra do C e que o VLibras também sinaliza como CACHORRO.

4. **[Recomendado] Corrigir o artigo: "o yak" no lugar de "a yak".** Em português o bicho é masculino ("o iaque"). A escrita continua "yak", porque "iaque" começa com I e não serviria para o Y. São 1 fala, 1 vídeo de Libras e um ajuste nos dados (`letras.json`). Antes de gravar, a frase nova precisa passar pelo teste do VLibras (ver pergunta 7, sobre a Yuki).

5. **[Recomendado] Trocar o nome do quati, hoje Quico (Q).** "Quico" e "Kiko" (o kiwi, do K) têm o mesmo som e moram no mesmo bairro (Lago dos Visitantes), então só pelo áudio a criança não distingue os dois. "Quico" também lembra o personagem do Chaves (associação não verificada). A troca segue o mesmo processo usado com a Valu.

6. **[Recomendado] Fazer um teste de nomeação de figuras antes de qualquer troca.** Mostrar a figura de cada bicho, sem o nome, para 5 a 10 crianças de 4 a 7 anos (com autorização dos pais) ou para 2 ou 3 professoras, e anotar se dizem o nome certo. Hoje, o quanto cada bicho é conhecido é só uma estimativa, sem fonte.

7. **[Recomendado] Todo nome novo passa pelo VLibras e, no fim, por um consultor surdo.** O teste no VLibras é grátis e já descartou Vera, Violeta, Vitória e Vali. Mas quem dá a palavra final é uma pessoa surda ou um intérprete de Libras (TILS). O mesmo vale para os sinais-nome dos 26 personagens e para as descrições dos bichos sem sinal (por exemplo, o narval como "unicórnio do mar"). Nada disso pode ser feito por IA.

8. **[Desejável] Apresentar os bichos menos conhecidos com curiosidades.** A animação com voz no mapa e as histórias podem contar, por exemplo, que o wombat faz cocô em cubinhos ou que o xexéu imita o canto de outras aves. Cada fato precisa de fonte confiável (ICMBio, museu) antes de virar fala ou música, e nenhum foi conferido ainda.

### Custos

Nesta parte não há nada para comprar.
- As falas novas ("o yak" e o novo nome do quati) gastam poucos créditos do plano pago do ElevenLabs.
- O consultor surdo entra na consultoria da Fase 1 de Libras (estimada em R$ 7–20 mil) e precisa entrar antes da gravação com pessoa.
- O teste de nomeação, com uma escola parceira, e os testes no VLibras são grátis.
- As curiosidades já entram na produção de histórias e músicas.
- A busca de marca no INPI deve ser feita antes do uso comercial (sem valor confirmado).

### Riscos

1. **Não há fonte sobre quanto cada bicho é conhecido.** Os sites de consulta (Wikipédia, Priberam, Planalto, SciELO) estavam bloqueados, então "o bicho mais conhecido da letra" é só uma estimativa. Também não comparamos opções que têm sinal, como tigre, formiga, onça, porco e urubu. O teste de nomeação resolve isso.
2. **O VLibras não é a Libras inteira.** Um sinal fora do dicionário do VLibras pode existir em outros dicionários (o do INES não foi consultado), e o tradutor pode mudar com o tempo. A validação final é do consultor surdo.
3. **Mudar tarde custa caro.** Trocar um nome ou um bicho depois do 3D, das músicas e da gravação de Libras com pessoa multiplica o retrabalho. O nome do quati e o artigo do yak precisam estar decididos antes de fechar o roteiro.
4. **Os nomes podem lembrar outras coisas.** Valu lembra "valeu" e é apelido de Valentina e Valéria. Quico lembra o Chaves. "Xuxu" (o xexéu) pode lembrar a Xuxa, que tem sinal de famosa no VLibras (isso não foi testado). Nenhum nome passou por busca de marca no INPI.

**Perguntas desta área:** 7.

### Fontes

1. VLibras, UFPB/Governo Federal (2026, consulta). Lista de sinais do dicionário VLibras (24.220 entradas) — https://dicionario2.vlibras.gov.br/bundles — conferida
2. VLibras, UFPB/Governo Federal (2026, consulta). Tradutor de português para Libras escrita (testes com Vivi, Valu, Quico e Yuki) — https://traducao2.vlibras.gov.br/translate — conferida
3. VLibras, UFPB/Governo Federal (2026, consulta). Sinal VACA no acervo de sinais — https://dicionario2.vlibras.gov.br/static/BUNDLES/2018.3.1/WEBGL/BR/VACA — conferida
4. VLibras, UFPB/Governo Federal (2026, consulta). IGUANA não existe no acervo (o mesmo vale para NARVAL e QUATI) — https://dicionario2.vlibras.gov.br/static/BUNDLES/2018.3.1/WEBGL/BR/IGUANA — conferida
5. Projeto Alfabicho (2026). Auditoria de Libras (palavras soletradas, Vivi vira MORAR, KIWI é a fruta) — file:///home/user/JogoDasSilabas/Docs/auditoria_libras.md — conferida
6. Projeto Alfabicho (2026). Regra do Ditado (precisa de uma palavra de até 6 letras) — file:///home/user/JogoDasSilabas/Assets/_Project/Scripts/Core/Dominio.cs — conferida
7. Projeto Alfabicho (2026). Dados das letras (Y escrito como "a yak") — file:///home/user/JogoDasSilabas/Assets/_Project/Resources/Data/letras.json — conferida
8. Projeto Alfabicho (2026). Lista de falas da Nandinha — file:///home/user/JogoDasSilabas/Docs/lista_voz.json — conferida
9. Projeto Alfabicho (2026). Cidade Alfabicho (Quico e Kiko no Lago dos Visitantes) — file:///home/user/JogoDasSilabas/Docs/CidadeAlfabicho.md — conferida
10. Pompéia, Miranda e Bueno (provavelmente 2001; a pesquisa citou 2003). A set of 400 pictures standardised for Portuguese — link não registrado na pesquisa — não conferida (site bloqueado na pesquisa)

---

## 4. Músicas originais por letra

### O que decidimos / recomendamos

1. **[Decidido; piloto feito] Produzir no ElevenLabs Music v2.5, na conta da Delumo, com plano pago.** A música "Bia, a baleia" (letra B, 75 s) saiu com a letra exata e custou 1.125 créditos (cerca de US$ 0,41). A 2ª versão falhou por falta de saldo, e só o plano pago permite uso comercial.
   - O Suno fica só para um teste A/B no piloto.
   - O Higgsfield serve só para rascunho, porque os direitos no plano "standby" não foram verificados.
   - O Udio está fora: os downloads estão desligados desde outubro de 2025.

2. **[Recomendado] Aprovar a Bia de ouvido antes do lote e só escrever as outras 25 letras com os bichos e os nomes fechados.** Música feita antes disso vira retrabalho. A Valu já está decidida, e o Y continua sendo o yak. A correção do artigo para "o iaque/yak" e o novo nome do quati Quico ainda são sugestões, e qualquer troca passa antes pelo teste de nomeação de figuras com crianças (ver Bichos). A pesquisa ainda citava narval, wombat, yak, kiwi e xexéu como possíveis trocas, mas vale a decisão de manter os bichos.

3. **[Feito no piloto] Letras no modelo do próprio jogo.**
   - As frases são as mesmas do jogo ("Eu sou a letra B!", "O B faz ba, be, bi, bo, bu").
   - Só entram palavras do banco da letra e só o som ensinado na fase.
   - O refrão se repete 3 vezes, há rima e aliteração (BNCC EI03EF02), uma sílaba por batida e a sílaba forte no tempo forte ("ba-LEI-a").
   - K, W e Y têm poucas palavras e ganham só um jingle curto.

   *Por quê:* o ganho da música na consciência de sílabas e rimas é pequeno, mas real, e cresce com a repetição; por isso a estrutura é previsível. A pesquisa punha o R entre os sons prolongados ("rrrr"), mas vale o jogo, que ensina o R por sílabas (ra, re, ri, ro, ru).

4. **[Recomendado] Conferir a pronúncia em duas etapas. Se a IA errar, a Nandinha dá o modelo do som.**
   - Primeiro, a transcrição automática do ElevenLabs, que marca o tempo de cada palavra, aponta palavra trocada ou engolida.
   - Depois, uma fonoaudióloga ou professora alfabetizadora confere numa ficha a sílaba forte, as vogais abertas e fechadas, o "ão", o R e o S.
   - Conte com 3 a 4 tentativas por música.

   A pesquisa propõe um dueto: o bicho canta e a tutora fala "ba, be, bi, bo, bu" numa pausa, para a pronúncia ser igual à das atividades. No piloto a Bia cantou tudo sozinha. A revisão deve olhar também o verso "B, B, B, de baleia", que repete o nome da letra em série.

5. **[Decidido] Modo Calmo: música de fundo desligada. [Recomendado] Canção só a pedido, com pergunta antes, numa versão calma já pronta.** O jogo na web não consegue suavizar o som na hora, então a versão calma precisa sair pronta: mesma letra e mesma ordem, mais lenta, sem bateria, sem sons de susto e sem final forte. Esses parâmetros não têm fonte. O piloto já saiu suave (cerca de 92 batidas por minuto, volume estável, sem sustos), então um profissional de TEA decide se uma versão só serve para os dois modos.

6. **[Decidido: nunca IA. A decidir: orçamento] Libras nas músicas com roteiro próprio, feito e validado por pessoas surdas.** "Ba, be, bi, bo, bu" cantado, rima e aliteração não têm equivalente em Libras. Por isso a versão em Libras não traduz a letra: mostra o sinal do bicho, a palavra escrita e a datilologia, com legenda sempre visível. A gravação é feita junto com a Fase 1, pelo tradutor-ator ou por artista surdo, e custa R$ 8–26 mil à parte da Fase 1. Se você não aprovar esse gasto, as músicas ficam com o avatar VLibras como reserva, como prevê hoje o plano da Cidade Alfabicho.

7. **[Recomendado] No jogo: canal de som próprio para as canções, carregamento por região sem chamar serviços de fora, e boca e karaokê sincronizados.**
   - No canal da música de fundo, a canção sairia baixa e abaixaria toda vez que a tutora falasse.
   - As cerca de 78 faixas (26 músicas × 3 versões) não podem pesar no carregamento inicial, que já tem uns 115 MB. Elas ficam em pacotes por região, guardados junto com o jogo (ver Unity, item 8).
   - O tempo de cada palavra, que já move as 8 bocas da Valu no piloto, pode acender as sílabas do karaokê e fazer o bicho cantar com a boca certa.
   - A pesquisa sugeria baixar as faixas pela internet na hora de jogar; isso fica de fora pela regra de privacidade e funcionamento offline.

8. **[Recomendado] Direitos: letra escrita por uma pessoa, com contrato de cessão para a Delumo, e versão final gerada só com plano pago ativo.**
   - A Lei 9.610/98 (art. 11) só reconhece pessoa física como autora. A melodia feita por IA provavelmente não tem proteção autoral.
   - O que sai no plano gratuito não vira comercial depois de assinar. Por isso o piloto da Bia vale como teste; a versão final sai no plano pago.
   - Guardar o comprovante (data, plano e número da geração), os termos da época e um diário de criação.
   - Pedir à ElevenLabs confirmação por escrito de que um jogo educativo independente não entra na exceção "Studio Games".
   - Registrar as letras na Biblioteca Nacional é opcional.

### Custos

Os planos estão na tabela de compras (ElevenLabs Creator recomendado; Starter como mínimo; Pro só com muitas refações). Outros números desta área:
- O piloto "Bia, a baleia" gastou 1.125 créditos (cerca de US$ 0,41).
- As 26 músicas, com uma versão de cada, gastam cerca de 30 mil créditos, mais as refações.
- Os rascunhos no Higgsfield custam 8,72 créditos por 60 s (uma variação).
- O Suno Pro, só para o teste A/B, custa US$ 10/mês.
- Fonoaudióloga ou alfabetizadora, profissional de TEA, contrato de cessão, registro na Biblioteca Nacional e cantora ou produtor humano não têm valor confirmado.

- Os preços da ElevenLabs e do Suno vieram de trechos de busca, porque os sites oficiais estavam bloqueados. Confira a página de preços antes de assinar.
- **Conta de volume (feita a partir da pesquisa e do piloto, a confirmar):**
  - A pesquisa estima uns 330 minutos de geração no projeto todo, somando tentativas, versões calmas e correções.
  - No ritmo do piloto (1.125 créditos por 75 s, uns 900 por minuto), isso dá perto de 300 mil créditos: 2 a 3 meses de Creator ou 1 mês de Pro.
  - A pesquisa previa só 1 a 2 meses de Creator.
  - Os "US$ 50" que ela cita usam o preço por minuto do acesso direto (API), não o da assinatura, e não valem como custo do projeto.

### Riscos

1. **Dicção da IA em português do Brasil.** A "qualidade nativa em português" é uma afirmação da própria ElevenLabs, sem teste independente. A melodia pode deslocar a sílaba forte, enfraquecer o "ão", trocar R e S ou misturar o nome da letra com o som dela. *Como reduzir:* revisão em duas etapas e a fala da Nandinha no lugar do trecho errado.
2. **Recursos ainda não testados.** O conector não mostra três recursos citados pela pesquisa: montar a música por seções com tempo exato, refazer só um trecho e separar a voz dos instrumentos. Se eles só existirem no site do ElevenLabs ou no acesso direto, o dueto e o karaokê dão mais trabalho. É preciso testar no piloto antes de prometer.
3. **Direitos e termos que mudam.** Os termos da ElevenLabs e do Suno mudaram em 2026, e a exceção "Studio Games" não foi confirmada. Também não se sabe o plano atual da Delumo na ElevenLabs, porque o conector pediu nova autorização.
4. **Modo Calmo e Libras sem validação.** Os números da versão calma (andamento, volume, sem percussão) são regra de projeto, sem fonte. Sons de susto podem incomodar crianças com sensibilidade auditiva, e a canção pode ser rápida demais para sinalizar. Isso precisa ser validado com um profissional de TEA e com pessoas surdas.

**Perguntas desta área:** 3, 6 e 7.

### Fontes

*A rede bloqueou quase todos os sites durante a pesquisa. Das 33 fontes, só 4 foram conferidas: 2 pelos conectores e 2 por arquivos do próprio projeto.*

1. ElevenLabs (2026). Music v2.5 model — https://elevenlabs.io/blog/music-v2-5-model — não conferida (site bloqueado na pesquisa); o conector confirmou que o modelo existe
2. ElevenLabs (2026). Composition plans — https://elevenlabs.io/docs/eleven-api/guides/how-to/music/composition-plans — não conferida (site bloqueado na pesquisa)
3. ElevenLabs (2026). Eleven Music Model-Specific Terms — https://elevenlabs.io/eleven-music-model-specific-terms — não conferida (site bloqueado na pesquisa)
4. ElevenLabs (2026). Preços da API — https://elevenlabs.io/pricing/api — não conferida (site bloqueado na pesquisa)
5. ElevenLabs (2026). Catálogo do nó Music e da transcrição Scribe, lido pelo conector em 13/12/2026 — sem URL pública — conferida
6. Gordon, Fehd & McCandliss (2015). Treino musical e consciência fonológica: meta-análise, Frontiers in Psychology — https://pmc.ncbi.nlm.nih.gov/articles/PMC4664655 — não conferida (site bloqueado na pesquisa)
7. Degé & Schwarzer (2011). Música x treino fonológico em pré-escolares, Frontiers in Psychology — https://pmc.ncbi.nlm.nih.gov/articles/PMC3121007 — não conferida (site bloqueado na pesquisa)
8. Cardoso-Martins, Resende & Rodrigues (2002). Nome das letras e relação letra-som, Reading and Writing — https://doi.org/10.1023/A:1015213514722 — não conferida (site bloqueado na pesquisa)
9. Profez (2018). BNCC EI03EF02, resumo de terceiros (falta conferir no documento oficial do MEC; mesma fonte da Base pedagógica, fonte 10) — https://profez.com.br/bncc/educacao-infantil/escuta-fala-pensamento-imaginacao/criancas-pequenas/ei03ef02 — não conferida (site bloqueado na pesquisa)
10. INPI (2024). Direitos autorais e obras geradas por IA, citando o art. 11 da Lei 9.610/98 (usar só para o art. 11) — https://www.gov.br/inpi/pt-br/servicos/programas-de-computador/Direitosautoraiseobrasgeradas.pdf — não conferida (site bloqueado na pesquisa)

---

## 5. Arte, 3D e animação

### O que decidimos / recomendamos

1. **[Feito] Fichas de personagem feitas com o Nano Banana 3 (pilotos da Valu, da Bia e da Pipoca).** Ele venceu o Nano Banana Pro e o Seedream 5 Pro. Manteve o estilo de livro ilustrado, acertou as costas e deixou o fundo branco, por 0,75 crédito por imagem 2K.
   - Cada ficha aprovada passa a ser a "fonte da verdade" para cenários, vídeos e, se houver, 3D.
   - A pesquisa sugeria o Seedream como caminho principal, mas o piloto mostrou o Nano Banana 3 melhor.
   - Atenção: ele só faz imagens. Não cria modelo 3D nem animação.
   - **[A fazer]** As outras fichas só começam depois que os nomes estiverem fechados. Ainda faltam o novo nome do quati Quico e o teste de nomeação com crianças.

2. **[Feito] Bicho falando no mapa: só a boca muda, dentro do próprio jogo (piloto da Valu).** Basta uma folha de 8 bocas por bicho (0,75 crédito) e o tempo de cada palavra que o ElevenLabs devolve, e isso serve para todas as falas. Fica barato, funciona sem internet, pesa quase nada e pode ficar parado no Modo Calmo. A pesquisa recomendava bicho em 3D ou vídeo gerado (Intone, cerca de 5.600 créditos para 27 falas). Seguimos o piloto porque é mais simples e reaproveita a fala de apresentação de cada bicho, que já tem clipe de Libras.

3. **[A fazer] Cenários e mapa: comparar as duas formas em um bairro só (Rio das Bolhas) antes de fazer os 7.**
   - De um lado, imagens do Nano Banana 3.
   - Do outro, imagens feitas no 3D Jutsu do Higgsfield, que é um Blender na nuvem e não gasta créditos.
   - Fica a opção que alinhar melhor as camadas (fundo, meio e frente) e os 3 estágios de evolução pelo menor custo.

   A pesquisa apostava só na IA, mas a checagem mostrou que o Nano Banana 3 não separa camadas nas ferramentas que temos.

4. **[A fazer] Vídeos de chegada: a imagem aprovada do bairro é o primeiro quadro, e as fichas servem de referência.**
   - **[Decidido]** O vídeo sai do HappyWan, no ElevenLabs, o mesmo modelo dos 9 vídeos atuais.
   - No HappyWan, o primeiro quadro não combina com imagens de referência. Por isso o Nano Banana 3 faz o primeiro quadro (o bicho no bairro, a partir da ficha aprovada), e o HappyWan anima a partir dele.
   - O som do gerador fica desligado, porque a música e os efeitos são do jogo.
   - No Modo Calmo, o vídeo só toca depois da pergunta, como já foi decidido.

5. **[Decidido em 14/12/2026] Visual 3D de pelúcia, em imagens (sem modelo 3D).** A Delumo aprovou o estilo 3D de pelúcia para personagens, cenários, figuras das palavras e interface. Tudo sai do Nano Banana 3 no ElevenLabs como imagem, e a animação é feita no jogo com quadros: cada bicho tem boca aberta, boca fechada, olhos fechados, comemora e pensando (o `Vivo` pisca e reage ao acerto e ao erro; desde 15/12/2026 os bichos não falam, só a Pipoca). A Pipoca tem 9 poses, mais piscar e boca. Não há modelo 3D nem esqueleto, então o jogo continua leve. A arte nova fica no ramo `arte-3d` até tudo estar pronto. Os 9 vídeos de história continuam em 2D até nova decisão.

   O texto abaixo era o plano anterior, para o caso de personagens 3D de verdade:

   **[Substituído] Personagens em 3D só se forem mesmo necessários, e só depois do piloto.**
   - Se houver 3D, os bichos ficam em pé como mascotes sempre que der, com exceção de baleia, narval e aves.
   - Nesse caso, a IA gera um modelo leve (Hyper3D Low Poly, o único no Higgsfield com esqueleto de quadrúpede e de ave), e o acabamento é feito no Blender com o Rigify, que é grátis.
   - O Auto-Rig Pro (~US$ 50) só entra se o Rigify der trabalho demais.

   A pesquisa partia de personagens 3D, mas com a boca resolvida em 2D o Blender só entra se for necessário.

6. **[Decidido] Créditos: uma conta só, a do ElevenLabs.** Ver "Orçamento de créditos do ElevenLabs" no começo do documento. O Higgsfield não precisa de recarga nem de plano.

7. **[Decidido] Jogo leve e sem internet durante a partida.** O jogo continua no Unity 6.6 com o modo gráfico Built-in, sempre na mesma versão, e sem nenhum plugin pago. Se houver personagem 3D, ele tem até 2 MB e nenhum pelo de verdade. Os vídeos ficam fora do pacote inicial e só carregam quando tocam, como os atuais. Isso protege o PC da escola, o projetor e o tablet, e cumpre a regra de privacidade e de funcionar sem internet.

8. **[Decidido] Direitos, origem das artes e limites.**
   - As artes finais são geradas só em planos pagos, e uma planilha registra o modelo, a data e o pedido de cada arte final.
   - Atenção: as fichas do piloto saíram na área "standby", cujos direitos de uso comercial ainda não foram verificados (ver Músicas, item 1). Confirme isso antes de usar essas fichas como finais.
   - O estilo é descrito em palavras, sem citar "Pixar", que é marca da Disney.
   - A HeyGen fica de fora, inclusive os avatares dela que aparecem dentro do ElevenLabs.
   - Nenhuma imagem ou vídeo de IA faz sinal de Libras: toda fala nova passa pelo fluxo de Libras validado por pessoas.

### Custos

> Esta tabela é da pesquisa, com preços do Higgsfield. Com a decisão de gerar tudo no ElevenLabs, vale o "Orçamento de créditos do ElevenLabs". A tabela fica só para comparação.

O custo por peça no Higgsfield era este:

| Peça | Custo | Situação |
|---|---|---|
| Ficha de personagem (Nano Banana 3, 2K) | 0,75 crédito por imagem; a pesquisa estimou cerca de 245 créditos para os 27 personagens, contando refações | Sim |
| Folha de 8 bocas por bicho (fala no mapa) | 0,75 crédito por bicho | Sim |
| Cenários e mapa feitos por IA (Nano Banana 3, 4K) | 2 créditos por imagem; cerca de 130 créditos no total (estimativa otimista, sem retoques) | Só se vencer a comparação |
| Cenários feitos no 3D Jutsu | 0 crédito, segundo o fornecedor | Só se vencer a comparação |
| Rascunho de vídeo de chegada (Kling 4.0) | 18,75 créditos por 5 s | Não (serve para economizar) |
| Vídeo de chegada final (Seedance 2.5, 6 s) | 42 créditos em 720p ou 96 em 1080p; cerca de 1.100 créditos para os 9 vídeos em 720p (perto de US$ 88 em recarga) | Sim |
| Fala no mapa em vídeo gerado (Intone) | cerca de 5.600 créditos para 27 falas (perto de US$ 450) | Não (trocada pela folha de bocas) |
| Geração de modelos 3D (Hyper3D Low Poly ou Meshy) | sem valor confirmado (medir no piloto) | Só se houver 3D |

### Riscos

1. **O bicho mudar de cara entre a ficha, o cenário, o vídeo e o 3D.** Mesmo com referências, os geradores alteram o personagem. Toda arte final precisa ser conferida contra a ficha aprovada, e os vídeos, quadro a quadro.
2. **Camadas e estágios do cenário desalinhados.** Se os cenários vierem da IA, cada camada e cada estágio sai de uma geração diferente e pode não se encaixar. É por isso que existe a comparação no Rio das Bolhas.
3. **Dinheiro e termos de uso.** O saldo atual não cobre a fase de vídeo, e o ElevenLabs ficou sem saldo. Ninguém conferiu ainda os termos comerciais do Higgsfield e do ElevenLabs para um jogo vendido a escolas, e isso precisa ser lido antes de produzir em escala.
4. **Bocas difíceis e computador fraco.** Bichos com bico ou focinho comprido (pato, kiwi, xexéu, baleia, narval) não falam como os outros: a saída é só abrir e fechar o bico ou a boca. Arte pesada (pelo, texturas grandes, 3D) deixa o jogo travado no PC da escola. É preciso medir no piloto, com a meta de 30 quadros por segundo ou mais.

**Perguntas desta área:** 2, 5 e 6.

### Fontes

1. Google (2026). Nano Banana 3 brings precise creative control to your images — https://blog.google/innovation-and-ai/models-and-research/gemini-models/nano-banana-3/ — não conferida (site bloqueado na pesquisa)
2. Higgsfield (2026). Catálogo de modelos e roteiros /character-sheet, /photo-to-3d-model e /3d-jutsu, consultados pelo conector em 13/12/2026 — sem URL pública — conferida
3. Higgsfield (2026). Cotações, saldo e tabela de planos, consultados pelo conector em 13/12/2026 — sem URL pública — conferida
4. ElevenLabs (2026). Catálogo Creative e guias dos modelos, consultados pelo conector em 13/12/2026 — sem URL pública — conferida
5. ElevenLabs (2026). Create speech with timing — https://elevenlabs.io/docs/api-reference/text-to-speech-with-timestamps — não conferida (site bloqueado na pesquisa)
6. Blender Foundation (2026). Rigify: Basic Usage, Manual 5.0 — https://docs.blender.org/manual/en/5.0/addons/rigging/rigify/basics.html — não conferida (não aberta na pesquisa)
7. Adobe (2026). Mixamo FAQ — https://helpx.adobe.com/creative-cloud/faq/mixamo-faq.html — não conferida (não aberta na pesquisa)
8. Unity Technologies (2026). Optimize Web platform for mobile — https://docs.unity3d.com/Manual/web-optimization-mobile.html — não conferida (site bloqueado na pesquisa)
9. Unity Technologies (2023). Video overview, Manual 2023.1 — https://docs.unity3d.com/2023.1/Documentation/Manual/Video.html — não conferida (site bloqueado na pesquisa)
10. Superhive (2026). Auto-Rig Pro — https://superhivemarket.com/products/auto-rig-pro — não conferida (não aberta na pesquisa)

---

## 6. Base pedagógica e referências

O núcleo do jogo tem o apoio mais forte que existe: o som da letra, juntar sons, caçar o som inicial, ler palavras e o ditado. Esse apoio vem das meta-análises do National Reading Panel sobre o ensino fônico sistemático (ensinar de forma planejada a relação entre letras e sons), das fases de leitura de Ehri e das habilidades EF01LP05 a EF01LP10 da BNCC. Algumas coisas são escolhas nossas de projeto, sem estudo direto: a ordem exata das letras, os números do motor adaptativo e as porcentagens da Missão do Dia. As novidades (músicas, animação no mapa e Modo Calmo) se apoiam no currículo e em princípios gerais, mas há pouca prova de que melhorem a leitura. **Atenção:** nenhuma fonte desta área pôde ser aberta na verificação, porque a rede bloqueou os sites. Tudo o que está abaixo ainda precisa ser conferido antes de ir para o site.

### O que decidimos / recomendamos

1. **[A fazer] Citar a política e o currículo certos.**
   - Citar primeiro a BNCC e o Compromisso Nacional Criança Alfabetizada (Decreto 11.556/2023). A PNA (Decreto 9.765/2019) foi revogada e só pode aparecer como referência histórica.
   - Corrigir no GDD e no GAMEBOOK os códigos trocados:
     - a EF02LP08 está descrita como "correspondência som-letra", mas tudo indica que trata de separar palavras ao escrever frases;
     - a EF01LP09 está descrita como "separar em sílabas", mas isso é a EF01LP06.
   - Acrescentar EF01LP10, EI03EF02 e EI03EF09.

   *Por quê:* citar política revogada ou código errado tira a credibilidade com professores e secretarias.

2. **[A fazer] Uma ficha de fundamentação para cada conteúdo novo.**
   - Vale para cada música, animação do mapa e ajuste do Modo Calmo.
   - A ficha traz letra-alvo, som trabalhado (fonema, sílaba ou rima), código BNCC, fonte, texto exato e quem revisou.
   - Quem revisa: pedagoga alfabetizadora e fonoaudióloga; na Libras, intérprete ou pessoa surda fluente. Sinal gerado por IA, nunca.

   *Por quê:* música e animação só ensinam quando estão ligadas a um objetivo. Sem isso, só distraem.

3. **[Piloto feito] Músicas como reforço, no modelo atual do jogo.** A letra trabalha sílabas e rimas e usa só palavras do banco da letra (ver Músicas, item 3). A música é reforço e motivação, não atividade principal, porque sozinha ela ajuda pouco na leitura. *Divergência:* a verificação citou um estudo com crianças brasileiras (Sargiani, Ehri & Maluf, 2018) a favor de juntar som e vogal (/b/ + /a/ = BA). Como a pedagogia não muda, isso fica só como pergunta para a especialista (pergunta 3).

4. **[Piloto feito] Animação com voz do bicho no mapa.** A animação reaproveita a fala de apresentação que cada bicho já tem, já revisada e com clipe de Libras, e a boca troca no ritmo da voz. Mantemos a regra de ouro: quando o bicho fala "do jeito dele", a tutora repete a forma correta. *Por quê:* a pesquisa só apoia animação que mostra o que está sendo dito. Enfeite que se mexe à toa tira a atenção. No Modo Calmo, a animação pode ficar parada.

5. **[Feito] Modo Calmo muda só a apresentação (ver seção 1).**
   - **[A fazer]** Corrigir o GAMEBOOK, que ainda diz "modo calmo por padrão".
   - *Divergência:* a pesquisa também propunha começar com 2 opções, e a verificação queria a música ligada em volume baixo. Vale a decisão: só apresentação, música de fundo desligada e canções quando a criança escolher.

6. **[Decidido] Bichos: manter e testar antes de trocar (ver seção 3).** O bicho-letra só ajuda se a criança reconhece o bicho e se o nome começa claramente com o som da letra. *Divergência:* a pesquisa apontou narval, xexéu, wombat, yak, kiwi, quati e iguana como pouco conhecidos. A decisão é mantê-los até o teste de nomeação mostrar o contrário.

7. **[A fazer] Nomes honestos das atividades no Painel do Professor; a atividade em si não muda.**
   - "Leitura mágica" é decodificação de palavras soltas (ler juntando os sons das letras), não fluência, que é ler um texto com precisão e ritmo.
   - "Memória" deixa de se chamar "leitura global" e passa a "reconhecimento de palavras já decodificáveis".
   - A Sondagem passa a aparecer como "nível estimado; confirme com uma sondagem de escrita espontânea".

   *Por quê:* evita críticas de especialistas. A Sondagem automática não é um teste validado.

8. **[Recomendado] Página "Fundamentação" para professores e famílias.**
   - Uma página no site e uma aba "Sobre o método" no Painel, que funciona sem internet.
   - Conteúdo: o que o jogo ensina, por quê, códigos BNCC, política vigente e referências.
   - Inclui o aviso: "O Alfabicho complementa o professor; ainda não tem estudo próprio de eficácia."

   *Por quê:* dá credibilidade sem prometer o que não foi medido. Resultados de outros jogos, como GraphoGame e Escribo, não provam nada sobre o Alfabicho.

### Custos

Nesta área quase não há o que comprar. Corrigir política e códigos BNCC, refazer a conferência das fontes, fazer as fichas de fundamentação, o teste de nomeação e a página "Fundamentação" são trabalho interno e grátis. O gasto real é a revisão por especialistas (pedagoga e fonoaudióloga, Libras, validação do Modo Calmo), e a pesquisa não trouxe valor para isso. A tabela de compras também traz as historinhas por região, que dependem da sua aprovação, e o guia pedagógico em PDF, previsto só depois do piloto.

### Riscos

1. **Fontes sem conferência.** Nenhuma das 32 fontes abriu na verificação, e os códigos da BNCC vieram de sites secundários. O "Selo Alfabetização" (Decreto 12.191/2024) nem foi confirmado. Frases como "alinhado à BNCC" e "baseado em evidências" precisam ser comprovadas, por causa do Código de Defesa do Consumidor (art. 37) e da Resolução CONANDA 163/2014, ambos ainda a conferir.
2. **Prometer mais do que existe.** O Alfabicho não tem estudo próprio. GraphoGame e Escribo não servem de prova: parte dos estudos da Escribo foi feita pela própria empresa, e uma meta-análise de 2020 não achou efeito confiável do GraphoGame (a conferir). Sobre promessa terapêutica no Modo Calmo e a Anvisa, ver Modo Calmo, risco 1.
3. **Conteúdo novo que ensina errado ou só distrai.**
   - Música e animação sem um som-alvo viram enfeite.
   - O "jeito do bicho falar" pode ensinar um som errado.
   - O som-modelo do E ("É", aberto) não combina com "elefante", que começa com E fechado.
   - Letra feita só por IA pode ficar sem proteção de direito autoral no Brasil (a conferir). A letra final deve ter autor humano e contrato de cessão.
4. **Debate método fônico × letramento.** O método fônico, a psicogênese (Ferreiro & Teberosky) e o relatório federal RENABE são temas politicamente sensíveis, e o RENABE é contestado por pesquisadores. O jogo combina fônica com a Sondagem, e a página "Fundamentação" precisa explicar isso para não parecer contraditório.

**Perguntas desta área:** 1, 3 e 8.

### Fontes

*Nenhuma fonte abriu na verificação. O conteúdo bate com o que o verificador já sabia, mas ainda falta conferir no original.*

1. NICHD/NIH (2000). Report of the National Reading Panel: Findings and Determinations — https://www.nichd.nih.gov/publications/pubs/nrp/findings — não conferida (site bloqueado na pesquisa)
2. NICHD/NIH (2000). National Reading Panel, cap. 2, parte I: consciência fonêmica — https://www.nichd.nih.gov/sites/default/files/publications/pubs/nrp/Documents/ch2-I.pdf — não conferida (site bloqueado na pesquisa)
3. NICHD/NIH (2000). National Reading Panel, cap. 2, parte II: ensino fônico — https://www.nichd.nih.gov/sites/default/files/publications/pubs/nrp/Documents/ch2-II.pdf — não conferida (site bloqueado na pesquisa)
4. Ehri, Nunes, Stahl & Willows (2001). Meta-análise da fônica sistemática, Review of Educational Research 71(3) — https://journals.sagepub.com/doi/10.3102/00346543071003393 — não conferida (site bloqueado na pesquisa)
5. Camilli, Vargas & Yurecko (2003). Reanálise do National Reading Panel (contraponto: efeito menor) — https://epaa.asu.edu/index.php/epaa/article/download/243/369 — não conferida (site bloqueado na pesquisa)
6. AFT / Linnea Ehri (2005). Fases do desenvolvimento da leitura e escrita de palavras — https://aft.org/node/100431 — não conferida (site bloqueado na pesquisa)
7. Presidência da República (2023). Decreto nº 11.556, Compromisso Nacional Criança Alfabetizada — https://www.planalto.gov.br/ccivil_03/_ato2023-2026/2023/decreto/d11556.htm — não conferida (site bloqueado na pesquisa)
8. Presidência da República (2019). Decreto nº 9.765, PNA (revogada; só referência histórica) — https://planalto.gov.br/ccivil_03/_ato2019-2022/2019/decreto/D9765impressao.htm — não conferida (site bloqueado na pesquisa)
9. Profez (2018). BNCC EF01LP05, fonte secundária; conferir no PDF oficial do MEC — https://profez.com.br/bncc/lingua-portuguesa/1-ano/ef01lp05 — não conferida (site bloqueado na pesquisa)
10. Profez (2018). BNCC EI03EF02 (canções, rimas, aliterações), fonte secundária — https://profez.com.br/bncc/educacao-infantil/escuta-fala-pensamento-imaginacao/criancas-pequenas/ei03ef02 — não conferida (site bloqueado na pesquisa)

Ficaram de fora até serem conferidos:
- o Decreto 12.191/2024;
- um "artigo de reanálise" sem autor;
- a suposta divergência na base da Câmara, que foi um erro de leitura;
- as citações herdadas do GDD (Escribo, RENOTE, GraphoGame, Revista Brasileira de Alfabetização, Elefante Letrado).

Obras clássicas como Soares, Morais, Ferreiro & Teberosky, Capovilla, Dehaene, NCAEP 2020, WCAG 2.2 e o Decreto 5.626/2005 estão na pesquisa, mas sem link.

---

## 7. Unity, Blender e plugins

### O que decidimos / recomendamos

1. **[Decidido] Unity 6.6 no modo de desenho atual (Built-in), com a versão travada (6000.6.4f1).** A própria Unity marca os modelos de projeto Built-in como ultrapassados desde a 6.5 e diz que eles não existem mais na 6.7. Por isso não vamos atualizar a Unity no meio do projeto. Todo "material" visual novo, como a aparência de pelúcia, deve ser feito no editor visual da Unity (Shader Graph), que gera uma versão para o modo atual e outra para o modo novo (URP). Assim não é preciso refazer nada se um dia o jogo migrar.

2. **[Decidido] Nenhum plugin pago na Unity.** Os pacotes oficiais e grátis bastam: o Animator (já vem com a Unity) e a Timeline para montar as cenas, o Cinemachine para a câmera e o Unity Recorder só se alguma cena precisar virar vídeo. Cada cena com câmera precisa também de uma versão sem movimento, para o Modo Calmo.

3. **[Feito no piloto] Bicho falando no mapa: componente próprio que troca o sprite da boca (ver Arte, item 2).** A pesquisa recomendava outro caminho: o plugin grátis uLipSync, feito para bonecos 3D. Ficamos com a decisão do piloto, e o uLipSync passa a ser só reserva. **[A fazer]** O ElevenLabs dá o tempo por letra e por palavra, não por som. Por isso "ch", "lh", "nh" e as vogais nasais precisam de uma regra própria para escolher a boca.

4. **[Feito] Fichas com o Nano Banana 3 (ver Arte, item 1); 3D só por outros geradores.** O Nano Banana 3 só gera imagens. Se algum dia precisarmos de um boneco 3D, ele virá de outros geradores do Higgsfield (Hyper3D Rodin, Hyper3D Low Poly ou Meshy) e terá de ser limpo no Blender. O esqueleto automático do Meshy é humano, e o próprio catálogo avisa que animais podem ficar mal montados.

5. **[Decidido] Blender só se for necessário.**
   - Se precisarmos dele, o Rigify resolve: são esqueletos prontos que vêm grátis no Blender, com modelos de gato, lobo, cavalo, pássaro e tubarão.
   - O Auto-Rig Pro (pago, licença por pessoa) só vale a compra se alguém for montar à mão o esqueleto de muitos bichos.
   - A pesquisa punha o Blender no centro, para o mapa em maquete e o pelo renderizado. Seguimos a decisão de usar o Blender só se o piloto mostrar que ele faz falta.
   - **Regra fixa:** nenhuma animação feita por IA, nenhum esqueleto automático e nenhuma captura de movimento genérica vira sinal de Libras. A única exceção prevista é a Fase 2 de Libras: captura do próprio sinalizante surdo, limpa à mão e aprovada sinal por sinal por uma pessoa surda. O plugin grátis da Rokoko, por exemplo, serve só para danças.

6. **[A fazer] Ponte da IA com o Blender (Higgsfield Bridge): já está na sua conta, falta ligar.** Ela permite que a IA monte cenas e renderize dentro do seu Blender. Hoje o Blender aparece desconectado. Para ligar, abra o Blender no seu PC, abra o painel do Higgsfield e clique em **Connect**. Existe também o BlenderMCP (gratuito, feito pela comunidade), que é opcional e exige cuidado (ver Riscos).

7. **[Recomendado, ainda não instalado] Ponte da IA com a Unity: o programa oficial "unity", gratuito.** É o caminho que a Unity indica hoje para a IA trabalhar no editor (cenas, testes e geração do jogo). A ferramenta antiga do pacote AI Assistant foi descontinuada, e as alternativas da comunidade não são necessárias. Para funcionar, o projeto precisa de um pacote extra (com.unity.pipeline), e sua conta Unity tem de estar conectada. Antes de rodar o comando de instalação, confira-o na página oficial da Unity.

8. **[Decidido] Jogo leve e sem chamadas externas.** Vamos usar a compressão Brotli, retirar as partes do motor que o jogo não usa e dividir os arquivos por região, guardados junto com o jogo. Durante a partida o jogo não chama nenhum serviço de fora. Dividir os arquivos também evita o limite do Firefox, que não guarda arquivos acima de uns 50 MB. A pesquisa sugeria baixar conteúdo só quando a criança chega ao lugar (o recurso Addressables). Pela regra de privacidade e funcionamento offline, o carregamento por região fica local, e o tamanho máximo de download será definido no piloto.

### Custos

Tudo o que esta área usa é grátis: Unity Personal, Animator, Timeline, Cinemachine, Recorder, Shader Graph, o programa "unity", o componente próprio de troca de boca, Blender, Rigify, Geometry Nodes, uLipSync, lilToon, Unity Toon Shader, Higgsfield Bridge, BlenderMCP e Rokoko. Os pagos são opcionais e estão na tabela de compras.
- As folhas de bocas e as fichas no Higgsfield custam 0,75 crédito por imagem 2K. Para os 26 bichos (ficha + bocas), são cerca de 39 créditos sem refações. O saldo atual é de ~154 créditos.
- Os tempos das palavras usam créditos do ElevenLabs; o custo do alinhamento não foi confirmado.
- Gerar 3D pela ponte gasta créditos do Higgsfield.
- Ficaram sem confirmação, porque os sites estavam bloqueados: o preço do Auto-Rig Pro (estimativa da equipe: ~US$ 50, compra única), os termos da Asset Store, o limite de receita da licença Personal da Unity e o custo do alinhamento no ElevenLabs.

### Riscos

1. **Troca de versão da Unity.** Atualizar para a 6.7 provavelmente vai exigir migrar para o modo novo (URP). A checagem confirmou só a saída dos modelos de projeto, não a do modo atual inteiro, então o risco é provável, não certo. Materiais escritos à mão para o modo atual não funcionam no URP. *Para se proteger:* manter a versão travada e fazer tudo no Shader Graph com as duas versões.
2. **Desempenho nos PCs da escola.** No navegador, a Unity não usa os recursos de aceleração do processador (Burst e várias tarefas ao mesmo tempo). Analisar o áudio ao vivo, usar pelo em camadas ou muitos ajustes de animação pode deixar o jogo travando em notebooks com vídeo simples. A troca de boca por imagem reduz esse risco. Mesmo assim, é preciso medir no PC mais fraco, no projetor e no tablet.
3. **Licenças e direitos.** As amostras "Unity-chan" que vêm com o uLipSync e com o Unity Toon Shader não podem ir para o jogo. Modelos baixados do Sketchfab ou do Poly Pizza costumam exigir crédito ao autor (CC-BY); só o Poly Haven é livre de verdade (CC0). Os termos de uso comercial do que a IA gera (malhas e imagens) e os termos da Asset Store não foram lidos, porque os sites estavam bloqueados.
4. **Pontes de IA que mexem no seu computador.** O BlenderMCP executa comandos sem pedir senha, e o programa "unity" também pode executar código no projeto. Instale só a partir das páginas oficiais, use só no seu próprio computador e salve o trabalho antes de usar.

**Perguntas desta área:** 5.

### Fontes

1. Unity Technologies (2026). Programa oficial "unity" com ponte de IA (MCP) embutida — https://unity.com/install.sh — não conferida (site bloqueado na pesquisa; conteúdo lido na skill oficial da Unity instalada)
2. Unity Technologies (2026). Modelos de projeto Built-in depreciados na 6.5 e ausentes na 6.7 — https://public-cdn.cloud.unity3d.com/hub/prod/cli/ — não conferida (site bloqueado na pesquisa; trecho lido na skill oficial da Unity)
3. Unity Technologies (2026). Cinemachine, repositório oficial — https://github.com/Unity-Technologies/com.unity.cinemachine — conferida
4. Unity Technologies (2026). Unity Toon Shader (Built-in, URP e HDRP) — https://github.com/Unity-Technologies/com.unity.toonshader — conferida
5. ElevenLabs (2026). SDK oficial: Forced Alignment (tempo de cada letra e palavra) — https://github.com/elevenlabs/elevenlabs-python/blob/main/src/elevenlabs/forced_alignment/client.py — conferida
6. ElevenLabs (2026). SDK oficial: fala com tempo por letra (convert_with_timestamps) — https://github.com/elevenlabs/elevenlabs-python/blob/main/src/elevenlabs/text_to_speech/client.py — conferida
7. Blender (2026). Rigify: esqueletos de animais no código-fonte oficial — https://github.com/blender/blender/tree/main/scripts/addons_core/rigify/metarigs/Animals — conferida
8. Higgsfield (2026). Catálogo de modelos (Nano Banana 3, Rodin, Meshy, Hyper3D) — https://higgsfield.ai/mcp?tab=claude — conferida (pelo conector; a URL é a página do conector)
9. hecomi (última versão em 2024; consultado em 2026). uLipSync: licença MIT e uso no navegador — https://github.com/hecomi/uLipSync — conferida
10. ahujasid (2026). BlenderMCP: licença GPL-3.0, executa comandos sem senha — https://github.com/ahujasid/blender-mcp — conferida

---

## Próximos passos

1. **Assinar o plano pago do ElevenLabs.** O Creator é o recomendado. Antes, confira o preço e os termos, e peça por escrito a confirmação sobre a exceção "Studio Games". Responda às perguntas 3 e 6.
2. **Começar a Fase 0 de Libras:** revisão surda dos 225 vídeos e regravação do VLibras na taxa de quadros nativa. Confira também a licença do VLibras para uso comercial.
3. **Fazer o teste de nomeação de figuras** (5 a 10 crianças de 4 a 7 anos, com autorização dos pais, ou 2 a 3 professoras). Depois, decidir o novo nome do quati e o artigo do yak, sempre testando no VLibras.
4. **Congelar o roteiro:** bichos, nomes e falas do mapa, do Modo Calmo e da tela inicial. Só então fazer as fichas e as folhas de bocas dos outros bichos.
5. **Fechar o modelo das músicas.**
   - Aprovar a "Bia, a baleia" de ouvido, com fonoaudióloga ou pedagoga.
   - Fazer o teste A/B com o Suno.
   - Testar os recursos de seções, de refazer só um trecho e de separar a voz.
   - Depois, escrever as outras 25 letras, com autor humano e contrato de cessão, e gerar as versões finais no plano pago.
6. **Rodar o piloto visual.**
   - Assinar 1 mês de Creator no ElevenLabs e medir o custo real de 1 imagem (Nano Banana 3), 1 vídeo (HappyWan) e 1 música.
   - Fazer o piloto do Rio das Bolhas e de um vídeo de chegada no ElevenLabs.
   - Medir o desempenho no PC mais fraco, no projetor e no tablet.
   - Só então escolher um plano.
7. **Completar no jogo os ajustes decididos do Modo Calmo.** O cartão antes dos vídeos, a comemoração simples e o movimento reduzido já estão no jogo.
   - Faltam: alvos que não somem (depende da pergunta 1), a seta "Seguir", o cartão antes da animação com voz e das músicas, e a fala da Pipoca no cartão.
   - Unificar a chave antiga "sem pressa".
   - Adotar a checagem de flashes e o aviso "não é tratamento".
   - A agenda visual e a pausa entram se você aprovar.
8. **Corrigir a documentação e o Painel.**
   - Corrigir a política e os códigos BNCC no GDD, no GAMEBOOK, no site e no Painel, e tirar do GAMEBOOK o "modo calmo por padrão".
   - Renomear as atividades no Painel.
   - Criar as fichas de fundamentação antes de produzir músicas e animações.
9. **Preparar a Fase 1.** Pedir 3 cotações reais, montar a equipe surda e assinar o contrato antes de filmar: cessão com prazo, proibição de uso para IA e créditos na tela.
10. **Conferir e validar antes de publicar.**
    - Reabrir as fontes "não conferidas" e ler os termos comerciais do Higgsfield, do ElevenLabs e da Asset Store.
    - Validar o Modo Calmo com adultos autistas e profissionais antes de qualquer frase de "validado".
    - Publicar a página "Fundamentação".

## Perguntas em aberto

1. **Motor adaptativo (só muda com sua autorização).**
   - No Modo Calmo, o motor pode deixar de "descontar" a resposta certa que demorou? É a única mudança no motor que a revisão do Modo Calmo recomenda. Sem ela, dar mais tempo pode fazer o jogo achar que a criança sabe menos do que sabe.
   - O critério de "palavra decodificável" deve respeitar regras do português, como o S entre vogais (casa) e o L final (sol)?
2. **Modo Calmo com Libras e vídeo de chegada.**
   - O código já guarda o Modo Calmo na ficha da criança e o combina com Libras e Aprender Libras pelo Painel; só a tela inicial é uma escolha exclusiva. Confirma que uma criança surda e autista pode ter os dois?
   - Depois da pergunta, o vídeo de chegada deve ter uma versão calma própria (um segundo vídeo por bairro) ou virar a imagem do bairro com movimento suave (quase sem custo)? A pesquisa não achou diretriz que favoreça uma ou outra.
3. **Orçamento para pessoas.** Há verba e prazo para estes gastos?
   - A Fase 1 de Libras (R$ 35–90 mil, a confirmar com cotações).
   - A Libras das 26 músicas por artista surdo (mais R$ 8–26 mil).
   - A validação do Modo Calmo com adultos autistas e profissionais.
   - A revisão de dicção e pedagógica por fonoaudióloga e pedagoga (você já conhece alguém?). Essa revisão também decide o som-modelo do E e se as músicas mantêm o "ba, be, bi, bo, bu" ou passam a juntar som e vogal.

   Sem validação, lançamos o Modo Calmo sem nenhuma frase de "validado". Sem revisão de dicção, a Nandinha fala o "ba, be, bi, bo, bu" em todas as músicas.
4. **Região.** Em qual região do Brasil o jogo vai ser usado primeiro? A resposta define de onde vêm o consultor e o revisor surdos.
5. **2D ou 3D, e o PC mais fraco.**
   - Os bichos ficam em 2D, como no piloto, ou vão para 3D (danças, cena de chegada)? Se forem para 3D, ficam em pé como mascotes (pelúcia com camiseta), menos baleia, narval e aves?
   - Quem trabalha no Blender: você, um artista contratado ou a IA pela ponte do Higgsfield?
   - No futuro, você quer um personagem 3D sinalizando (Fase 2, com a Pipoca redesenhada com mãos de 5 dedos)?
   - Qual é o PC de escola mais fraco em que o jogo precisa rodar (processador, placa de vídeo e memória)?
6. **Contas e teto de gasto.**
   - Qual é o plano da Delumo hoje no ElevenLabs? As músicas serão publicadas fora do jogo (YouTube, Spotify, apresentações em escolas)? Isso decide entre Starter e Creator e o cuidado com a exceção "Studio Games".
   - Qual é o teto de gasto por mês no ElevenLabs (Creator, US$ 22, ou Pro, US$ 99)?
7. **Bichos e vozes.**
   - Aprova trocar o nome do quati Quico? Se sim, preparo 3 opções com Q, com som diferente de "Kiko" e já testadas no VLibras.
   - Na correção do yak, a Yuki continua menina ("Eu sou a Yuki, o yak!") ou vira menino ("Eu sou o Yuki, o yak!")?
   - Há uma escola parceira para o teste de nomeação? E, se as crianças não reconhecerem algum bicho, você aceita reabrir a troca só desse bicho?
   - Cada bicho canta com voz própria (26 vozes desenhadas, nunca clonadas de criança real) ou todos usam uma voz única, como a Valu, que hoje fala com a voz da Nandinha?
8. **Historinhas e conferência das fontes.**
   - Criamos as historinhas por região (narradas, com palavras do banco) ou tiramos essa promessa do GAMEBOOK e do GDD?
   - Pode liberar na rede da sessão os sites gov.br, planalto.gov.br e basenacionalcomum.mec.gov.br, para conferir as fontes antes da página "Fundamentação"?

## Nota sobre as fontes

A pesquisa marcou cada fonte como **conferida** ou **não conferida**. Conferida quer dizer que a fonte foi aberta e lida, pelo conector, no repositório oficial ou nos arquivos do projeto. Durante a pesquisa, a rede bloqueou muitos sites oficiais (gov.br, planalto.gov.br, NCBI/PMC, W3C, Apple, páginas de preço), e a cota de buscas acabou. O conteúdo dessas fontes veio de trechos de resultados de busca e do conhecimento prévio do verificador.

Situação por área:

| Área | Conferidas |
|---|---|
| Modo Calmo | 0 das 10 listadas |
| Libras | 1 das 52 da pesquisa (o repositório do VLibras) |
| Músicas | 4 das 33 da pesquisa |
| Base pedagógica | 0 das 32 da pesquisa |
| Bichos | 9 das 10 listadas (VLibras e arquivos do projeto) |
| Arte | 3 das 10 listadas (conectores) |
| Unity | 8 das 10 listadas (repositórios oficiais e conector) |

Regras para usar as fontes:
- **Fonte não conferida precisa ser aberta por uma pessoa antes de ser citada** no site, no app ou na divulgação.
- O que foi conferido pelo conector (catálogo, saldo, preço em créditos) não substitui a leitura dos termos de uso comercial.
- Os arquivos do projeto (`file://`) são registros internos e não servem como referência pública.
- Os preços de ElevenLabs, Suno e Auto-Rig Pro devem ser vistos na página oficial antes de qualquer compra.
