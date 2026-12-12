# Site do Alfabicho (alfabicho.com.br)

Site estático publicado na Vercel. Na Vercel, o projeto `alfabicho` usa **Root Directory = `site`** e **Framework Preset = Other** (sem comando de build).

| Caminho | O que é |
|---|---|
| `index.html` | Página de apresentação |
| `jogar/` | Página "em breve"; na publicação o Actions põe o jogo compilado aqui |
| `img/` | Imagens otimizadas (WebP), geradas a partir de `Assets/_Project/Resources` |
| `vercel.json` | Cache dos arquivos e publicação só pelo GitHub Actions |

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
