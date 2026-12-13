'use strict';

const icons = {
  orbit: '<circle cx="12" cy="12" r="6"/><ellipse cx="12" cy="12" rx="11" ry="3.6" transform="rotate(-37 12 12)"/><circle cx="19" cy="5" r="1" fill="currentColor"/>',
  grid: '<rect x="3.5" y="3.5" width="7" height="7" rx="1.5"/><rect x="13.5" y="3.5" width="7" height="7" rx="1.5"/><rect x="3.5" y="13.5" width="7" height="7" rx="1.5"/><rect x="13.5" y="13.5" width="7" height="7" rx="1.5"/>',
  book: '<path d="M12 5.5C9.4 3.7 6.2 3.3 3 4.5v14c3.2-1.2 6.4-.8 9 1 2.6-1.8 5.8-2.2 9-1v-14c-3.2-1.2-6.4-.8-9 1v14z"/>',
  bolt: '<path d="m13 2-9 12h7l-1 8 10-12h-7l1-8z"/>',
  flame: '<path d="M12 22c4.1 0 7-3 7-6.6 0-3.2-2-5.3-3-6.3.2 2-1 3.3-2.3 3.1 1-3.9-1.2-7.5-3-9.2.2 3.8-2.6 5.9-4.1 8C5.5 12.5 5 14 5 15.4 5 19 8 22 12 22z"/><path d="M9 19c0-1.7 1-2.8 3-4.5.2 1.8 2.9 2.1 2.9 4.3 0 1.5-1.4 2.9-3 2.9S9 20.5 9 19z"/>',
  user: '<circle cx="12" cy="8" r="3.5"/><path d="M5 20v-1.3c0-2.5 2-4.5 4.5-4.5h5c2.5 0 4.5 2 4.5 4.5V20"/>',
  sparkle: '<path d="M10 3c.4 4.7 2.3 6.6 7 7-4.7.4-6.6 2.3-7 7-.4-4.7-2.3-6.6-7-7 4.7-.4 6.6-2.3 7-7zM18 14v6m-3-3h6"/>',
  play: '<path d="M8 5.6v12.8c0 .4.4.7.8.5l10-6.4c.4-.2.4-.8 0-1l-10-6.4c-.4-.2-.8.1-.8.5z" fill="currentColor" stroke="none"/>',
  message: '<path d="M20 11.5c0 3.9-3.6 7-8 7-1.2 0-2.3-.2-3.4-.6L4 20l1.5-3.8A6.4 6.4 0 0 1 4 11.5c0-3.9 3.6-7 8-7s8 3.1 8 7z"/><path d="M8.5 11.5h7"/>',
  coffee: '<path d="M4 8h13v6a4 4 0 0 1-4 4H8a4 4 0 0 1-4-4V8zm13 1h2a2 2 0 0 1 0 4h-2M3 21h16M8 5V3m4 2V3"/>',
  plane: '<path d="m3 13 7.6.1 5.8-6.9c1.1-1.3 2.7-2 3.5-1.3s.5 2.5-.7 3.8l-5.8 6.9.4 7.1-2-.9-1.9-5.4-3 2-.8 2-1.2-.5.2-3.4-2.9-2.1.8-1.4z"/>',
  home: '<path d="M3 11 12 3l9 8M5.5 9v11h13V9M10 20v-6h4v6"/>',
  heart: '<path d="M20.5 6.2a4.8 4.8 0 0 0-6.8 0L12 8l-1.7-1.8a4.8 4.8 0 1 0-6.8 6.8L12 21l8.5-8a4.8 4.8 0 0 0 0-6.8z"/>',
  briefcase: '<rect x="3" y="7" width="18" height="13" rx="2"/><path d="M8 7V5a1 1 0 0 1 1-1h6a1 1 0 0 1 1 1v2M3 12l9 3 9-3m-9 1v3"/>',
  target: '<circle cx="12" cy="12" r="9"/><circle cx="12" cy="12" r="5"/><circle cx="12" cy="12" r="1"/>',
  volume: '<path d="M4 9v6h4l5 4V5L8 9H4zm13 .3c1.3 1.5 1.3 3.9 0 5.4m2.8-8.2a8.4 8.4 0 0 1 0 11"/>',
  repeat: '<path d="M4.6 9a7.5 7.5 0 1 1-.2 5.7M4.5 4.5v5h5"/>',
  globe: '<circle cx="12" cy="12" r="9"/><ellipse cx="12" cy="12" rx="4" ry="9"/><path d="M3 12h18"/>',
  cards: '<rect x="6" y="5" width="13" height="15" rx="2"/><path d="m5 17-2-.5-.8-12L15 3m-5 7h5m-5 4h4"/>',
  chevron: '<path d="m6 9 6 6 6-6"/>',
  pencil: '<path d="m4 16-.8 4.8L8 20 20 8l-4-4L4 16zm10-10 4 4"/>',
  headset: '<path d="M4 14v-2a8 8 0 0 1 16 0v2"/><rect x="3.5" y="12.5" width="4.5" height="7" rx="1.8"/><rect x="16" y="12.5" width="4.5" height="7" rx="1.8"/>',
  check: '<path d="m5 12 4 4L19 6"/>',
  trophy: '<path d="M8 4h8v6a4 4 0 0 1-8 0V4zm0 2H4v2a4 4 0 0 0 4 4m8-6h4v2a4 4 0 0 1-4 4m-4 2v5m-4 1h8"/>',
  star: '<path d="m12 3 2.9 5.9 6.5.9-4.7 4.6 1.1 6.4L12 17.8 6.2 20.8l1.1-6.4-4.7-4.6 6.5-.9L12 3z"/>',
  settings: '<circle cx="12" cy="12" r="3"/><path d="M19.4 15a1.65 1.65 0 0 0 .33 1.82l.06.06a2 2 0 1 1-2.83 2.83l-.06-.06a1.65 1.65 0 0 0-1.82-.33 1.65 1.65 0 0 0-1 1.51V21a2 2 0 1 1-4 0v-.09A1.65 1.65 0 0 0 9 19.4a1.65 1.65 0 0 0-1.82.33l-.06.06a2 2 0 1 1-2.83-2.83l.06-.06a1.65 1.65 0 0 0 .33-1.82 1.65 1.65 0 0 0-1.51-1H3a2 2 0 1 1 0-4h.09A1.65 1.65 0 0 0 4.6 9a1.65 1.65 0 0 0-.33-1.82l-.06-.06a2 2 0 1 1 2.83-2.83l.06.06a1.65 1.65 0 0 0 1.82.33H9a1.65 1.65 0 0 0 1-1.51V3a2 2 0 1 1 4 0v.09a1.65 1.65 0 0 0 1 1.51 1.65 1.65 0 0 0 1.82-.33l.06-.06a2 2 0 1 1 2.83 2.83l-.06.06a1.65 1.65 0 0 0-.33 1.82V9c.26.6.85 1 1.51 1H21a2 2 0 1 1 0 4h-.09a1.65 1.65 0 0 0-1.51 1z"/>',
  palette: '<circle cx="13.5" cy="6.5" r=".8" fill="currentColor"/><circle cx="17.5" cy="10.5" r=".8" fill="currentColor"/><circle cx="8.5" cy="7.5" r=".8" fill="currentColor"/><circle cx="6.5" cy="12.5" r=".8" fill="currentColor"/><path d="M12 2C6.5 2 2 6.5 2 12s4.5 10 10 10c.9 0 1.7-.7 1.7-1.6 0-.4-.2-.8-.4-1.1-.3-.3-.4-.7-.4-1.1 0-.9.7-1.6 1.6-1.6H17c2.8 0 5-2.2 5-5 0-5.3-4.5-9.6-10-9.6z"/>',
};

const icon = (name, className = '') => `<span class="${className}" data-icon="${name}">${iconDrawing(name)}</span>`;

function iconDrawing(name) {
  return `<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.65" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">${icons[name] || ''}</svg>`;
}

function esc(value) {
  return String(value ?? '').replace(/[&<>"']/g, ch => ({
    '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;',
  })[ch]);
}

const siteThemes = [
  { id: 'violet', name: 'Космос', desc: 'Классический фиолетовый и мята', bg: 'linear-gradient(135deg, #2d1f4e, #16182c)', dots: ['#d1baff', '#b6f7c6', '#86a0f7'], meta: '#0d0e19' },
  { id: 'ocean', name: 'Океан', desc: 'Глубокий синий и бирюза', bg: 'linear-gradient(135deg, #10325c, #0a1829)', dots: ['#7ed0ff', '#6ef3db', '#47b5e8'], meta: '#08101c' },
  { id: 'emerald', name: 'Изумруд', desc: 'Ночной лес и свежая мята', bg: 'linear-gradient(135deg, #123e2f, #0a1b15)', dots: ['#7ff2b8', '#a8f7e4', '#44c99b'], meta: '#081410' },
  { id: 'sunset', name: 'Закат', desc: 'Тёплый коралл и персик', bg: 'linear-gradient(135deg, #52242a, #1d1116)', dots: ['#ffad87', '#ffd98a', '#f07d7d'], meta: '#170e12' },
  { id: 'rose', name: 'Рубин', desc: 'Бархатный розовый и малина', bg: 'linear-gradient(135deg, #501f44, #1c0f1b)', dots: ['#ffa3d1', '#ffd1e8', '#e072b8'], meta: '#160c15' },
  { id: 'amber', name: 'Золото', desc: 'Тёплый янтарь и шампань', bg: 'linear-gradient(135deg, #4b3818, #1a150d)', dots: ['#f7d47c', '#ffba7a', '#e39e4b'], meta: '#14110b' },
  { id: 'slate', name: 'Графит', desc: 'Строгий стальной минимализм', bg: 'linear-gradient(135deg, #32394a, #14171f)', dots: ['#d4def5', '#a8e6cf', '#98a9c4'], meta: '#0f1116' },
];
const themeIds = new Set(siteThemes.map(t => t.id));

const levelsMeta = [
  { id: 'A1', title: 'Начальный', theme: 'mint' },
  { id: 'A2', title: 'Базовый', theme: 'peach' },
  { id: 'B1', title: 'Средний', theme: 'blue' },
  { id: 'B2', title: 'Выше среднего', theme: 'violet' },
  { id: 'C1', title: 'Продвинутый', theme: 'pink' },
  { id: 'C2', title: 'Совершенство', theme: 'yellow' },
];
const levelMap = new Map(levelsMeta.map(l => [l.id, l]));

const grammarRules = [
  { level: 'A1', title: 'Глагол to be', rule: 'С I пишем am, с he, she, it — is, с you, we, they — are. В вопросе ставим глагол перед подлежащим.', example: 'I am ready. Are you ready?', translation: 'Я готов. Ты готов?' },
  { level: 'A1', title: 'Артикли a, an и the', rule: 'A и an вводят один неопределённый предмет. The указывает на конкретный предмет, о котором собеседники уже знают. An ставится перед гласным звуком.', example: 'I saw a dog. The dog was near an old tree.', translation: 'Я увидел собаку. Она была рядом со старым деревом.' },
  { level: 'A1', title: 'Present Simple', rule: 'Говори о привычках и фактах с начальной формой глагола. После he, she и it обычно добавляй -s.', example: 'I walk to work. She walks to school.', translation: 'Я хожу на работу пешком. Она ходит в школу пешком.' },
  { level: 'A2', title: 'Past Simple', rule: 'Используй для законченных событий в прошлом. К правильному глаголу добавляется -ed. После did используется обычная форма.', example: 'Did you call? I called yesterday.', translation: 'Ты звонил? Я звонил вчера.' },
  { level: 'A2', title: 'Some, any, much и many', rule: 'Some обычно встречается в утверждениях и предложениях, any — в вопросах и отрицаниях. Many — с исчисляемыми, much — с неисчисляемыми.', example: 'Do you have any juice? How many apples do you have?', translation: 'У тебя есть сок? Сколько у тебя яблок?' },
  { level: 'A2', title: 'Планы с be going to', rule: 'Для намерения используй am, is или are + going to + глагол. Заранее согласованные планы часто выражают Present Continuous.', example: "I'm going to buy a ticket. I'm meeting Nina at six.", translation: 'Я собираюсь купить билет. Я встречаюсь с Ниной в шесть.' },
  { level: 'B1', title: 'Present Perfect и Past Simple', rule: 'Present Perfect связывает прошлое с настоящим или описывает опыт без точной даты. Past Simple подходит для события с закончившимся временем.', example: 'I have visited Rome twice. I went there last May.', translation: 'Я бывал в Риме дважды. Я ездил туда в мае прошлого года.' },
  { level: 'B1', title: 'First Conditional', rule: 'Для реального будущего условия используй Present Simple после if и will + глагол в результате.', example: 'If it rains, we will take the bus.', translation: 'Если пойдёт дождь, мы поедем на автобусе.' },
  { level: 'B1', title: 'Should, must и have to', rule: 'Should выражает совет. Must и have to выражают необходимость. Mustn’t означает запрет, don’t have to — отсутствие необходимости.', example: "You should rest. You don't have to work today.", translation: 'Тебе стоит отдохнуть. Сегодня тебе не обязательно работать.' },
  { level: 'B2', title: 'Second и Third Conditional', rule: 'Для воображаемого настоящего: if + Past Simple и would + глагол. Для несбывшегося прошлого: if + Past Perfect и would have + причастие.', example: "If I had time, I'd go. If I had known, I would have gone.", translation: 'Будь у меня время, я бы пошёл. Если бы я знал, я бы тогда пошёл.' },
  { level: 'B2', title: 'Пассивный залог', rule: 'Используй be в нужном времени и причастие, когда важнее действие или объект, чем тот, кто его совершил.', example: 'The report was published on Tuesday.', translation: 'Отчёт был опубликован во вторник.' },
  { level: 'B2', title: 'Косвенная речь', rule: 'После глагола сообщения в прошлом время часто сдвигается на шаг назад. Если факт всё ещё актуален, исходное время также бывает уместным.', example: 'She said she was ready.', translation: 'Она сказала, что готова.' },
  { level: 'C1', title: 'Осторожность в выводах (Hedging)', rule: 'May, appears to и suggests помогают обозначить степень уверенности и звучать академично и точно.', example: 'The findings suggest that the change may have helped.', translation: 'Результаты позволяют предположить, что изменение могло помочь.' },
  { level: 'C1', title: 'Инверсия после отрицательных наречий', rule: 'В формальном стиле после never, rarely и not only в начале предложения вспомогательный глагол ставится перед подлежащим.', example: 'Rarely do we see such clear results.', translation: 'Редко мы видим настолько ясные результаты.' },
  { level: 'C1', title: 'Эмфаза с What … is', rule: 'Вынеси ключевую часть мысли в конец конструкции What … is, чтобы сделать смысловой акцент.', example: 'What we need is a more reliable method.', translation: 'Нам нужен именно более надёжный метод.' },
  { level: 'C2', title: 'Оттенки регистров', rule: 'Выбирай формулировку по аудитории и цели. Формальность придаёт дистанцию, разговорность — непосредственность.', example: 'I take issue with that interpretation.', translation: 'Эта интерпретация вызывает у меня возражения.' },
  { level: 'C2', title: 'Эллипсис в сложных предложениях', rule: 'Повторяющуюся часть можно опустить, когда она однозначно восстанавливается из контекста.', example: 'The first proposal was accepted; the second, rejected.', translation: 'Первое предложение приняли, второе отклонили.' },
  { level: 'C2', title: 'Mandative subjunctive', rule: 'После формальных требований и рекомендаций в конструкции that можно использовать исходную форму глагола независимо от лица.', example: 'The panel recommended that the decision be reviewed.', translation: 'Комиссия рекомендовала пересмотреть решение.' },
];

const topics = window.wordspaceTopics.map(topic => ({
  ...topic,
  words: topic.words.map(([en, ru, example, exampleRu]) => ({
    id: en.replaceAll(' ', '-'), en, ru, example, exampleRu, topicId: topic.id, level: topic.level,
  })),
}));
const words = topics.flatMap(topic => topic.words);
const wordById = new Map(words.map(word => [word.id, word]));
const topicById = new Map(topics.map(topic => [topic.id, topic]));
const storageKey = 'wordspace.progress.v1';
const dailyGoal = 12;
const intervals = [0, 1, 3, 7, 14, 30];

const exerciseFormats = [
  { id: 'matching', title: 'Найди пары', description: 'Соедини английские слова с их переводами на интерактивной доске.', icon: 'grid', theme: 'mint' },
  { id: 'scramble', title: 'Собери слово', description: 'Сложи английское слово или выражение из перемешанных плиток.', icon: 'sparkle', theme: 'pink' },
  { id: 'sentence', title: 'Конструктор фраз', description: 'Собери английское предложение из слов по его переводу.', icon: 'message', theme: 'blue' },
  { id: 'blitz', title: 'Блиц: Верно / Нет', description: 'Скоростной раунд с таймером 8 секунд и комбо-сериями.', icon: 'bolt', theme: 'yellow' },
  { id: 'to-ru', title: 'Перевод на русский', description: 'Выбери перевод английского слова.', icon: 'globe', theme: 'mint' },
  { id: 'to-en', title: 'Перевод на английский', description: 'Найди английское слово по переводу.', icon: 'message', theme: 'violet' },
  { id: 'type', title: 'Письменный ответ', description: 'Напиши слово по-английски с подсказками по буквам.', icon: 'pencil', theme: 'peach' },
  { id: 'context', title: 'Слово в контексте', description: 'Выбери слово, которое подходит к предложению.', icon: 'book', theme: 'yellow' },
  { id: 'listen', title: 'Аудирование', description: 'Послушай слово и выбери его перевод.', icon: 'headset', theme: 'blue' },
  { id: 'sprint', title: 'Спринт дня · 5 слов', description: 'Быстрая разминка на 5 заданий разных форматов.', icon: 'flame', theme: 'peach' },
  { id: 'favorites', title: 'Избранные слова', description: 'Тренируй только слова, отмеченные звёздочкой ★.', icon: 'star', theme: 'yellow' },
  { id: 'review', title: 'Работа над ошибками', description: 'Повтори сложные слова и те, для которых пришло время.', icon: 'repeat', theme: 'pink' },
];

const audioAvailable = 'speechSynthesis' in window && 'SpeechSynthesisUtterance' in window;
const content = document.querySelector('#content');
const toast = document.querySelector('#toast');
const nav = document.querySelectorAll('[data-nav]');
let storageAvailable = true;
let progress = loadProgress();
let activeRoute = '';
let session = null;
let toastTimer;
let blitzInterval = null;
let speech;
let dictLimit = 40;
const filters = { search: '', topic: '', status: 'all', topicSearch: '', practiceTopic: '', grammarLevel: '', grammarSearch: '' };

function loadProgress() {
  const empty = { words: {}, days: {}, favorites: [], xp: 0, correct: 0, answers: 0, level: 'A1', autoSpeak: false, theme: 'violet', dailyGoal: 12, speechRate: .88 };
  try {
    const saved = JSON.parse(localStorage.getItem(storageKey) || 'null');
    if (saved && typeof saved === 'object') {
      return {
        ...empty,
        ...saved,
        favorites: Array.isArray(saved.favorites) ? saved.favorites : [],
        theme: themeIds.has(saved.theme) ? saved.theme : 'violet',
        dailyGoal: Number(saved.dailyGoal) > 0 ? Number(saved.dailyGoal) : 12,
        speechRate: Number(saved.speechRate) > 0 ? Number(saved.speechRate) : .88,
      };
    }
    return empty;
  } catch {
    return empty;
  }
}

function applyTheme(themeId) {
  const id = themeIds.has(themeId) ? themeId : 'violet';
  if (id === 'violet') delete document.documentElement.dataset.theme;
  else document.documentElement.dataset.theme = id;
  const meta = document.querySelector('meta[name="theme-color"]');
  const info = siteThemes.find(t => t.id === id);
  if (meta && info) meta.setAttribute('content', info.meta);
}

function persist() {
  if (storageAvailable) {
    try {
      localStorage.setItem(storageKey, JSON.stringify(progress));
    } catch {
      storageAvailable = false;
      announce('Браузер заблокировал сохранение. Прогресс доступен, пока эта вкладка открыта.');
    }
  }
  updateHeader();
}

function stopBlitz() {
  if (blitzInterval) {
    clearInterval(blitzInterval);
    blitzInterval = null;
  }
}

function dayKey(offset = 0) {
  const date = new Date();
  date.setDate(date.getDate() + offset);
  return `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, '0')}-${String(date.getDate()).padStart(2, '0')}`;
}

function streakLength() {
  let length = 0;
  const start = progress.days[dayKey()] ? 0 : -1;
  while (progress.days[dayKey(start - length)]) length++;
  return length;
}

function pluralDays(number) {
  if (number % 100 >= 11 && number % 100 <= 14) return 'дней';
  return ['дней', 'день', 'дня', 'дня', 'дня'][number % 10] || 'дней';
}

function isFavorite(wordId) {
  return progress.favorites.includes(wordId);
}

function toggleFavorite(wordId) {
  const idx = progress.favorites.indexOf(wordId);
  const word = wordById.get(wordId);
  if (idx >= 0) {
    progress.favorites.splice(idx, 1);
    persist();
    announce(`Убрано из избранного: ${word ? word.en : ''}`);
    return false;
  }
  progress.favorites.push(wordId);
  persist();
  announce(`Добавлено в избранное ★: ${word ? word.en : ''}`);
  return true;
}

function wordStatus(word) {
  const record = progress.words[word.id];
  if (!record) return 'new';
  if (record.due <= dayKey()) return 'due';
  return record.level >= 3 ? 'mastered' : 'seen';
}

function statusLabel(st) {
  return { new: 'Новое', seen: 'Изучается', due: 'Повторить', mastered: 'Закреплено' }[st] || 'Новое';
}

function rememberCard(word, hard) {
  const previous = progress.words[word.id];
  if (!previous || hard) {
    progress.words[word.id] = {
      level: hard ? 0 : (previous?.level ?? 0),
      due: dayKey(hard ? 0 : 1),
      difficult: hard,
    };
  }
  recordActivity(previous ? 0 : 3);
}

function recordAnswer(word, correct, bonus = 0) {
  const previous = progress.words[word.id];
  const level = correct ? Math.min((previous?.level || 0) + 1, intervals.length - 1) : 0;
  progress.words[word.id] = { level, due: dayKey(intervals[level]), difficult: !correct };
  progress.answers++;
  if (correct) progress.correct++;
  const earned = correct ? 5 + Math.max(0, bonus) : 0;
  recordActivity(earned);
  return earned;
}

function recordActivity(xp) {
  const today = dayKey();
  progress.days[today] = (progress.days[today] || 0) + 1;
  progress.xp += xp;
  persist();
}

function meter(value, max, label) {
  const safeMax = Math.max(1, max);
  const percent = Math.min(100, Math.round(100 * value / safeMax));
  return `<div class="meter" role="progressbar" aria-label="${esc(label)}" aria-valuenow="${Math.min(value, safeMax)}" aria-valuemin="0" aria-valuemax="${safeMax}"><span style="width:${percent}%"></span></div>`;
}

function updateHeader() {
  const streak = streakLength();
  const link = document.querySelector('#streak');
  link.querySelector('strong').textContent = streak;
  link.querySelector('.streak-unit').textContent = pluralDays(streak);
  link.setAttribute('aria-label', `Мой прогресс. Серия: ${streak} ${pluralDays(streak)}`);
}

function announce(message) {
  window.clearTimeout(toastTimer);
  toast.textContent = message;
  toast.hidden = false;
  toastTimer = window.setTimeout(() => { toast.hidden = true; }, 3800);
}

function audioButton(text, label = 'Прослушать') {
  return `<button class="icon-button" type="button" data-action="speak" data-text="${esc(text)}" aria-label="${esc(label)}" title="${esc(label)}">${icon('volume')}</button>`;
}

function favButton(wordId) {
  const fav = isFavorite(wordId);
  return `<button class="icon-button${fav ? ' fav-active' : ''}" type="button" data-action="toggle-fav" data-word="${esc(wordId)}" aria-label="${fav ? 'Убрать из избранного' : 'В избранное'}" title="${fav ? 'Убрать из избранного' : 'В избранное'}">${fav ? '★' : '☆'}</button>`;
}

function speak(text) {
  if (!audioAvailable) {
    announce('В этом браузере озвучка недоступна.');
    return;
  }
  window.speechSynthesis.cancel();
  const voices = window.speechSynthesis.getVoices();
  speech = new SpeechSynthesisUtterance(text);
  speech.lang = 'en-US';
  speech.rate = progress.speechRate || .88;
  const voice = voices.find(v => v.lang === 'en-US' && v.localService)
    || voices.find(v => v.lang.startsWith('en'));
  if (voice) speech.voice = voice;
  speech.onerror = event => {
    if (!['interrupted', 'canceled'].includes(event.error)) announce('Не удалось воспроизвести слово.');
  };
  window.speechSynthesis.speak(speech);
}

function levelSwitcherHtml(activeLevel, actionName) {
  return `<div class="level-bar" role="tablist" aria-label="Уровни английского">${levelsMeta.map(lvl => `
    <button type="button" class="level-pill${lvl.id === activeLevel ? ' active' : ''}" data-action="${actionName}" data-level="${lvl.id}">
      ${lvl.id} <span>${lvl.title}</span>
    </button>`).join('')}</div>`;
}

function dailyPanel() {
  const goal = progress.dailyGoal || dailyGoal;
  const count = progress.days[dayKey()] || 0;
  const done = count >= goal;
  return `<section class="panel goal theme-${done ? 'mint' : 'peach'}">
    <div class="goal-top">${icon(done ? 'check' : 'flame', 'tile-icon')}<div><h2>${done ? 'Цель дня выполнена!' : 'Цель на сегодня'}</h2><p>${done ? 'Отличный темп, так держать!' : `${goal} действий в день`}</p></div></div>
    ${meter(count, goal, 'Дневная цель')}
    <div class="goal-detail"><span>${count} / ${goal} действий</span><strong>${Math.min(Math.round(count * 100 / goal), 100)}%</strong></div>
    <a class="button primary small" href="#quiz/sprint">${icon('flame')}Спринт дня · 5 слов</a>
  </section>`;
}

function topicTile(topic) {
  const seen = topic.words.filter(word => progress.words[word.id]).length;
  const completed = seen === topic.words.length;
  return `<a class="topic theme-${topic.theme}" href="#lesson/${topic.id}">
    <div class="topic-top">${icon(topic.icon, 'tile-icon')}<span class="level${completed ? ' done' : ''}">${completed ? '✓ Пройдено' : topic.level}</span></div>
    <h3>${esc(topic.title)}</h3><p>${esc(topic.description)}</p>
    <div class="topic-foot">${meter(seen, topic.words.length, 'Просмотренные слова')}<span>${seen} / ${topic.words.length}</span></div>
  </a>`;
}

function overview() {
  const curLevel = levelMap.has(progress.level) ? progress.level : 'A1';
  const lvlMeta = levelMap.get(curLevel);
  const lvlTopics = topics.filter(t => t.level === curLevel);
  const lvlWords = lvlTopics.flatMap(t => t.words);
  const firstIncomplete = lvlTopics.find(t => t.words.some(w => !progress.words[w.id]));
  const today = new Date();
  const dayIndex = Math.floor(Date.UTC(today.getFullYear(), today.getMonth(), today.getDate()) / 86400000);
  const word = lvlWords[dayIndex % lvlWords.length] || words[0];
  const due = lvlWords.filter(w => wordStatus(w) === 'due').length;
  const mastered = lvlWords.filter(w => wordStatus(w) === 'mastered').length;
  const startLabel = lvlWords.some(w => progress.words[w.id]) ? 'Продолжить урок' : 'Начать урок';
  const lead = firstIncomplete
    ? `<a class="button primary" href="#lesson/${firstIncomplete.id}">${icon('play')}${startLabel}</a>`
    : `<a class="button primary" href="#practice">${icon('bolt')}Тренировать слова</a>`;

  content.innerHTML = `
    <section class="hero" aria-labelledby="hero-title">
      <div class="hero-art" aria-hidden="true"></div>
      <div class="hero-content">
        <div class="hero-label eyebrow">${icon('sparkle')} Английский · ${curLevel} ${lvlMeta.title} · 96 тем</div>
        <h1 id="hero-title">Твой английский<br>выходит <span>на орбиту.</span></h1>
        <p>1 536 слов от A1 до C2, карточки с озвучкой, 12 интерактивных тренажёров, избранное и справочник грамматики.</p>
        <div class="actions">
          ${lead}
          <a class="button secondary" href="#quiz/sprint">${icon('flame')}Спринт · 5 слов</a>
          <a class="button secondary" href="#dictionary">${icon('book')}Словарь</a>
        </div>
      </div>
    </section>
    <div class="dashboard">
      <section aria-labelledby="topics-title">
        <div class="section-title">
          <div>
            <h2 id="topics-title">Твой маршрут · ${curLevel}</h2>
            <p>Тем на уровне: ${lvlTopics.length} · Закреплено слов: ${mastered} из ${lvlWords.length}</p>
          </div>
          <a class="text-link" href="#dictionary">${icon('book')}Все слова · ${words.length}</a>
        </div>
        ${levelSwitcherHtml(curLevel, 'set-level')}
        <div class="topic-search"><input id="topic-search" type="search" placeholder="Поиск по темам и словам уровня ${curLevel}…" value="${esc(filters.topicSearch)}" autocomplete="off"></div>
        <div id="topics-grid" class="topics"></div>
      </section>
      <aside class="sidebar" aria-label="На сегодня">
        ${dailyPanel()}
        <section class="panel daily-word">
          <div class="eyebrow daily-label">${icon('sparkle')}Слово дня · ${word.level}</div>
          <div class="daily-head">
            <h2 lang="en">${esc(word.en)}</h2>
            <div class="daily-actions">${audioButton(word.en, 'Прослушать слово дня')}${favButton(word.id)}</div>
          </div>
          <p>${esc(word.ru)}</p>
          <p class="daily-example">«${esc(word.example)}»</p>
          <a class="text-link" href="#card/${word.id}">Открыть карточку</a>
        </section>
        <a class="panel review-shortcut" href="#dictionary/due">${icon('repeat')}Пора повторить (${curLevel})<strong>${due}</strong></a>
        <a class="panel review-shortcut" href="#dictionary/fav">${icon('star')}Избранные слова<strong>${progress.favorites.length}</strong></a>
      </aside>
    </div>`;
  renderOverviewTopics();
}

function renderOverviewTopics() {
  const grid = content.querySelector('#topics-grid');
  if (!grid) return;
  const curLevel = levelMap.has(progress.level) ? progress.level : 'A1';
  const q = normalize(filters.topicSearch);
  const matching = topics.filter(t => t.level === curLevel && (
    !q || normalize(t.title).includes(q) || normalize(t.description).includes(q) ||
    t.words.some(w => normalize(w.en).includes(q) || normalize(w.ru).includes(q))
  ));
  grid.innerHTML = matching.length
    ? matching.map(topicTile).join('')
    : '<div class="panel empty" style="grid-column:1/-1"><h3>Темы не найдены</h3><p>Попробуй другое слово или переключи уровень A1–C2.</p></div>';
}

function pageHead(title, description) {
  return `<div class="page-head"><h1>${esc(title)}</h1><p>${esc(description)}</p></div>`;
}

function selectOption(value, label, selected) {
  return `<option value="${esc(value)}"${value === selected ? ' selected' : ''}>${esc(label)}</option>`;
}

function dictionary(status) {
  dictLimit = 40;
  if (status === 'due') Object.assign(filters, { status: 'due', search: '', topic: '' });
  if (status === 'fav') Object.assign(filters, { status: 'fav', search: '', topic: '' });
  content.innerHTML = `
    ${pageHead('Словарь · 1 536 слов', 'Ищи по английским и русским словам, добавляй важные в избранное ★ и слушай произношение.')}
    <div class="filters">
      <label>Поиск<input id="word-search" type="search" placeholder="Например, ticket или билет" autocomplete="off"></label>
      <label class="select-label">Тема<select id="topic-filter">
        ${selectOption('', 'Все темы (96)', filters.topic)}
        ${topics.map(t => selectOption(t.id, `${t.level} · ${t.title}`, filters.topic)).join('')}
      </select>${icon('chevron')}</label>
      <label class="select-label">Статус<select id="status-filter">
        ${selectOption('all', 'Все слова', filters.status)}
        ${selectOption('fav', 'Избранные ★', filters.status)}
        ${selectOption('new', 'Новые', filters.status)}
        ${selectOption('seen', 'Изучаемые', filters.status)}
        ${selectOption('due', 'Пора повторить', filters.status)}
        ${selectOption('mastered', 'Закреплённые', filters.status)}
      </select>${icon('chevron')}</label>
    </div>
    <p class="count" id="word-count" role="status"></p><div id="word-results"></div>`;
  content.querySelector('#word-search').value = filters.search;
  renderDictionaryResults();
}

function normalize(text) {
  return String(text || '').toLowerCase().trim().replace(/ё/g, 'е').replace(/[’‘`]/g, "'").replace(/[–—]/g, '-').replace(/\s+/g, ' ').replace(/[.!?,;:"«»]+$/g, '').trim();
}

function stripLeadingGrammar(str) {
  return str.replace(/^(to|an|the|a)\s+/i, '').trim();
}

function damerauLevenshtein(a, b) {
  const n = a.length, m = b.length;
  const d = Array.from({ length: n + 1 }, () => new Array(m + 1).fill(0));
  for (let i = 0; i <= n; i++) d[i][0] = i;
  for (let j = 0; j <= m; j++) d[0][j] = j;
  for (let i = 1; i <= n; i++) {
    for (let j = 1; j <= m; j++) {
      const cost = a[i - 1] === b[j - 1] ? 0 : 1;
      let best = Math.min(d[i - 1][j] + 1, d[i][j - 1] + 1, d[i - 1][j - 1] + cost);
      if (i > 1 && j > 1 && a[i - 1] === b[j - 2] && a[i - 2] === b[j - 1]) {
        best = Math.min(best, d[i - 2][j - 2] + 1);
      }
      d[i][j] = best;
    }
  }
  return d[n][m];
}

function evaluateWritten(expectedRaw, writtenRaw) {
  const expected = normalize(expectedRaw);
  const answer = normalize(writtenRaw);
  if (!answer) return 'none';
  if (answer === expected) return 'exact';
  const es = stripLeadingGrammar(expected);
  const as = stripLeadingGrammar(answer);
  if (as === expected || answer === es || as === es) return 'equivalent';
  if (expected.replace(/our\b/, 'or') === answer || answer.replace(/our\b/, 'or') === expected) return 'equivalent';
  if (expected.replace(/ize\b/, 'ise') === answer || answer.replace(/ize\b/, 'ise') === expected) return 'equivalent';
  const dist = damerauLevenshtein(es, as);
  if (es.length >= 5 && dist <= (es.length <= 8 ? 1 : 2)) return 'close';
  return 'none';
}

function buildHintMask(english, revealCount) {
  let shown = 0;
  let out = '';
  for (const ch of english) {
    if (ch === ' ' || ch === '-' || ch === "'") out += ch === ' ' ? '   ' : ch;
    else if (shown < revealCount) { out += `${ch} `; shown++; }
    else out += '_ ';
  }
  return out.trim();
}

function renderDictionaryResults() {
  const query = normalize(filters.search);
  const stripped = stripLeadingGrammar(query);
  const matches = words.filter(word => {
    if (filters.topic && word.topicId !== filters.topic) return false;
    if (filters.status === 'fav') {
      if (!isFavorite(word.id)) return false;
    } else if (filters.status !== 'all' && wordStatus(word) !== filters.status) {
      return false;
    }
    if (!query) return true;
    const en = normalize(word.en);
    const ru = normalize(word.ru);
    return en.includes(query) || ru.includes(query) || (stripped && (en.includes(stripped) || ru.includes(stripped)));
  });

  if (query) {
    matches.sort((a, b) => {
      const rank = w => {
        const en = normalize(w.en), ru = normalize(w.ru);
        if (en === query || en === stripped || ru === query) return 0;
        if (en.startsWith(query) || en.startsWith(stripped) || ru.startsWith(query)) return 1;
        return 2;
      };
      return rank(a) - rank(b);
    });
  }

  content.querySelector('#word-count').textContent = `Найдено: ${matches.length} из ${words.length}`;
  const results = content.querySelector('#word-results');
  if (!matches.length) {
    const message = filters.status === 'fav' && !query && !filters.topic
      ? 'Нажми на звёздочку ☆ рядом со словом или в карточке, чтобы добавить его в избранное.'
      : filters.status === 'due' && !query && !filters.topic
      ? 'Слова появятся здесь после ошибки в тренировке или когда подойдёт срок повторения.'
      : 'Попробуй изменить запрос или фильтры.';
    results.innerHTML = `<div class="panel empty"><h2>Список пока пуст</h2><p>${message}</p><button class="button secondary" type="button" data-action="clear-filters">Показать все слова</button></div>`;
    return;
  }
  const visible = matches.slice(0, dictLimit);
  const listHtml = visible.map(word => {
    const st = wordStatus(word);
    const topic = topicById.get(word.topicId);
    return `<li>
      <strong lang="en">${esc(word.en)}</strong>
      <span class="translation">${esc(word.ru)}</span>
      <div class="word-meta">
        <span class="word-note">${topic.level} · ${esc(topic.title)}</span>
        <span class="status-chip ${st}">${statusLabel(st)}</span>
      </div>
      <div class="word-row-actions">
        ${favButton(word.id)}
        ${audioButton(word.en, `Прослушать: ${word.en}`)}
        <a class="button secondary" href="#card/${word.id}">Карточка</a>
      </div>
    </li>`;
  }).join('');
  const moreBtn = visible.length < matches.length
    ? `<button class="button secondary load-more" type="button" data-action="load-more">Показать ещё ${Math.min(40, matches.length - visible.length)}</button>`
    : '';
  results.innerHTML = `<ul class="panel word-list">${listHtml}</ul>${moreBtn}`;
}

function grammar() {
  content.innerHTML = `
    ${pageHead('Справочник грамматики', 'Ключевые правила от A1 до C2 с примерами и озвучкой — удобно освежить перед тренировкой.')}
    <div class="level-bar">
      <button type="button" class="level-pill${!filters.grammarLevel ? ' active' : ''}" data-action="grammar-level" data-level="">Все уровни</button>
      ${levelsMeta.map(l => `<button type="button" class="level-pill${filters.grammarLevel === l.id ? ' active' : ''}" data-action="grammar-level" data-level="${l.id}">${l.id}</button>`).join('')}
    </div>
    <div class="topic-search"><input id="grammar-search" type="search" placeholder="Поиск по правилам, например Conditional или Present Simple…" value="${esc(filters.grammarSearch)}" autocomplete="off"></div>
    <div id="grammar-results" class="grammar-list"></div>`;
  renderGrammarResults();
}

function renderGrammarResults() {
  const box = content.querySelector('#grammar-results');
  if (!box) return;
  const q = normalize(filters.grammarSearch);
  const list = grammarRules.filter(g =>
    (!filters.grammarLevel || g.level === filters.grammarLevel) &&
    (!q || normalize(g.title).includes(q) || normalize(g.rule).includes(q) || normalize(g.example).includes(q) || normalize(g.translation).includes(q))
  );
  if (!list.length) {
    box.innerHTML = '<div class="panel empty"><h2>Правило не найдено</h2><p>Попробуй изменить запрос или выбрать другой уровень.</p></div>';
    return;
  }
  box.innerHTML = list.map(g => {
    const meta = levelMap.get(g.level);
    return `<article class="panel grammar-card theme-${meta.theme}">
      <span class="level">${g.level} · ${meta.title}</span>
      <h2>${esc(g.title)}</h2>
      <p>${esc(g.rule)}</p>
      <div class="grammar-example">
        <div><strong lang="en">${esc(g.example)}</strong><span>${esc(g.translation)}</span></div>
        ${audioButton(g.example, 'Озвучить пример')}
      </div>
    </article>`;
  }).join('');
}

function practice() {
  const curLevel = levelMap.has(progress.level) ? progress.level : 'A1';
  const lvlTopics = topics.filter(t => t.level === curLevel);
  if (filters.practiceTopic && !lvlTopics.some(t => t.id === filters.practiceTopic)) filters.practiceTopic = '';
  const selectedTopic = filters.practiceTopic ? topicById.get(filters.practiceTopic) : null;
  const scopeWords = selectedTopic ? selectedTopic.words : lvlTopics.flatMap(t => t.words);
  const count = scopeWords.filter(w => progress.words[w.id]).length;
  const due = scopeWords.filter(w => wordStatus(w) === 'due').length;
  const favCount = (selectedTopic ? selectedTopic.words : words).filter(w => isFavorite(w.id)).length;
  const hasGap = scopeWords.some(w => progress.words[w.id] && gapFor(w));
  const hasSentence = scopeWords.some(w => progress.words[w.id] && sentenceParts(w.example).length >= 3);
  const firstTopic = selectedTopic || lvlTopics[0];
  const topicSuffix = selectedTopic ? `/${selectedTopic.id}` : '';

  content.innerHTML = `
    ${pageHead(`Тренировка · ${curLevel}`, '12 интерактивных форматов: пары, сборка слов, конструктор фраз, скоростной блиц, аудирование и спринт дня.')}
    ${levelSwitcherHtml(curLevel, 'set-practice-level')}
    <div class="filters" style="max-width:440px">
      <label class="select-label">Область тренировки<select id="practice-topic">
        ${selectOption('', `Все темы уровня ${curLevel}`, filters.practiceTopic)}
        ${lvlTopics.map(t => selectOption(t.id, `${t.title} (${t.words.filter(w => progress.words[w.id]).length}/${t.words.length})`, filters.practiceTopic)).join('')}
      </select>${icon('chevron')}</label>
    </div>
    <section class="panel practice-feature theme-violet">
      <div>${icon('bolt', 'tile-icon')}<div><h2>Смешанная контрольная</h2><p>До 12 интерактивных заданий: сборка слов, конструктор фраз, блиц, перевод и письмо.</p></div></div>
      <a class="button primary" href="${count ? `#quiz/mixed${topicSuffix}` : `#lesson/${firstTopic.id}`}">${icon('play')}${count ? 'Начать контрольную' : 'Выучить первые слова'}</a>
    </section>
    <div class="practice-grid">${exerciseFormats.map(format => {
      const audioBlocked = format.id === 'listen' && !audioAvailable;
      let hint = '';
      if (format.id === 'sprint') hint = '';
      else if (format.id === 'favorites' && !favCount) hint = 'Отметь слова звёздочкой ☆ в словаре или карточках.';
      else if (format.id === 'review' && !due) hint = 'Пока нет слов на повторение.';
      else if (audioBlocked) hint = 'Озвучка недоступна в этом браузере.';
      else if (format.id !== 'favorites' && !count) hint = 'Сначала пройди несколько карточек на этом уровне.';
      else if (format.id === 'matching' && count < 2) hint = 'Нужно минимум 2 пройденных слова.';
      else if (format.id === 'context' && !hasGap) hint = 'Станет доступно после карточек с подходящими примерами.';
      else if (format.id === 'sentence' && !hasSentence) hint = 'Станет доступно после карточек с предложениями.';
      const btnLabel = format.id === 'review' ? `Начать · ${due}`
        : format.id === 'favorites' ? `Начать · ${favCount}`
        : format.id === 'sprint' ? 'Поехали!' : 'Начать';
      return `<section class="panel practice-card theme-${format.theme}">
        ${icon(format.icon, 'tile-icon')}
        <div><h2>${format.title}</h2><p>${format.description}</p></div>
        ${hint ? `<div class="practice-hint">${hint}</div>` : `<a class="button ${format.id === 'sprint' ? 'primary' : 'secondary'} small" href="#quiz/${format.id}${topicSuffix}">${btnLabel}</a>`}
      </section>`;
    }).join('')}</div>`;
}

function sessionFrame(back, backLabel, title, index, length, inner, streak = 0) {
  const streakHtml = streak >= 2
    ? `<span class="streak-pill${streak >= 5 ? ' hot' : ''}">Серия x${streak}${streak >= 6 ? ' · +2' : streak >= 3 ? ' · +1' : ''}</span>`
    : '';
  return `<div class="session">
    <a class="text-link" href="${back}">${backLabel}</a>
    <div class="session-head"><h1>${esc(title)}</h1><div class="session-head-right">${streakHtml}<strong>${Math.min(index + 1, length)} / ${length}</strong></div></div>
    ${meter(index, length, 'Прогресс занятия')}
    ${inner}
  </div>`;
}

function startLesson(topic, singleWord) {
  stopBlitz();
  const remaining = topic.words.filter(word => !progress.words[word.id]);
  const queue = singleWord ? [singleWord] : remaining.length ? remaining : topic.words;
  session = { kind: 'lesson', topic, singleWord, queue, index: 0, revealed: false };
  renderLesson();
}

function renderLesson() {
  const { topic, singleWord, queue, index, revealed } = session;
  const back = singleWord ? '#dictionary' : '#overview';
  const backLabel = singleWord ? 'К словарю' : 'К обзору';
  if (index >= queue.length) {
    content.innerHTML = sessionFrame(back, backLabel, topic.title, index, queue.length, `
      <section class="panel results theme-mint">${icon('check', 'tile-icon')}<h2>${singleWord ? 'Карточка пройдена' : 'Урок завершён'}</h2>
        <p>Карточки пройдены: ${queue.length}. Выбери интерактивную тренировку, чтобы закрепить тему:</p>
        <div class="session-actions">
          <a class="button primary" href="#quiz/mixed/${topic.id}">${icon('bolt')}Контрольная</a>
          <a class="button secondary" href="#quiz/matching/${topic.id}">${icon('grid')}Найди пары</a>
          <a class="button secondary" href="#quiz/blitz/${topic.id}">${icon('flame')}Блиц</a>
          <a class="button secondary" href="${back}">${backLabel}</a>
        </div>
      </section>`);
    return;
  }
  const word = queue[index];
  content.innerHTML = sessionFrame(back, backLabel, singleWord ? 'Карточка слова' : topic.title, index, queue.length, `
    <section class="panel flashcard">
      <div class="flash-top">
        <div><div class="eyebrow">Карточка · ${topic.level} · ${esc(topic.title)}</div><h2 class="flash-word" lang="en">${esc(word.en)}</h2></div>
        <div class="daily-actions">${audioButton(word.en)}${favButton(word.id)}</div>
      </div>
      ${revealed ? `<p class="flash-translation">${esc(word.ru)}</p>` : ''}
      <div class="example">
        <div><p lang="en">${esc(word.example)}</p>${revealed ? `<p>${esc(word.exampleRu)}</p>` : ''}</div>
        ${audioButton(word.example, 'Озвучить пример')}
      </div>
      ${revealed
        ? `<div class="session-actions">
            <button class="button secondary" type="button" data-action="hard">${icon('repeat')}Повторить позже [2]</button>
            <button class="button primary" type="button" data-action="known">${icon('check')}Запомнил [1]</button>
          </div>`
        : `<div class="session-actions"><button class="button primary" type="button" data-action="reveal">Показать перевод [Пробел]</button></div>`}
      <div class="flash-foot">
        <span>Клавиши: Пробел — перевод · R — слово · E — пример · 1/2 — оценка</span>
        <button class="button ${progress.autoSpeak ? 'primary' : 'secondary'} small" type="button" data-action="toggle-auto-speak">
          ${icon('volume')}Авто-озвучка: ${progress.autoSpeak ? 'Вкл' : 'Выкл'}
        </button>
      </div>
    </section>`);
  if (!revealed && progress.autoSpeak) speak(word.en);
}

function shuffle(items) {
  const result = [...items];
  for (let i = result.length - 1; i > 0; i--) {
    const j = Math.floor(Math.random() * (i + 1));
    [result[i], result[j]] = [result[j], result[i]];
  }
  return result;
}

function shuffleDistinct(items) {
  if (items.length <= 1) return [...items];
  let out = shuffle(items);
  for (let attempt = 0; attempt < 6; attempt++) {
    if (out.some((v, idx) => v !== items[idx])) return out;
    out = shuffle(items);
  }
  if (out.length >= 2) [out[0], out[1]] = [out[1], out[0]];
  return out;
}

function gapFor(word) {
  const escaped = word.en.replace(/[.*+?^${}()|[\]\\]/g, '\\$&');
  const rx = new RegExp(`\\b${escaped}\\b`, 'i');
  return rx.test(word.example) ? word.example.replace(rx, '_____') : null;
}

function scrambleParts(english) {
  const trimmed = english.trim();
  const parts = trimmed.split(/\s+/).filter(Boolean);
  if (parts.length >= 3) return parts;
  return [...trimmed].filter(ch => ch !== ' ');
}

function sentenceParts(sentence) {
  return String(sentence || '').trim().split(/\s+/).filter(Boolean);
}

function makeQuestions(queue, mode, scopePool) {
  if (mode === 'matching') {
    const rounds = [];
    let offset = 0;
    while (offset < queue.length) {
      let take = Math.min(5, queue.length - offset);
      if (queue.length - (offset + take) === 1 && take === 5) take = 4;
      const batch = queue.slice(offset, offset + take);
      offset += take;
      if (batch.length < 2) break;
      rounds.push({ word: batch[0], format: 'matching', matchLeft: batch, matchRight: shuffleDistinct(batch) });
    }
    return rounds;
  }

  const baseFormats = ['to-ru', 'to-en', 'type', 'context', 'scramble', 'sentence', 'blitz'];
  if (audioAvailable) baseFormats.push('listen');
  const mixedFormats = shuffle(baseFormats);

  return queue.map((word, index) => {
    const isMixed = ['mixed', 'review', 'sprint', 'favorites'].includes(mode);
    let format = isMixed ? mixedFormats[index % mixedFormats.length] : mode;
    const gap = gapFor(word);
    if (format === 'context' && !gap) format = 'to-en';
    const sAnswer = sentenceParts(word.example);
    if (format === 'sentence' && sAnswer.length < 3) format = 'scramble';

    let pool = word.topicId ? topicById.get(word.topicId).words.filter(w => w !== word) : [];
    if (pool.length < 3) pool = scopePool.filter(w => w !== word);
    const distractors = shuffle(pool).slice(0, 3);
    const options = shuffle([word, ...distractors]);

    const q = { word, format, options, gap };
    if (format === 'scramble') {
      q.answerTokens = scrambleParts(word.en);
      q.tokens = shuffleDistinct(q.answerTokens);
      q.multiWord = word.en.trim().split(/\s+/).length >= 3;
    }
    if (format === 'sentence') {
      q.answerTokens = sAnswer;
      q.tokens = shuffleDistinct(sAnswer);
    }
    if (format === 'blitz') {
      q.blitzIsTrue = Math.random() < .5 || !distractors.length;
      q.blitzShown = q.blitzIsTrue ? word : distractors[0];
    }
    return q;
  });
}

function startQuiz(mode, topic, repeatWords) {
  stopBlitz();
  const curLevel = levelMap.has(progress.level) ? progress.level : 'A1';
  const levelWords = topics.filter(t => t.level === curLevel).flatMap(t => t.words);
  const scopePool = topic ? topic.words : (mode === 'favorites' ? words : levelWords);

  let eligible;
  if (repeatWords) {
    eligible = repeatWords;
  } else if (mode === 'favorites') {
    eligible = scopePool.filter(w => isFavorite(w.id));
  } else if (mode === 'sprint') {
    const knownOrFav = scopePool.filter(w => progress.words[w.id] || isFavorite(w.id));
    eligible = knownOrFav.length ? knownOrFav : scopePool;
  } else {
    eligible = scopePool.filter(w => mode === 'review' ? wordStatus(w) === 'due' : progress.words[w.id]);
  }

  if (mode === 'context') eligible = eligible.filter(w => gapFor(w));
  if (mode === 'sentence') eligible = eligible.filter(w => sentenceParts(w.example).length >= 3);

  const shuffled = shuffle(eligible);
  if (mode === 'review') {
    shuffled.sort((a, b) => Number(Boolean(progress.words[b.id]?.difficult)) - Number(Boolean(progress.words[a.id]?.difficult)));
  }
  if (mode === 'sprint') {
    shuffled.sort((a, b) =>
      (Number(wordStatus(b) === 'due') - Number(wordStatus(a) === 'due')) ||
      (Number(isFavorite(b.id)) - Number(isFavorite(a.id)))
    );
  }

  const maxCount = mode === 'sprint' ? 5 : mode === 'matching' ? 15 : 12;
  const queue = shuffled.slice(0, maxCount);
  const questions = makeQuestions(queue, mode, scopePool);

  if (!questions.length || (mode === 'listen' && !audioAvailable)) {
    const title = mode === 'listen' && !audioAvailable ? 'Озвучка недоступна' : 'Нет слов для тренировки';
    const message = mode === 'favorites'
      ? 'Отметь слова звёздочкой ☆ в словаре или карточках, чтобы тренировать их здесь.'
      : mode === 'review'
      ? 'Здесь появятся сложные слова и слова, которые пора повторить.'
      : 'Открой урок на этом уровне или выбери другой формат.';
    content.innerHTML = `<div class="session panel empty"><h1>${title}</h1><p>${message}</p><a class="button primary" href="#practice">К тренировкам</a></div>`;
    return;
  }

  session = {
    kind: 'quiz', mode, topic, questions, index: 0, score: 0, xpEarned: 0,
    streak: 0, bestStreak: 0, mistakes: [], answer: null,
    pickedTokens: [], hintCount: 0,
    matchLeft: null, matchRight: null, matchDone: [], matchErrors: [], matchBadPair: null,
  };
  renderQuiz();
}

function streakBonus() {
  if (!session) return 0;
  return session.streak >= 6 ? 2 : session.streak >= 3 ? 1 : 0;
}

function resetQuestionUi() {
  stopBlitz();
  if (!session) return;
  session.pickedTokens = [];
  session.hintCount = 0;
  session.matchLeft = null;
  session.matchRight = null;
  session.matchDone = [];
  session.matchErrors = [];
  session.matchBadPair = null;
}

function renderQuiz() {
  stopBlitz();
  const { mode, topic, questions, index, score, xpEarned, streak, bestStreak, mistakes, answer } = session;
  const fmtInfo = exerciseFormats.find(f => f.id === mode);
  const title = (mode === 'mixed' ? 'Смешанная контрольная' : fmtInfo.title) + (topic ? ` · ${topic.title}` : '');
  const back = topic ? `#lesson/${topic.id}` : '#practice';
  const backLabel = topic ? 'К уроку' : 'К тренировкам';

  if (index >= questions.length) {
    const finishedReview = mode === 'review' && !words.some(w => wordStatus(w) === 'due');
    let next = '<button class="button primary" type="button" data-action="new-quiz">Ещё тренировка</button>';
    if (mistakes.length) next = '<button class="button primary" type="button" data-action="repeat-mistakes">Повторить ошибки</button>';
    else if (finishedReview) next = '<a class="button primary" href="#quiz/mixed">Смешанная контрольная</a>';
    content.innerHTML = sessionFrame(back, backLabel, title, index, questions.length, `
      <section class="panel results theme-mint">${icon('trophy', 'tile-icon')}
        <h2>Тренировка завершена</h2>
        <p>Правильных ответов: ${score} из ${questions.length} · +${xpEarned} XP${bestStreak >= 2 ? ` · Лучшая серия: x${bestStreak}` : ''}</p>
        ${mistakes.length ? `<ul>${mistakes.map(w => `<li><strong lang="en">${esc(w.en)}</strong> — ${esc(w.ru)}</li>`).join('')}</ul>` : '<p>Блестящий результат — все слова вспомнились без ошибок!</p>'}
        <div class="session-actions">${next}<a class="button secondary" href="#practice">К тренировкам</a></div>
      </section>`);
    return;
  }

  const q = questions[index];
  if (q.format === 'matching') { renderMatching(q, back, backLabel, title); return; }
  if (q.format === 'scramble' || q.format === 'sentence') { renderBuilder(q, back, backLabel, title); return; }
  if (q.format === 'blitz') { renderBlitz(q, back, backLabel, title); return; }

  const { word, format, options } = q;
  const toEnglish = format === 'to-en' || format === 'type' || format === 'context';
  const isAudio = format === 'listen';
  const isContext = format === 'context';
  const prompt = isAudio ? 'Что ты услышал?' : isContext ? q.gap : toEnglish ? word.ru : word.en;
  const instruction = isAudio ? 'Аудирование' : format === 'type' ? 'Напиши по-английски'
    : isContext ? 'Выбери слово для пропуска' : toEnglish ? 'Выбери английское слово' : 'Выбери перевод';

  const optionsHtml = options.map((option, pos) => {
    const st = !answer ? '' : option === word ? ' correct' : option.id === answer.picked ? ' wrong' : '';
    return `<button class="option${st}" type="button" data-action="choose" data-word="${esc(option.id)}"${answer ? ' disabled' : ''}>
      <span class="option-key" aria-hidden="true">${pos + 1}</span><span${toEnglish ? ' lang="en"' : ''}>${esc(toEnglish ? option.en : option.ru)}</span></button>`;
  }).join('');

  const hintHtml = session.hintCount > 0 ? `<div class="hint-line">Подсказка: ${esc(buildHintMask(word.en, session.hintCount))}</div>` : '';
  const field = `${hintHtml}<form class="answer-field"><label>Твой ответ<input name="answer" lang="en" placeholder="Введи слово по-английски" autocomplete="off" autocapitalize="off" spellcheck="false" required></label>
    <button class="button secondary" type="button" data-action="written-hint">${icon('sparkle')}Подсказка</button>
    <button class="button primary" type="submit">Проверить</button></form>`;

  content.innerHTML = sessionFrame(back, backLabel, title, index, questions.length, `
    <section class="panel question">
      <div class="eyebrow">${instruction}</div>
      <h2${!toEnglish && !isAudio && !isContext ? ' lang="en"' : ''}>${esc(prompt)}</h2>
      ${isContext ? `<p class="question-sub">${esc(word.exampleRu)}</p>` : ''}
      ${isAudio ? `<div class="audio-prompt"><button class="button secondary" type="button" data-action="play-question">${icon('volume')}Прослушать</button></div>` : ''}
      ${format === 'type' ? (answer ? `<p class="question-sub">Твой ответ: <strong>${esc(answer.picked)}</strong></p>` : field) : `<div class="options">${optionsHtml}</div>`}
      ${feedbackHtml(q)}
    </section>`, streak);
}

function feedbackHtml(q) {
  const { answer, index, questions } = session;
  if (!answer) return '';
  const word = q.word;
  const cls = !answer.correct ? ' wrong' : answer.match === 'close' ? ' close' : '';
  const head = !answer.correct ? (answer.timedOut ? 'Время вышло' : 'Правильный ответ')
    : answer.match === 'close' ? `Почти точно (опечатка) · +${answer.earned} XP`
    : `Правильно! · +${answer.earned} XP`;
  const mainLine = q.format === 'sentence'
    ? `<span lang="en">${esc(word.example)}</span>`
    : `<span lang="en">${esc(word.en)}</span> — ${esc(word.ru)}`;
  return `<div class="feedback${cls}" role="status">
    <strong>${head}</strong>${mainLine}
    ${q.format !== 'sentence' ? `<div class="feedback-example">Пример: <span lang="en">${esc(word.example)}</span></div>` : ''}
    <div style="margin-top:8px;display:flex;gap:6px">${audioButton(word.en, 'Слово')}${audioButton(word.example, 'Пример')}</div>
  </div>
  <div class="session-actions"><button class="button primary" type="button" data-action="next-question">${index + 1 === questions.length ? 'Показать результат' : 'Следующий вопрос'}</button></div>`;
}

function renderMatching(q, back, backLabel, title) {
  const { matchDone, matchLeft, matchRight, matchBadPair, answer, index, questions, streak } = session;
  const leftHtml = q.matchLeft.map(w => {
    const done = matchDone.includes(w.id);
    const sel = matchLeft === w.id;
    const bad = matchBadPair && matchBadPair[0] === w.id;
    const cls = done ? ' correct' : bad ? ' wrong' : sel ? ' selected' : '';
    return `<button class="option match-item${cls}" type="button" data-action="match-left" data-word="${esc(w.id)}"${done || answer ? ' disabled' : ''}>
      <span lang="en">${done ? '✓ ' : ''}${esc(w.en)}</span>
    </button>`;
  }).join('');
  const rightHtml = q.matchRight.map(w => {
    const done = matchDone.includes(w.id);
    const sel = matchRight === w.id;
    const bad = matchBadPair && matchBadPair[1] === w.id;
    const cls = done ? ' correct' : bad ? ' wrong' : sel ? ' selected' : '';
    return `<button class="option match-item${cls}" type="button" data-action="match-right" data-word="${esc(w.id)}"${done || answer ? ' disabled' : ''}>
      <span>${done ? '✓ ' : ''}${esc(w.ru)}</span>
    </button>`;
  }).join('');
  const doneBlock = answer ? `
    <div class="feedback${answer.correct ? '' : ' close'}" role="status">
      <strong>${answer.correct ? 'Идеально! Все пары собраны без ошибок!' : 'Раунд завершён'}</strong>
      ${answer.correct ? 'Отличная скорость и точность.' : 'Слова с ошибками добавлены на повторение.'}
    </div>
    <div class="session-actions"><button class="button primary" type="button" data-action="next-question">${index + 1 === questions.length ? 'Показать результат' : 'Следующий раунд'}</button></div>` : '';

  content.innerHTML = sessionFrame(back, backLabel, title, index, questions.length, `
    <section class="panel question">
      <div class="eyebrow">Найди пары · Интерактивная доска</div>
      <p class="question-sub" style="margin-top:6px">Выбери английское слово слева и его перевод справа.</p>
      <div class="match-board"><div class="match-col">${leftHtml}</div><div class="match-col">${rightHtml}</div></div>
      ${doneBlock}
    </section>`, streak);
}

function renderBuilder(q, back, backLabel, title) {
  const { pickedTokens, answer, index, questions, streak } = session;
  const isSentence = q.format === 'sentence';
  const eyebrow = isSentence ? 'Конструктор фраз · Собери предложение'
    : q.multiWord ? 'Собери выражение из частей' : 'Собери слово из букв';
  const prompt = isSentence ? q.word.exampleRu : q.word.ru;
  const trayHtml = pickedTokens.length
    ? pickedTokens.map((tokIdx, pos) => `<button type="button" class="tile-chip picked" data-action="unpick-token" data-pos="${pos}"${answer ? ' disabled' : ''}>${esc(q.tokens[tokIdx])}</button>`).join('')
    : `<span class="builder-empty">${isSentence ? 'Кликай по словам ниже, чтобы собрать предложение…' : 'Нажимай на плитки или печатай буквы на клавиатуре…'}</span>`;
  const poolHtml = !answer ? `<div class="builder-pool">${q.tokens.map((tok, idx) =>
    `<button type="button" class="tile-chip" data-action="pick-token" data-idx="${idx}"${pickedTokens.includes(idx) ? ' disabled' : ''}>${esc(tok)}</button>`).join('')}</div>
    <div class="session-actions">
      <button class="button primary" type="button" data-action="submit-builder"${pickedTokens.length ? '' : ' disabled'}>${icon('check')}Проверить</button>
      <button class="button secondary" type="button" data-action="builder-hint">${icon('sparkle')}Подсказка</button>
      <button class="button secondary" type="button" data-action="builder-clear"${pickedTokens.length ? '' : ' disabled'}>${icon('repeat')}Сбросить</button>
    </div>` : '';

  content.innerHTML = sessionFrame(back, backLabel, title, index, questions.length, `
    <section class="panel question">
      <div class="eyebrow">${eyebrow}</div>
      <h2>${esc(prompt)}</h2>
      ${isSentence ? `<p class="question-sub">Ключевое слово: ${esc(q.word.ru)}</p>` : ''}
      <div class="builder-tray">${trayHtml}</div>
      ${poolHtml}
      ${feedbackHtml(q)}
    </section>`, streak);
}

function renderBlitz(q, back, backLabel, title) {
  const { answer, index, questions, streak } = session;
  content.innerHTML = sessionFrame(back, backLabel, title, index, questions.length, `
    <section class="panel question">
      <div class="blitz-head">
        <div class="eyebrow">Блиц на время · Верный ли перевод?</div>
        <div class="blitz-time" id="blitz-time">${answer ? (answer.timedOut ? 'Время вышло' : 'Принято') : '8.0 с'}</div>
      </div>
      <div class="blitz-bar"><span id="blitz-bar-fill"></span></div>
      <div class="blitz-card">
        <div style="display:flex;justify-content:space-between;align-items:center;gap:10px">
          <h2 style="margin:0" lang="en">${esc(q.word.en)}</h2>
          ${audioButton(q.word.en)}
        </div>
        <div class="blitz-arrow">↓</div>
        <div class="blitz-ru">${esc(q.blitzShown.ru)}</div>
      </div>
      <div class="blitz-actions">
        <button class="button blitz-yes" type="button" data-action="blitz-yes"${answer ? ' disabled' : ''}>✓ Верно [1 / ←]</button>
        <button class="button blitz-no" type="button" data-action="blitz-no"${answer ? ' disabled' : ''}>✕ Неверно [2 / →]</button>
      </div>
      ${feedbackHtml(q)}
    </section>`, streak);

  if (!answer) {
    const totalMs = 8000;
    const start = Date.now();
    const fill = content.querySelector('#blitz-bar-fill');
    const label = content.querySelector('#blitz-time');
    blitzInterval = setInterval(() => {
      if (!session || session.kind !== 'quiz' || session.answer) { stopBlitz(); return; }
      const rem = Math.max(0, totalMs - (Date.now() - start));
      const ratio = rem / totalMs;
      if (fill) {
        fill.style.width = `${(ratio * 100).toFixed(1)}%`;
        fill.style.background = ratio < .3 ? '#e87a98' : ratio < .55 ? 'var(--yellow)' : 'var(--mint)';
      }
      if (label) label.textContent = `${(rem / 1000).toFixed(1)} с`;
      if (rem <= 0) {
        stopBlitz();
        answerBlitz(false, true);
      }
    }, 60);
  }
}

function answerBlitz(saidTrue, timedOut) {
  stopBlitz();
  const q = session?.questions?.[session.index];
  if (!q || session.answer) return;
  const correct = !timedOut && saidTrue === q.blitzIsTrue;
  finalizeQuestion(q, correct, correct ? 'exact' : 'none', '', timedOut);
}

function finalizeQuestion(q, correct, match, picked, timedOut = false) {
  if (correct) {
    session.score++;
    session.streak++;
    if (session.streak > session.bestStreak) session.bestStreak = session.streak;
  } else {
    session.streak = 0;
    if (!session.mistakes.includes(q.word)) session.mistakes.push(q.word);
  }
  const earned = recordAnswer(q.word, correct, correct ? streakBonus() : 0);
  session.xpEarned += earned;
  session.answer = { picked, correct, match, earned, timedOut };
  renderQuiz();
  focusAction('next-question');
}

function checkAnswer(picked, typed = false) {
  const q = session?.questions?.[session.index];
  if (!q || session.answer) return;
  const { word } = q;
  if (typed) {
    const match = evaluateWritten(word.en, picked);
    if (!normalize(picked)) return;
    finalizeQuestion(q, match !== 'none', match, picked);
  } else {
    const correct = picked === word.id;
    finalizeQuestion(q, correct, correct ? 'exact' : 'none', picked);
  }
}

function handleMatchPick(wordId, side) {
  const q = session?.questions?.[session.index];
  if (!q || session.answer) return;
  session.matchBadPair = null;
  if (side === 'left') session.matchLeft = session.matchLeft === wordId ? null : wordId;
  else session.matchRight = session.matchRight === wordId ? null : wordId;

  if (session.matchLeft && session.matchRight) {
    const leftId = session.matchLeft;
    const rightId = session.matchRight;
    session.matchLeft = null;
    session.matchRight = null;
    const word = wordById.get(leftId);
    if (leftId === rightId) {
      session.matchDone.push(leftId);
      session.streak++;
      if (session.streak > session.bestStreak) session.bestStreak = session.streak;
      const clean = !session.matchErrors.includes(leftId);
      session.xpEarned += recordAnswer(word, clean, clean ? streakBonus() : 0);
      if (session.matchDone.length === q.matchLeft.length) {
        const perfect = session.matchErrors.length === 0;
        if (perfect) session.score++;
        session.answer = { correct: perfect, match: perfect ? 'exact' : 'none', earned: 0 };
      }
    } else {
      session.streak = 0;
      session.matchBadPair = [leftId, rightId];
      if (!session.matchErrors.includes(leftId)) session.matchErrors.push(leftId);
      if (word && !session.mistakes.includes(word)) session.mistakes.push(word);
      announce('Пара не совпала — попробуй ещё раз.');
    }
  }
  renderQuiz();
}

function submitBuilder() {
  const q = session?.questions?.[session.index];
  if (!q || session.answer || !session.pickedTokens.length) return;
  const joinWithSpace = q.format === 'sentence' || q.multiWord;
  const assembled = session.pickedTokens.map(i => q.tokens[i]).join(joinWithSpace ? ' ' : '');
  const expected = q.format === 'sentence' ? q.word.example : q.word.en;
  const correct = q.format === 'sentence'
    ? normalize(assembled) === normalize(expected)
    : normalize(assembled) === normalize(expected) || normalize(assembled).replace(/\s+/g, '') === expected.replace(/\s+/g, '').toLowerCase();
  finalizeQuestion(q, correct, correct ? 'exact' : 'none', assembled);
}

function applyBuilderHint() {
  const q = session?.questions?.[session.index];
  if (!q || session.answer) return;
  let valid = 0;
  while (valid < session.pickedTokens.length && valid < q.answerTokens.length &&
    q.tokens[session.pickedTokens[valid]].toLowerCase() === q.answerTokens[valid].toLowerCase()) {
    valid++;
  }
  session.pickedTokens.length = valid;
  if (valid < q.answerTokens.length) {
    const needed = q.answerTokens[valid].toLowerCase();
    for (let i = 0; i < q.tokens.length; i++) {
      if (!session.pickedTokens.includes(i) && q.tokens[i].toLowerCase() === needed) {
        session.pickedTokens.push(i);
        break;
      }
    }
  }
  renderQuiz();
}

function showProgress() {
  const studied = words.filter(word => progress.words[word.id]).length;
  const mastered = words.filter(word => (progress.words[word.id]?.level || 0) >= 3).length;
  const accuracy = progress.answers ? `${Math.round(progress.correct * 100 / progress.answers)}%` : '—';
  const stats = [
    ['cards', 'mint', studied, 'Пройдено слов'],
    ['check', 'violet', mastered, 'Закреплено слов'],
    ['target', 'blue', accuracy, 'Точность ответов'],
    ['bolt', 'yellow', `${progress.xp}`, `XP · ★ ${progress.favorites.length}`],
  ];
  const today = new Date();
  const days = Array.from({ length: 7 }, (_, index) => {
    const date = new Date(today);
    date.setDate(date.getDate() - 6 + index);
    const active = Boolean(progress.days[dayKey(index - 6)]);
    const name = date.toLocaleDateString('ru-RU', { weekday: 'short' });
    const full = date.toLocaleDateString('ru-RU', { weekday: 'long', month: 'long', day: 'numeric' });
    return `<div class="week-day" aria-label="${full}. ${active ? 'Есть занятия' : 'Нет занятий'}">
      <span>${name}</span><span class="day-marker${active ? ' active' : ''}${index === 6 ? ' today' : ''}">${active ? icon('check') : date.getDate()}</span></div>`;
  }).join('');

  const breakdown = levelsMeta.map(lvl => {
    const lvlWords = words.filter(w => w.level === lvl.id);
    const seen = lvlWords.filter(w => progress.words[w.id]).length;
    const done = lvlWords.filter(w => wordStatus(w) === 'mastered').length;
    return `<button type="button" class="level-card theme-${lvl.theme}" data-action="jump-level" data-level="${lvl.id}">
      <div class="level-card-head"><strong>${lvl.id} · ${lvl.title}</strong><span>${seen}/${lvlWords.length}</span></div>
      ${meter(seen, lvlWords.length, lvl.id)}
      <small>Закреплено слов: ${done}</small>
    </button>`;
  }).join('');

  content.innerHTML = `
    ${pageHead('Мой прогресс', 'Слово считается закреплённым после трёх правильных ответов подряд.')}
    <div class="stats-grid">${stats.map(([glyph, theme, number, label]) => `<section class="panel stat theme-${theme}">${icon(glyph, 'tile-icon')}<strong>${number}</strong><p>${label}</p></section>`).join('')}</div>
    <div class="progress-layout"><section class="panel week"><h2>Последние 7 дней</h2><div class="week-days">${days}</div></section>${dailyPanel()}</div>
    <section class="panel level-breakdown">
      <h2>Прогресс по уровням A1–C2</h2>
      <p>Нажми на любой уровень, чтобы открыть его темы.</p>
      <div class="level-cards">${breakdown}</div>
    </section>
    <div class="actions" style="margin-top:16px">
      <a class="button secondary" href="#settings">${icon('settings')}Настройки и цвета сайта</a>
    </div>`;
}

function showSettings() {
  const curTheme = progress.theme || 'violet';
  const curGoal = progress.dailyGoal || dailyGoal;
  const curRate = progress.speechRate || .88;
  const goals = [5, 10, 12, 20, 30];
  const rates = [
    { val: .75, label: 'Медленно (0.75×)' },
    { val: .88, label: 'Обычно (0.88×)' },
    { val: 1.05, label: 'Быстро (1.05×)' },
  ];

  content.innerHTML = `
    ${pageHead('Настройки сайта', 'Выбери любимую цветовую палитру, дневную цель и параметры озвучки. Всё сохраняется автоматически.')}
    <div class="settings-stack">
      <section class="panel settings-card">
        <h2>Цветовая тема сайта</h2>
        <p>Палитра применяется мгновенно ко всем страницам, карточкам и тренажёрам.</p>
        <div class="theme-cards">
          ${siteThemes.map(t => {
            const active = t.id === curTheme;
            return `<button type="button" class="theme-card${active ? ' active' : ''}" data-action="set-theme" data-theme="${t.id}" aria-pressed="${active}">
              <div class="theme-preview" style="background:${t.bg}">
                <div class="theme-dots">${t.dots.map(c => `<i style="background:${c}"></i>`).join('')}</div>
                ${active ? '<span class="theme-check">✓</span>' : ''}
              </div>
              <div><strong>${t.name}</strong><span>${t.desc}</span></div>
            </button>`;
          }).join('')}
        </div>
      </section>

      <section class="panel settings-card">
        <h2>Обучение и озвучка</h2>
        <div class="setting-rows">
          <div class="setting-row">
            <div><h3>Дневная цель</h3><p>Сколько действий нужно выполнить за день для заполнения шкалы.</p></div>
            <div class="choice-pills">
              ${goals.map(g => `<button type="button" class="level-pill${g === curGoal ? ' active' : ''}" data-action="set-goal" data-goal="${g}">${g}</button>`).join('')}
            </div>
          </div>
          <div class="setting-row">
            <div><h3>Авто-озвучка карточек</h3><p>Автоматически произносить английское слово при открытии новой карточки.</p></div>
            <button type="button" class="button ${progress.autoSpeak ? 'primary' : 'secondary'} small" data-action="toggle-auto-speak">
              ${icon('volume')}${progress.autoSpeak ? 'Включено' : 'Выключено'}
            </button>
          </div>
          <div class="setting-row">
            <div><h3>Скорость озвучки</h3><p>Настрой темп английской речи в карточках и аудировании.</p></div>
            <div class="choice-pills">
              ${rates.map(r => `<button type="button" class="level-pill${Math.abs(r.val - curRate) < .02 ? ' active' : ''}" data-action="set-rate" data-rate="${r.val}">${r.label}</button>`).join('')}
            </div>
          </div>
          <div class="setting-row">
            <div><h3>Сброс локального прогресса</h3><p>Очистит изученные слова, серию дней и избранное в этом браузере (тема сохранится).</p></div>
            <button type="button" class="button danger small" data-action="reset-progress">Сбросить прогресс</button>
          </div>
        </div>
      </section>
    </div>`;
}

function renderRoute({ focus = true } = {}) {
  const next = window.location.hash.slice(1) || 'overview';
  if (activeRoute === next) return;
  activeRoute = next;
  stopBlitz();
  if (audioAvailable) window.speechSynthesis.cancel();
  session = null;
  const [page, key, topicKey] = next.split('/');
  const selectedTab = ['dictionary', 'card'].includes(page) ? 'dictionary'
    : ['practice', 'quiz'].includes(page) ? 'practice'
    : page === 'grammar' ? 'grammar'
    : page === 'settings' ? 'settings'
    : page === 'progress' ? 'progress' : 'overview';
  for (const link of nav) {
    if (link.dataset.nav === selectedTab) link.setAttribute('aria-current', 'page');
    else link.removeAttribute('aria-current');
  }
  const topic = topicById.get(key);
  const word = wordById.get(key);
  if (page === 'dictionary') dictionary(key);
  else if (page === 'practice') practice();
  else if (page === 'grammar') grammar();
  else if (page === 'settings') showSettings();
  else if (page === 'progress') showProgress();
  else if (page === 'lesson' && topic) startLesson(topic);
  else if (page === 'card' && word) startLesson(topicById.get(word.topicId), word);
  else if (page === 'quiz' && (key === 'mixed' || exerciseFormats.some(format => format.id === key))) startQuiz(key, topicById.get(topicKey));
  else overview();
  if (focus) {
    window.scrollTo(0, 0);
    content.focus({ preventScroll: true });
  }
}

function focusAction(action) {
  content.querySelector(`[data-action="${action}"]`)?.focus({ preventScroll: true });
}

content.addEventListener('click', event => {
  const button = event.target.closest('button[data-action]');
  if (!button) return;
  switch (button.dataset.action) {
    case 'speak':
      speak(button.dataset.text);
      break;
    case 'toggle-fav':
      toggleFavorite(button.dataset.word);
      if (session?.kind === 'lesson') renderLesson();
      else if (activeRoute.startsWith('dictionary')) renderDictionaryResults();
      else if (activeRoute === 'overview' || !activeRoute) overview();
      break;
    case 'set-level':
      progress.level = button.dataset.level;
      filters.topicSearch = '';
      persist();
      overview();
      break;
    case 'set-practice-level':
      progress.level = button.dataset.level;
      filters.practiceTopic = '';
      persist();
      practice();
      break;
    case 'jump-level':
      progress.level = button.dataset.level;
      persist();
      window.location.hash = '#overview';
      break;
    case 'grammar-level':
      filters.grammarLevel = button.dataset.level;
      grammar();
      break;
    case 'load-more':
      dictLimit += 40;
      renderDictionaryResults();
      break;
    case 'toggle-auto-speak':
      progress.autoSpeak = !progress.autoSpeak;
      persist();
      if (session?.kind === 'lesson') renderLesson();
      else if (activeRoute === 'settings') showSettings();
      break;
    case 'set-theme': {
      const nextTheme = button.dataset.theme;
      if (themeIds.has(nextTheme)) {
        progress.theme = nextTheme;
        applyTheme(nextTheme);
        persist();
        const info = siteThemes.find(t => t.id === nextTheme);
        announce(`Тема изменена: ${info ? info.name : nextTheme}`);
        if (activeRoute === 'settings') showSettings();
      }
      break;
    }
    case 'set-goal':
      progress.dailyGoal = Number(button.dataset.goal) || 12;
      persist();
      announce(`Дневная цель: ${progress.dailyGoal} действий`);
      if (activeRoute === 'settings') showSettings();
      break;
    case 'set-rate':
      progress.speechRate = Number(button.dataset.rate) || .88;
      persist();
      speak('Welcome to Wordspace');
      if (activeRoute === 'settings') showSettings();
      break;
    case 'reset-progress':
      if (window.confirm('Точно сбросить весь локальный прогресс на сайте?')) {
        const keepTheme = progress.theme;
        const keepGoal = progress.dailyGoal;
        const keepRate = progress.speechRate;
        const keepAuto = progress.autoSpeak;
        progress = { words: {}, days: {}, favorites: [], xp: 0, correct: 0, answers: 0, level: 'A1', autoSpeak: keepAuto, theme: keepTheme, dailyGoal: keepGoal, speechRate: keepRate };
        persist();
        announce('Локальный прогресс очищен.');
        showSettings();
      }
      break;
    case 'play-question':
      speak(session.questions[session.index].word.en);
      break;
    case 'clear-filters':
      Object.assign(filters, { search: '', topic: '', status: 'all' });
      dictionary();
      content.querySelector('#word-search')?.focus();
      break;
    case 'reveal':
      session.revealed = true;
      renderLesson();
      focusAction('known');
      break;
    case 'hard':
    case 'known':
      rememberCard(session.queue[session.index], button.dataset.action === 'hard');
      session.index++;
      session.revealed = false;
      renderLesson();
      if (session.index < session.queue.length) focusAction('reveal');
      else content.querySelector('.results .primary')?.focus();
      break;
    case 'choose':
      checkAnswer(button.dataset.word);
      break;
    case 'written-hint':
      session.hintCount++;
      renderQuiz();
      content.querySelector('.answer-field input')?.focus();
      break;
    case 'match-left':
      handleMatchPick(button.dataset.word, 'left');
      break;
    case 'match-right':
      handleMatchPick(button.dataset.word, 'right');
      break;
    case 'pick-token':
      session.pickedTokens.push(Number(button.dataset.idx));
      renderQuiz();
      break;
    case 'unpick-token':
      session.pickedTokens.splice(Number(button.dataset.pos), 1);
      renderQuiz();
      break;
    case 'builder-hint':
      applyBuilderHint();
      break;
    case 'builder-clear':
      session.pickedTokens = [];
      renderQuiz();
      break;
    case 'submit-builder':
      submitBuilder();
      break;
    case 'blitz-yes':
      answerBlitz(true, false);
      break;
    case 'blitz-no':
      answerBlitz(false, false);
      break;
    case 'next-question':
      session.index++;
      session.answer = null;
      resetQuestionUi();
      renderQuiz();
      content.querySelector('.results .primary, .answer-field input, [data-action="play-question"], .option')?.focus({ preventScroll: true });
      break;
    case 'repeat-mistakes':
      startQuiz(session.mode, session.topic, session.mistakes);
      content.focus({ preventScroll: true });
      break;
    case 'new-quiz':
      startQuiz(session.mode, session.topic);
      content.focus({ preventScroll: true });
      break;
  }
});

content.addEventListener('input', event => {
  if (event.target.id === 'word-search') {
    filters.search = event.target.value;
    dictLimit = 40;
    renderDictionaryResults();
  } else if (event.target.id === 'topic-search') {
    filters.topicSearch = event.target.value;
    renderOverviewTopics();
  } else if (event.target.id === 'grammar-search') {
    filters.grammarSearch = event.target.value;
    renderGrammarResults();
  }
});

content.addEventListener('change', event => {
  if (event.target.id === 'practice-topic') {
    filters.practiceTopic = event.target.value;
    practice();
    return;
  }
  const keys = { 'topic-filter': 'topic', 'status-filter': 'status' };
  const key = keys[event.target.id];
  if (!key) return;
  filters[key] = event.target.value;
  dictLimit = 40;
  renderDictionaryResults();
});

content.addEventListener('submit', event => {
  if (!event.target.classList.contains('answer-field')) return;
  event.preventDefault();
  const input = event.target.elements.answer;
  if (!normalize(input.value)) {
    input.focus();
    return;
  }
  checkAnswer(input.value.trim(), true);
});

window.addEventListener('keydown', event => {
  if (event.repeat || event.altKey || event.ctrlKey || event.metaKey ||
      event.target.matches('input, select, textarea, [contenteditable]')) return;

  if (session?.kind === 'lesson' && session.index < session.queue.length) {
    const word = session.queue[session.index];
    if (event.key === 'r' || event.key === 'R') { event.preventDefault(); speak(word.en); return; }
    if (event.key === 'e' || event.key === 'E') { event.preventDefault(); speak(word.example); return; }
    if (!session.revealed && event.code === 'Space') {
      event.preventDefault();
      session.revealed = true;
      renderLesson();
      return;
    }
    if (session.revealed && (event.key === '1' || event.key === 'ArrowRight')) {
      event.preventDefault();
      content.querySelector('[data-action="known"]')?.click();
      return;
    }
    if (session.revealed && (event.key === '2' || event.key === 'ArrowLeft')) {
      event.preventDefault();
      content.querySelector('[data-action="hard"]')?.click();
      return;
    }
    return;
  }

  if (session?.kind !== 'quiz' || session.answer) return;
  const q = session.questions[session.index];
  if (!q) return;

  if (q.format === 'blitz') {
    if (event.key === '1' || event.key === 'ArrowLeft') { event.preventDefault(); answerBlitz(true, false); }
    else if (event.key === '2' || event.key === 'ArrowRight') { event.preventDefault(); answerBlitz(false, false); }
    return;
  }
  if (q.format === 'scramble') {
    if (event.key === 'Backspace' && session.pickedTokens.length) {
      event.preventDefault();
      session.pickedTokens.pop();
      renderQuiz();
      return;
    }
    if (event.key === 'Enter' && session.pickedTokens.length) {
      event.preventDefault();
      submitBuilder();
      return;
    }
    if (/^[a-zA-Z]$/.test(event.key)) {
      const ch = event.key.toLowerCase();
      for (let i = 0; i < q.tokens.length; i++) {
        if (!session.pickedTokens.includes(i) && q.tokens[i].toLowerCase() === ch) {
          event.preventDefault();
          session.pickedTokens.push(i);
          renderQuiz();
          return;
        }
      }
    }
    return;
  }
  if (/^[1-4]$/.test(event.key)) {
    const option = content.querySelectorAll('.option')[Number(event.key) - 1];
    if (!option) return;
    event.preventDefault();
    option.click();
  }
});

window.addEventListener('hashchange', () => renderRoute());
document.querySelector('.skip-link').addEventListener('click', event => {
  event.preventDefault();
  content.focus();
});
window.addEventListener('storage', event => {
  if (event.key !== storageKey) return;
  progress = loadProgress();
  applyTheme(progress.theme);
  updateHeader();
  if (!session) {
    activeRoute = '';
    renderRoute({ focus: false });
  }
});

for (const element of document.querySelectorAll('[data-icon]')) element.innerHTML = iconDrawing(element.dataset.icon);
if (audioAvailable) window.speechSynthesis.getVoices();
applyTheme(progress.theme);
updateHeader();
renderRoute({ focus: false });
