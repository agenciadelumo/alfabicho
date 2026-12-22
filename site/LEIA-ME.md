# Site do Alfabicho (alfabicho.com.br)

Site estático publicado na Vercel. Na Vercel, o projeto `alfabicho` usa **Root Directory = `site`** e **Framework Preset = Other** (sem comando de build).

| Caminho | O que é |
|---|---|
| `index.html` | Página de apresentação |
| `jogar/` | Página "em breve"; na publicação o Actions põe o jogo compilado aqui |
| `img/` | Imagens otimizadas (WebP), geradas a partir de `Assets/_Project/Resources` |
| `vercel.json` | Cache dos arquivos e publicação só pelo GitHub Actions |
| `api/visita.js` | Contador de visitas (função da Vercel) |
| `visitas/` | Página com as visitas por estado e por dia (fora dos buscadores) |

## Como o site e o jogo são publicados
A publicação é automática pelo GitHub Actions (`.github/workflows/web.yml`). A cada `git push` na `main`
que mexa em `Assets/`, `Packages/`, `ProjectSettings/` ou `site/`, o Actions:
1. compila o jogo no Unity 6000.6.4f1 para WebGL (método `JogoDasSilabas.EditorTools.BuildWeb.Build`, molde de página
   `Assets/WebGLTemplates/Alfabicho`);
2. copia a compilação para `site/jogar/` (no lugar da página "em breve");
3. publica `site/` em produção na Vercel (`alfabicho.com.br`).

As publicações automáticas da Vercel pelo Git estão desligadas (`"git": {"deploymentEnabled": false}` no `vercel.json`),
para um push não trocar o jogo pela página "em breve". Para publicar de novo sem mudar nada:
GitHub → **Actions → Publicar site e jogo → Run workflow**.

Segredos que o Actions usa (GitHub → Settings → Secrets and variables → Actions):
`UNITY_LICENSE` (conteúdo de `C:\ProgramData\Unity\Unity_lic.ulf`), `UNITY_EMAIL`, `UNITY_PASSWORD` e `VERCEL_TOKEN`.

Para compilar no próprio computador: no Unity, menu **Alfabicho → Compilar para navegador (WebGL)** (sai em `Builds/WebGL`).
O jogo sai comprimido em gzip com descompressão no navegador, então abre em qualquer servidor, sem cabeçalhos especiais.

## Domínio
Domínios no projeto da Vercel: `alfabicho.com.br` (principal) e `www.alfabicho.com.br`
(redireciona para o principal). DNS no Registro.br: veja os valores na aba *Domains* do projeto.

## Contador de visitas
Pedido da Delumo em 21/12/2026. O rodapé do site mostra o total de visitas, que leva para `/visitas/`
(visitas por estado, por país fora do Brasil e por dia, nos últimos 30 dias).
- Uma visita = uma aba aberta (site ou jogo), marcada no `sessionStorage`. O jogo (`/jogar`) também conta,
  pelo molde `Assets/WebGLTemplates/Alfabicho/index.html`; sem internet, falha calado e o jogo segue.
- O estado vem do cabeçalho `x-vercel-ip-country-region` que a Vercel põe no pedido (pelo IP; aproximado).
- Só totais: não guarda IP, cookie nem dado pessoal.
- Robôs não contam: as páginas só somam visitas em `alfabicho.com.br` (nos endereços `*.vercel.app` só mostram
  o total) e fora de navegador automático (`navigator.webdriver`); a função também ignora POST com user-agent
  de robô. Antes desse filtro, as capturas de tela da Vercel somaram 2 visitas "US" em 21/12/2026.
- Banco: Upstash Redis (integração da Vercel, plano grátis), ligado ao projeto `alfabicho`. A função lê
  `KV_REST_API_URL` e `KV_REST_API_TOKEN` (ou `UPSTASH_REDIS_REST_URL` e `UPSTASH_REDIS_REST_TOKEN`).
  Sem o banco, responde 503 e o rodapé não mostra nada. Chaves no Redis: `alfabicho:visitas:*`.
  Banco criado em 21/12/2026: `alfabicho-visitas` (Upstash for Redis, Free, ligado em Production e Preview).
