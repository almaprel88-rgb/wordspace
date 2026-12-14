const levels = new Set(['A1', 'A2', 'B1', 'B2', 'C1', 'C2']);
const encoder = new TextEncoder();
const baseApiHeaders = { 'Cache-Control': 'no-store', 'X-Content-Type-Options': 'nosniff' };
const allowedCorsOrigins = new Set(['https://almaprel88-rgb.github.io']);

function corsHeaders(request, origin) {
  const reqOrigin = request?.headers?.get('Origin');
  if (reqOrigin && (reqOrigin === origin || allowedCorsOrigins.has(reqOrigin))) {
    return {
      ...baseApiHeaders,
      'Access-Control-Allow-Origin': reqOrigin,
      'Access-Control-Allow-Methods': 'GET, PUT, DELETE, OPTIONS',
      'Access-Control-Allow-Headers': 'Content-Type, Authorization',
      'Vary': 'Origin',
    };
  }
  return baseApiHeaders;
}

function json(data, status = 200, request = null, origin = '') {
  return Response.json(data, { status, headers: corsHeaders(request, origin) });
}

function cleanName(raw) {
  return typeof raw === 'string' ? raw.normalize('NFC').trim().replace(/\s+/gu, ' ') : '';
}

function isValidName(name) {
  return /^[\p{L}\p{N}][\p{L}\p{N} _-]{1,23}$/u.test(name);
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
    'SELECT name, level, points, updated_at FROM leaderboard ORDER BY points DESC, updated_at ASC, player_id ASC LIMIT 1000',
  ).all();
  return result.results;
}

async function isNameTaken(db, name, excludePlayerId = '') {
  const target = name.toLocaleLowerCase();
  const rows = await db.prepare('SELECT player_id, name FROM leaderboard').all();
  for (const row of rows.results) {
    if (excludePlayerId && row.player_id === excludePlayerId) continue;
    if (typeof row.name === 'string' && row.name.toLocaleLowerCase() === target) return true;
  }
  return false;
}

async function checkNameRoute(request, db, url) {
  const name = cleanName(url.searchParams.get('name') || '');
  const excludeId = (url.searchParams.get('player_id') || '').trim();
  if (!isValidName(name)) {
    return json({ valid: false, available: false }, 200, request, url.origin);
  }
  const taken = await isNameTaken(db, name, excludeId);
  return json({ valid: true, available: !taken }, 200, request, url.origin);
}

async function updatePlayer(request, db, playerId, origin) {
  const requestOrigin = request.headers.get('Origin');
  if (requestOrigin && requestOrigin !== origin && !allowedCorsOrigins.has(requestOrigin)) {
    return json({ error: 'origin_not_allowed' }, 403, request, origin);
  }
  const token = request.headers.get('Authorization')?.match(/^Bearer ([0-9a-f]{64})$/)?.[1];
  if (!token) return json({ error: 'missing_player_token' }, 401, request, origin);
  const hash = new Uint8Array(await crypto.subtle.digest('SHA-256', encoder.encode(token)));
  const tokenHash = Array.from(hash, byte => byte.toString(16).padStart(2, '0')).join('');
  if (request.method === 'DELETE') {
    const result = await db.prepare('DELETE FROM leaderboard WHERE player_id = ? AND token_hash = ?')
      .bind(playerId, tokenHash).run();
    return result.meta.changes ? new Response(null, { status: 204, headers: corsHeaders(request, origin) })
      : json({ error: 'missing_player' }, 404, request, origin);
  }
  const score = await smallJson(request);
  const name = cleanName(score?.name);
  if (!isValidName(name) || !levels.has(score?.level) ||
      !Number.isSafeInteger(score?.points) || score.points < 0 || score.points > 10000000) {
    return json({ error: 'invalid_score' }, 400, request, origin);
  }
  if (await isNameTaken(db, name, playerId)) {
    return json({ error: 'name_taken' }, 409, request, origin);
  }
  const result = await db.prepare(
    'INSERT INTO leaderboard (player_id, token_hash, name, level, points, updated_at) VALUES (?, ?, ?, ?, ?, ?) ' +
      'ON CONFLICT(player_id) DO UPDATE SET name = excluded.name, level = excluded.level, ' +
      'points = MAX(leaderboard.points, excluded.points), updated_at = CASE WHEN excluded.points > leaderboard.points ' +
      'THEN excluded.updated_at ELSE leaderboard.updated_at END WHERE leaderboard.token_hash = excluded.token_hash',
  ).bind(playerId, tokenHash, name, score.level, score.points, Date.now()).run();
  return result.meta.changes ? json({ saved: true }, 200, request, origin) : json({ error: 'wrong_player_token' }, 403, request, origin);
}

function escapeHtml(text) {
  return String(text).replace(/[&<>"']/g, character => ({
    '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;',
  })[character]);
}

async function rankingPage(db) {
  const players = await standings(db);
  const maxPoints = players.length ? Math.max(1, players[0].points) : 1;
  const initials = name => Array.from(String(name || '?').trim()).slice(0, 2).join('').toUpperCase();
  const podiumOrder = [1, 0, 2].filter(i => i < players.length);
  const podium = players.length ? `<section class="podium">${podiumOrder.map(idx => {
    const p = players[idx];
    const place = idx + 1;
    return `<article class="pod pod-${place}">
      <span class="pod-rank">#${place}</span>
      <div class="pod-avatar">${escapeHtml(initials(p.name))}</div>
      <strong>${escapeHtml(p.name)}</strong>
      <span class="lvl">${p.level}</span>
      <b>${p.points}</b>
    </article>`;
  }).join('')}</section>` : '';
  const rest = players.slice(3);
  const list = players.length
    ? (rest.length ? `<ol class="board" start="4">${rest.map((player, i) => {
        const place = i + 4;
        const pct = Math.max(4, Math.round(100 * player.points / maxPoints));
        return `<li style="animation-delay:${Math.min(i * 30, 450)}ms">
          <span class="rank">${place}</span>
          <span class="avatar-mini">${escapeHtml(initials(player.name))}</span>
          <div class="who"><strong>${escapeHtml(player.name)}</strong><div class="bar"><i style="width:${pct}%"></i></div></div>
          <span class="lvl">${player.level}</span>
          <b>${player.points}</b>
        </li>`;
      }).join('')}</ol>` : '')
    : '<p class="empty">Таблица пока пуста. Первый игрок появится здесь сразу после выбора ника в Wordspace.</p>';
  return new Response(`<!doctype html>
    <html lang="ru"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
    <meta name="theme-color" content="#0d0e19"><title>Общий рейтинг · Wordspace</title>
    <style>
    *{box-sizing:border-box}body{margin:0;background:#0d0e19;color:#f8f6ff;font:16px/1.5 "Segoe UI Variable","Segoe UI",system-ui,sans-serif;
    background-image:radial-gradient(ellipse 52% 45% at 10% 4%,rgba(114,78,206,.36),transparent 72%),radial-gradient(ellipse 48% 44% at 92% 10%,rgba(56,128,198,.28),transparent 72%);min-height:100vh}
    header{background:rgba(16,17,30,.78);backdrop-filter:blur(16px);border-bottom:1px solid rgba(182,168,232,.2);padding:18px max(5%,calc((100vw - 880px)/2));display:flex;justify-content:space-between;align-items:center}
    a{color:#d1baff;font-weight:700;text-decoration:none}a:hover{text-decoration:underline}
    main{max-width:900px;margin:38px auto 64px;padding:0 20px}h1{font-size:clamp(2rem,5.5vw,3.1rem);line-height:1.06;margin:0 0 8px;letter-spacing:-.045em}
    .sub{color:#b5b2cc;margin:0 0 26px}
    .podium{display:grid;grid-template-columns:repeat(3,minmax(0,1fr));gap:14px;align-items:end;margin-bottom:22px}
    .pod{position:relative;display:grid;justify-items:center;gap:8px;padding:20px 14px;border-radius:22px;background:rgba(32,29,52,.82);border:1px solid rgba(182,168,232,.26);backdrop-filter:blur(14px);text-align:center;animation:rise .45s ease both}
    .pod-1{padding:26px 14px;border-color:rgba(247,219,144,.65);background:linear-gradient(155deg,rgba(78,60,28,.75),rgba(30,27,50,.9));box-shadow:0 16px 40px rgba(247,212,124,.14)}
    .pod-2{border-color:rgba(215,224,242,.45);animation-delay:70ms}.pod-3{border-color:rgba(245,188,158,.45);animation-delay:140ms}
    .pod-rank{font-size:.82rem;font-weight:800;padding:3px 10px;border-radius:99px;background:rgba(255,255,255,.08)}
    .pod-1 .pod-rank{background:rgba(247,219,144,.2);color:#ffe49c}.pod-2 .pod-rank{color:#dce6f7}.pod-3 .pod-rank{color:#f5bc9e}
    .pod-avatar{width:56px;height:56px;border-radius:50%;display:grid;place-items:center;font-weight:800;font-size:1.2rem;background:rgba(209,186,255,.16);border:2px solid rgba(209,186,255,.45)}
    .pod-1 .pod-avatar{width:66px;height:66px;font-size:1.35rem;border-color:#ffd977;color:#ffe49c;background:rgba(247,212,124,.18)}
    .pod strong{font-size:1.05rem;overflow-wrap:anywhere}.pod b{color:#b6f7c6;font-size:1.25rem}
    .board,.empty{background:rgba(27,27,44,.78);border:1px solid rgba(182,168,232,.22);border-radius:22px;padding:10px 18px;backdrop-filter:blur(12px);margin:0}
    .board{list-style:none}.board li{display:grid;grid-template-columns:34px 38px minmax(0,1fr) 52px auto;align-items:center;gap:12px;border-bottom:1px solid rgba(182,168,232,.13);padding:12px 4px;animation:rise .36s ease both}
    .board li:last-child{border-bottom:0}.rank{font-weight:800;color:#9a97b6;text-align:center}
    .avatar-mini{width:36px;height:36px;border-radius:50%;display:grid;place-items:center;font-size:.82rem;font-weight:800;background:rgba(209,186,255,.15);border:1px solid rgba(209,186,255,.32);color:#e6dcff}
    .who{min-width:0}.who strong{display:block;overflow-wrap:anywhere}
    .bar{height:4px;border-radius:99px;background:rgba(255,255,255,.08);margin-top:5px;overflow:hidden}.bar i{display:block;height:100%;background:linear-gradient(90deg,#d1baff,#b6f7c6);border-radius:99px}
    .lvl{color:#d1baff;background:rgba(62,46,88,.6);border:1px solid rgba(209,186,255,.25);border-radius:8px;padding:2px 8px;text-align:center;font-size:.82rem;font-weight:700}
    .board b{color:#b6f7c6;font-size:1.05rem}
    @keyframes rise{from{opacity:0;transform:translateY(10px)}to{opacity:1;transform:none}}
    @media(max-width:620px){.podium{grid-template-columns:1fr}.pod-1{order:-1}}
    </style></head><body><header><a href="/">← Wordspace</a><a href="/windows">Скачать для Windows</a></header><main><h1>Общий рейтинг Wordspace</h1>
    <p class="sub">Все игроки Wordspace · Участников: ${players.length}</p>${podium}${list}</main></body></html>`,
  { headers: { ...baseApiHeaders, 'Content-Type': 'text/html; charset=utf-8' } });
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
  return new Response(`<!doctype html><html lang="ru"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
    <meta name="theme-color" content="#0d0e19"><title>Wordspace для Windows · ${current.version}</title><link rel="stylesheet" href="/styles.css"></head>
    <body><div class="ambient" aria-hidden="true"></div><main class="shell" style="max-width:760px;padding-block:48px">
    <a class="text-link" href="/">← Вернуться на сайт Wordspace</a>
    <section class="panel" style="padding:28px;margin-top:16px">
      <span class="pill-badge">Windows · Версия ${current.version}</span>
      <h1 style="margin:14px 0 10px;font-size:clamp(1.9rem,4.5vw,2.75rem);letter-spacing:-.04em">Wordspace для Windows</h1>
      <p style="color:var(--muted);line-height:1.55">96 тем и 1 536 слов от A1 до C2, офлайн-озвучка, 12 интерактивных тренажёров, избранные слова ★, спринт дня, серия дней и локальные диалоги с ИИ.</p>
      <div class="actions" style="margin-top:20px">
        <a class="button primary" href="/windows/Wordspace.exe" download>Скачать Wordspace.exe (${current.version})</a>
        <a class="button secondary" href="https://github.com/almaprel88-rgb/wordspace" target="_blank" rel="noopener">Исходный код на GitHub</a>
      </div>
      <h2 style="margin:26px 0 8px;font-size:1.2rem">Что нового в ${current.version}</h2>
      <ul style="color:var(--muted);line-height:1.65;padding-inline-start:1.25rem;margin:0">
        <li>Новый космонавт Космо и интерактивный гайд-тур по всем разделам (включая Настройки с 7 цветовыми темами).</li>
        <li>108 тем и 1 728 уникальных слов, блокировка уровней выше текущего и итоговая контрольная для перехода на следующий уровень.</li>
        <li>Общий рейтинг всех игроков с пьедесталом Топ-3, уникальным ником, анимацией достижений и кнопкой «Перевод» в диалогах с ИИ.</li>
      </ul>
      <h2 style="margin:24px 0 8px;font-size:1.2rem">Как обновиться</h2>
      <p style="color:var(--muted);line-height:1.55">Начиная с версии 2.5 приложение само скачивает подписанные обновления в фоне и ставит их при следующем запуске. Для ручной установки закрой Wordspace и замени старый <code>Wordspace.exe</code> скачанным файлом (папку <code>ai</code> оставь рядом). Весь прогресс, слова, избранное и очки сохранятся.</p>
    </section></main></body></html>`,
    {headers:{'Content-Type':'text/html; charset=utf-8','Cache-Control':'no-cache'}});
}

export default {
  async fetch(request, env) {
    const url = new URL(request.url);
    if (url.pathname === '/windows' || url.pathname.startsWith('/windows/')) return releaseRoute(request, env.RELEASES, url.pathname);
    const id = url.pathname.match(/^\/api\/leaderboard\/([0-9a-f]{32})$/)?.[1];
    const isLeaderboardApi = url.pathname === '/api/leaderboard' || url.pathname === '/api/leaderboard/check' || Boolean(id);
    if (isLeaderboardApi && request.method === 'OPTIONS') {
      return new Response(null, { status: 204, headers: corsHeaders(request, url.origin) });
    }
    if (isLeaderboardApi || url.pathname === '/ranking') {
      if (!env.DB) return json({ error: 'ranking_unavailable' }, 503, request, url.origin);
      try {
        if (url.pathname === '/ranking' && request.method === 'GET') return await rankingPage(env.DB);
        if (url.pathname === '/api/leaderboard/check' && request.method === 'GET') return await checkNameRoute(request, env.DB, url);
        if (!id && url.pathname === '/api/leaderboard' && request.method === 'GET') {
          const players = await standings(env.DB);
          return json({ players, total: players.length }, 200, request, url.origin);
        }
        if (id && ['PUT', 'DELETE'].includes(request.method)) return await updatePlayer(request, env.DB, id, url.origin);
        return json({ error: 'method_not_allowed' }, 405, request, url.origin);
      } catch {
        return json({ error: 'ranking_unavailable' }, 503, request, url.origin);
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
