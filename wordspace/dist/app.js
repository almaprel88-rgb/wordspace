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
  crown: '<path d="M3 18 5 7l4.5 5L12 5l2.5 7L19 7l2 11H3zm1 3h16"/>',
  lock: '<rect x="5" y="11" width="14" height="9" rx="2"/><path d="M8 11V8a4 4 0 0 1 8 0v3"/><path d="M12 14.5v2.5"/>',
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
  { id: 'A1', title: 'Начальный', theme: 'mint', rank: 0, answerPoints: 2, lessonPoints: 10 },
  { id: 'A2', title: 'Базовый', theme: 'peach', rank: 1, answerPoints: 3, lessonPoints: 12 },
  { id: 'B1', title: 'Средний', theme: 'blue', rank: 2, answerPoints: 4, lessonPoints: 15 },
  { id: 'B2', title: 'Выше среднего', theme: 'violet', rank: 3, answerPoints: 5, lessonPoints: 18 },
  { id: 'C1', title: 'Продвинутый', theme: 'pink', rank: 4, answerPoints: 6, lessonPoints: 22 },
  { id: 'C2', title: 'Совершенство', theme: 'yellow', rank: 5, answerPoints: 7, lessonPoints: 25 },
];
const levelMap = new Map(levelsMeta.map(l => [l.id, l]));

const rewardsMeta = [
  { points: 25, title: 'Первый полёт', icon: 'plane', theme: 'mint' },
  { points: 75, title: 'На орбите', icon: 'orbit', theme: 'violet' },
  { points: 150, title: 'Исследователь', icon: 'globe', theme: 'blue' },
  { points: 300, title: 'Звёздный словарь', icon: 'sparkle', theme: 'pink' },
  { points: 600, title: 'Мастер Wordspace', icon: 'trophy', theme: 'yellow' },
  { points: 1200, title: 'Легенда орбиты', icon: 'bolt', theme: 'mint' },
  { points: 2000, title: 'Навигатор смыслов', icon: 'target', theme: 'blue' },
  { points: 3000, title: 'Голос галактики', icon: 'message', theme: 'pink' },
  { points: 5000, title: 'Командор Wordspace', icon: 'flame', theme: 'yellow' },
];
const RENAME_COST_XP = 100;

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
let rankingCache = null;
let rankingSyncTimer = null;
let rankingSyncBusy = false;
let pendingRouteAfterNick = '';
const SITE_VERSION = '2.21.14';
const rankingApiBase = (window.location.hostname === 'wordspace.185-70-184-64.sslip.io' || window.location.hostname === '185.70.184.64')
  ? '' : 'https://wordspace.185-70-184-64.sslip.io';
const filters = { search: '', topic: '', status: 'all', topicSearch: '', practiceTopic: '', grammarLevel: '', grammarSearch: '', rankingSearch: '', rankingLevel: '' };

function emptyProfile() {
  return { words: {}, days: {}, favorites: [], passedExams: [], completedTopics: [], xp: 0, correct: 0, answers: 0, dialogueReplies: 0, level: 'A1', maxUnlockedLevel: 'A1', autoSpeak: false, theme: 'violet', dailyGoal: 12, speechRate: .88, rankingId: '', rankingToken: '', rankingName: '', nicknameChanges: 0, emailVerified: false, guideDone: false, progressRevision: 0, progressDirty: false };
}

function loadProgress() {
  const empty = emptyProfile();
  try {
    const saved = JSON.parse(localStorage.getItem(storageKey) || 'null');
    if (saved && typeof saved === 'object') {
      const lvl = levelMap.has(saved.level) ? saved.level : 'A1';
      const maxLvl = levelMap.has(saved.maxUnlockedLevel) ? saved.maxUnlockedLevel : lvl;
      const seenWords = saved.words && typeof saved.words === 'object' ? saved.words : {};
      const completedTopics = Array.isArray(saved.completedTopics)
        ? saved.completedTopics
        : topics.filter(t => t.words.every(w => Boolean(seenWords[w.id]))).map(t => t.id);
      return {
        ...empty,
        ...saved,
        level: lvl,
        maxUnlockedLevel: levelMap.get(maxLvl).rank >= levelMap.get(lvl).rank ? maxLvl : lvl,
        favorites: Array.isArray(saved.favorites) ? saved.favorites : [],
        passedExams: Array.isArray(saved.passedExams) ? saved.passedExams : [],
        completedTopics,
        theme: themeIds.has(saved.theme) ? saved.theme : 'violet',
        dailyGoal: Number(saved.dailyGoal) > 0 ? Number(saved.dailyGoal) : 12,
        speechRate: Number(saved.speechRate) > 0 ? Number(saved.speechRate) : .88,
        rankingId: typeof saved.rankingId === 'string' ? saved.rankingId : '',
        rankingToken: typeof saved.rankingToken === 'string' ? saved.rankingToken : '',
        rankingName: typeof saved.rankingName === 'string' ? saved.rankingName : '',
        nicknameChanges: Number(saved.nicknameChanges) > 0 ? Math.floor(Number(saved.nicknameChanges)) : 0,
        emailVerified: Boolean(saved.emailVerified),
        guideDone: Boolean(saved.guideDone),
        progressRevision: Number(saved.progressRevision) > 0 ? Math.floor(Number(saved.progressRevision)) : 0,
        progressDirty: Boolean(saved.progressDirty),
      };
    }
    return empty;
  } catch {
    return empty;
  }
}

function maxUnlockedRank() {
  let rank = levelMap.get(progress.maxUnlockedLevel)?.rank ?? levelMap.get(progress.level)?.rank ?? 0;
  for (const id of (progress.passedExams || [])) {
    const meta = levelMap.get(id);
    if (meta) rank = Math.max(rank, Math.min(levelsMeta.length - 1, meta.rank + 1));
  }
  return rank;
}

function isLevelUnlocked(levelId) {
  const meta = levelMap.get(levelId);
  return Boolean(meta && meta.rank <= maxUnlockedRank());
}

function nextRenameCost() {
  return (progress.nicknameChanges || 0) > 0 ? RENAME_COST_XP : 0;
}

let achievementToastTimer = null;
function showAchievementCelebration(reward) {
  if (!reward) return;
  let el = document.querySelector('#achievement-toast');
  if (!el) {
    el = document.createElement('div');
    el.id = 'achievement-toast';
    el.className = 'achievement-toast';
    el.setAttribute('role', 'status');
    document.body.appendChild(el);
  }
  window.clearTimeout(achievementToastTimer);
  el.className = `achievement-toast theme-${reward.theme} show`;
  el.innerHTML = `
    <div class="ach-badge">${icon(reward.icon, 'tile-icon')}</div>
    <div class="ach-body">
      <div class="ach-eyebrow">${icon('sparkle')} Достижение открыто!</div>
      <strong>«${esc(reward.title)}»</strong>
      <span>Порог ${reward.points} XP достигнут</span>
    </div>
    <button type="button" class="ach-close" aria-label="Закрыть">×</button>`;
  el.onclick = event => {
    if (event.target.closest('.ach-close')) {
      el.classList.remove('show');
      return;
    }
    el.classList.remove('show');
    window.location.hash = '#progress';
  };
  achievementToastTimer = window.setTimeout(() => el.classList.remove('show'), 4800);
}

function checkAchievements(prevXp) {
  if (progress.xp <= prevXp) return;
  const unlocked = [1,2,3,4,5,6].filter(id => prevXp < avatarCosts[id] && progress.xp >= avatarCosts[id]);
  if (unlocked.length) announce('Награда в профиле · ' + unlocked.map(id => avatarNames[id]).join(', '));
  for (const reward of rewardsMeta) {
    if (prevXp < reward.points && progress.xp >= reward.points) {
      showAchievementCelebration(reward);
      break;
    }
  }
}

function showLockedLevelModal(levelId) {
  const locked = levelMap.get(levelId);
  if (!locked) return;
  const maxRank = maxUnlockedRank();
  const currentMax = levelsMeta[maxRank] || levelsMeta[0];
  const prev = locked.rank > 0 ? levelsMeta[locked.rank - 1] : currentMax;
  const curTopics = topics.filter(t => t.level === currentMax.id);
  const doneTopics = curTopics.filter(t => t.words.every(w => Boolean(progress.words[w.id]))).length;

  const message = prev.id === currentMax.id
    ? `Чтобы открыть «${locked.id} · ${locked.title}», пройди все темы уровня ${currentMax.id} и успешно сдай итоговую контрольную от ${EXAM_PASS_PERCENT}%. Шаг за шагом ты выйдешь на новую орбиту!`
    : `Доступ к «${locked.id} · ${locked.title}» открывается последовательно. Сначала заверши текущий уровень ${currentMax.id} с итоговой контрольной, затем пройди ${prev.id} — и эта вершина станет твоей!`;

  document.querySelector('#locked-level-overlay')?.remove();
  const overlay = document.createElement('div');
  overlay.id = 'locked-level-overlay';
  overlay.className = 'locked-overlay';
  overlay.innerHTML = `
    <div class="panel locked-modal theme-${locked.theme}" role="dialog" aria-modal="true" aria-labelledby="locked-modal-title">
      <div class="locked-emblem">${icon('lock')}</div>
      <div class="locked-pill">Доступ пока закрыт · ${locked.id}</div>
      <h2 id="locked-modal-title">Уровень ${locked.id} ждёт тебя впереди</h2>
      <p>${esc(message)}</p>
      <div class="locked-progress theme-${currentMax.theme}">
        <div class="locked-progress-head"><strong>Твой прогресс на уровне ${currentMax.id}</strong><span>${doneTopics} из ${curTopics.length} тем</span></div>
        ${meter(doneTopics, curTopics.length, `Прогресс уровня ${currentMax.id}`)}
      </div>
      <div class="locked-actions">
        <button type="button" class="button primary small" data-locked-go="${currentMax.id}">${icon('play')}Продолжить уровень ${currentMax.id}</button>
        <button type="button" class="button secondary small" data-locked-close="1">Понятно</button>
      </div>
    </div>`;
  const close = after => {
    overlay.classList.add('closing');
    window.setTimeout(() => { overlay.remove(); if (after) after(); }, 180);
  };
  overlay.onclick = event => {
    if (event.target === overlay || event.target.closest('[data-locked-close]')) {
      close();
      return;
    }
    const go = event.target.closest('[data-locked-go]');
    if (go) {
      close(() => {
        progress.level = go.dataset.lockedGo;
        filters.topicSearch = '';
        filters.practiceTopic = '';
        persist();
        if (window.location.hash !== '#overview') window.location.hash = '#overview';
        else overview();
      });
    }
  };
  document.body.appendChild(overlay);
}

let activeGuideStep = -1;

function closeAstronautGuide(returnOverview = true) {
  activeGuideStep = -1;
  progress.guideDone = true;
  persist();
  document.querySelector('#astronaut-guide-overlay')?.remove();
  if (returnOverview && window.location.hash !== '#overview') {
    window.location.hash = '#overview';
  }
}

function positionAstronautGuide(step, guideSteps) {
  const overlay = document.querySelector('#astronaut-guide-overlay');
  if (!overlay || activeGuideStep !== step) return;
  const cur = guideSteps[step];
  const last = step === guideSteps.length - 1;
  const target = step > 0 && cur.targetNav
    ? document.querySelector(`[data-nav="${cur.targetNav}"]`)
    : null;

  const vw = window.innerWidth;
  const vh = window.innerHeight;
  const bubbleW = Math.min(480, vw - 28);
  const rect = target ? target.getBoundingClientRect() : null;
  const hasTarget = Boolean(rect && rect.width > 0 && rect.height > 0);

  let leftPos = (vw - bubbleW) / 2;
  let topPos = Math.max(96, (vh - 260) / 2);
  let arrowLeft = bubbleW / 2 - 10;
  let ringHtml = '';

  if (hasTarget) {
    const centerX = rect.left + rect.width / 2;
    leftPos = Math.max(14, Math.min(vw - bubbleW - 14, centerX - bubbleW / 2));
    if (vw <= 640 && rect.top > vh * 0.55) {
      topPos = Math.max(66, Math.min(vh - 380, rect.top - 320));
    } else {
      topPos = Math.min(vh - 240, rect.bottom + 18);
    }
    arrowLeft = Math.max(24, Math.min(bubbleW - 44, centerX - leftPos - 10));
    ringHtml = `<div class="guide-spotlight" style="left:${rect.left - 6}px;top:${rect.top - 5}px;width:${rect.width + 12}px;height:${rect.height + 10}px"></div>`;
  }
  const showArrow = hasTarget && !(vw <= 640 && rect.top > vh * 0.55);

  const dots = guideSteps.map((_, idx) => `<span class="guide-dot${idx === step ? ' active' : ''}"></span>`).join('');
  overlay.innerHTML = `
    ${ringHtml}
    <div class="panel guide-callout${showArrow ? ' anchored' : ''}" role="dialog" aria-modal="true" aria-labelledby="guide-title"
         style="left:${leftPos}px;top:${topPos}px;width:${bubbleW}px">
      ${showArrow ? `<span class="guide-arrow" style="left:${arrowLeft}px"></span>` : ''}
      <div class="guide-art-wrap">
        <img class="guide-astronaut" src="astronaut.jpg" alt="Космонавт Космо — проводник Wordspace">
      </div>
      <div class="guide-copy">
        <div class="hero-label eyebrow">Космо · ${esc(cur.tag)} · ${step + 1}/${guideSteps.length}</div>
        <h2 id="guide-title">${esc(cur.title)}</h2>
        <p>${esc(cur.text)}</p>
        <div class="guide-dots">${dots}</div>
        <div class="guide-actions">
          ${step > 0 ? `<button type="button" class="button secondary small" data-guide-step="${step - 1}">Назад</button>` : ''}
          <button type="button" class="button small guide-skip" data-guide-close="1">Пропустить</button>
          <button type="button" class="button primary small" data-guide-step="${step + 1}">${icon(last ? 'orbit' : 'play')}${last ? 'Поехали!' : 'Далее'}</button>
        </div>
      </div>
    </div>`;
}

function showAstronautGuide(step = 0, navigate = true) {
  const nick = progress.rankingName || 'исследователь';
  const curLvl = levelMap.has(progress.level) ? progress.level : 'A1';
  const guideSteps = [
    {
      tag: 'Добро пожаловать',
      title: `Привет, ${nick}! Я Космо`,
      text: 'Я твой проводник в Wordspace! Давай быстро пролетим по всем вкладкам — я буду выскакивать прямо рядом с тем, о чём рассказываю.',
      targetNav: 'overview',
      route: '#overview',
    },
    {
      tag: 'Твой маршрут',
      title: 'Обзор, темы и замок на уровнях',
      text: `Здесь темы твоего уровня ${curLvl} и «Слово дня». Более сложные уровни пока под замком — пройди все темы текущего уровня и сдай итоговую контрольную от 75%, чтобы открыть следующий!`,
      targetNav: 'overview',
      route: '#overview',
    },
    {
      tag: 'Словарь',
      title: `Словарь · ${words.length} слов`,
      text: `Здесь собраны все слова от A1 до C2, причём слова твоего уровня ${curLvl} всегда показываются первыми, а остальные — ниже по порядку. Отмечай важные слова звёздочкой ★.`,
      targetNav: 'dictionary',
      route: '#dictionary',
    },
    {
      tag: 'Практика',
      title: '12 тренажёров и честные подсказки',
      text: 'Здесь пары, сборка слов, конструктор фраз, блиц и спринт дня. Подсказки выручают в сложных словах, но снижают очки за этот вопрос!',
      targetNav: 'practice',
      route: '#practice',
    },
    {
      tag: 'Грамматика',
      title: 'Правила с примерами и озвучкой',
      text: 'Здесь собраны краткие и понятные правила для уровней A1–C2 с живыми примерами, которые можно прослушать в один клик.',
      targetNav: 'grammar',
      route: '#grammar',
    },
    {
      tag: 'Рейтинг и награды',
      title: 'Общий рейтинг и достижения',
      text: 'Здесь видны все игроки Wordspace, а твои очки синхронизируются автоматически. Первая смена ника бесплатна, дальше — за 100 XP. Собирай достижения и выходи на пьедестал!',
      targetNav: 'ranking',
      route: '#ranking',
    },
    {
      tag: 'Настройки и темы',
      title: 'Настройки, 7 тем и повтор гайда',
      text: 'Нажми на шестерёнку, чтобы выбрать одну из 7 цветовых тем, настроить цель дня и озвучку или в любой момент заново посмотреть этот гайд от Космо!',
      targetNav: 'settings',
      route: '#settings',
    },
  ];

  if (step < 0) step = 0;
  if (step >= guideSteps.length) {
    closeAstronautGuide(true);
    return;
  }

  activeGuideStep = step;
  const cur = guideSteps[step];
  if (navigate && cur.route && window.location.hash !== cur.route) {
    window.location.hash = cur.route;
  }

  let overlay = document.querySelector('#astronaut-guide-overlay');
  if (!overlay) {
    overlay = document.createElement('div');
    overlay.id = 'astronaut-guide-overlay';
    overlay.className = 'guide-overlay';
    document.body.appendChild(overlay);
  }
  overlay.onclick = event => {
    const closeBtn = event.target.closest('[data-guide-close]');
    if (closeBtn) {
      closeAstronautGuide(true);
      return;
    }
    const stepBtn = event.target.closest('[data-guide-step]');
    if (stepBtn) showAstronautGuide(Number(stepBtn.dataset.guideStep), true);
  };

  window.requestAnimationFrame(() => positionAstronautGuide(step, guideSteps));
}

window.addEventListener('resize', () => {
  if (activeGuideStep >= 0) showAstronautGuide(activeGuideStep, false);
});

function randomHex(bytes) {
  const arr = new Uint8Array(bytes);
  if (window.crypto?.getRandomValues) window.crypto.getRandomValues(arr);
  else for (let i = 0; i < bytes; i++) arr[i] = Math.floor(Math.random() * 256);
  return Array.from(arr, b => b.toString(16).padStart(2, '0')).join('');
}

function ensureRankingIdentity() {
  if (!/^[0-9a-f]{32}$/.test(progress.rankingId) || !/^[0-9a-f]{64}$/.test(progress.rankingToken)) {
    progress.rankingId = randomHex(16);
    progress.rankingToken = randomHex(32);
    persist();
  }
}

function cleanNickname(raw) {
  return String(raw || '').normalize('NFC').trim().replace(/\s+/gu, ' ');
}

function isValidNickname(name) {
  return /^[\p{L}\p{N}][\p{L}\p{N} _-]{1,23}$/u.test(name);
}

function nickInitials(name) {
  const cleaned = cleanNickname(name);
  if (!cleaned) return '?';
  const parts = cleaned.split(/[\s_-]+/).filter(Boolean);
  if (parts.length >= 2) return (Array.from(parts[0])[0] + Array.from(parts[1])[0]).toUpperCase();
  return Array.from(cleaned).slice(0, 2).join('').toUpperCase();
}

function pluralPoints(n) {
  const lastTwo = n % 100;
  const last = n % 10;
  const word = lastTwo >= 11 && lastTwo <= 14 ? 'очков' : last === 1 ? 'очко' : last >= 2 && last <= 4 ? 'очка' : 'очков';
  return `${n} ${word}`;
}

async function fetchLeaderboard() {
  const res = await fetch(`${rankingApiBase}/api/leaderboard`, { cache: 'no-store' });
  if (!res.ok) throw new Error('ranking_unavailable');
  const data = await res.json();
  if (!Array.isArray(data?.players)) throw new Error('ranking_unavailable');
  return data.players;
}

async function checkNicknameAvailable(alias) {
  ensureRankingIdentity();
  const q = `name=${encodeURIComponent(alias)}&player_id=${encodeURIComponent(progress.rankingId)}`;
  try {
    const res = await fetch(`${rankingApiBase}/api/leaderboard/check?${q}`, { cache: 'no-store' });
    if (res.ok) {
      const data = await res.json();
      if (typeof data?.available === 'boolean') return Boolean(data.valid && data.available);
    }
  } catch {
    // Fallback below
  }
  const players = await fetchLeaderboard();
  const low = alias.toLocaleLowerCase();
  const ownLow = (progress.rankingName || '').toLocaleLowerCase();
  return players.every(p => {
    const pLow = String(p.name || '').toLocaleLowerCase();
    return pLow !== low || (ownLow && pLow === ownLow);
  });
}

let accountCapNotified = false;
async function publishRankingScore(alias, checkUnique = true) {
  ensureRankingIdentity();
  if (checkUnique) {
    const free = await checkNicknameAvailable(alias);
    if (!free) {
      const err = new Error('name_taken');
      err.code = 'name_taken';
      throw err;
    }
  }
  const lvl = levelMap.has(progress.level) ? progress.level : 'A1';
  const res = await fetch(`${rankingApiBase}/api/leaderboard/${progress.rankingId}`, {
    method: 'PUT',
    headers: {
      'Content-Type': 'application/json',
      'Authorization': `Bearer ${progress.rankingToken}`,
    },
    body: JSON.stringify({ name: alias, level: lvl, rename: checkUnique, renamedBefore: progress.nicknameChanges > 0, points: Math.max(0, Math.floor(progress.xp || 0)) }),
  });
  if (res.status === 401 || res.status === 402 || res.status === 409 || res.status === 422) {
    const code = res.status === 409 ? 'name_taken' : res.status === 402 ? 'insufficient' : res.status === 422 ? 'score_rate_limit' : 'session_expired';
    const err = new Error(code);
    err.code = code;
    throw err;
  }
  if (!res.ok) throw new Error('ranking_unavailable');
  const result = await res.json();
  if (result.collection) saveCollection(result.collection);
  if (result.requiresAccount && !accountCapNotified) {
    accountCapNotified = true;
    announce(`Привяжи почту в Настройках, чтобы сохранять в рейтинге больше ${result.cappedAt || 1500} XP.`);
  }
}

function scheduleRankingSync(delay = 2200) {
  if (!progress.rankingName) return;
  window.clearTimeout(rankingSyncTimer);
  rankingSyncTimer = window.setTimeout(async () => {
    if (rankingSyncBusy || !progress.rankingName) return;
    rankingSyncBusy = true;
    try {
      await publishRankingScore(progress.rankingName, false);
    } catch {
      // Ignore offline sync errors quietly
    } finally {
      rankingSyncBusy = false;
    }
  }, delay);
}

const EXAM_PASS_PERCENT = 75;
const EXAM_PER_TOPIC = 3;

function nextLevelMeta(levelId) {
  const idx = levelsMeta.findIndex(l => l.id === levelId);
  return idx >= 0 && idx + 1 < levelsMeta.length ? levelsMeta[idx + 1] : null;
}

function isLevelLessonsComplete(levelId) {
  const lvlTopics = topics.filter(t => t.level === levelId);
  return lvlTopics.length > 0 && lvlTopics.every(t => t.words.every(w => Boolean(progress.words[w.id])));
}

function isLevelExamPassed(levelId) {
  return Array.isArray(progress.passedExams) && progress.passedExams.includes(levelId);
}

function recordLevelExamPassed(levelId) {
  if (!levelMap.has(levelId)) return 0;
  if (!Array.isArray(progress.passedExams)) progress.passedExams = [];
  if (progress.passedExams.includes(levelId)) return 0;
  const prevXp = progress.xp || 0;
  progress.passedExams.push(levelId);
  const next = nextLevelMeta(levelId);
  if (next && next.rank > (levelMap.get(progress.maxUnlockedLevel)?.rank ?? 0)) {
    progress.maxUnlockedLevel = next.id;
  }
  const bonus = (levelMap.get(levelId)?.lessonPoints || 10) * 3;
  progress.xp += bonus;
  persist();
  checkAchievements(prevXp);
  scheduleRankingSync(800);
  return bonus;
}

function advanceFromLevel(levelId) {
  const next = nextLevelMeta(levelId);
  if (!next) return;
  progress.level = next.id;
  if (next.rank > (levelMap.get(progress.maxUnlockedLevel)?.rank ?? 0)) {
    progress.maxUnlockedLevel = next.id;
  }
  filters.topicSearch = '';
  filters.practiceTopic = '';
  persist();
  scheduleRankingSync(600);
  announce(`Поздравляем! Ты перешёл на уровень ${next.id} — ${next.title}.`);
  if (window.location.hash === '#overview' || !window.location.hash) {
    activeRoute = '';
    renderRoute({ focus: true });
  } else {
    window.location.hash = '#overview';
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

let cloudSyncTimer = null;
let cloudSyncBusy = false;

function cloudProgressPayload(src = progress) {
  const wordsOut = {};
  for (const [wid, st] of Object.entries(src.words || {})) {
    if (!st || typeof st !== 'object') continue;
    wordsOut[wid] = {
      level: Math.max(0, Math.min(10, Math.floor(Number(st.level) || 0))),
      due: typeof st.due === 'string' ? st.due : '1970-01-01',
      difficult: Boolean(st.difficult),
    };
  }
  return {
    words: wordsOut,
    days: src.days && typeof src.days === 'object' ? src.days : {},
    favorites: Array.isArray(src.favorites) ? src.favorites : [],
    completedTopics: Array.isArray(src.completedTopics) ? src.completedTopics : [],
    passedExams: Array.isArray(src.passedExams) ? src.passedExams : [],
    level: levelMap.has(src.level) ? src.level : 'A1',
    maxUnlockedLevel: levelMap.has(src.maxUnlockedLevel) ? src.maxUnlockedLevel : (levelMap.has(src.level) ? src.level : 'A1'),
    answers: Math.max(0, Math.floor(Number(src.answers) || 0)),
    correct: Math.max(0, Math.min(Math.floor(Number(src.answers) || 0), Math.floor(Number(src.correct) || 0))),
    dialogueReplies: Math.max(0, Math.floor(Number(src.dialogueReplies) || 0)),
    dailyGoal: Number(src.dailyGoal) >= 3 ? Math.floor(Number(src.dailyGoal)) : 12,
    autoSpeak: Boolean(src.autoSpeak),
    theme: themeIds.has(src.theme) ? src.theme : 'violet',
    guideDone: Boolean(src.guideDone),
  };
}

function applyCloudToProfile(target, cloud, rev) {
  if (!cloud || typeof cloud !== 'object') return false;
  target.words = cloud.words && typeof cloud.words === 'object' ? cloud.words : {};
  target.days = cloud.days && typeof cloud.days === 'object' ? cloud.days : {};
  target.favorites = Array.isArray(cloud.favorites) ? cloud.favorites : [];
  target.completedTopics = Array.isArray(cloud.completedTopics) ? cloud.completedTopics : [];
  target.passedExams = Array.isArray(cloud.passedExams) ? cloud.passedExams : [];
  if (levelMap.has(cloud.level)) target.level = cloud.level;
  if (levelMap.has(cloud.maxUnlockedLevel)) target.maxUnlockedLevel = cloud.maxUnlockedLevel;
  if (typeof cloud.answers === 'number') target.answers = Math.max(0, Math.floor(cloud.answers));
  if (typeof cloud.correct === 'number') target.correct = Math.max(0, Math.floor(cloud.correct));
  if (typeof cloud.dialogueReplies === 'number') target.dialogueReplies = Math.max(0, Math.floor(cloud.dialogueReplies));
  if (Number(cloud.dailyGoal) >= 3) target.dailyGoal = Math.floor(Number(cloud.dailyGoal));
  if (typeof cloud.autoSpeak === 'boolean') target.autoSpeak = cloud.autoSpeak;
  if (themeIds.has(cloud.theme)) target.theme = cloud.theme;
  if (cloud.guideDone) target.guideDone = true;
  target.progressRevision = Number(rev) > 0 ? Math.floor(Number(rev)) : (target.progressRevision || 0);
  target.progressDirty = false;
  return true;
}

async function fetchCloudProgressRequest(method, token, payload = null, timeoutMs = 12000) {
  const controller = typeof AbortController === 'function' ? new AbortController() : null;
  const timer = controller ? window.setTimeout(() => controller.abort(), timeoutMs) : 0;
  try {
    const headers = { 'Authorization': `Bearer ${token}` };
    if (payload) headers['Content-Type'] = 'application/json';
    const res = await fetch(`${rankingApiBase}/api/progress`, {
      method,
      headers,
      body: payload ? JSON.stringify(payload) : undefined,
      cache: 'no-store',
      ...(controller ? { signal: controller.signal } : {}),
    });
    if (!res.ok) return null;
    return await res.json();
  } catch {
    return null;
  } finally {
    if (timer) window.clearTimeout(timer);
  }
}

async function bootstrapAccountProgress(profileObj, token, pushLocalFirst = false) {
  if (!token || !/^[0-9a-f]{64}$/.test(token)) return;
  const hasLocal = Boolean(
    Object.keys(profileObj.words || {}).length ||
    (profileObj.favorites || []).length ||
    (profileObj.passedExams || []).length ||
    Object.keys(profileObj.days || {}).length
  );
  if (pushLocalFirst || hasLocal) {
    const saved = await fetchCloudProgressRequest('PUT', token, {
      baseRevision: 0,
      progress: cloudProgressPayload(profileObj),
    }, 5000);
    if (saved?.progress) applyCloudToProfile(profileObj, saved.progress, saved.revision);
    else if (pushLocalFirst) profileObj.progressDirty = true;
    return;
  }
  const pulled = await fetchCloudProgressRequest('GET', token, null, 5000);
  if (pulled && pulled.revision > 0 && pulled.progress) {
    applyCloudToProfile(profileObj, pulled.progress, pulled.revision);
  }
}

async function syncCloudProgress() {
  if (cloudSyncBusy || !progress.accountEmail || !/^[0-9a-f]{64}$/.test(progress.rankingToken || '')) return;
  cloudSyncBusy = true;
  try {
    const hasLocal = Boolean(
      Object.keys(progress.words || {}).length ||
      (progress.favorites || []).length ||
      (progress.passedExams || []).length
    );
    if (progress.progressDirty) {
      const saved = await fetchCloudProgressRequest('PUT', progress.rankingToken, {
        baseRevision: progress.progressRevision || 0,
        progress: cloudProgressPayload(),
      });
      if (saved?.progress) {
        applyCloudToProfile(progress, saved.progress, saved.revision);
        applyTheme(progress.theme);
        persist(false);
      }
      return;
    }
    const pulled = await fetchCloudProgressRequest('GET', progress.rankingToken);
    if (!pulled) return;
    if (pulled.revision === 0 && hasLocal) {
      const seeded = await fetchCloudProgressRequest('PUT', progress.rankingToken, {
        baseRevision: 0,
        progress: cloudProgressPayload(),
      });
      if (seeded?.progress) {
        applyCloudToProfile(progress, seeded.progress, seeded.revision);
        persist(false);
      }
    } else if (pulled.revision > (progress.progressRevision || 0) && pulled.progress) {
      applyCloudToProfile(progress, pulled.progress, pulled.revision);
      applyTheme(progress.theme);
      persist(false);
      if (!session) {
        activeRoute = '';
        renderRoute({ focus: false });
      }
    }
  } finally {
    cloudSyncBusy = false;
  }
}

function scheduleCloudSync(delay = 1600) {
  if (!progress.accountEmail || !/^[0-9a-f]{64}$/.test(progress.rankingToken || '')) return;
  window.clearTimeout(cloudSyncTimer);
  cloudSyncTimer = window.setTimeout(() => { syncCloudProgress(); }, delay);
}

function persist(markDirty = true) {
  if (markDirty) {
    progress.progressDirty = true;
    scheduleCloudSync();
  }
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

function isMastered(word) {
  return (progress.words[word.id]?.level || 0) >= 3;
}

function wordStatus(word) {
  const record = progress.words[word.id];
  if (!record) return 'new';
  if (record.due <= dayKey()) return 'due';
  return isMastered(word) ? 'mastered' : 'seen';
}

function statusLabel(st) {
  return { new: 'Новое', seen: 'Изучается', due: 'Повторить', mastered: 'Закреплено' }[st] || 'Новое';
}

function rememberCard(word, hard) {
  const previous = progress.words[word.id];
  if (!previous || hard || previous.difficult) {
    progress.words[word.id] = {
      level: hard ? 0 : Math.max(previous?.level || 0, previous ? 1 : 0),
      due: dayKey(hard ? 0 : 1),
      difficult: hard,
    };
  }
  let bonus = 0;
  const topic = topicById.get(word.topicId);
  if (topic) {
    if (!Array.isArray(progress.completedTopics)) progress.completedTopics = [];
    if (!progress.completedTopics.includes(topic.id) && topic.words.every(w => Boolean(progress.words[w.id]))) {
      progress.completedTopics.push(topic.id);
      bonus = levelMap.get(topic.level)?.lessonPoints || 10;
    }
  }
  recordActivity(bonus);
}

function recordAnswer(word, correct, bonus = 0, hintsUsed = 0, exam = false) {
  const previous = progress.words[word.id];
  let level = correct ? Math.min((previous?.level || 0) + 1, intervals.length - 1) : 0;
  if (exam && correct && !hintsUsed) level = Math.max(3, level);
  progress.words[word.id] = { level, due: dayKey(intervals[level]), difficult: !correct };
  progress.answers++;
  if (correct) progress.correct++;
  let earned = 0;
  if (correct) {
    const base = levelMap.get(word.level)?.answerPoints || 2;
    earned = hintsUsed > 0
      ? Math.max(1, Math.floor(base / Math.pow(2, hintsUsed)))
      : base + Math.max(0, bonus);
  }
  recordActivity(earned);
  return earned;
}

function recordActivity(xp) {
  const prevXp = progress.xp || 0;
  const today = dayKey();
  progress.days[today] = (progress.days[today] || 0) + 1;
  progress.xp += xp;
  persist();
  if (xp > 0) {
    checkAchievements(prevXp);
    scheduleRankingSync();
  }
}

function meter(value, max, label) {
  const safeMax = Math.max(1, max);
  const percent = Math.min(100, Math.round(100 * value / safeMax));
  return `<div class="meter" role="progressbar" aria-label="${esc(label)}" aria-valuenow="${Math.min(value, safeMax)}" aria-valuemin="0" aria-valuemax="${safeMax}"><span style="width:${percent}%"></span></div>`;
}

function updateHeader() {
  const streak = streakLength();
  const profileIcon = document.querySelector('.avatar[data-nav="progress"]');
  if (profileIcon && progress.rankingName) {
    profileIcon.innerHTML = myAvatar() ? avatarHtml(myAvatar(), progress.rankingName, 'rank-avatar') : iconDrawing('user');
  }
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
  return `<div class="level-bar" role="tablist" aria-label="Уровни английского">${levelsMeta.map(lvl => {
    const unlocked = isLevelUnlocked(lvl.id);
    if (!unlocked) {
      const prev = lvl.rank > 0 ? levelsMeta[lvl.rank - 1].id : '';
      return `<button type="button" class="level-pill locked" data-action="locked-level" data-level="${lvl.id}" data-prev="${prev}" title="Заблокирован — пройди ${prev} и итоговую контрольную">
        ${icon('lock')} ${lvl.id} <span>${lvl.title}</span>
      </button>`;
    }
    return `<button type="button" class="level-pill${lvl.id === activeLevel ? ' active' : ''}" data-action="${actionName}" data-level="${lvl.id}">
      ${lvl.id} <span>${lvl.title}</span>
    </button>`;
  }).join('')}</div>`;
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
    ${topic.link.previous ? `<small>Повторение A1 · ${esc(topic.link.root)}</small>` : ''}
    <div class="topic-foot">${meter(seen, topic.words.length, 'Просмотренные слова')}<span>${seen} / ${topic.words.length}</span></div>
  </a>`;
}

function levelProgressionBannerHtml(curLevel, lvlTopics) {
  const nextLvl = nextLevelMeta(curLevel);
  const doneTopics = lvlTopics.filter(t => t.words.every(w => Boolean(progress.words[w.id]))).length;
  const allDone = lvlTopics.length > 0 && doneTopics === lvlTopics.length;
  const passed = isLevelExamPassed(curLevel);

  if (allDone && passed) {
    const title = nextLvl
      ? `Уровень ${curLevel} завершён · Итоговая контрольная сдана ✓`
      : 'Уровень C2 завершён · Финальная контрольная сдана ✓';
    const desc = nextLvl
      ? `Весь материал ${curLevel} успешно повторен. Теперь можно перейти на уровень ${nextLvl.id} («${nextLvl.title}»).`
      : 'Поздравляем! Ты прошёл все темы и сдал финальную контрольную максимального уровня C2.';
    return `<section class="panel level-banner passed theme-mint">
      <div class="level-banner-body">${icon('trophy', 'tile-icon')}<div><h3>${title}</h3><p>${desc}</p></div></div>
      <div class="level-banner-actions">
        ${nextLvl ? `<button type="button" class="button primary small" data-action="advance-level" data-level="${curLevel}">${icon('play')}Перейти на ${nextLvl.id}</button>` : ''}
        <a class="button secondary small" href="#exam/${curLevel}">${icon('repeat')}Повторить</a>
      </div>
    </section>`;
  }

  if (allDone) {
    const title = `Все темы ${curLevel} пройдены! Сдай итоговую контрольную`;
    const desc = nextLvl
      ? `Кратко повтори материал всего уровня (${lvlTopics.length * EXAM_PER_TOPIC} задания) и набери от ${EXAM_PASS_PERCENT}%, чтобы открыть переход на ${nextLvl.id}.`
      : `Кратко повтори материал уровня C2 (${lvlTopics.length * EXAM_PER_TOPIC} задания) и набери от ${EXAM_PASS_PERCENT}% для завершения курса.`;
    return `<section class="panel level-banner ready theme-yellow">
      <div class="level-banner-body">${icon('trophy', 'tile-icon')}<div><h3>${title}</h3><p>${desc}</p></div></div>
      <div class="level-banner-actions">
        <a class="button primary small" href="#exam/${curLevel}">${icon('trophy')}Итоговая контрольная</a>
      </div>
    </section>`;
  }

  const title = nextLvl
    ? `Переход на ${nextLvl.id} · Итоговая контрольная ${curLevel}`
    : 'Финал уровня C2 · Итоговая контрольная';
  const desc = `Пройдено тем: ${doneTopics} из ${lvlTopics.length}. Пройди все темы уровня, затем сдай итоговую контрольную с кратким повторением${nextLvl ? ` — после этого появится кнопка перехода на ${nextLvl.id}.` : '.'}`;
  const lvlTheme = levelMap.get(curLevel)?.theme || 'violet';
  return `<section class="panel level-banner locked theme-${lvlTheme}">
    <div class="level-banner-body">${icon('target', 'tile-icon')}<div style="flex:1"><h3>${title}</h3><p>${desc}</p>${meter(doneTopics, lvlTopics.length, 'Прогресс до итоговой контрольной')}</div></div>
  </section>`;
}

function overview() {
  const curLevel = levelMap.has(progress.level) ? progress.level : 'A1';
  const lvlMeta = levelMap.get(curLevel);
  const lvlTopics = topics.filter(t => t.level === curLevel);
  const lvlWords = lvlTopics.flatMap(t => t.words);
  const firstIncomplete = lvlTopics.find(t => t.words.some(w => !progress.words[w.id]));
  const nextLvl = nextLevelMeta(curLevel);
  const examPassed = isLevelExamPassed(curLevel);
  const today = new Date();
  const dayIndex = Math.floor(Date.UTC(today.getFullYear(), today.getMonth(), today.getDate()) / 86400000);
  const word = lvlWords[dayIndex % lvlWords.length] || words[0];
  const due = lvlWords.filter(w => wordStatus(w) === 'due').length;
  const mastered = lvlWords.filter(isMastered).length;
  const startLabel = lvlWords.some(w => progress.words[w.id]) ? 'Продолжить урок' : 'Начать урок';
  const lead = firstIncomplete
    ? `<a class="button primary" href="#lesson/${firstIncomplete.id}">${icon('play')}${startLabel}</a>`
    : !examPassed
    ? `<a class="button primary" href="#exam/${curLevel}">${icon('trophy')}Итоговая контрольная · ${curLevel}</a>`
    : nextLvl
    ? `<button type="button" class="button primary" data-action="advance-level" data-level="${curLevel}">${icon('play')}Перейти на уровень ${nextLvl.id}</button>`
    : `<a class="button primary" href="#practice">${icon('bolt')}Тренировать слова</a>`;

  content.innerHTML = `
    <section class="hero" aria-labelledby="hero-title">
      <div class="hero-art" aria-hidden="true"></div>
      <div class="hero-content">
        <div class="hero-label eyebrow">${icon('sparkle')} Английский · ${curLevel} ${lvlMeta.title} · ${topics.length} тем</div>
        <h1 id="hero-title">Твой английский<br>выходит <span>на орбиту.</span></h1>
        <p>${words.length.toLocaleString('ru-RU')} слов от A1 до C2, карточки с озвучкой, 12 интерактивных тренажёров, общий рейтинг и справочник грамматики.</p>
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
            <p>Чтобы закрепить слово, ответь верно 3 раза подряд в тренировках или 1 раз без подсказок на итоговой.</p>
          </div>
          <a class="text-link" href="#dictionary">${icon('book')}Все слова · ${words.length}</a>
        </div>
        ${!progress.accountEmail ? '<button class="button secondary small" data-action="link-email">Привязать почту к профилю</button>' : ''}
        ${levelSwitcherHtml(curLevel, 'set-level')}
        ${levelProgressionBannerHtml(curLevel, lvlTopics)}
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
    !q || normalize(t.title).includes(q) || normalize(t.description).includes(q) || normalize(t.link.root).includes(q) ||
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
  const curLevel = levelMap.has(progress.level) ? progress.level : 'A1';
  content.innerHTML = `
    ${pageHead(`Словарь · ${words.length.toLocaleString('ru-RU')} слов`, `Сначала показаны слова твоего уровня ${curLevel}, а ниже — все остальные уровни A1–C2 по порядку.`)}
    <div class="filters">
      <label>Поиск<input id="word-search" type="search" placeholder="Например, ticket или билет" autocomplete="off"></label>
      <label class="select-label">Тема<select id="topic-filter">
        ${selectOption('', `Все темы (${topics.length})`, filters.topic)}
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
    } else if (filters.status === 'mastered') {
      if (!isMastered(word)) return false;
    } else if (filters.status !== 'all' && wordStatus(word) !== filters.status) {
      return false;
    }
    if (!query) return true;
    const en = normalize(word.en);
    const ru = normalize(word.ru);
    return en.includes(query) || ru.includes(query) || (stripped && (en.includes(stripped) || ru.includes(stripped)));
  });

  const curLevel = levelMap.has(progress.level) ? progress.level : 'A1';
  const lvlOrder = w => w.level === curLevel ? 0 : 1 + (levelMap.get(w.level)?.rank ?? 99);

  if (query) {
    matches.sort((a, b) => {
      const rank = w => {
        const en = normalize(w.en), ru = normalize(w.ru);
        if (en === query || en === stripped || ru === query) return 0;
        if (en.startsWith(query) || en.startsWith(stripped) || ru.startsWith(query)) return 1;
        return 2;
      };
      return (rank(a) - rank(b)) || (lvlOrder(a) - lvlOrder(b));
    });
  } else {
    matches.sort((a, b) => lvlOrder(a) - lvlOrder(b));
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
        <span class="status-chip ${st}">${statusLabel(st)}${['due', 'seen'].includes(st) ? (isMastered(word) ? ' · закреплено' : ` · ${progress.words[word.id].level || 0}/3`) : ''}</span>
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
    ${!selectedTopic ? levelProgressionBannerHtml(curLevel, lvlTopics) : ''}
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
    const levelReadyForExam = !singleWord && isLevelLessonsComplete(topic.level) && !isLevelExamPassed(topic.level);
    const nextLvl = nextLevelMeta(topic.level);
    const previous = topicById.get(topic.link.previous);
    const summaryText = levelReadyForExam
      ? `Карточки пройдены: ${queue.length}. Поздравляем — все темы уровня ${topic.level} завершены! Пройди итоговую контрольную с кратким повторением${nextLvl ? `, чтобы открыть переход на ${nextLvl.id}` : ''}:`
      : `Карточки пройдены: ${queue.length}. Выбери интерактивную тренировку, чтобы закрепить тему:`;
    content.innerHTML = sessionFrame(back, backLabel, topic.title, index, queue.length, `
      <section class="panel results theme-${levelReadyForExam ? 'yellow' : 'mint'}">${icon(levelReadyForExam ? 'trophy' : 'check', 'tile-icon')}<h2>${singleWord ? 'Карточка пройдена' : 'Урок завершён'}</h2>
        <p>${summaryText}</p>
        ${singleWord ? '' : `<div>
          <strong>Тема A1 · ${esc(topic.link.root)}</strong>
          ${[previous, topic].filter(Boolean).map(t => `<p>${t.level} · ${esc(t.title)}<br>
            <strong lang="en">${esc(t.link.en)}</strong><br>${esc(t.link.ru)}</p>`).join('')}
        </div>`}
        <div class="session-actions">
          ${levelReadyForExam ? `<a class="button primary" href="#exam/${topic.level}">${icon('trophy')}Итоговая контрольная · ${topic.level}</a>` : ''}
          <a class="button ${levelReadyForExam ? 'secondary' : 'primary'}" href="#quiz/mixed/${topic.id}">${icon('bolt')}Контрольная</a>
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

function makeQuestions(queue, mode, scopePool, useLinks = false) {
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
    const isMixed = ['mixed', 'review', 'sprint', 'favorites', 'level-exam'].includes(mode);
    let format = isMixed ? mixedFormats[index % mixedFormats.length] : mode;
    const gap = gapFor(word);
    if (format === 'context' && !gap) format = 'to-en';
    const link = useLinks && topicById.get(word.topicId).link;
    const linked = link && link.word === word.en;
    if (linked) format = 'sentence';
    const sAnswer = sentenceParts(linked ? link.en : word.example);
    if (format === 'sentence' && sAnswer.length < 3) format = 'scramble';

    let pool = word.topicId ? topicById.get(word.topicId).words.filter(w => w !== word) : [];
    if (pool.length < 3) pool = scopePool.filter(w => w !== word);
    const distractors = shuffle(pool).slice(0, 3);
    const options = shuffle([word, ...distractors]);

    const q = { word, format, options, gap, link: linked ? link : null };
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

function showLevelExamIntro(levelId) {
  stopBlitz();
  const lvl = levelMap.get(levelId) || levelsMeta[0];
  const nextLvl = nextLevelMeta(lvl.id);
  const lvlTopics = topics.filter(t => t.level === lvl.id);
  const lvlGrammar = grammarRules.filter(g => g.level === lvl.id);
  const allDone = isLevelLessonsComplete(lvl.id);
  const passedBefore = isLevelExamPassed(lvl.id);
  const total = lvlTopics.length * EXAM_PER_TOPIC;
  const required = Math.ceil(total * (EXAM_PASS_PERCENT / 100));

  if (!allDone) {
    const doneCount = lvlTopics.filter(t => t.words.every(w => Boolean(progress.words[w.id]))).length;
    content.innerHTML = `<div class="session">
      <a class="text-link" href="#overview">К обзору</a>
      <section class="panel results theme-${lvl.theme}">
        ${icon('target', 'tile-icon')}
        <h2>Итоговая контрольная · ${lvl.id} пока закрыта</h2>
        <p>Сначала пройди все темы уровня ${lvl.id}: сейчас пройдено ${doneCount} из ${lvlTopics.length}. После этого откроется краткое повторение, итоговая контрольная и переход${nextLvl ? ` на ${nextLvl.id}` : ''}.</p>
        <div class="session-actions"><a class="button primary" href="#overview">${icon('play')}К темам уровня ${lvl.id}</a></div>
      </section>
    </div>`;
    return;
  }

  const grammarHtml = lvlGrammar.map(g => `
    <article class="exam-grammar-item">
      <h3>${esc(g.title)}</h3>
      <p>${esc(g.rule)}</p>
      <div class="example">
        <div><p lang="en">${esc(g.example)}</p><p>${esc(g.translation)}</p></div>
        ${audioButton(g.example, 'Озвучить пример')}
      </div>
    </article>`).join('');

  const wordsHtml = lvlTopics.map(t => {
    const sample = t.words.find(w => progress.words[w.id]?.difficult || wordStatus(w) === 'due')
      || t.words.find(w => !isMastered(w))
      || t.words[0];
    return `<div class="exam-word-item theme-${t.theme}">
      <div>
        <div class="exam-word-topic">${esc(t.title)}</div>
        <strong lang="en">${esc(sample.en)}</strong>
        <span>${esc(sample.ru)}</span>
      </div>
      ${audioButton(sample.en, `Прослушать ${sample.en}`)}
    </div>`;
  }).join('');

  const goalCopy = `${total} задания. По два слова из каждой темы и ${lvlTopics.length} предложений со словами из разных тем. Для зачёта нужно ${required} из ${total} (${EXAM_PASS_PERCENT}%). Правильный ответ без подсказок закрепляет ключевое слово задания.`;

  content.innerHTML = `<div class="session exam-intro">
    <a class="text-link" href="#overview">К обзору</a>
    <section class="panel exam-hero theme-yellow">
      <div class="eyebrow">Итоговая контрольная · ${lvl.id} ${lvl.title}</div>
      <h1>Краткое повторение перед контрольной</h1>
      <p>${goalCopy}</p>
      <p class="exam-bonus">${passedBefore ? `Экзамен уровня ${lvl.id} уже сдан ✓ — можешь освежить знания и пройти его снова.` : 'Бонус за первую успешную сдачу: +60 XP.'}</p>
      <div class="session-actions">
        <button type="button" class="button primary" data-action="start-level-exam" data-level="${lvl.id}">${icon('play')}Начать итоговую контрольную</button>
        ${passedBefore && nextLvl ? `<button type="button" class="button secondary" data-action="advance-level" data-level="${lvl.id}">${icon('trophy')}Перейти на уровень ${nextLvl.id}</button>` : ''}
      </div>
    </section>
    ${lvlGrammar.length ? `<section class="panel exam-section">
      <h2>1. Ключевая грамматика уровня ${lvl.id}</h2>
      <p class="exam-section-sub">Быстро освежи главные правила перед контрольной.</p>
      <div class="exam-grammar-list">${grammarHtml}</div>
    </section>` : ''}
    <section class="panel exam-section">
      <h2>2. Опорные слова по всем ${lvlTopics.length} темам ${lvl.id}</h2>
      <p class="exam-section-sub">По одному важному слову из каждой темы — пробегись глазами и прослушай сложные.</p>
      <div class="exam-words-grid">${wordsHtml}</div>
      <div class="session-actions">
        <button type="button" class="button primary" data-action="start-level-exam" data-level="${lvl.id}">${icon('play')}Я повторил — начать контрольную</button>
        <a class="button secondary" href="#overview">К обзору</a>
      </div>
    </section>
  </div>`;
}

function startLevelExam(levelId) {
  stopBlitz();
  const lvlTopics = shuffle(topics.filter(t => t.level === levelId));
  const levelWords = lvlTopics.flatMap(t => t.words);
  const priority = w => progress.words[w.id]?.difficult || wordStatus(w) === 'due' ? 0 : isMastered(w) ? 2 : 1;
  const queue = lvlTopics.flatMap(t => {
    const anchor = t.words.find(w => w.en === t.link.word);
    const picks = shuffle(t.words.filter(w => w !== anchor))
      .sort((a, b) => priority(a) - priority(b)).slice(0, EXAM_PER_TOPIC - 1);
    return [...picks, anchor];
  });
  const questions = makeQuestions(shuffle(queue), 'level-exam', levelWords, true);
  session = {
    kind: 'quiz', mode: 'level-exam', topic: null, examLevelId: levelId,
    examBonusRecorded: false, examBonusXp: 0,
    questions, index: 0, score: 0, xpEarned: 0,
    streak: 0, bestStreak: 0, mistakes: [], answer: null,
    pickedTokens: [], hintCount: 0,
    matchLeft: null, matchRight: null, matchDone: [], matchErrors: [], matchBadPair: null,
  };
  renderQuiz();
  window.scrollTo(0, 0);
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
  const useLinks = mode === 'mixed' && topic && !repeatWords;
  if (useLinks) shuffled.sort((a, b) => Number(b.en === topic.link.word) - Number(a.en === topic.link.word));
  const queue = shuffled.slice(0, maxCount);
  const questions = makeQuestions(queue, mode, scopePool, useLinks);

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
  const { mode, topic, examLevelId, questions, index, score, xpEarned, streak, bestStreak, mistakes, answer } = session;
  const isExam = mode === 'level-exam' && Boolean(examLevelId);
  const fmtInfo = exerciseFormats.find(f => f.id === mode);
  const title = isExam
    ? `Итоговая контрольная · ${examLevelId}`
    : (mode === 'mixed' ? 'Смешанная контрольная' : fmtInfo.title) + (topic ? ` · ${topic.title}` : '');
  const back = isExam ? '#overview' : topic ? `#lesson/${topic.id}` : '#practice';
  const backLabel = isExam ? 'К обзору' : topic ? 'К уроку' : 'К тренировкам';

  if (index >= questions.length) {
    if (isExam) {
      const required = Math.ceil(questions.length * (EXAM_PASS_PERCENT / 100));
      const levelWords = words.filter(w => w.level === examLevelId);
      const mastery = `Закреплено среди проверенных слов: ${questions.filter(q => isMastered(q.word)).length} из ${questions.length}. Всего на ${examLevelId}: ${levelWords.filter(isMastered).length} из ${levelWords.length}.`;
      const passed = questions.length > 0 && score >= required;
      const percent = questions.length ? Math.round(score * 100 / questions.length) : 0;
      const nextLvl = nextLevelMeta(examLevelId);
      if (passed && !session.examBonusRecorded) {
        session.examBonusRecorded = true;
        session.examBonusXp = recordLevelExamPassed(examLevelId);
      }
      const totalXp = xpEarned + (session.examBonusXp || 0);
      if (passed) {
        const bonusNote = session.examBonusXp ? ` (включая +${session.examBonusXp} XP за экзамен)` : '';
        const congrats = nextLvl
          ? `Отличная работа! Весь материал уровня ${examLevelId} успешно повторен. Теперь открыт переход на уровень ${nextLvl.id} («${nextLvl.title}»).`
          : 'Потрясающе! Ты прошёл все темы и сдал финальную контрольную максимального уровня C2!';
        const primaryBtn = nextLvl
          ? `<button class="button primary" type="button" data-action="advance-level" data-level="${examLevelId}">${icon('play')}Перейти на уровень ${nextLvl.id}</button>`
          : `<a class="button primary" href="#progress">${icon('trophy')}Смотреть прогресс</a>`;
        content.innerHTML = sessionFrame(back, backLabel, title, index, questions.length, `
          <section class="panel results exam-passed theme-mint">${icon('trophy', 'tile-icon')}
            <h2>Итоговая контрольная ${examLevelId} сдана!</h2>
            <p>Результат: ${score} из ${questions.length} (${percent}%) · +${totalXp} XP${bonusNote}${bestStreak >= 2 ? ` · Лучшая серия: x${bestStreak}` : ''}</p>
            <p>${mastery}</p>
            <p style="color:var(--ink)">${congrats}</p>
            ${mistakes.length ? `<ul>${mistakes.map(w => `<li><strong lang="en">${esc(w.en)}</strong> — ${esc(w.ru)}</li>`).join('')}</ul>` : ''}
            <div class="session-actions">
              ${primaryBtn}
              ${mistakes.length ? '<button class="button secondary" type="button" data-action="repeat-exam-mistakes">Повторить ошибки</button>' : ''}
              <a class="button secondary" href="#overview">К обзору</a>
            </div>
          </section>`);
        return;
      }
      content.innerHTML = sessionFrame(back, backLabel, title, index, questions.length, `
        <section class="panel results theme-peach">${icon('repeat', 'tile-icon')}
          <h2>Итоговая контрольная пока не сдана</h2>
          <p>${mastery}</p>
          <p>Результат: ${score} из ${questions.length} (${percent}%). Для зачёта и открытия перехода${nextLvl ? ` на уровень ${nextLvl.id}` : ''} нужно минимум ${required} из ${questions.length} (${EXAM_PASS_PERCENT}%).</p>
          ${mistakes.length ? `<ul>${mistakes.map(w => `<li><strong lang="en">${esc(w.en)}</strong> — ${esc(w.ru)}</li>`).join('')}</ul>` : ''}
          <div class="session-actions">
            <button class="button primary" type="button" data-action="retake-level-exam" data-level="${examLevelId}">${icon('repeat')}Пересдать контрольную</button>
            ${mistakes.length ? '<button class="button secondary" type="button" data-action="repeat-exam-mistakes">Повторить ошибки</button>' : ''}
            <a class="button secondary" href="#overview">К обзору</a>
          </div>
        </section>`);
      return;
    }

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
  const topicTag = isExam && word.topicId ? ` · ${topicById.get(word.topicId).title}` : '';
  const instruction = (isAudio ? 'Аудирование' : format === 'type' ? 'Напиши по-английски'
    : isContext ? 'Выбери слово для пропуска' : toEnglish ? 'Выбери английское слово' : 'Выбери перевод') + topicTag;

  const optionsHtml = options.map((option, pos) => {
    const st = !answer ? '' : option === word ? ' correct' : option.id === answer.picked ? ' wrong' : '';
    return `<button class="option${st}" type="button" data-action="choose" data-word="${esc(option.id)}"${answer ? ' disabled' : ''}>
      <span class="option-key" aria-hidden="true">${pos + 1}</span><span${toEnglish ? ' lang="en"' : ''}>${esc(toEnglish ? option.en : option.ru)}</span></button>`;
  }).join('');

  const hintHtml = session.hintCount > 0 ? `<div class="hint-line">Подсказка: ${esc(buildHintMask(word.en, session.hintCount))} <span style="opacity:.8;font-weight:500">(очки снижены)</span></div>` : '';
  const field = `${hintHtml}<form class="answer-field"><label>Твой ответ<input name="answer" lang="en" placeholder="Введи слово по-английски" autocomplete="off" autocapitalize="off" spellcheck="false" required></label>
    <button class="button secondary" type="button" data-action="written-hint" title="Подсказка снижает очки за этот вопрос">${icon('sparkle')}Подсказка</button>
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
  const hintTag = answer.hintsUsed > 0 ? ' · с подсказкой' : '';
  const head = !answer.correct ? (answer.timedOut ? 'Время вышло' : 'Правильный ответ')
    : answer.match === 'close' ? `Почти точно (опечатка) · +${answer.earned} XP${hintTag}`
    : `Правильно! · +${answer.earned} XP${hintTag}`;
  const mainLine = q.format === 'sentence'
    ? `<span lang="en">${esc(q.link?.en ?? word.example)}</span>`
    : `<span lang="en">${esc(word.en)}</span> — ${esc(word.ru)}`;
  return `<div class="feedback${cls}" role="status">
    <strong>${head}</strong>${mainLine}
    ${q.format !== 'sentence' ? `<div class="feedback-example">Пример: <span lang="en">${esc(word.example)}</span></div>` : ''}
    <div style="margin-top:8px;display:flex;gap:6px">${audioButton(word.en, 'Слово')}${audioButton(q.link?.en ?? word.example, 'Пример')}</div>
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
  const topicTag = session.examLevelId && q.word.topicId ? ` · ${topicById.get(q.word.topicId).title}` : '';
  const eyebrow = (isSentence ? 'Конструктор фраз · Собери предложение'
    : q.multiWord ? 'Собери выражение из частей' : 'Собери слово из букв') + topicTag;
  const prompt = isSentence ? (q.link?.ru ?? q.word.exampleRu) : q.word.ru;
  const trayHtml = pickedTokens.length
    ? pickedTokens.map((tokIdx, pos) => `<button type="button" class="tile-chip picked" data-action="unpick-token" data-pos="${pos}"${answer ? ' disabled' : ''}>${esc(q.tokens[tokIdx])}</button>`).join('')
    : `<span class="builder-empty">${isSentence ? 'Кликай по словам ниже, чтобы собрать предложение…' : 'Нажимай на плитки или печатай буквы на клавиатуре…'}</span>`;
  const poolHtml = !answer ? `<div class="builder-pool">${q.tokens.map((tok, idx) =>
    `<button type="button" class="tile-chip" data-action="pick-token" data-idx="${idx}"${pickedTokens.includes(idx) ? ' disabled' : ''}>${esc(tok)}</button>`).join('')}</div>
    <div class="session-actions">
      <button class="button primary" type="button" data-action="submit-builder"${pickedTokens.length ? '' : ' disabled'}>${icon('check')}Проверить</button>
      <button class="button secondary" type="button" data-action="builder-hint" title="Подсказка снижает очки за этот вопрос">${icon('sparkle')}Подсказка</button>
      <button class="button secondary" type="button" data-action="builder-clear"${pickedTokens.length ? '' : ' disabled'}>${icon('repeat')}Сбросить</button>
    </div>${session.hintCount > 0 ? `<p class="question-sub" style="margin-top:8px;color:var(--yellow)">Использована подсказка (${session.hintCount}) — награда за вопрос снижена.</p>` : ''}` : '';

  content.innerHTML = sessionFrame(back, backLabel, title, index, questions.length, `
    <section class="panel question">
      <div class="eyebrow">${eyebrow}</div>
      ${q.link ? `<p class="question-sub">Тема A1 · ${esc(q.link.root)}</p>` : ''}
      <h2>${esc(prompt)}</h2>
      ${isSentence ? `<p class="question-sub">Ключевое слово: ${esc(q.word.ru)}</p>` : ''}
      <div class="builder-tray">${trayHtml}</div>
      ${poolHtml}
      ${feedbackHtml(q)}
    </section>`, streak);
}

function renderBlitz(q, back, backLabel, title) {
  const { answer, index, questions, streak } = session;
  const topicTag = session.examLevelId && q.word.topicId ? ` · ${topicById.get(q.word.topicId).title}` : '';
  content.innerHTML = sessionFrame(back, backLabel, title, index, questions.length, `
    <section class="panel question">
      <div class="blitz-head">
        <div class="eyebrow">Блиц на время · Верный ли перевод?${topicTag}</div>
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
  const hintsUsed = session.hintCount || 0;
  if (correct) {
    session.score++;
    session.streak++;
    if (session.streak > session.bestStreak) session.bestStreak = session.streak;
  } else {
    session.streak = 0;
    if (!session.mistakes.includes(q.word)) session.mistakes.push(q.word);
  }
  const earned = recordAnswer(q.word, correct, correct ? streakBonus() : 0, hintsUsed, Boolean(session.examLevelId));
  session.xpEarned += earned;
  session.answer = { picked, correct, match, earned, timedOut, hintsUsed };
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
  const expected = q.format === 'sentence' ? (q.link?.en ?? q.word.example) : q.word.en;
  const correct = q.format === 'sentence'
    ? normalize(assembled) === normalize(expected)
    : normalize(assembled) === normalize(expected) || normalize(assembled).replace(/\s+/g, '') === expected.replace(/\s+/g, '').toLowerCase();
  finalizeQuestion(q, correct, correct ? 'exact' : 'none', assembled);
}

function applyBuilderHint() {
  const q = session?.questions?.[session.index];
  if (!q || session.answer) return;
  session.hintCount = (session.hintCount || 0) + 1;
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

const avatarSheets = ['avatars.png', 'cosmic.png', 'voyager.png'];
const avatarNames = [
  'Инициалы',
  'Луна', 'Спектр', 'Оракул', 'Ронин', 'Импульс', 'Затмение',
  'Аметист', 'Карантин', 'Фараон', 'Андроид', 'Пепел', 'Сингулярность',
  'Сатурн', 'Гея', 'Кратер', 'Комета', 'Скафандр', 'Туманность',
  'Гелиос', 'Звездолёт', 'Бабочка', 'Орбиталь', 'Двойная звезда', 'Горизонт событий',
  'Одиссей', 'Небесный кит', 'Красное затмение', 'Монолит', 'Аврора', 'Цитадель',
  'Метеорит', 'Притяжение', 'Клён и Луна', 'Титан', 'Квазар', 'Вихрь',
];
const avatarCosts = [
  0,
  25, 100, 300, 600, 1200, 2500,
  100, 200, 350, 500, 800, 1200,
  0, 50, 150, 450, 900, 1800,
  75, 150, 300, 450, 700, 1000,
  0, 75, 250, 750, 1500, 3000,
  125, 250, 400, 650, 950, 1500,
];
const milestoneAvatarIds = [13, 25, 1, 14, 26, 2, 15, 27, 3, 16, 4, 28, 17, 5, 29, 18, 6, 30];
const shopAvatarIds = [7, 8, 9, 10, 11, 12, 19, 20, 21, 22, 23, 24, 31, 32, 33, 34, 35, 36];
const shopBits = new Map(shopAvatarIds.map((id, idx) => [id, 1 << (idx + 7)]));
const shopAvatarOrder = [...shopAvatarIds].sort((a, b) => avatarCosts[a] - avatarCosts[b] || a - b);
const earnedCups = () => Math.max(progress.xp || 0, progress.collection?.earned || 0);
const freeCups = () => Math.max(0, earnedCups() - (progress.collection?.spent || 0));
const myAvatar = () => progress.collection?.selected || 0;

function avatarHtml(id, name, cls) {
  if (!Number.isInteger(id) || id < 1 || id >= avatarNames.length)
    return `<span class="${cls}">${esc(nickInitials(name))}</span>`;
  const idx = id - 1;
  const sheet = avatarSheets[Math.floor(idx / 12)] || avatarSheets[0];
  const cell = idx % 12;
  const position = (cell % 4 * 100 / 3) + '% ' + Math.floor(cell / 4) * 50 + '%';
  return `<span class="${cls} cosmic-portrait" role="img" aria-label="${avatarNames[id]}" style="background: url(${sheet}) ${position} / 400% 300%"></span>`;
}

function saveCollection(wallet) {
  if (!wallet || wallet.revision < (progress.collection?.revision || 0)) return;
  const changed = progress.collection?.revision !== wallet.revision || wallet.earned > progress.xp;
  progress.collection = wallet;
  progress.xp = Math.max(progress.xp, wallet.earned);
  progress.nicknameChanges = Math.max(progress.nicknameChanges || 0, wallet.renames);
  persist();
  if (changed && !changingAvatar) {
    if (activeRoute === 'avatars') showAvatars();
    else if (activeRoute === 'progress') showProgress();
  }
}

function showAvatars() {
  const available = freeCups();
  const tile = id => {
    const price = avatarCosts[id];
    const selected = id === myAvatar();
    const shop = shopBits.has(id);
    const owned = shop ? Boolean((progress.collection?.owned || 0) & shopBits.get(id)) : earnedCups() >= price;
    const disabled = selected || (!owned && (!shop || available < price));
    const label = selected ? 'Выбрано' : owned ? 'Выбрать' : shop ? 'Купить · ' + price + ' 🏆' : price ? 'От ' + price + ' 🏆' : 'Бесплатно';
    return `<button class="panel avatar-tile${selected ? ' chosen' : ''}${owned ? ' owned' : ''}" data-action="pick-avatar" data-id="${id}" type="button" ${disabled ? 'disabled' : ''}>
      ${avatarHtml(id, progress.rankingName, 'rank-avatar')}
      <strong>${avatarNames[id]}</strong><span>${label}</span>
      ${!owned && !shop ? meter(earnedCups(), price, avatarNames[id]) : ''}
    </button>`;
  };
  content.innerHTML = `<a class="text-link" href="#progress">← Мой профиль</a>
    <section class="panel profile-summary theme-violet" style="margin-top:16px">
      ${avatarHtml(myAvatar(), progress.rankingName, 'rank-avatar lg')}
      <div><h2>Аватарки</h2><p>Заработано за всё время · ${earnedCups()} 🏆</p><p>Доступно для покупок · ${available} 🏆</p></div>
      <button class="button secondary small" data-action="pick-avatar" data-id="0" ${myAvatar() ? '' : 'disabled'}>Инициалы</button>
    </section>
    <h2>За достижения (${milestoneAvatarIds.length})</h2><p>Открываются навсегда по мере набора очков. Кубки не списываются.</p>
    <div class="avatar-grid">${milestoneAvatarIds.map(tile).join('')}</div>
    <h2>Магазин за кубки (${shopAvatarOrder.length})</h2><p>Покупаются за накопленные кубки и не меняют место в рейтинге.</p>
    <div class="avatar-grid">${shopAvatarOrder.map(tile).join('')}</div>`;
}

let changingAvatar = false;
async function pickAvatar(id) {
  if (changingAvatar) return;
  const bit = shopBits.get(id);
  const buy = Boolean(bit) && !((progress.collection?.owned || 0) & bit);
  if (buy && !window.confirm(`Купить «${avatarNames[id]}» за ${avatarCosts[id]} кубков и установить в профиль?`)) return;
  changingAvatar = true;
  try {
    await publishRankingScore(progress.rankingName, false);
    const result = await accountRequest('avatar', { playerId: progress.rankingId, id, action: buy ? 'buy' : 'equip' });
    saveCollection(result.collection);
    rankingCache = null;
    announce(buy ? 'Аватарка куплена и установлена' : 'Аватарка обновлена');
  } catch (e) {
    if (e.collection) saveCollection(e.collection);
    announce(e.message === 'insufficient' ? 'Недостаточно кубков' : 'Не удалось изменить аватарку. Проверь подключение и повтори вход.');
  } finally {
    changingAvatar = false;
    if (activeRoute === 'avatars') showAvatars();
  }
}

function showProgress() {
  const studied = words.filter(word => progress.words[word.id]).length;
  const mastered = words.filter(isMastered).length;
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
    const unlocked = isLevelUnlocked(lvl.id);
    const prev = lvl.rank > 0 ? levelsMeta[lvl.rank - 1].id : '';
    const lvlWords = words.filter(w => w.level === lvl.id);
    const seen = lvlWords.filter(w => progress.words[w.id]).length;
    const done = lvlWords.filter(isMastered).length;
    const examBadge = isLevelExamPassed(lvl.id) ? ' · ✓ Экзамен сдан' : '';
    if (!unlocked) {
      return `<button type="button" class="level-card locked" data-action="locked-level" data-level="${lvl.id}" data-prev="${prev}">
        <div class="level-card-head"><strong>${icon('lock')} ${lvl.id} · ${lvl.title}</strong><span class="lock-chip">Закрыт</span></div>
        ${meter(0, lvlWords.length, lvl.id)}
        <small>Откроется после сдачи ${prev}</small>
      </button>`;
    }
    return `<button type="button" class="level-card theme-${lvl.theme}" data-action="jump-level" data-level="${lvl.id}">
      <div class="level-card-head"><strong>${lvl.id} · ${lvl.title}</strong><span>Пройдено ${seen}/${lvlWords.length}</span></div>
      ${meter(seen, lvlWords.length, lvl.id)}
      <small>Закреплено слов: ${done}${examBadge}</small>
    </button>`;
  }).join('');

  const curXp = progress.xp || 0;
  const nextReward = rewardsMeta.find(r => curXp < r.points);
  const unlockedRewards = rewardsMeta.filter(r => curXp >= r.points).length;
  const achievementsHtml = rewardsMeta.map((r, idx) => {
    const unlocked = curXp >= r.points;
    const isNext = r === nextReward;
    return `<article class="reward-card theme-${r.theme}${unlocked ? ' unlocked' : ' locked'}${isNext ? ' next' : ''}" style="animation-delay:${idx * 45}ms">
      <div class="reward-top">
        <span class="reward-icon">${icon(r.icon, 'tile-icon')}</span>
        ${unlocked ? '<span class="me-pill">✓ Получено</span>' : `<span class="reward-lock">${icon('lock')}</span>`}
      </div>
      <strong>${esc(r.title)}</strong>
      <small>${unlocked ? `Открыто на ${r.points} XP` : `Цель: ${r.points} XP`}</small>
      ${isNext ? meter(curXp, r.points, r.title) : ''}
    </article>`;
  }).join('');

  const currentLevel = levelMap.get(progress.level) || levelsMeta[0];
  content.innerHTML = `
    <section class="panel profile-summary theme-${currentLevel.theme}" aria-label="Мой профиль">
      <a href="#avatars" aria-label="Выбрать аватарку">${avatarHtml(myAvatar(), progress.rankingName, 'rank-avatar lg')}</a>
      <div><div class="eyebrow">Мой профиль</div>
        <h2>${esc(progress.rankingName)}</h2>
        <a class="text-link" href="#avatars">Аватарки · ${freeCups()} 🏆</a>
        ${progress.accountEmail ? `<p>${esc(progress.accountEmail)}</p>` : '<button type="button" class="button secondary small" data-action="link-email">Привязать почту</button>'}
      </div>
      <span class="lvl-pill theme-${currentLevel.theme}">${currentLevel.id}</span>
    </section>
    ${pageHead('Мой прогресс', 'Чтобы закрепить слово, ответь верно 3 раза подряд в тренировках или 1 раз без подсказок на итоговой.')}
    <div class="stats-grid">${stats.map(([glyph, theme, number, label]) => `<section class="panel stat theme-${theme}">${icon(glyph, 'tile-icon')}<strong>${number}</strong><p>${label}</p></section>`).join('')}</div>
    <div class="progress-layout"><section class="panel week"><h2>Последние 7 дней</h2><div class="week-days">${days}</div></section>${dailyPanel()}</div>
    <section class="panel level-breakdown">
      <h2>Прогресс по уровням A1–C2</h2>
      <p>Открытые уровни доступны сразу; уровни выше твоего открываются после итоговой контрольной.</p>
      <div class="level-cards">${breakdown}</div>
    </section>
    <section class="panel rewards-panel">
      <div class="rewards-head"><h2>Космические достижения</h2><span>Открыто: ${unlockedRewards} из ${rewardsMeta.length}</span></div>
      <div class="rewards-grid">${achievementsHtml}</div>
    </section>
    <div class="actions" style="margin-top:16px">
      <a class="button secondary" href="#settings">${icon('settings')}Настройки и цвета сайта</a>
    </div>`;
}

const accountErrors = {
  bad_credentials: 'Проверь почту и пароль. Если аккаунта ещё нет, выбери «Создать аккаунт».',
  invalid_email: 'Укажи адрес электронной почты полностью.',
  invalid_password: 'Используй от 12 до 128 символов.',
  name_taken: 'Этот ник уже занят. Выбери другой.',
  invalid_name: 'Ник должен начинаться с буквы или цифры. Допустимы пробел, дефис и _.',
  unavailable: 'Не удалось создать аккаунт. Попробуй войти или укажи другую почту.',
  slow_down: 'Слишком много попыток. Попробуй снова через пять минут.',
  link_failed: 'Не удалось подтвердить профиль. Проверь синхронизацию рейтинга.',
  mail_unavailable: 'Отправка писем сейчас не настроена на сервере (нужен SMTP).',
  bad_code: 'Неверный или просроченный 6-значный код.',
  score_rate_limit: 'Слишком резкий скачок очков — синхронизация приостановлена.',
};

async function accountRequest(action, data = {}) {
  const headers = { 'Content-Type': 'application/json' };
  if (['link', 'logout', 'avatar'].includes(action)) headers.Authorization = 'Bearer ' + progress.rankingToken;
  const controller = typeof AbortController === 'function' ? new AbortController() : null;
  const timer = controller ? window.setTimeout(() => controller.abort(), 20000) : 0;
  try {
    const response = await fetch(rankingApiBase + '/api/account/' + action, {
      method: 'POST', headers, body: JSON.stringify(data), redirect: 'error', cache: 'no-store',
      ...(controller ? { signal: controller.signal } : {}),
    });
    let result = null;
    try { result = await response.json(); } catch { result = null; }
    if (!response.ok) {
      const err = new Error(result?.error || 'server_unavailable');
      if (result?.collection) err.collection = result.collection;
      throw err;
    }
    if (!result || typeof result !== 'object') throw new Error('server_unavailable');
    return result;
  } finally {
    if (timer) window.clearTimeout(timer);
  }
}

function archiveAccount() {
  const { rankingToken, accountEmail, expires, ...local } = progress;
  localStorage.setItem(storageKey + '.' + local.rankingId, JSON.stringify(local));
}

function switchAccount(next) {
  localStorage.setItem(storageKey, JSON.stringify(next));
  window.clearTimeout(rankingSyncTimer);
  window.location.replace(window.location.pathname + window.location.search + '#overview');
  window.location.reload();
}

async function signOut(button) {
  button.disabled = true;
  try {
    archiveAccount();
    await accountRequest('logout').catch(() => {});
    switchAccount({});
  } catch {
    button.disabled = false;
    announce('Не удалось сохранить профиль на устройстве.');
  }
}

function showAccount(mode = 'login') {
  const link = mode === 'link';
  const create = mode === 'register';
  const title = link ? 'Привязать почту' : create ? 'Создать аккаунт' : 'Войти в Wordspace';
  content.innerHTML = `<div class="nickname-shell">
    <section class="panel nickname-card">
      <div class="hero-label eyebrow">${icon('user')} Профиль игрока</div>
      <h1>${title}</h1>
      <p class="nickname-desc">${link ? 'Сохраним ник «' + esc(progress.rankingName) + '», очки, слова и уроки в облаке.'
        : create ? 'Сначала укажи почту и пароль, затем выбери ник. Почту можно подтвердить по коду для восстановления пароля.'
        : 'Ник, очки, слова и пройденные уроки загрузятся из облака на это устройство.'}</p>
      <form class="nick-form account-form">
        <div class="credentials">
          <label>Электронная почта<input type="email" name="email" autocomplete="username" maxlength="254" required placeholder="name@example.com"></label>
          <label>Пароль<input name="password" type="password" autocomplete="${mode === 'login' ? 'current-password' : 'new-password'}" minlength="12" maxlength="128" required placeholder="От 12 символов"></label>
          ${mode === 'login' ? '' : '<label>Повтори пароль<input name="repeat" type="password" autocomplete="new-password" maxlength="128" required></label>'}
        </div>
        <label hidden>Ник в рейтинге<input name="alias" maxlength="24" minlength="2" autocomplete="nickname" placeholder="От 2 до 24 символов"></label>
        <p class="nick-status error" role="alert"></p>
        <div class="session-actions">
          <button type="submit" class="button primary">${create ? 'Далее' : link ? 'Привязать почту' : 'Войти'}</button>
          <button type="button" class="button secondary">${link ? 'Назад' : create ? 'Уже есть аккаунт' : 'Создать аккаунт'}</button>
          ${!link && !create ? '<button type="button" class="button secondary" id="account-forgot">Забыли пароль?</button>' : ''}
          <button type="button" class="button secondary" id="account-offline" hidden>Продолжить без сети</button>
        </div>
        <p class="question-sub" style="margin-top:6px"><a class="text-link" href="#privacy">Политика конфиденциальности</a></p>
      </form>
    </section></div>`;
  const form = content.querySelector('.account-form');
  const { email, password, repeat, alias } = form.elements;
  const submit = form.querySelector('button[type="submit"]');
  const other = form.querySelectorAll('button')[1];
  const forgotBtn = form.querySelector('#account-forgot');
  const offlineBtn = form.querySelector('#account-offline');
  const status = form.querySelector('[role=alert]');
  if (forgotBtn) forgotBtn.onclick = () => showPasswordReset(email.value.trim());
  if (offlineBtn) {
    offlineBtn.onclick = () => {
      const chosen = create ? cleanNickname(alias.value) : '';
      if (isValidNickname(chosen)) {
        ensureRankingIdentity();
        progress.rankingName = chosen;
        persist();
        announce(`Ник «${chosen}» сохранён локально — в общий рейтинг он добавится автоматически при подключении.`);
        const dest = pendingRouteAfterNick || '#overview';
        pendingRouteAfterNick = '';
        activeRoute = '';
        if (window.location.hash !== dest) window.location.hash = dest;
        else renderRoute({ focus: true });
        if (!progress.guideDone) window.setTimeout(() => showAstronautGuide(0), 250);
        return;
      }
      showNicknameSetup(false);
    };
  }
  other.onclick = () => {
    if (offlineBtn) offlineBtn.hidden = true;
    if (alias.required) {
      alias.required = false;
      alias.parentElement.hidden = true;
      form.querySelector('.credentials').hidden = false;
      submit.textContent = 'Далее';
      other.textContent = 'Уже есть аккаунт';
      status.textContent = '';
    } else if (link) { activeRoute = ""; renderRoute(); }
    else showAccount(create ? 'login' : 'register');
  };
  form.onsubmit = async event => {
    event.preventDefault();
    if (submit.disabled) return;
    if (offlineBtn) offlineBtn.hidden = true;
    if (repeat && password.value !== repeat.value) {
      status.textContent = 'Пароли не совпадают.';
      return;
    }
    status.textContent = '';
    if (create && !alias.required) {
      alias.required = true;
      form.querySelector('.credentials').hidden = true;
      alias.parentElement.hidden = false;
      submit.textContent = 'Создать аккаунт';
      other.textContent = 'Назад';
      alias.focus();
      return;
    }
    submit.disabled = other.disabled = true;
    try {
      if (link) await publishRankingScore(progress.rankingName, false);
      const result = await accountRequest(mode, { email: email.value.trim(), password: password.value,
        name: cleanNickname(alias.value), playerId: link ? progress.rankingId : undefined });
      if (!form.isConnected) return;
      if (!link && progress.rankingId) archiveAccount();
      const local = link ? progress : JSON.parse(localStorage.getItem(storageKey + '.' + result.playerId) || '{}');
      const nextProfile = { ...emptyProfile(), ...local, rankingId: result.playerId, rankingToken: result.token,
        rankingName: result.name, xp: Math.max(local.xp || 0, result.points), level: local.level || result.level,
        collection: result.collection, accountEmail: email.value.trim().toLowerCase(), emailVerified: Boolean(result.verified), expires: result.expires };
      await bootstrapAccountProgress(nextProfile, result.token, link);
      switchAccount(nextProfile);
    } catch (error) {
      status.textContent = accountErrors[error.message] || 'Не удалось войти. Проверь подключение и разрешение на сохранение данных.';
      if (!link && !accountErrors[error.message] && offlineBtn) offlineBtn.hidden = false;
      if (error.message === 'unavailable' || error.message === 'invalid_email' || error.message === 'invalid_password') {
        if (alias.required) {
          alias.required = false;
          alias.parentElement.hidden = true;
          form.querySelector('.credentials').hidden = false;
          submit.textContent = 'Далее';
          other.textContent = 'Уже есть аккаунт';
        }
      }
      submit.disabled = other.disabled = false;
    }
  };
  email.focus();
}

function showPasswordReset(prefillEmail = '') {
  content.innerHTML = `<div class="nickname-shell">
    <section class="panel nickname-card">
      <div class="hero-label eyebrow">${icon('user')} Восстановление доступа</div>
      <h1>Сброс пароля</h1>
      <p class="nickname-desc">Укажи электронную почту аккаунта — отправим 6-значный код для задания нового пароля.</p>
      <form class="nick-form account-form" id="reset-form">
        <div class="credentials">
          <label>Электронная почта<input type="email" name="email" autocomplete="username" maxlength="254" required value="${esc(prefillEmail)}" placeholder="name@example.com"></label>
          <label hidden>Код из письма (6 цифр)<input type="text" name="code" inputmode="numeric" pattern="\\d{6}" maxlength="6" placeholder="123456"></label>
          <label hidden>Новый пароль<input type="password" name="newPassword" autocomplete="new-password" minlength="12" maxlength="128" placeholder="От 12 символов"></label>
          <label hidden>Повтори новый пароль<input type="password" name="repeat" autocomplete="new-password" maxlength="128"></label>
        </div>
        <p class="nick-status error" role="alert"></p>
        <div class="session-actions">
          <button type="submit" class="button primary">Отправить код</button>
          <button type="button" class="button secondary" id="reset-resend" hidden>Отправить повторно</button>
          <button type="button" class="button secondary" id="reset-back">Назад ко входу</button>
        </div>
      </form>
    </section></div>`;
  const form = content.querySelector('#reset-form');
  const { email, code, newPassword, repeat } = form.elements;
  const submit = form.querySelector('button[type="submit"]');
  const resend = form.querySelector('#reset-resend');
  const status = form.querySelector('[role=alert]');
  let stage = 0;
  form.querySelector('#reset-back').onclick = () => showAccount('login');
  resend.onclick = async () => {
    if (submit.disabled || resend.disabled) return;
    status.textContent = '';
    submit.disabled = resend.disabled = true;
    try {
      await accountRequest('send_code', { email: email.value.trim(), purpose: 'reset' });
      announce('Если почта зарегистрирована, новый код отправлен.');
    } catch (error) {
      status.textContent = accountErrors[error.message] || 'Не удалось отправить код повторно.';
    } finally {
      submit.disabled = resend.disabled = false;
    }
  };
  form.onsubmit = async event => {
    event.preventDefault();
    if (submit.disabled) return;
    status.textContent = '';
    submit.disabled = resend.disabled = true;
    try {
      if (stage === 0) {
        await accountRequest('send_code', { email: email.value.trim(), purpose: 'reset' });
        stage = 1;
        email.readOnly = true;
        code.parentElement.hidden = false;
        newPassword.parentElement.hidden = false;
        repeat.parentElement.hidden = false;
        resend.hidden = false;
        code.required = newPassword.required = repeat.required = true;
        submit.textContent = 'Сменить пароль';
        announce('Если почта зарегистрирована, код отправлен.');
        code.focus();
      } else {
        if (newPassword.value !== repeat.value) { status.textContent = 'Пароли не совпадают.'; return; }
        const result = await accountRequest('reset_password', { email: email.value.trim(), code: code.value.trim(), newPassword: newPassword.value });
        if (!form.isConnected) return;
        const local = JSON.parse(localStorage.getItem(storageKey + '.' + result.playerId) || '{}');
        const nextProfile = { ...emptyProfile(), ...local, rankingId: result.playerId, rankingToken: result.token,
          rankingName: result.name, xp: Math.max(local.xp || 0, result.points), level: local.level || result.level,
          collection: result.collection, accountEmail: email.value.trim().toLowerCase(), emailVerified: true, expires: result.expires };
        await bootstrapAccountProgress(nextProfile, result.token, false);
        switchAccount(nextProfile);
      }
    } catch (error) {
      status.textContent = accountErrors[error.message] || 'Не удалось выполнить запрос. Проверь подключение.';
    } finally {
      submit.disabled = resend.disabled = false;
    }
  };
  email.focus();
}

function showEmailVerify() {
  if (!progress.accountEmail) { showAccount('link'); return; }
  content.innerHTML = `<div class="nickname-shell">
    <a class="text-link verify-back-settings" href="#settings">← Назад в Настройки</a>
    <section class="panel nickname-card">
      <div class="hero-label eyebrow">${icon('user')} Безопасность</div>
      <h1>Подтверждение почты</h1>
      <p class="nickname-desc">Отправим 6-значный код на <strong>${esc(progress.accountEmail)}</strong>.</p>
      <form class="nick-form account-form" id="verify-form">
        <div class="credentials">
          <label hidden>Код из письма (6 цифр)<input type="text" name="code" inputmode="numeric" pattern="\\d{6}" maxlength="6" placeholder="123456"></label>
        </div>
        <p class="nick-status error" role="alert"></p>
        <div class="session-actions">
          <button type="submit" class="button primary">Отправить код</button>
          <button type="button" class="button secondary" id="verify-resend" hidden>Отправить повторно</button>
          <a class="button secondary verify-back-settings" href="#settings">Отмена</a>
        </div>
      </form>
    </section></div>`;
  const returnToSettings = () => {
    if (window.location.hash === '#settings') {
      activeRoute = '';
      renderRoute({ focus: true });
    } else {
      window.location.hash = '#settings';
    }
  };
  content.querySelectorAll('.verify-back-settings').forEach(el => {
    el.addEventListener('click', ev => { ev.preventDefault(); returnToSettings(); });
  });
  const form = content.querySelector('#verify-form');
  const { code } = form.elements;
  const submit = form.querySelector('button[type="submit"]');
  const resend = form.querySelector('#verify-resend');
  const status = form.querySelector('[role=alert]');
  let sent = false;
  resend.onclick = async () => {
    if (submit.disabled || resend.disabled) return;
    status.textContent = '';
    submit.disabled = resend.disabled = true;
    try {
      await accountRequest('send_code', { email: progress.accountEmail, purpose: 'verify' });
      announce('Новый код отправлен на почту.');
    } catch (error) {
      status.textContent = accountErrors[error.message] || 'Не удалось отправить код повторно.';
    } finally {
      submit.disabled = resend.disabled = false;
    }
  };
  form.onsubmit = async event => {
    event.preventDefault();
    if (submit.disabled) return;
    status.textContent = '';
    submit.disabled = resend.disabled = true;
    try {
      if (!sent) {
        await accountRequest('send_code', { email: progress.accountEmail, purpose: 'verify' });
        sent = true;
        code.parentElement.hidden = false;
        resend.hidden = false;
        code.required = true;
        submit.textContent = 'Подтвердить почту';
        announce('Код отправлен на почту.');
        code.focus();
      } else {
        await accountRequest('verify_email', { email: progress.accountEmail, code: code.value.trim() });
        progress.emailVerified = true;
        persist();
        announce('Почта подтверждена!');
        returnToSettings();
      }
    } catch (error) {
      status.textContent = accountErrors[error.message] || 'Не удалось подтвердить почту.';
    } finally {
      submit.disabled = resend.disabled = false;
    }
  };
}

function showPrivacy() {
  content.innerHTML = `<div class="nickname-shell">
    <a class="text-link" href="${progress.rankingName ? '#settings' : '#overview'}">← Назад</a>
    <section class="panel nickname-card">
      <div class="hero-label eyebrow">${icon('orbit')} Конфиденциальность</div>
      <h1>Политика конфиденциальности</h1>
      <p class="nickname-desc"><strong>Аккаунт:</strong> почта, хэш пароля (scrypt), игровой ник, уровень, очки и аватарка хранятся на сервере для синхронизации и защиты профиля.</p>
      <p class="nickname-desc"><strong>Технические данные:</strong> сервер фиксирует IP, устройство, браузер, реферер и страну/город по HTTPS для защиты от спама и аналитики.</p>
      <p class="nickname-desc"><strong>Локально:</strong> изученные слова, ошибки и тема оформления сохраняются на вашем устройстве.</p>
    </section></div>`;
}

function showNicknameSetup(isRename = false) {
  const curLevel = levelMap.has(progress.level) ? progress.level : 'A1';
  const lvlMeta = levelMap.get(curLevel);
  const current = progress.rankingName || '';
  const cost = isRename ? nextRenameCost() : 0;
  const canAfford = !isRename || freeCups() >= cost;
  const priceBanner = isRename
    ? `<div class="nick-price ${cost === 0 ? 'free' : canAfford ? 'paid' : 'blocked'}">${cost === 0
        ? `Первая смена ника — БЕСПЛАТНО (следующие — ${RENAME_COST_XP} XP)`
        : canAfford
        ? `Стоимость смены ника: ${cost} XP · У тебя: ${freeCups()} XP`
        : `Нужно ${cost} XP для смены ника · Не хватает ещё ${cost - freeCups()} XP`}</div>`
    : '';
  const submitLabel = isRename
    ? (cost === 0 ? 'Сменить ник бесплатно' : `Сменить ник · ${cost} XP`)
    : 'Закрепить ник и войти';
  content.innerHTML = `<div class="nickname-shell">
    ${isRename ? '<a class="text-link" href="#ranking">← Назад к рейтингу</a>' : ''}
    <section class="panel nickname-card">
      <div class="hero-label eyebrow">${icon(isRename ? 'user' : 'trophy')} ${isRename ? 'Профиль игрока' : 'Добро пожаловать в Wordspace'}</div>
      <h1>${isRename ? 'Сменить ник в рейтинге' : 'Выбери свой ник в игре'}</h1>
      <p class="nickname-desc">${isRename
        ? (cost === 0
          ? `Первая смена ника бесплатна! Последующие смены будут стоить ${RENAME_COST_XP} XP. Ник закрепляется только за тобой.`
          : `Повторная смена ника стоит ${cost} XP (свободно для покупок: ${freeCups()} XP). Ник закрепится только за тобой.`)
        : 'Твой ник закрепится только за тобой и будет недоступен другим игрокам. С ним ты сразу появишься в общем рейтинге Wordspace.'}</p>
      ${priceBanner}
      <div class="nick-preview theme-${lvlMeta.theme}">
        <div class="rank-avatar" id="nick-preview-avatar">${esc(nickInitials(current || 'WS'))}</div>
        <div class="nick-preview-info">
          <strong id="nick-preview-name">${esc(current || 'Твой ник')}</strong>
          <span>${curLevel} · ${lvlMeta.title} · ${pluralPoints(progress.xp || 0)}</span>
        </div>
        <span class="nick-badge">В рейтинге</span>
      </div>
      <form class="nick-form" id="nick-form" data-rename="${isRename ? '1' : '0'}">
        <label>Твой уникальный ник
          <input id="nick-input" name="nickname" maxlength="24" autocomplete="nickname" placeholder="Например, OrbitMaster" value="${esc(current)}" required>
        </label>
        <p class="nick-status" id="nick-status" role="status">От 2 до 24 символов: буквы, цифры, пробел, дефис или _.</p>
        <div class="session-actions">
          <button type="submit" class="button primary" id="nick-submit"${isRename && !canAfford ? ' disabled' : ''}>${icon('play')}${submitLabel}</button>
          <button type="button" class="button secondary" id="nick-offline" data-action="nick-offline" hidden>Продолжить без сети</button>
          ${isRename ? '<a class="button secondary" href="#ranking">Отмена</a>' : ''}
        </div>
      </form>
    </section>
  </div>`;
  const input = content.querySelector('#nick-input');
  input?.focus();
}

function renderRankingContent() {
  const selfEl = content.querySelector('#ranking-self');
  const boardEl = content.querySelector('#ranking-board');
  const totalEl = content.querySelector('#ranking-total');
  const pillsEl = content.querySelector('#ranking-level-pills');
  if (!boardEl) return;

  if (pillsEl) {
    pillsEl.innerHTML = `<button type="button" class="level-pill${!filters.rankingLevel ? ' active' : ''}" data-action="ranking-level" data-level="">Все уровни</button>` +
      levelsMeta.map(l => `<button type="button" class="level-pill${filters.rankingLevel === l.id ? ' active' : ''}" data-action="ranking-level" data-level="${l.id}">${l.id}</button>`).join('');
  }

  if (!rankingCache) return;
  const players = rankingCache;
  const myName = progress.rankingName || '';
  const myLow = myName.toLocaleLowerCase();
  if (totalEl) totalEl.textContent = `Все игроки Wordspace · Участников: ${players.length} · Автообновление включено`;

  const myIndex = players.findIndex(p => String(p.name || '').toLocaleLowerCase() === myLow);
  const myLvlId = levelMap.has(progress.level) ? progress.level : 'A1';
  const myLvl = levelMap.get(myLvlId);
  const myPoints = myIndex >= 0 ? Math.max(players[myIndex].points, progress.xp || 0) : (progress.xp || 0);

  let selfSub = 'Твой результат синхронизируется с общим рейтингом.';
  let chaseHtml = '';
  if (myIndex === 0) {
    selfSub = 'Ты на 1-м месте — лидер Wordspace!';
  } else if (myIndex > 0) {
    const above = players[myIndex - 1];
    const diff = Math.max(1, above.points - myPoints + 1);
    selfSub = `До #${myIndex} (${above.name}) осталось ${pluralPoints(diff)}`;
    chaseHtml = meter(myPoints, Math.max(1, above.points), 'До следующего места');
  }
  if (selfEl) {
    selfEl.innerHTML = `<a href="#progress" title="Открыть мой профиль" class="panel ranking-self theme-${myIndex === 0 ? 'yellow' : myLvl.theme}">
      ${avatarHtml(myAvatar(), myName, 'rank-avatar lg')}
      <div class="ranking-self-mid">
        <div class="ranking-name-row"><strong>${esc(myName)}</strong><span class="me-pill">Это ты</span></div>
        <p>${esc(selfSub)}</p>
        ${chaseHtml}
      </div>
      <span class="lvl-pill theme-${myLvl.theme}">${myLvl.id}</span>
      <div class="ranking-self-place">
        <strong>${myIndex >= 0 ? `#${myIndex + 1}` : '—'}</strong>
        <span>${pluralPoints(myPoints)}</span>
      </div>
    </a>`;
  }

  if (!players.length) {
    boardEl.innerHTML = '<div class="panel empty"><h3>Рейтинг пока пуст</h3><p>Как только игроки выберут ник, они сразу появятся здесь.</p></div>';
    return;
  }

  const maxPoints = Math.max(1, players[0].points);
  const q = normalize(filters.rankingSearch);
  const filtered = Boolean(q || filters.rankingLevel);

  const rowHtml = (p, place, animIdx) => {
    const isMe = String(p.name || '').toLocaleLowerCase() === myLow;
    const meta = levelMap.get(p.level) || levelsMeta[0];
    const pct = Math.max(4, Math.round(100 * p.points / maxPoints));
    const delay = animIdx < 24 ? ` style="animation-delay:${animIdx * 28}ms"` : '';
    const rankCls = place <= 3 ? ` top-${place}` : '';
    return `<article class="panel ranking-row${isMe ? ' is-me' : ''} theme-${meta.theme}"${delay}>
      <span class="ranking-pos${rankCls}">#${place}</span>
      ${avatarHtml(p.avatar, p.name, 'rank-avatar')}
      <div class="ranking-who">
        <div class="ranking-name-row"><strong>${esc(p.name)}</strong>${isMe ? '<span class="me-pill">Ты</span>' : ''}</div>
        <div class="ranking-bar"><i style="width:${pct}%"></i></div>
      </div>
      <span class="lvl-pill theme-${meta.theme}">${esc(meta.id)}</span>
      <div class="ranking-pts">${pluralPoints(p.points)}</div>
    </article>`;
  };

  if (!filtered) {
    const podiumOrder = players.length === 1 ? [0] : players.length === 2 ? [1, 0] : [1, 0, 2];
    const podiumHtml = `<section class="ranking-podium">${podiumOrder.map((idx, posIdx) => {
      const p = players[idx];
      const place = idx + 1;
      const isMe = String(p.name || '').toLocaleLowerCase() === myLow;
      const meta = levelMap.get(p.level) || levelsMeta[0];
      const delay = place === 1 ? 60 : place === 2 ? 130 : 200;
      return `<article class="panel podium-card place-${place}${isMe ? ' is-me' : ''}" style="animation-delay:${delay}ms">
        <span class="podium-badge">${place === 1 ? icon('crown') : ''}${place} место</span>
        ${avatarHtml(p.avatar, p.name, 'podium-avatar')}
        <h3>${esc(p.name)}</h3>
        ${isMe ? '<span class="me-pill">Это ты ★</span>' : ''}
        <span class="lvl-pill theme-${meta.theme}">${esc(meta.id)}</span>
        <strong class="podium-pts">${pluralPoints(p.points)}</strong>
      </article>`;
    }).join('')}</section>`;

    const rest = players.slice(3);
    const listHtml = rest.length
      ? `<div class="ranking-list-head"><h2>Все игроки</h2><span>С 4 по ${players.length} место</span></div>
         <div class="ranking-list">${rest.map((p, i) => rowHtml(p, i + 4, i)).join('')}</div>`
      : '';
    boardEl.innerHTML = podiumHtml + listHtml;
    return;
  }

  const matched = [];
  players.forEach((p, idx) => {
    const lvlOk = !filters.rankingLevel || p.level === filters.rankingLevel;
    const nameOk = !q || normalize(p.name).includes(q);
    if (lvlOk && nameOk) matched.push({ place: idx + 1, player: p });
  });
  boardEl.innerHTML = `<div class="ranking-list-head">
      <h2>Найдено игроков: ${matched.length} из ${players.length}</h2>
      <button type="button" class="text-link" data-action="clear-ranking-filter">Сбросить фильтр</button>
    </div>` + (matched.length
      ? `<div class="ranking-list">${matched.map((item, i) => rowHtml(item.player, item.place, i)).join('')}</div>`
      : '<div class="panel empty"><p>Игроки по такому запросу не найдены.</p></div>');
}

const RANKING_CACHE_KEY = 'wordspace.ranking.cache.v1';

function loadSavedRankingCache() {
  try {
    const raw = JSON.parse(localStorage.getItem(RANKING_CACHE_KEY) || 'null');
    return Array.isArray(raw) ? raw : [];
  } catch { return []; }
}

function saveRankingCache(players) {
  try {
    if (Array.isArray(players) && players.length) {
      localStorage.setItem(RANKING_CACHE_KEY, JSON.stringify(players.slice(0, 500)));
    }
  } catch { /* ignore */ }
}

function mergeSelfIntoRanking(source) {
  const list = Array.isArray(source)
    ? source.filter(p => p && p.name).map(p => ({ name: String(p.name), avatar: p.avatar, level: p.level || 'A1', points: Math.max(0, Number(p.points) || 0) }))
    : [];
  const myName = progress.rankingName || '';
  if (myName) {
    const myLvl = levelMap.has(progress.level) ? progress.level : 'A1';
    const myPts = Math.max(0, Math.floor(progress.xp || 0));
    const low = myName.toLocaleLowerCase();
    const existing = list.find(p => p.name.toLocaleLowerCase() === low);
    if (existing) {
      existing.level = myLvl;
      existing.avatar = myAvatar();
      if (myPts > existing.points) existing.points = myPts;
    } else {
      list.push({ name: myName, avatar: myAvatar(), level: myLvl, points: myPts });
    }
  }
  return list.sort((a, b) => (b.points - a.points) || a.name.localeCompare(b.name));
}

async function loadRankingData() {
  const btn = content.querySelector('#ranking-refresh');
  const boardEl = content.querySelector('#ranking-board');
  const totalEl = content.querySelector('#ranking-total');
  if (btn) btn.disabled = true;
  if (!rankingCache) {
    const saved = loadSavedRankingCache();
    if (saved.length) {
      rankingCache = mergeSelfIntoRanking(saved);
      renderRankingContent();
    } else if (boardEl) {
      boardEl.innerHTML = '<div class="panel empty"><h3>Загружаем рейтинг…</h3><p>Синхронизируем твой результат и получаем список всех игроков.</p></div>';
    }
  }
  try {
    if (progress.rankingName) {
      try { await publishRankingScore(progress.rankingName, false); } catch { /* ignore */ }
    }
    const players = await fetchLeaderboard();
    if (activeRoute !== 'ranking') return;
    const merged = mergeSelfIntoRanking(players);
    saveRankingCache(merged);
    rankingCache = merged;
    renderRankingContent();
  } catch {
    if (activeRoute !== 'ranking') return;
    const fallback = mergeSelfIntoRanking(rankingCache || loadSavedRankingCache());
    rankingCache = fallback;
    renderRankingContent();
    if (totalEl) {
      totalEl.textContent = fallback.length > 1
        ? `Сохранённый рейтинг (${fallback.length}) · обновится при подключении к серверу`
        : 'Локальный рейтинг · общий список синхронизируется автоматически при подключении';
    }
  } finally {
    if (btn) btn.disabled = false;
  }
}

function showRanking() {
  if (!progress.rankingName) {
    pendingRouteAfterNick = '#ranking';
    showAccount();
    return;
  }
  content.innerHTML = `
    <section class="panel ranking-hero">
      <div class="ranking-hero-left">
        ${icon('trophy', 'tile-icon')}
        <div>
          <h1>Общий рейтинг игроков</h1>
          <p id="ranking-total">Загружаем всех игроков Wordspace…</p>
        </div>
      </div>
      <div class="ranking-hero-actions">
        <button type="button" class="button secondary small" id="ranking-refresh" data-action="refresh-ranking">${icon('repeat')}Обновить</button>
        <button type="button" class="button secondary small" data-action="rename-nick">${icon('user')}Сменить ник</button>
      </div>
    </section>
    <div id="ranking-self"></div>
    <div class="ranking-filters">
      <label class="ranking-search-field">Поиск по нику<input id="ranking-search" type="search" placeholder="Введи ник игрока…" value="${esc(filters.rankingSearch)}" autocomplete="off"></label>
      <div class="level-bar" id="ranking-level-pills"></div>
    </div>
    <div id="ranking-board"></div>`;
  if (rankingCache) renderRankingContent();
  loadRankingData();
}

function showSettings() {
  const curTheme = progress.theme || 'violet';
  const activeThemeObj = siteThemes.find(t => t.id === curTheme) || siteThemes[0];
  const curGoal = progress.dailyGoal || dailyGoal;
  const curRate = progress.speechRate || .88;
  const goals = [5, 10, 12, 20, 30];
  const rates = [
    { val: .75, label: 'Медленно (0.75×)' },
    { val: .88, label: 'Обычно (0.88×)' },
    { val: 1.05, label: 'Быстро (1.05×)' },
  ];

  content.innerHTML = `
    <section class="panel settings-hero">
      <div class="settings-hero-left">
        ${icon('settings', 'tile-icon')}
        <div>
          <h1>Настройки</h1>
          <p>Оформление, цель дня, озвучка и твой космический проводник Космо.</p>
        </div>
      </div>
      <div class="active-theme-pill">
        <span class="theme-dots">${activeThemeObj.dots.map(c => `<i style="background:${c}"></i>`).join('')}</span>
        <strong>${esc(activeThemeObj.name)}</strong>
      </div>
    </section>

    <div class="settings-stack">
      <section class="panel settings-card">
        <div class="settings-card-head">
          <div><h2>Оформление и цветовая тема</h2><p>Выбери настроение сайта — палитра мгновенно обновляет всё оформление.</p></div>
          <span class="settings-count">7 палитр</span>
        </div>
        <div class="theme-cards">
          ${siteThemes.map(t => {
            const active = t.id === curTheme;
            return `<button type="button" class="theme-card${active ? ' active' : ''}" data-action="set-theme" data-theme="${t.id}" aria-pressed="${active}">
              <div class="theme-mini-win" style="background:${t.bg}">
                <div class="theme-mini-top"><div class="theme-dots">${t.dots.map(c => `<i style="background:${c}"></i>`).join('')}</div></div>
                <div class="theme-mini-body">
                  <div><span style="background:${t.dots[0]};width:68%"></span><span style="background:rgba(255,255,255,.35);width:48%"></span></div>
                  <em style="background:${t.dots[1]}"></em>
                </div>
              </div>
              <div class="theme-card-meta">
                <div><strong>${t.name}</strong><span>${t.desc}</span></div>
                ${active ? '<span class="theme-check">✓</span>' : ''}
              </div>
            </button>`;
          }).join('')}
        </div>
      </section>

      <div class="settings-lower-grid">
        <section class="panel settings-card">
          <h2>Обучение и озвучка</h2>
          <p>Настрой комфортный ритм занятий и скорость речи.</p>
          <div class="setting-rows">
            <div class="setting-row col">
              <div><h3>Дневная цель</h3><p>Сколько действий нужно выполнить за день.</p></div>
              <div class="choice-pills">
                ${goals.map(g => `<button type="button" class="level-pill${g === curGoal ? ' active' : ''}" data-action="set-goal" data-goal="${g}">${g} / день</button>`).join('')}
              </div>
            </div>
            <div class="setting-row">
              <div><h3>Авто-озвучка карточек</h3><p>Произносить слово сразу при открытии карточки.</p></div>
              <button type="button" class="button ${progress.autoSpeak ? 'primary' : 'secondary'} small" data-action="toggle-auto-speak">
                ${icon('volume')}${progress.autoSpeak ? 'Включено' : 'Выключено'}
              </button>
            </div>
            <div class="setting-row col">
              <div><h3>Скорость озвучки</h3><p>Темп английской речи в карточках и аудировании.</p></div>
              <div class="choice-pills">
                ${rates.map(r => `<button type="button" class="level-pill${Math.abs(r.val - curRate) < .02 ? ' active' : ''}" data-action="set-rate" data-rate="${r.val}">${r.label}</button>`).join('')}
              </div>
            </div>
          </div>
        </section>

        <section class="panel settings-card settings-cosmo-card">
          <img class="settings-cosmo-big" src="astronaut.jpg" alt="Космонавт Космо">
          <h2>Гайд от космонавта Космо</h2>
          <p>Космо пролетит по всем вкладкам сайта, подсветит нужные кнопки и расскажет, где что находится.</p>
          <button type="button" class="button primary" data-action="open-guide">${icon('orbit')}Посмотреть гайд Космо</button>
          <div class="settings-cosmo-divider"></div>
          ${progress.accountEmail
            ? `<p>${esc(progress.accountEmail)} · ${progress.emailVerified ? '✓ подтверждена' : 'не подтверждена'}</p>
               ${progress.emailVerified ? '' : '<button type="button" class="button primary small" data-action="verify-email">Подтвердить почту</button>'}
               <button class="button secondary small" data-action="logout">Выйти из аккаунта</button>`
            : '<button class="button primary small" data-action="link-email">Привязать почту к профилю</button>'}
          <button type="button" class="button secondary small" data-action="rename-nick">${icon('user')}${progress.rankingName ? `Сменить ник · ${esc(progress.rankingName)}` : 'Выбрать ник'}</button>
          <a class="button secondary small" href="#privacy">Политика конфиденциальности</a>
          <button type="button" class="button danger small" data-action="reset-progress">Сбросить локальный прогресс</button>
        </section>
      </div>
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
    : ['practice', 'quiz', 'exam'].includes(page) ? 'practice'
    : page === 'grammar' ? 'grammar'
    : page === 'ranking' ? 'ranking'
    : page === 'settings' ? 'settings'
    : ['progress', 'avatars'].includes(page) ? 'progress' : 'overview';
  for (const link of nav) {
    if (link.dataset.nav === selectedTab) link.setAttribute('aria-current', 'page');
    else link.removeAttribute('aria-current');
  }
  if (page === 'privacy') {
    showPrivacy();
    if (focus) { window.scrollTo(0, 0); content.focus({ preventScroll: true }); }
    return;
  }
  if (!progress.rankingName) {
    pendingRouteAfterNick = `#${next}`;
    showAccount();
    if (focus) {
      window.scrollTo(0, 0);
      content.focus({ preventScroll: true });
    }
    return;
  }
  const topic = topicById.get(key);
  const word = wordById.get(key);
  if (page === 'dictionary') dictionary(key);
  else if (page === 'practice') practice();
  else if (page === 'grammar') grammar();
  else if (page === 'ranking') showRanking();
  else if (page === 'settings') showSettings();
  else if (page === 'progress') showProgress();
  else if (page === 'avatars') showAvatars();
  else if (page === 'exam') showLevelExamIntro(levelMap.has(key) ? key : (levelMap.has(progress.level) ? progress.level : 'A1'));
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
    case 'locked-level':
      showLockedLevelModal(button.dataset.level);
      break;
    case 'open-guide':
      showAstronautGuide(0);
      break;
    case 'set-level':
      if (!isLevelUnlocked(button.dataset.level)) break;
      progress.level = button.dataset.level;
      filters.topicSearch = '';
      persist();
      overview();
      break;
    case 'set-practice-level':
      if (!isLevelUnlocked(button.dataset.level)) break;
      progress.level = button.dataset.level;
      filters.practiceTopic = '';
      persist();
      practice();
      break;
    case 'jump-level':
      if (!isLevelUnlocked(button.dataset.level)) break;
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
        const keepRankId = progress.rankingId;
        const keepRankToken = progress.rankingToken;
        const keepRankName = progress.rankingName;
        const keepRenames = progress.nicknameChanges || 0;
        progress = { words: {}, days: {}, favorites: [], passedExams: [], completedTopics: [], xp: 0, correct: 0, answers: 0, dialogueReplies: 0, level: 'A1', maxUnlockedLevel: 'A1', autoSpeak: keepAuto, theme: keepTheme, dailyGoal: keepGoal, speechRate: keepRate, collection: progress.accountEmail ? progress.collection : { earned: 0, spent: 0, owned: 0, selected: 0, renames: keepRenames, revision: 0 }, accountEmail: progress.accountEmail, emailVerified: progress.emailVerified, expires: progress.expires, rankingId: keepRankId, rankingToken: keepRankToken, rankingName: keepRankName, nicknameChanges: keepRenames, guideDone: true, progressRevision: progress.progressRevision || 0, progressDirty: false };
        persist(false);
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
    case 'refresh-ranking':
      loadRankingData();
      break;
    case 'rename-nick':
      showNicknameSetup(true);
      break;
    case 'ranking-level':
      filters.rankingLevel = button.dataset.level;
      renderRankingContent();
      break;
    case 'clear-ranking-filter':
      filters.rankingSearch = '';
      filters.rankingLevel = '';
      {
        const inp = content.querySelector('#ranking-search');
        if (inp) inp.value = '';
      }
      renderRankingContent();
      break;
    case 'pick-avatar':
      pickAvatar(Number(button.dataset.id));
      break;
    case 'link-email':
      showAccount('link');
      break;
    case 'verify-email':
      showEmailVerify();
      break;
    case 'logout':
      signOut(button);
      break;
    case 'start-level-exam':
      startLevelExam(button.dataset.level);
      break;
    case 'retake-level-exam':
      showLevelExamIntro(button.dataset.level);
      window.scrollTo(0, 0);
      break;
    case 'advance-level':
      advanceFromLevel(button.dataset.level);
      break;
    case 'repeat-exam-mistakes':
      startQuiz('review', null, session.mistakes);
      content.focus({ preventScroll: true });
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
  } else if (event.target.id === 'ranking-search') {
    filters.rankingSearch = event.target.value;
    renderRankingContent();
  } else if (event.target.id === 'nick-input') {
    const val = cleanNickname(event.target.value);
    const nameEl = content.querySelector('#nick-preview-name');
    const avaEl = content.querySelector('#nick-preview-avatar');
    const stEl = content.querySelector('#nick-status');
    const offBtn = content.querySelector('#nick-offline');
    if (nameEl) nameEl.textContent = val || 'Твой ник';
    if (avaEl) avaEl.textContent = nickInitials(val || 'WS');
    if (offBtn) offBtn.hidden = true;
    if (stEl) {
      stEl.className = 'nick-status';
      if (!val) stEl.textContent = 'От 2 до 24 символов: буквы, цифры, пробел, дефис или _.';
      else if (!isValidNickname(val)) { stEl.classList.add('warn'); stEl.textContent = 'Нужно от 2 до 24 символов (буквы, цифры, пробел, дефис или _), начинаться с буквы или цифры.'; }
      else { stEl.classList.add('ok'); stEl.textContent = 'Формат подходит — нажми кнопку, чтобы проверить уникальность и закрепить ник.'; }
    }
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

content.addEventListener('submit', async event => {
  if (event.target.id === 'nick-form') {
    event.preventDefault();
    const form = event.target;
    const isRename = form.dataset.rename === '1';
    const input = form.querySelector('#nick-input');
    const submitBtn = form.querySelector('#nick-submit');
    const statusEl = form.querySelector('#nick-status');
    const offlineBtn = form.querySelector('#nick-offline');
    const alias = cleanNickname(input?.value);
    if (!isValidNickname(alias)) {
      if (statusEl) { statusEl.className = 'nick-status warn'; statusEl.textContent = 'В нике нужно от 2 до 24 букв, цифр, пробелов, дефисов или _.'; }
      input?.focus();
      return;
    }
    if (submitBtn) submitBtn.disabled = true;
    if (input) input.disabled = true;
    if (offlineBtn) offlineBtn.hidden = true;
    if (statusEl) { statusEl.className = 'nick-status'; statusEl.textContent = `Проверяем, свободен ли ник «${alias}», и регистрируем в рейтинге…`; }
    try {
      const sameAsOwn = Boolean(progress.rankingName && progress.rankingName === alias);
      if (isRename && sameAsOwn) {
        announce('Ник не изменился.');
        activeRoute = '';
        window.location.hash = '#ranking';
        return;
      }
      const sameCaseInsensitive = Boolean(progress.rankingName && progress.rankingName.toLocaleLowerCase() === alias.toLocaleLowerCase());
      const cost = isRename ? nextRenameCost() : 0;
      if (isRename && freeCups() < cost) {
        if (statusEl) { statusEl.className = 'nick-status warn'; statusEl.textContent = `Недостаточно XP для смены ника (нужно ${cost} XP).`; }
        if (input) input.disabled = false;
        return;
      }
      await publishRankingScore(alias, !sameCaseInsensitive || isRename);
      progress.rankingName = alias;
      rankingCache = null;
      persist();
      announce(isRename
        ? (cost > 0 ? `Ник обновлён: «${alias}»! Списано ${cost} XP.` : `Ник обновлён бесплатно: «${alias}» закреплён за тобой!`)
        : `Добро пожаловать, ${alias}! Ты добавлен в общий рейтинг.`);
      const dest = isRename ? '#ranking' : (pendingRouteAfterNick || '#overview');
      pendingRouteAfterNick = '';
      activeRoute = '';
      if (window.location.hash !== dest) window.location.hash = dest;
      else renderRoute({ focus: true });
      if (!isRename && !progress.guideDone) window.setTimeout(() => showAstronautGuide(0), 250);
    } catch (err) {
      if (err?.code === 'name_taken') {
        if (statusEl) { statusEl.className = 'nick-status error'; statusEl.textContent = `Ник «${alias}» уже занят другим игроком! Придумай другой уникальный ник.`; }
        if (submitBtn) submitBtn.disabled = false;
        if (input) { input.disabled = false; input.focus(); input.select(); }
      } else {
        if (!isRename) {
          progress.rankingName = alias;
          rankingCache = null;
          persist();
          announce(`Ник «${alias}» сохранён локально — в общий рейтинг он добавится автоматически при подключении.`);
          const dest = pendingRouteAfterNick || '#overview';
          pendingRouteAfterNick = '';
          activeRoute = '';
          if (window.location.hash !== dest) window.location.hash = dest;
          else renderRoute({ focus: true });
          if (!progress.guideDone) window.setTimeout(() => showAstronautGuide(0), 250);
          return;
        }
        if (statusEl) {
          statusEl.className = 'nick-status warn';
          statusEl.textContent = err?.code === 'insufficient'
            ? 'Недостаточно кубков для смены ника.'
            : err?.code === 'session_expired'
            ? 'Срок сессии истёк — перезагрузи страницу и войди заново.'
            : 'Сервер рейтинга сейчас недоступен — не удалось проверить уникальность ника.';
        }
        if (submitBtn) submitBtn.disabled = false;
        if (input) input.disabled = false;
      }
    }
    return;
  }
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
  if (event.key === 'Escape') {
    const dl = document.getElementById('download-guide-overlay');
    if (dl) { dl.remove(); return; }
    const locked = document.getElementById('locked-level-overlay');
    if (locked && !locked.hidden) { locked.remove(); return; }
    const guide = document.getElementById('astronaut-guide-overlay');
    if (guide) { closeAstronautGuide(true); return; }
  }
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
  const fresh = loadProgress();
  if (fresh.rankingToken !== progress.rankingToken) {
    window.location.reload();
    return;
  }
  progress = fresh;
  applyTheme(progress.theme);
  updateHeader();
  if (!session) {
    activeRoute = '';
    renderRoute({ focus: false });
  }
});

let manualUpdateBusy = false;
let availableSiteVersion = '';

function isNewerVersion(candidate, current) {
  if (!candidate || !current) return false;
  const a = String(candidate).split('.').map(n => parseInt(n, 10) || 0);
  const b = String(current).split('.').map(n => parseInt(n, 10) || 0);
  const len = Math.max(a.length, b.length);
  for (let i = 0; i < len; i++) {
    const x = a[i] || 0;
    const y = b[i] || 0;
    if (x > y) return true;
    if (x < y) return false;
  }
  return false;
}

function ensureUpdateOverlay() {
  let overlay = document.getElementById('site-update-overlay');
  if (overlay) return overlay;
  overlay = document.createElement('div');
  overlay.className = 'update-overlay';
  overlay.id = 'site-update-overlay';
  overlay.setAttribute('role', 'dialog');
  overlay.setAttribute('aria-modal', 'true');
  overlay.setAttribute('aria-labelledby', 'update-overlay-title');
  overlay.hidden = true;
  overlay.innerHTML = `<div class="update-modal panel">
    <div class="update-modal-icon">${iconDrawing('orbit')}</div>
    <span class="pill-badge" id="update-overlay-badge">Новая версия</span>
    <h2 id="update-overlay-title">Вышло обновление сайта</h2>
    <p>Нажми кнопку ниже, чтобы загрузить актуальную версию Wordspace.</p>
    <button type="button" class="button primary update-modal-btn" id="site-update-modal-btn">${iconDrawing('repeat')}<span>Обновить сайт</span></button>
  </div>`;
  document.body.appendChild(overlay);
  overlay.querySelector('#site-update-modal-btn')?.addEventListener('click', performManualSiteUpdate);
  return overlay;
}

function showSiteUpdateButton(newVersion) {
  availableSiteVersion = newVersion || '';
  const btn = document.getElementById('site-update-btn');
  if (btn) {
    btn.hidden = false;
    btn.classList.add('has-update');
    const label = btn.querySelector('span:last-child');
    if (label) label.textContent = newVersion ? `Обновить · ${newVersion}` : 'Обновить';
  }
  const overlay = ensureUpdateOverlay();
  if (overlay) {
    overlay.hidden = false;
    const badge = document.getElementById('update-overlay-badge');
    const title = document.getElementById('update-overlay-title');
    if (badge) badge.textContent = newVersion ? `Версия ${newVersion}` : 'Новая версия';
    if (title) title.textContent = newVersion ? `Вышло обновление ${newVersion}` : 'Вышло обновление сайта';
  }
}

async function checkSiteVersion() {
  try {
    const res = await fetch(`${rankingApiBase}/api/version?t=${Date.now()}`, { cache: 'no-store' });
    if (!res.ok) return null;
    const data = await res.json();
    if (data && data.version && isNewerVersion(data.version, SITE_VERSION)) {
      showSiteUpdateButton(data.version);
      return data.version;
    }
  } catch { /* ignore */ }
  return null;
}

async function reportSiteVisit() {
  try {
    const utm = new URLSearchParams(window.location.search).get('utm_source') || '';
    const screenRes = window.screen ? `${window.screen.width}x${window.screen.height}` : '';
    await fetch(`${rankingApiBase}/api/visit`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      keepalive: true,
      body: JSON.stringify({
        referrer: document.referrer || '',
        pageUrl: window.location.href,
        screen: screenRes,
        utmSource: utm,
        playerId: progress.rankingId || '',
        playerName: progress.rankingName || '',
      }),
    });
  } catch { /* ignore */ }
}

async function performManualSiteUpdate() {
  if (manualUpdateBusy) return;
  manualUpdateBusy = true;
  const btn = document.getElementById('site-update-btn');
  const modalBtn = document.getElementById('site-update-modal-btn');
  if (btn) btn.classList.add('is-updating');
  if (modalBtn) {
    modalBtn.classList.add('is-updating');
    modalBtn.disabled = true;
    const span = modalBtn.querySelector('span:last-child');
    if (span) span.textContent = 'Обновляем сайт…';
  }
  try {
    if (progress.rankingName) {
      try { await publishRankingScore(progress.rankingName, false); } catch { /* ignore */ }
    }
    const latest = await checkSiteVersion();
    if ('caches' in window) {
      try {
        const keys = await caches.keys();
        await Promise.all(keys.map(k => caches.delete(k)));
      } catch { /* ignore */ }
    }
    const targetVersion = latest || availableSiteVersion;
    if (targetVersion && isNewerVersion(targetVersion, SITE_VERSION)) {
      announce(`Обновляем сайт до версии ${targetVersion}…`);
      window.setTimeout(() => {
        const u = new URL(window.location.href);
        u.searchParams.set('v', targetVersion + '-' + Date.now());
        window.location.replace(u.toString());
      }, 350);
      return;
    }
    if (activeRoute === 'ranking') await loadRankingData();
    announce(`Сайт обновлён · актуальная версия ${SITE_VERSION}`);
  } catch {
    announce('Не удалось проверить обновление сайта — проверь подключение к серверу.');
  } finally {
    manualUpdateBusy = false;
    if (btn) btn.classList.remove('is-updating');
    if (modalBtn) {
      modalBtn.classList.remove('is-updating');
      modalBtn.disabled = false;
      const span = modalBtn.querySelector('span:last-child');
      if (span) span.textContent = 'Обновить сайт';
    }
  }
}

function showWindowsDownloadGuide() {
  document.getElementById('download-guide-overlay')?.remove();
  const overlay = document.createElement('div');
  overlay.id = 'download-guide-overlay';
  overlay.className = 'locked-overlay';
  overlay.innerHTML = `
    <div class="panel locked-modal download-modal theme-mint" role="dialog" aria-modal="true" aria-labelledby="download-guide-title">
      <div class="locked-emblem">${icon('play')}</div>
      <div class="locked-pill">Windows · Wordspace.exe (~30 МБ)</div>
      <h2 id="download-guide-title">Установка Wordspace для Windows</h2>
      <p>Установка не требуется — приложение работает из одного файла <code>Wordspace.exe</code>. Прочитай 3 шага и нажми кнопку загрузки:</p>
      <ol class="download-steps">
        <li class="download-step">
          <span class="download-step-num">1</span>
          <div><strong>Разреши загрузку в браузере</strong><span>Если Chrome или Edge спросит, точно ли сохранить <code>.exe</code>-файл — нажми «Сохранить» («Сохранить в любом случае»).</span></div>
        </li>
        <li class="download-step">
          <span class="download-step-num">2</span>
          <div><strong>Перенеси в удобную папку</strong><span>Положи <code>Wordspace.exe</code> на Рабочий стол или в Документы (не в <code>Program Files</code>), чтобы автообновление работало само.</span></div>
        </li>
        <li class="download-step">
          <span class="download-step-num">3</span>
          <div><strong>Первый запуск</strong><span>На синем окне защиты Windows нажми <b>«Подробнее» → «Выполнить в любом случае»</b>. В дальнейшем окно не появится.</span></div>
        </li>
      </ol>
      <div class="locked-actions">
        <a class="button primary small" href="https://wordspace.185-70-184-64.sslip.io/windows/Wordspace.exe" download>${icon('play')}Скачать Wordspace.exe</a>
        <a class="button secondary small" href="https://github.com/almaprel88-rgb/wordspace/releases/latest" target="_blank" rel="noopener noreferrer">GitHub</a>
        <button type="button" class="button secondary small" data-download-close="1">Закрыть</button>
      </div>
    </div>`;
  const close = () => {
    overlay.classList.add('closing');
    window.setTimeout(() => overlay.remove(), 180);
  };
  overlay.onclick = event => {
    if (event.target === overlay || event.target.closest('[data-download-close]')) close();
  };
  document.body.appendChild(overlay);
  overlay.querySelector('.locked-actions a')?.focus();
}

document.getElementById('download-windows-btn')?.addEventListener('click', showWindowsDownloadGuide);
document.getElementById('site-update-btn')?.addEventListener('click', performManualSiteUpdate);
document.getElementById('site-update-modal-btn')?.addEventListener('click', performManualSiteUpdate);
window.setTimeout(() => {
  checkSiteVersion();
  reportSiteVisit();
  syncCloudProgress();
}, 400);
window.setInterval(checkSiteVersion, 60000);
document.addEventListener('visibilitychange', () => {
  if (document.visibilityState === 'visible') {
    checkSiteVersion();
    syncCloudProgress();
  }
});

for (const element of document.querySelectorAll('[data-icon]')) element.innerHTML = iconDrawing(element.dataset.icon);
if (audioAvailable) window.speechSynthesis.getVoices();
if (progress.accountEmail && progress.expires <= Date.now() / 1000) {
  try {
    archiveAccount();
    localStorage.removeItem(storageKey);
    progress = loadProgress();
  } catch { announce('Недостаточно места для сохранения профиля.'); }
}
applyTheme(progress.theme);
updateHeader();
if (progress.rankingName) scheduleRankingSync(500);
renderRoute({ focus: false });
if (progress.rankingName && !progress.guideDone) window.setTimeout(() => showAstronautGuide(0), 320);
