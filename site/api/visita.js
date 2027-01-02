// Contador de visitas do Alfabicho (site e jogo).
//
// Guarda só totais: quantas visitas, por dia, por estado (ou país, fora do Brasil) e por página.
// Não guarda IP, cookie nem nada que identifique a pessoa. O estado vem do cabeçalho de localização
// que a Vercel põe em cada pedido (x-vercel-ip-country-region), calculado pelo IP da conexão: é
// aproximado (no celular pode aparecer o estado da operadora).
//
// Uma visita = uma aba aberta: a página manda nova=1 só na primeira página da aba (sessionStorage).
// Robôs não contam: as páginas só contam em alfabicho.com.br fora de navegador automático, e aqui
// um POST com user-agent de robô (ROBO) só devolve o total.
//   POST /api/visita/?pagina=site|jogo&nova=0|1  conta e devolve { total }
//   GET  /api/visita/?resumo=1                   devolve { total }
//   GET  /api/visita/                            devolve tudo (página /visitas/)
//
// Banco: Upstash Redis, ligado ao projeto pela integração da Vercel (variáveis KV_REST_API_URL e
// KV_REST_API_TOKEN, ou UPSTASH_REDIS_REST_URL e UPSTASH_REDIS_REST_TOKEN). Sem banco, responde 503
// e a página simplesmente não mostra o contador.

const P = 'alfabicho:visitas:';
const PAGINAS = new Set(['site', 'jogo']);
// robôs, capturas de tela e testes automáticos não contam
const ROBO = /bot|crawl|spider|slurp|headless|lighthouse|screenshot|vercel|preview|python|curl|wget/i;

function banco() {
  const url = process.env.KV_REST_API_URL || process.env.UPSTASH_REDIS_REST_URL;
  const token = process.env.KV_REST_API_TOKEN || process.env.UPSTASH_REDIS_REST_TOKEN;
  return url && token ? { url: url.replace(/\/+$/, ''), token } : null;
}

async function comandos(b, lista) {
  const r = await fetch(b.url + '/pipeline', {
    method: 'POST',
    headers: { Authorization: 'Bearer ' + b.token, 'Content-Type': 'application/json' },
    body: JSON.stringify(lista),
  });
  if (!r.ok) throw new Error('banco respondeu ' + r.status);
  const res = await r.json();
  return res.map((x) => (x && 'result' in x ? x.result : null));
}

// data de hoje no horário de Brasília (UTC-3, sem horário de verão)
function hoje() {
  return new Date(Date.now() - 3 * 3600 * 1000).toISOString().slice(0, 10);
}

// "BR-RS" no Brasil; fora dele, só o país ("PT"); sem localização, "??"
function lugar(req) {
  const pais = String(req.headers['x-vercel-ip-country'] || '').toUpperCase();
  const uf = String(req.headers['x-vercel-ip-country-region'] || '').toUpperCase();
  if (pais === 'BR' && /^[A-Z]{2}$/.test(uf)) return 'BR-' + uf;
  if (/^[A-Z]{2}$/.test(pais)) return pais;
  return '??';
}

// HGETALL devolve [campo, valor, campo, valor...]
function mapa(lista) {
  const m = {};
  if (Array.isArray(lista)) for (let i = 0; i + 1 < lista.length; i += 2) m[lista[i]] = Number(lista[i + 1]) || 0;
  return m;
}

function responder(res, status, dados) {
  res.statusCode = status;
  res.setHeader('Content-Type', 'application/json; charset=utf-8');
  res.setHeader('Cache-Control', 'no-store');
  res.setHeader('X-Robots-Tag', 'noindex');
  res.end(JSON.stringify(dados));
}

module.exports = async (req, res) => {
  const b = banco();
  if (!b) return responder(res, 503, { erro: 'contador sem banco de dados' });
  const q = req.query || {};
  try {
    if (req.method === 'POST' && ROBO.test(String(req.headers['user-agent'] || ''))) {
      const [total] = await comandos(b, [['GET', P + 'total']]);
      return responder(res, 200, { total: Number(total) || 0 });
    }
    if (req.method === 'POST') {
      const pagina = PAGINAS.has(q.pagina) ? q.pagina : 'site';
      const lista = [['HINCRBY', P + 'pagina', pagina, 1]];
      if (q.nova === '1') {
        lista.push(
          ['INCR', P + 'total'],
          ['HINCRBY', P + 'lugar', lugar(req), 1],
          ['HINCRBY', P + 'dia', hoje(), 1],
        );
      }
      lista.push(['GET', P + 'total']);
      const r = await comandos(b, lista);
      return responder(res, 200, { total: Number(r[r.length - 1]) || 0 });
    }
    if (req.method === 'GET') {
      if (q.resumo) {
        const [total] = await comandos(b, [['GET', P + 'total']]);
        return responder(res, 200, { total: Number(total) || 0 });
      }
      const [total, paginas, lugares, dias] = await comandos(b, [
        ['GET', P + 'total'],
        ['HGETALL', P + 'pagina'],
        ['HGETALL', P + 'lugar'],
        ['HGETALL', P + 'dia'],
      ]);
      return responder(res, 200, {
        total: Number(total) || 0,
        paginas: mapa(paginas),
        lugares: mapa(lugares),
        dias: mapa(dias),
        hoje: hoje(),
      });
    }
    res.setHeader('Allow', 'GET, POST');
    return responder(res, 405, { erro: 'método não aceito' });
  } catch (e) {
    console.error('contador de visitas:', e.message);
    return responder(res, 502, { erro: 'banco indisponível' });
  }
};
