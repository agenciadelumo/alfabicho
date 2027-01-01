#!/usr/bin/env python3
"""Marca a pasta do site como versão de teste (só no endereço de teste, nunca em alfabicho.com.br).

Uso: python3 Tools/marcar_teste.py <pasta do site> <código da versão>

- põe um aviso fino "Versão de teste" no pé das páginas (não recebe toque, para não cobrir botão);
- pede aos buscadores para não mostrar o endereço (etiqueta na página e cabeçalho no vercel.json).
Roda no GitHub Actions depois de o jogo compilado entrar em site/jogar. Não muda nada no repositório.
"""
import json
import re
import sys
from pathlib import Path

AVISO = ('<div id="versao-teste" aria-hidden="true" style="position:fixed;left:50%;bottom:0;transform:translateX(-50%);'
         'z-index:9;pointer-events:none;padding:1px 10px;border-radius:8px 8px 0 0;background:rgba(59,42,32,.72);'
         'color:#FFF6E5;font:700 11px/1.5 system-ui,sans-serif;white-space:nowrap">'
         'Versão de teste · código {codigo}</div>\n')
ROBOS = '<meta name="robots" content="noindex, nofollow">'


def marcar_pagina(arquivo, codigo):
    texto = arquivo.read_text(encoding='utf-8')
    if 'id="versao-teste"' in texto:
        return
    if texto.count('</body>') != 1 or texto.count('<head>') != 1:
        sys.exit(f'{arquivo}: não achei o lugar do aviso de teste')
    texto = re.sub(r'<meta name="robots"[^>]*>\n?', '', texto)
    texto = texto.replace('<head>', '<head>\n' + ROBOS, 1)
    texto = texto.replace('</body>', AVISO.format(codigo=codigo) + '</body>', 1)
    arquivo.write_text(texto, encoding='utf-8')


def main():
    if len(sys.argv) != 3:
        sys.exit(__doc__)
    site, codigo = Path(sys.argv[1]), re.sub(r'[^0-9a-zA-Z._-]', '', sys.argv[2])[:12]
    paginas = [site / 'index.html', site / 'jogar' / 'index.html', site / 'visitas' / 'index.html']
    for p in paginas:
        marcar_pagina(p, codigo)

    config = site / 'vercel.json'
    dados = json.loads(config.read_text(encoding='utf-8'))
    regra = {'source': '/(.*)', 'headers': [{'key': 'X-Robots-Tag', 'value': 'noindex, nofollow'}]}
    if regra not in dados.setdefault('headers', []):
        dados['headers'].append(regra)
    config.write_text(json.dumps(dados, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')
    print(f'{len(paginas)} páginas marcadas como versão de teste ({codigo})')


if __name__ == '__main__':
    main()
