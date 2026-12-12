const levels = new Set(['A1', 'A2', 'B1', 'B2', 'C1', 'C2']);
const encoder = new TextEncoder();
const apiHeaders = { 'Cache-Control': 'no-store', 'X-Content-Type-Options': 'nosniff' };

function json(data, status = 200) {
  return Response.json(data, { status, headers: apiHeaders });
}

async function smallJson(request) {
  if (!request.headers.get('Content-Type')?.toLowerCase().startsWith('application/json') || !request.body) return null;
  const reader = request.body.getReader();
  const decoder = new TextDecoder();
  let length = 0;
  let text = '';
  try {
    for (let chunk = await reader.read(); !chunk.done; chunk = await reader.read()) {
      length += chunk.value.byteLength;
      if (length > 1024) {
        await reader.cancel();
        return null;
      }
      text += decoder.decode(chunk.value, { stream: true });
    }
    return JSON.parse(text + decoder.decode());
  } catch {
    return null;
  } finally {
    reader.releaseLock();
  }
}

async function standings(db) {
  const result = await db.prepare(
    'SELECT name, level, points FROM leaderboard ORDER BY points DESC, updated_at ASC, player_id ASC LIMIT 50',
  ).all();
  return result.results;
}

async function updatePlayer(request, db, playerId, origin) {
  const requestOrigin = request.headers.get('Origin');
  if (requestOrigin && requestOrigin !== origin) return json({ error: 'origin_not_allowed' }, 403);
  const token = request.headers.get('Authorization')?.match(/^Bearer ([0-9a-f]{64})$/)?.[1];
  if (!token) return json({ error: 'missing_player_token' }, 401);
  const hash = new Uint8Array(await crypto.subtle.digest('SHA-256', encoder.encode(token)));
  const tokenHash = Array.from(hash, byte => byte.toString(16).padStart(2, '0')).join('');
  if (request.method === 'DELETE') {
    const result = await db.prepare('DELETE FROM leaderboard WHERE player_id = ? AND token_hash = ?')
      .bind(playerId, tokenHash).run();
    return result.meta.changes ? new Response(null, { status: 204, headers: apiHeaders })
      : json({ error: 'missing_player' }, 404);
  }
  const score = await smallJson(request);
  const name = typeof score?.name === 'string' ? score.name.normalize('NFC').trim().replace(/\s+/gu, ' ') : '';
  if (!/^[\p{L}\p{N}][\p{L}\p{N} _-]{1,23}$/u.test(name) || !levels.has(score?.level) ||
      !Number.isSafeInteger(score?.points) || score.points < 0 || score.points > 10000000) {
    return json({ error: 'invalid_score' }, 400);
  }
  const result = await db.prepare(
    'INSERT INTO leaderboard (player_id, token_hash, name, level, points, updated_at) VALUES (?, ?, ?, ?, ?, ?) ' +
      'ON CONFLICT(player_id) DO UPDATE SET name = excluded.name, level = excluded.level, ' +
      'points = MAX(leaderboard.points, excluded.points), updated_at = CASE WHEN excluded.points > leaderboard.points ' +
      'THEN excluded.updated_at ELSE leaderboard.updated_at END WHERE leaderboard.token_hash = excluded.token_hash',
  ).bind(playerId, tokenHash, name, score.level, score.points, Date.now()).run();
  return result.meta.changes ? json({ saved: true }) : json({ error: 'wrong_player_token' }, 403);
}

function escapeHtml(text) {
  return String(text).replace(/[&<>"']/g, character => ({
    '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;',
  })[character]);
}

async function rankingPage(db) {
  const players = await standings(db);
  const list = players.length ? `<ol class="board">${players.map(player =>
    `<li><strong>${escapeHtml(player.name)}</strong><span>${player.level}</span><b>${player.points}</b></li>`).join('')}</ol>`
    : '<p class="empty">Таблица пока пуста. Первый результат можно добавить из Wordspace для Windows.</p>';
  return new Response(`<!doctype html>
    <html lang="ru"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
    <meta name="theme-color" content="#13131d"><title>Дружеский рейтинг · Wordspace</title>
    <style>
    *{box-sizing:border-box}body{margin:0;background:#13131d;color:#f7f5ff;font:16px/1.5 "Segoe UI",system-ui,sans-serif}
    header{background:#1b1b28;border-bottom:1px solid #343449;padding:19px max(5%,calc((100vw - 820px)/2))}
    a{color:#d5bdfd;font-weight:700;text-decoration:none}a:hover{text-decoration:underline}
    main{max-width:860px;margin:42px auto;padding:0 20px}h1{font-size:clamp(2rem,6vw,3.3rem);line-height:1.04;margin:0 0 11px;letter-spacing:-.04em}
    p{color:#bbb7cf;margin:0 0 22px}.board,.empty{background:#1b1b28;border:1px solid #343449;border-radius:20px;padding:12px 18px}
    .board{list-style:none;counter-reset:place}.board li{display:grid;grid-template-columns:30px minmax(0,1fr) 44px auto;align-items:center;gap:12px;border-bottom:1px solid #343449;padding:10px 0}
    .board li::before{counter-increment:place;content:counter(place);color:#e7ca91}.board li:last-child{border-bottom:0}
    .board span{color:#bbb7cf}.board b{color:#baf5c2}.board strong{overflow-wrap:anywhere}
    </style></head><body><header><a href="/">Wordspace</a></header><main><h1>Дружеский рейтинг</h1>
    <p>Очки, которые игроки опубликовали в приложении Wordspace для Windows.</p>${list}</main></body></html>`,
  { headers: { ...apiHeaders, 'Content-Type': 'text/html; charset=utf-8' } });
}

const releaseKey = {kty:'RSA', e:'AQAB', n:'w9vmpXdNvP7L71oqSC8-iYbk2TYtPEw3l47_KUrRRZA6bOPxu6YIcbmPUEi9-XgzgvQRY1BsOPYxC_PAYvWXdcbwhvmxveJF20JK1q4x2Nfka7dM5BYW92atdoRZOCpu7ULgPT_UgtsumzOqDmt2bGKVWvcas9J5gp3z50WKphu9RWcl68dmxZ73r55I4l1oVir6Q1LLc5lRul03IHKv6wY2qSyMTOLrlQpH30O5vnfoHWV6k6RWVBaUfUpPYZ1CkY4sde3B4qc0zuoX_dpsWRQRa2brrKgsuj77LratNfow0RE0DIENL0FrsspiuvAnhvHwv2E2LdxutctfJiG4CPAl3eszqHx0rocYHlhXoIqB1zAh6MeET4qg1akg4DtYzJmcmtRl7CEDN54m8ottvkQIlRZDRO3gctpqvCO4EoszDHBl4whaM_pxqzSoPy9jWbrpglOdvoRGPQ5H__WKZG4kDCVUGif7ROdvVkzBd9b_qrHm5I2F0Bws7t5yP89p'};
const legacyRelease = {version:'2.4.0.0', hash:'99b98711a784f6e04c2b8449e3d8d2ed835f41b218a7329e58af6a262644de19'};
const latestKey = 'windows/latest.json';

function versionOrder(left, right) {
  const b = right.split('.').map(Number);
  return left.split('.').map((part,i) => Number(part) - b[i]).find(d => d !== 0) || 0;
}

async function publishRelease(request, bucket) {
  const version = request.headers.get('X-Version') || '';
  const hash = request.headers.get('X-SHA256') || '';
  const signature = request.headers.get('X-Signature') || '';
  const size = Number(request.headers.get('content-length'));
  if (!/^\d{1,5}(\.\d{1,5}){3}$/.test(version) || !/^[a-f0-9]{64}$/.test(hash) ||
      !Number.isSafeInteger(size) || size <= 0 || size > 64*1024*1024 || !/^[A-Za-z0-9+/]{512}$/.test(signature))
    return new Response(null,{status:400});
  const alg = 'RSASSA-PKCS1-v1_5';
  const key = await crypto.subtle.importKey('jwk', releaseKey, {name:alg,hash:'SHA-256'},false,['verify']);
  if (!await crypto.subtle.verify(alg,key,Uint8Array.from(atob(signature),c=>c.charCodeAt(0)),encoder.encode([version,size,hash].join('\n'))))
    return new Response(null,{status:403});
  const latest = await bucket.get(latestKey);
  const old = latest ? await latest.json() : legacyRelease;
  if (old.version === version && old.hash === hash) return new Response(null,{status:204});
  if (versionOrder(version,old.version) <= 0) return new Response(null,{status:409});
  const bytes = await request.arrayBuffer();
  const actual = Array.from(new Uint8Array(await crypto.subtle.digest('SHA-256',bytes)),b=>b.toString(16).padStart(2,'0')).join('');
  if (bytes.byteLength !== size || actual !== hash) return new Response(null,{status:422});
  await bucket.put('windows/'+hash+'/Wordspace.exe',bytes);
  const committed = await bucket.put(latestKey,JSON.stringify({version,hash,size,signature}),
    {onlyIf:latest ? {etagMatches:latest.etag} : new Headers({'If-None-Match':'*'})});
  return new Response(null,{status:committed ? 204 : 409});
}

async function releaseRoute(request, bucket, path) {
  if (path === '/windows/upload' && request.method === 'PUT') return publishRelease(request,bucket);
  if (!['GET','HEAD'].includes(request.method)) return new Response(null,{status:405});
  const manifest = await bucket.get(latestKey);
  const current = manifest ? await manifest.json() : legacyRelease;
  if (path === '/windows/version') return new Response(current.version,{headers:{'Cache-Control':'no-store'}});
  if (path === '/windows/release.json') return json(current);
  const pinned = path.match(/^\/windows\/files\/([a-f0-9]{64})$/);
  if (path === '/windows/Wordspace.exe' || pinned) {
    const object = 'windows/'+(pinned ? pinned[1] : current.hash)+'/Wordspace.exe';
    const file = request.method === 'HEAD' ? await bucket.head(object) : await bucket.get(object);
    if (!file) return new Response(null,{status:404});
    return new Response(file.body || null,{headers:{'Content-Type':'application/octet-stream',
      'Content-Length':String(file.size),'Content-Disposition':'attachment; filename="Wordspace.exe"',
      'Cache-Control':'no-cache','ETag':file.httpEtag}});
  }
  if (path !== '/windows' && path !== '/windows/') return new Response(null, {status:404});
  return new Response(`<!doctype html><html lang="ru"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
    <title>Wordspace для Windows</title><link rel="stylesheet" href="/styles.css"><main class="shell" style="max-width:680px;padding-block:48px">
    <a href="/">Wordspace</a><h1>Wordspace для Windows · ${current.version}</h1>
    <p>Начиная с версии 2.5 приложение загружает подписанные обновления в фоне и устанавливает их при следующем запуске.</p>
    <p><a class="btn primary" href="/windows/Wordspace.exe" download>Скачать Wordspace.exe</a></p>
    <h2>Как обновиться</h2><p>Закрой Wordspace и замени старый Wordspace.exe скачанным файлом. Оставь папку ai рядом с ним для локальных диалогов. Очки, слова и результат теста сохранятся в твоём профиле Windows.</p></main></html>`,
    {headers:{'Content-Type':'text/html; charset=utf-8','Cache-Control':'no-cache'}});
}

export default {
  async fetch(request, env) {
    const url = new URL(request.url);
    if (url.pathname === '/windows' || url.pathname.startsWith('/windows/')) return releaseRoute(request, env.RELEASES, url.pathname);
    const id = url.pathname.match(/^\/api\/leaderboard\/([0-9a-f]{32})$/)?.[1];
    if (url.pathname === '/api/leaderboard' || id || url.pathname === '/ranking') {
      if (!env.DB) return json({ error: 'ranking_unavailable' }, 503);
      try {
        if (url.pathname === '/ranking' && request.method === 'GET') return await rankingPage(env.DB);
        if (!id && request.method === 'GET') return json({ players: await standings(env.DB) });
        if (id && ['PUT', 'DELETE'].includes(request.method)) return await updatePlayer(request, env.DB, id, url.origin);
        return json({ error: 'method_not_allowed' }, 405);
      } catch {
        return json({ error: 'ranking_unavailable' }, 503);
      }
    }
    if (request.method !== 'GET' && request.method !== 'HEAD') return new Response('Method not allowed', { status: 405 });
    const name = url.pathname === '/' ? '/index.html' : url.pathname;
    const asset = Object.hasOwn(assets, name) ? assets[name] : null;
    if (!asset) return new Response('Страница не найдена', { status: 404 });
    const [contentType, data, binary] = asset;
    const headers = { 'Content-Type': contentType, 'X-Content-Type-Options': 'nosniff',
      'Cache-Control': name === '/index.html' ? 'no-cache' : 'public, max-age=300' };
    const body = binary ? Uint8Array.from(atob(data), character => character.charCodeAt(0)) : data;
    return new Response(request.method === 'HEAD' ? null : body, { headers });
  },
};
