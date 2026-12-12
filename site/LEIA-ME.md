# Site do Alfabicho (alfabicho.com.br)

Site estático publicado na Vercel. Na Vercel, o projeto aponta para este repositório com
**Root Directory = `site`** e **Framework Preset = Other** (sem comando de build).

| Caminho | O que é |
|---|---|
| `index.html` | Página de apresentação |
| `jogar/` | O jogo no navegador (por enquanto, uma página "em breve") |
| `img/` | Imagens otimizadas (WebP), geradas a partir de `Assets/_Project/Resources` |
| `vercel.json` | Cabeçalhos para os arquivos comprimidos do Unity WebGL e cache |

## Publicar o jogo no navegador
1. No Unity: *File → Build Profiles → Web*, compressão **Brotli** (ou Gzip), *Build* para uma pasta.
2. Apague o conteúdo de `site/jogar/` e copie para lá tudo o que o Unity gerou
   (`index.html`, `Build/`, `StreamingAssets/`, `TemplateData/`).
3. `git add site/jogar && git commit && git push`: a Vercel publica sozinha.

Os vídeos (abertura e sinais de Libras) vão em `StreamingAssets/`, cerca de 60 MB. Se a compilação
passar do limite de tamanho do plano da Vercel, hospede `jogar/` num armazenamento de arquivos
(ex.: Cloudflare R2) e deixe aqui só um redirecionamento.

## Domínio
Domínios no projeto da Vercel: `alfabicho.com.br` (principal) e `www.alfabicho.com.br`
(redireciona para o principal). DNS no Registro.br: veja os valores na aba *Domains* do projeto.
