/*
 * Grava o avatar do VLibras (Suíte VLibras, UFPB / Governo Federal, LGPL-3.0) fazendo cada sinal
 * de Docs/lista_libras.json, para o Alfabicho tocar os sinais como vídeo, sem internet.
 *
 * Requisitos:
 *   git clone --depth 1 https://github.com/spbgovbr-vlibras/vlibras-web-browsers
 *   (o player Unity WebGL pronto fica em vlibras-web-browsers/public/unity/)
 *   Playwright com Chromium (require('playwright')).
 *   Acesso a traducao2.vlibras.gov.br (tradutor português → glosa) e
 *   dicionario2.vlibras.gov.br (sinais do avatar).
 *
 * Atrás de proxy (HTTPS_PROXY), rode com NODE_USE_ENV_PROXY=1 para o tradutor também usar o proxy.
 *
 * Uso:
 *   node Tools/libras/gravar_libras.js <pasta public/unity do VLibras> <pasta de saída> [avatar] [filtro]
 *   avatar: icaro | hosana | guga (padrão: guga)   filtro: expressão regular dos ids (ex.: '^letra_.$')
 *
 * Saída: <saída>/webm/<id>.webm e <saída>/gravacoes.json (glosa, início do sinal no vídeo).
 * Depois: python3 Tools/libras/montar_libras.py <pasta de saída>
 */
const fs = require('fs');
const http = require('http');
const path = require('path');
const { chromium } = require('playwright');

const RAIZ = path.resolve(__dirname, '..', '..');
const TRADUTOR = 'https://traducao2.vlibras.gov.br/translate';
const DICIONARIO = 'https://dicionario2.vlibras.gov.br/static/BUNDLES/2018.3.1/WEBGL/BR/';
const LADO = 560; // captura quadrada (o montar_libras.py recorta o tronco do avatar)
const FUNDO = '#FFF6E5'; // creme do jogo (o canvas do player é transparente)
// sem GPU o avatar sai com poucos quadros por segundo: grava em câmera lenta e o montar_libras.py
// acelera o vídeo de volta (mais quadros diferentes por segundo de sinal)
// (0,25 no controle do player ≈ 2,5× mais lento; testado com a letra A e uma apresentação)
const VELOCIDADE = parseFloat(process.env.VELOCIDADE || '0.25');
const ACELERAR = parseFloat(process.env.ACELERAR || (VELOCIDADE < 1 ? '2.5' : '1'));

const [unityDir, saida, avatar = 'guga', filtro = ''] = process.argv.slice(2);
if (!unityDir || !saida) {
  console.log('uso: node gravar_libras.js <public/unity do VLibras> <saída> [avatar] [filtro]');
  process.exit(1);
}

function servidor() {
  const tipos = { '.html': 'text/html', '.js': 'application/javascript', '.json': 'application/json', '.unityweb': 'application/octet-stream' };
  return new Promise((ok) => {
    const s = http.createServer((req, res) => {
      const nome = decodeURIComponent(req.url.split('?')[0]).replace(/^\/+/, '') || 'player.html';
      // player.html e playerweb.json (com preserveDrawingBuffer) vêm daqui; o resto, do VLibras
      const local = nome === 'player.html' || nome === 'playerweb.json';
      const arq = local ? path.join(__dirname, nome) : path.join(unityDir, path.basename(nome));
      fs.readFile(arq, (err, dados) => {
        if (err) { res.writeHead(404); return res.end(); }
        res.writeHead(200, { 'Content-Type': tipos[path.extname(arq)] || 'application/octet-stream' });
        res.end(dados);
      });
    });
    s.listen(0, '127.0.0.1', () => ok(s));
  });
}

async function traduzir(texto) {
  for (let tentativa = 0; tentativa < 3; tentativa++) {
    try {
      const r = await fetch(TRADUTOR, { method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify({ text: texto }) });
      const corpo = (await r.text()).trim();
      if (!r.ok) throw new Error(`HTTP ${r.status}`);
      try { const j = JSON.parse(corpo); return typeof j === 'string' ? j : (j.gloss || j.translation || corpo); } catch { return corpo; }
    } catch (e) {
      if (tentativa === 2) throw e;
      await new Promise((r) => setTimeout(r, 1500 * (tentativa + 1)));
    }
  }
}

(async () => {
  const lista = JSON.parse(fs.readFileSync(path.join(RAIZ, 'Docs/lista_libras.json'), 'utf8')).itens.filter((i) => new RegExp(filtro).test(i.id));
  fs.mkdirSync(path.join(saida, 'webm'), { recursive: true });
  const arqMeta = path.join(saida, 'gravacoes.json');
  const meta = fs.existsSync(arqMeta) ? JSON.parse(fs.readFileSync(arqMeta, 'utf8')) : {};

  const srv = await servidor();
  const porta = srv.address().port;
  // WebGL sem GPU: renderização por software (SwiftShader)
  const proxy = process.env.HTTPS_PROXY || process.env.https_proxy;
  const nav = await chromium.launch({
    proxy: proxy ? { server: proxy, bypass: '127.0.0.1,localhost' } : undefined,
    args: ['--use-gl=angle', '--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--autoplay-policy=no-user-gesture-required'],
  });
  const pag = await nav.newPage({ viewport: { width: LADO, height: LADO } });
  pag.on('pageerror', (e) => console.log('  [página]', e.message));
  pag.on('requestfailed', (r) => console.log('  [rede] falhou', r.url().slice(0, 120), r.failure()?.errorText));
  pag.on('response', (r) => { if (r.status() >= 400) console.log('  [rede]', r.status(), r.url().slice(0, 120)); });
  await pag.goto(`http://127.0.0.1:${porta}/player.html`);
  await pag.waitForFunction(() => window.estado && window.estado.carregado, null, { timeout: 180000 });
  console.log('player carregado');
  await pag.evaluate(([base, av]) => {
    enviar('PlayerManager', 'setBaseUrl', base);
    enviar('PlayerManager', 'setSubtitlesState', 0);
    enviar('PlayerManager', 'Change', av);
  }, [DICIONARIO, avatar]);
  await pag.waitForTimeout(1500);
  await pag.evaluate((v) => enviar('PlayerManager', 'setSlider', v), VELOCIDADE);
  await pag.waitForTimeout(4000);
  await pag.screenshot({ path: path.join(saida, '_avatar.png') });

  let feitos = 0;
  for (const item of lista) {
    const destino = path.join(saida, 'webm', item.id + '.webm');
    // pula o que já está gravado, a não ser que a glosa manual (glosas_manuais.json) tenha mudado
    if (fs.existsSync(destino) && meta[item.id] && (!item.glosa || item.glosa === meta[item.id].glosa)) continue;
    try {
      const glosa = item.glosa || meta[item.id]?.glosa || (await traduzir(item.texto));
      const r = await pag.evaluate(async ([glosa, fundo]) => {
        // o canvas do Unity é transparente: compõe sobre o creme do jogo num canvas 2D e grava esse
        const gl = document.querySelector('#g canvas');
        const tela = document.createElement('canvas');
        tela.width = gl.width;
        tela.height = gl.height;
        const ctx = tela.getContext('2d');
        let vivo = true;
        const desenhar = () => {
          if (!vivo) return;
          ctx.fillStyle = fundo;
          ctx.fillRect(0, 0, tela.width, tela.height);
          ctx.drawImage(gl, 0, 0, tela.width, tela.height);
          requestAnimationFrame(desenhar);
        };
        requestAnimationFrame(desenhar);
        estado.eventos = [];
        const fluxo = tela.captureStream(30);
        const rec = new MediaRecorder(fluxo, { mimeType: 'video/webm;codecs=vp8', videoBitsPerSecond: 2500000 });
        const partes = [];
        rec.ondataavailable = (e) => e.data.size && partes.push(e.data);
        const t0 = performance.now();
        rec.start(250);
        estado.tocando = false;
        enviar('PlayerManager', 'playNow', glosa);
        const esperar = (cond, ms) => new Promise((ok) => {
          const fim = performance.now() + ms;
          const passo = () => (cond() || performance.now() > fim ? ok(cond()) : setTimeout(passo, 30));
          passo();
        });
        const comecou = await esperar(() => estado.tocando, 30000);
        const inicio = (performance.now() - t0) / 1000;
        // frases longas em câmera lenta passam de 1 min: espera até 5 min e avisa se cortar
        const terminou = comecou ? await esperar(() => !estado.tocando, 300000) : false;
        const fim = (performance.now() - t0) / 1000;
        await new Promise((ok) => setTimeout(ok, 450));
        await new Promise((ok) => { rec.onstop = ok; rec.stop(); });
        vivo = false;
        const blob = new Blob(partes, { type: 'video/webm' });
        const b64 = await new Promise((ok) => { const fr = new FileReader(); fr.onload = () => ok(fr.result.split(',')[1]); fr.readAsDataURL(blob); });
        return { comecou, terminou, inicio, fim, b64, eventos: estado.eventos.slice(0, 12) };
      }, [glosa, FUNDO]);
      if (process.env.DEPURAR) console.log('  eventos:', r.eventos.join(' '));
      if (!r.comecou) throw new Error('o avatar não começou a sinalizar');
      if (!r.terminou) throw new Error('o sinal não terminou a tempo (vídeo cortado)');
      fs.writeFileSync(destino, Buffer.from(r.b64, 'base64'));
      meta[item.id] = { texto: item.texto, glosa, inicio: +r.inicio.toFixed(3), fim: +r.fim.toFixed(3), velocidade: VELOCIDADE, acelerar: ACELERAR };
      fs.writeFileSync(arqMeta, JSON.stringify(meta, null, 1));
      feitos++;
      console.log(`${item.id}  [${glosa}]  ${((r.fim - r.inicio) / ACELERAR).toFixed(1)} s`);
    } catch (e) {
      console.log(`FALHOU ${item.id}: ${e.message}`);
    }
  }
  await nav.close();
  srv.close();
  console.log(`${feitos} gravados; ${Object.keys(meta).length} no total em ${arqMeta}`);
})();
