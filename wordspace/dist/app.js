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
};

const icon = (name, className = '') => `<span class="${className}" data-icon="${name}">${iconDrawing(name)}</span>`;

function iconDrawing(name) {
  return `<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.65" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">${icons[name] || ''}</svg>`;
}

const topics = window.wordspaceTopics.map(topic => ({
  ...topic,
  words: topic.words.map(([en, ru, example, exampleRu]) => ({
    id: en.replaceAll(' ', '-'), en, ru, example, exampleRu, topicId: topic.id,
  })),
}));
const words = topics.flatMap(topic => topic.words);
const wordById = new Map(words.map(word => [word.id, word]));
const topicById = new Map(topics.map(topic => [topic.id, topic]));
const storageKey = 'wordspace.progress.v1';
const dailyGoal = 10;
const intervals = [0, 1, 3, 7, 14, 30];
const exerciseFormats = [
  { id: 'to-ru', title: 'Перевод на русский', description: 'Выбери перевод английского слова.', icon: 'globe', theme: 'mint' },
  { id: 'to-en', title: 'Перевод на английский', description: 'Найди английское слово по переводу.', icon: 'message', theme: 'violet' },
  { id: 'type', title: 'Письменный ответ', description: 'Вспомни и напиши слово по-английски.', icon: 'pencil', theme: 'peach' },
  { id: 'listen', title: 'Аудирование', description: 'Послушай слово и выбери его перевод.', icon: 'headset', theme: 'blue' },
  { id: 'review', title: 'Работа над ошибками', description: 'Вернись к сложным словам и повтори те, для которых пришло время.', icon: 'repeat', theme: 'pink' },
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
let speech;
const filters = { search: '', topic: '', status: 'all' };

function loadProgress() {
  const empty = { words: {}, days: {}, xp: 0, correct: 0, answers: 0 };
  try {
    const saved = JSON.parse(localStorage.getItem(storageKey) || 'null');
    return saved && typeof saved === 'object' ? { ...empty, ...saved } : empty;
  } catch {
    return empty;
  }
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

function wordStatus(word) {
  const record = progress.words[word.id];
  if (!record) return 'new';
  if (record.due <= dayKey()) return 'due';
  return record.level >= 3 ? 'mastered' : 'seen';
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

function recordAnswer(word, correct) {
  const previous = progress.words[word.id];
  const level = correct ? Math.min((previous?.level || 0) + 1, intervals.length - 1) : 0;
  progress.words[word.id] = { level, due: dayKey(intervals[level]), difficult: !correct };
  progress.answers++;
  if (correct) progress.correct++;
  recordActivity(correct ? 5 : 0);
}

function recordActivity(xp) {
  const today = dayKey();
  progress.days[today] = (progress.days[today] || 0) + 1;
  progress.xp += xp;
  persist();
}

function meter(value, max, label) {
  const percent = Math.min(100, Math.round(100 * value / max));
  return `<div class="meter" role="progressbar" aria-label="${label}" aria-valuenow="${Math.min(value, max)}" aria-valuemin="0" aria-valuemax="${max}"><span style="width:${percent}%"></span></div>`;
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
  toastTimer = window.setTimeout(() => { toast.hidden = true; }, 4600);
}

function audioButton(text, label = 'Прослушать') {
  return `<button class="icon-button" type="button" data-action="speak" data-text="${text}" aria-label="${label}" title="${label}">${icon('volume')}</button>`;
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
  speech.rate = .87;
  const voice = voices.find(voice => voice.lang === 'en-US' && voice.localService)
    || voices.find(voice => voice.lang.startsWith('en'));
  if (voice) speech.voice = voice;
  speech.onerror = event => {
    if (!['interrupted', 'canceled'].includes(event.error)) announce('Не удалось воспроизвести слово. Попробуй ещё раз.');
  };
  window.speechSynthesis.speak(speech);
}

function dailyPanel() {
  const count = progress.days[dayKey()] || 0;
  return `<section class="panel goal theme-mint">
    <div class="goal-top">${icon('target', 'tile-icon')}<div><h2>Цель на сегодня</h2><p>${count < dailyGoal ? '10 заданий в день' : 'Цель выполнена!'}</p></div></div>
    ${meter(count, dailyGoal, 'Дневная цель')}
    <div class="goal-detail"><span>${count} / ${dailyGoal} заданий</span><strong>${Math.min(count * 10, 100)}%</strong></div>
  </section>`;
}

function topicTile(topic) {
  const seen = topic.words.filter(word => progress.words[word.id]).length;
  return `<a class="topic theme-${topic.theme}" href="#lesson/${topic.id}">
    <div class="topic-top">${icon(topic.icon, 'tile-icon')}<span class="level">${topic.level}</span></div>
    <h3>${topic.title}</h3><p>${topic.description}</p>
    <div class="topic-foot">${meter(seen, topic.words.length, 'Просмотренные слова')}<span>${seen} / ${topic.words.length} слов</span></div>
  </a>`;
}

function overview() {
  const firstIncomplete = topics.find(topic => topic.words.some(word => !progress.words[word.id]));
  const today = new Date();
  const dayIndex = Math.floor(Date.UTC(today.getFullYear(), today.getMonth(), today.getDate()) / 86400000);
  const word = words[dayIndex % words.length];
  const due = words.filter(word => wordStatus(word) === 'due').length;
  const startLabel = Object.keys(progress.words).length ? 'Продолжить урок' : 'Начать урок';
  const lead = firstIncomplete
    ? `<a class="button primary" href="#lesson/${firstIncomplete.id}">${icon('play')}${startLabel}</a>`
    : `<a class="button primary" href="#practice">${icon('bolt')}Тренировать слова</a>`;
  content.innerHTML = `
    <section class="hero" aria-labelledby="hero-title">
      <div class="hero-art" aria-hidden="true"></div>
      <div class="hero-content">
        <div class="hero-label eyebrow">${icon('sparkle')} Английский · A1–A2</div>
        <h1 id="hero-title">Твой английский<br>выходит <span>на орбиту.</span></h1>
        <p>Учи слова по карточкам и проверяй себя, пока не запомнишь.</p>
        <div class="actions">${lead}<a class="button secondary" href="#dictionary">${icon('book')}Открыть словарь</a></div>
      </div>
    </section>
    <div class="dashboard">
      <section aria-labelledby="topics-title">
        <div class="section-title"><div><h2 id="topics-title">Твой маршрут</h2><p>Выбери тему и начни учить слова.</p></div>
        <a class="text-link" href="#dictionary">${icon('book')}Все слова · ${words.length}</a></div>
        <div class="topics">${topics.map(topicTile).join('')}</div>
      </section>
      <aside class="sidebar" aria-label="На сегодня">
        ${dailyPanel()}
        <section class="panel daily-word">
          <div class="eyebrow daily-label">${icon('sparkle')}Слово дня</div>
          <div class="daily-head"><h2 lang="en">${word.en}</h2>${audioButton(word.en, 'Прослушать слово дня')}</div>
          <p>${word.ru}</p><a class="text-link" href="#card/${word.id}">Открыть карточку</a>
        </section>
        <a class="panel review-shortcut" href="#dictionary/due">${icon('repeat')}Пора повторить<strong>${due}</strong></a>
      </aside>
    </div>`;
}

function pageHead(title, description) {
  return `<div class="page-head"><h1>${title}</h1><p>${description}</p></div>`;
}

function selectOption(value, label, selected) {
  return `<option value="${value}"${value === selected ? ' selected' : ''}>${label}</option>`;
}

function dictionary(status) {
  if (status === 'due') Object.assign(filters, { status: 'due', search: '', topic: '' });
  content.innerHTML = `
    ${pageHead('Словарь', 'Найди слово, послушай произношение или открой карточку с примером.')}
    <div class="filters">
      <label>Поиск<input id="word-search" type="search" placeholder="Например, ticket или билет" autocomplete="off"></label>
      <label class="select-label">Тема<select id="topic-filter">
        ${selectOption('', 'Все темы', filters.topic)}
        ${topics.map(topic => selectOption(topic.id, topic.title, filters.topic)).join('')}
      </select>${icon('chevron')}</label>
      <label class="select-label">Статус<select id="status-filter">
        ${selectOption('all', 'Все слова', filters.status)}
        ${selectOption('new', 'Новые', filters.status)}
        ${selectOption('seen', 'Знакомые', filters.status)}
        ${selectOption('due', 'Пора повторить', filters.status)}
        ${selectOption('mastered', 'Закреплённые', filters.status)}
      </select>${icon('chevron')}</label>
    </div>
    <p class="count" id="word-count" role="status"></p><div id="word-results"></div>`;
  content.querySelector('#word-search').value = filters.search;
  renderDictionaryResults();
}

function normalize(text) {
  return text.toLowerCase().trim().replace(/ё/g, 'е').replace(/[’‘]/g, "'").replace(/\s+/g, ' ').replace(/[.!?]+$/, '').trim();
}

function renderDictionaryResults() {
  const query = normalize(filters.search);
  const matches = words.filter(word =>
    (!filters.topic || word.topicId === filters.topic) &&
    (filters.status === 'all' || wordStatus(word) === filters.status) &&
    (!query || normalize(word.en).includes(query) || normalize(word.ru).includes(query)));

  content.querySelector('#word-count').textContent = `Найдено: ${matches.length} из ${words.length}`;
  const results = content.querySelector('#word-results');
  if (!matches.length) {
    const message = filters.status === 'due' && !query && !filters.topic
      ? 'Слова появятся здесь после ошибки в тренировке или когда подойдёт срок повторения.'
      : 'Попробуй изменить запрос или фильтры.';
    results.innerHTML = `<div class="panel empty"><h2>Список пока пуст</h2><p>${message}</p><button class="button secondary" type="button" data-action="clear-filters">Показать все слова</button></div>`;
    return;
  }
  results.innerHTML = `<ul class="panel word-list">${matches.map(word => `
    <li><strong lang="en">${word.en}</strong><span class="translation">${word.ru}</span><span class="word-note">${topicById.get(word.topicId).title}</span>
    <div class="word-row-actions">${audioButton(word.en, `Прослушать: ${word.en}`)}<a class="button secondary" href="#card/${word.id}" aria-label="Открыть карточку: ${word.en}">Карточка</a></div></li>`).join('')}</ul>`;
}

function practice() {
  const count = words.filter(word => progress.words[word.id]).length;
  const due = words.filter(word => wordStatus(word) === 'due').length;
  content.innerHTML = `
    ${pageHead('Тренировка', 'Проверь, какие слова ты помнишь. Задания составляются из карточек, которые ты уже прошёл.')}
    <section class="panel practice-feature theme-violet">
      <div>${icon('bolt', 'tile-icon')}<div><h2>Смешанная контрольная</h2><p>До 10 заданий разных форматов.</p></div></div>
      <a class="button primary" href="${count ? '#quiz/mixed' : '#lesson/basics'}">${icon('play')}${count ? 'Начать контрольную' : 'Выучить первые слова'}</a>
    </section>
    <div class="practice-grid">${exerciseFormats.map(format => {
      const available = format.id === 'review' ? due : count;
      const audioBlocked = format.id === 'listen' && !audioAvailable;
      const hint = audioBlocked ? 'Озвучка недоступна в этом браузере.' : 'Сначала пройди несколько карточек.';
      return `<section class="panel practice-card theme-${format.theme}">
        ${icon(format.icon, 'tile-icon')}<div><h2>${format.title}</h2><p>${format.description}</p></div>
        ${available && !audioBlocked
          ? `<a class="button secondary" href="#quiz/${format.id}">Начать${format.id === 'review' ? ` · ${due}` : ''}</a>`
          : `<div class="practice-hint">${format.id === 'review' ? 'Пока нет слов на повторение.' : hint}</div>`}
      </section>`;
    }).join('')}</div>`;
}

function sessionFrame(back, backLabel, title, index, length, inner) {
  return `<div class="session">
    <a class="text-link" href="${back}">${backLabel}</a>
    <div class="session-head"><h1>${title}</h1><strong>${Math.min(index + 1, length)} / ${length}</strong></div>
    ${meter(index, length, 'Прогресс занятия')}
    ${inner}
  </div>`;
}

function startLesson(topic, singleWord) {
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
        <p>Карточки пройдены: ${queue.length}. Закрепи слова в контрольной.</p>
        <div class="session-actions"><a class="button primary" href="#quiz/mixed/${topic.id}">Проверить себя</a>
        <a class="button secondary" href="${back}">${backLabel}</a></div>
      </section>`);
    return;
  }
  const word = queue[index];
  content.innerHTML = sessionFrame(back, backLabel, singleWord ? 'Карточка слова' : topic.title, index, queue.length, `
    <section class="panel flashcard">
      <div class="flash-top"><div><div class="eyebrow">Карточка · ${topic.level}</div><h2 class="flash-word" lang="en">${word.en}</h2></div>
      ${audioButton(word.en)}</div>
      ${revealed ? `<p class="flash-translation">${word.ru}</p>
        <div class="example"><p lang="en">${word.example}</p><p>${word.exampleRu}</p></div>
        <div class="session-actions"><button class="button secondary" type="button" data-action="hard">${icon('repeat')}Повторить позже</button>
        <button class="button primary" type="button" data-action="known">${icon('check')}Запомнил</button></div>`
        : `<div class="example"><p lang="en">${word.example}</p></div>
        <button class="button primary" type="button" data-action="reveal">Показать перевод</button>`}
    </section>`);
}

function shuffle(items) {
  const result = [...items];
  for (let index = result.length - 1; index > 0; index--) {
    const other = Math.floor(Math.random() * (index + 1));
    [result[index], result[other]] = [result[other], result[index]];
  }
  return result;
}

function makeQuestions(queue, mode) {
  const formats = shuffle(exerciseFormats.slice(0, audioAvailable ? 4 : 3).map(format => format.id));
  return queue.map((word, index) => {
    const format = ['mixed', 'review'].includes(mode) ? formats[index % formats.length] : mode;
    const distractors = shuffle(words.filter(other => other !== word && other.topicId === word.topicId)).slice(0, 3);
    return { word, format, options: shuffle([word, ...distractors]) };
  });
}

function startQuiz(mode, topic, repeatWords) {
  const available = topic ? topic.words : words;
  const eligible = repeatWords || available.filter(word =>
    mode === 'review' ? wordStatus(word) === 'due' : progress.words[word.id]);
  const shuffled = shuffle(eligible);
  if (mode === 'review') {
    shuffled.sort((left, right) => Number(progress.words[right.id]?.difficult) - Number(progress.words[left.id]?.difficult));
  }
  const queue = shuffled.slice(0, 10);
  if (!queue.length || (mode === 'listen' && !audioAvailable)) {
    const title = mode === 'listen' && !audioAvailable ? 'Озвучка недоступна' : 'Нет слов для тренировки';
    const message = mode === 'review' ? 'Здесь появятся сложные слова и слова, которые пора повторить.' : 'Открой урок или выбери другой формат проверки.';
    content.innerHTML = `<div class="session panel empty"><h1>${title}</h1><p>${message}</p><a class="button primary" href="#practice">К тренировкам</a></div>`;
    return;
  }
  session = { kind: 'quiz', mode, topic, questions: makeQuestions(queue, mode), index: 0, score: 0, mistakes: [], answer: null };
  renderQuiz();
}

function renderQuiz() {
  const { mode, topic, questions, index, score, mistakes, answer } = session;
  const title = mode === 'mixed' ? 'Смешанная контрольная' : exerciseFormats.find(format => format.id === mode).title;
  const back = topic ? `#lesson/${topic.id}` : '#practice';
  const backLabel = topic ? 'К уроку' : 'К тренировкам';
  if (index >= questions.length) {
    const earned = score * 5;
    const finishedReview = mode === 'review' && !words.some(word => wordStatus(word) === 'due');
    let next = '<button class="button primary" type="button" data-action="new-quiz">Ещё тренировка</button>';
    if (mistakes.length) next = '<button class="button primary" type="button" data-action="repeat-mistakes">Повторить ошибки</button>';
    else if (finishedReview) next = '<a class="button primary" href="#quiz/mixed">Смешанная контрольная</a>';
    content.innerHTML = sessionFrame(back, backLabel, title, index, questions.length, `
      <section class="panel results theme-mint">${icon('trophy', 'tile-icon')}
        <h2>Контрольная завершена</h2><p>Правильных ответов: ${score} из ${questions.length} · +${earned} XP</p>
        ${mistakes.length ? `<ul>${mistakes.map(word => `<li><strong lang="en">${word.en}</strong> — ${word.ru}</li>`).join('')}</ul>` : '<p>Ты вспомнил все слова в этой проверке.</p>'}
        <div class="session-actions">
        ${next}
        <a class="button secondary" href="#practice">К тренировкам</a></div>
      </section>`);
    return;
  }

  const { word, format, options } = questions[index];
  const toEnglish = format === 'to-en' || format === 'type';
  const isAudio = format === 'listen';
  const prompt = isAudio ? 'Что ты услышал?' : toEnglish ? word.ru : word.en;
  const instruction = isAudio ? 'Аудирование' : format === 'type' ? 'Напиши по-английски' : toEnglish ? 'Выбери английское слово' : 'Выбери перевод';
  const optionsHtml = options.map((option, position) => {
    const status = !answer ? '' : option === word ? ' correct' : option.id === answer.picked ? ' wrong' : '';
    return `<button class="option${status}" type="button" data-action="choose" data-word="${option.id}"${answer ? ' disabled' : ''}>
      <span class="option-key" aria-hidden="true">${position + 1}</span><span${toEnglish ? ' lang="en"' : ''}>${toEnglish ? option.en : option.ru}</span></button>`;
  }).join('');
  const field = `<form class="answer-field"><label>Твой ответ<input name="answer" lang="en" placeholder="Введи слово" autocomplete="off" autocapitalize="off" spellcheck="false" required></label>
    <button class="button primary" type="submit">Проверить</button></form>`;
  content.innerHTML = sessionFrame(back, backLabel, title, index, questions.length, `
    <section class="panel question">
      <div class="eyebrow">${instruction}</div><h2${!toEnglish && !isAudio ? ' lang="en"' : ''}>${prompt}</h2>
      ${isAudio ? `<div class="audio-prompt"><button class="button secondary" type="button" data-action="play-question">${icon('volume')}Прослушать</button></div>` : ''}
      ${format === 'type' ? (answer ? '<p class="typed-answer"></p>' : field) : `<div class="options">${optionsHtml}</div>`}
      ${answer ? `<div class="feedback${answer.correct ? '' : ' wrong'}" role="status"><strong>${answer.correct ? 'Правильно!' : 'Правильный ответ'}</strong>
        <span lang="en">${word.en}</span> — ${word.ru}</div>
        <div class="session-actions"><button class="button primary" type="button" data-action="next-question">${index + 1 === questions.length ? 'Показать результат' : 'Следующий вопрос'}</button></div>` : ''}
    </section>`);
  if (format === 'type' && answer) content.querySelector('.typed-answer').textContent = `Твой ответ: ${answer.picked}`;
}

function checkAnswer(picked, typed = false) {
  const question = session?.questions?.[session.index];
  if (!question || session.answer) return;
  const { word } = question;
  const normalized = normalize(picked);
  if (!normalized) return;
  const correct = typed
    ? normalized === word.en || (word.en === 'neighbor' && normalized === 'neighbour')
    : picked === word.id;
  session.answer = { picked, correct };
  if (correct) session.score++;
  else session.mistakes.push(word);
  recordAnswer(word, correct);
  renderQuiz();
  focusAction('next-question');
}

function showProgress() {
  const studied = words.filter(word => progress.words[word.id]).length;
  const mastered = words.filter(word => (progress.words[word.id]?.level || 0) >= 3).length;
  const accuracy = progress.answers ? `${Math.round(progress.correct * 100 / progress.answers)}%` : '—';
  const stats = [
    ['cards', 'mint', studied, 'Пройдено слов'],
    ['check', 'violet', mastered, 'Закреплено слов'],
    ['target', 'blue', accuracy, 'Точность ответов'],
    ['bolt', 'yellow', progress.xp, 'Очки опыта'],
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
  content.innerHTML = `
    ${pageHead('Мой прогресс', 'Слово считается закреплённым после трёх правильных ответов подряд.')}
    <div class="stats-grid">${stats.map(([glyph, theme, number, label]) => `<section class="panel stat theme-${theme}">${icon(glyph, 'tile-icon')}<strong>${number}</strong><p>${label}</p></section>`).join('')}</div>
    <div class="progress-layout"><section class="panel week"><h2>Последние 7 дней</h2><div class="week-days">${days}</div></section>${dailyPanel()}</div>`;
}

function renderRoute({ focus = true } = {}) {
  const next = window.location.hash.slice(1) || 'overview';
  if (activeRoute === next) return;
  activeRoute = next;
  if (audioAvailable) window.speechSynthesis.cancel();
  session = null;
  const [page, key, topicKey] = next.split('/');
  const selectedTab = ['dictionary', 'card'].includes(page) ? 'dictionary'
    : ['practice', 'quiz'].includes(page) ? 'practice' : page === 'progress' ? '' : 'overview';
  for (const link of nav) {
    if (link.dataset.nav === selectedTab) link.setAttribute('aria-current', 'page');
    else link.removeAttribute('aria-current');
  }
  const topic = topicById.get(key);
  const word = wordById.get(key);
  if (page === 'dictionary') dictionary(key);
  else if (page === 'practice') practice();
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
    case 'play-question':
      speak(session.questions[session.index].word.en);
      break;
    case 'clear-filters':
      Object.assign(filters, { search: '', topic: '', status: 'all' });
      dictionary();
      content.querySelector('#word-search').focus();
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
      else content.querySelector('.results .primary').focus();
      break;
    case 'choose':
      checkAnswer(button.dataset.word);
      break;
    case 'next-question':
      session.index++;
      session.answer = null;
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
  if (event.target.id !== 'word-search') return;
  filters.search = event.target.value;
  renderDictionaryResults();
});

content.addEventListener('change', event => {
  const keys = { 'topic-filter': 'topic', 'status-filter': 'status' };
  const key = keys[event.target.id];
  if (!key) return;
  filters[key] = event.target.value;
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
  if (session?.kind !== 'quiz' || session.answer || event.repeat || event.altKey || event.ctrlKey || event.metaKey ||
      event.target.matches('input, select, textarea, [contenteditable]') || !/^[1-4]$/.test(event.key)) return;
  const option = content.querySelectorAll('.option')[Number(event.key) - 1];
  if (!option) return;
  event.preventDefault();
  option.click();
});

window.addEventListener('hashchange', () => renderRoute());
document.querySelector('.skip-link').addEventListener('click', event => {
  event.preventDefault();
  content.focus();
});
window.addEventListener('storage', event => {
  if (event.key !== storageKey) return;
  progress = loadProgress();
  updateHeader();
  if (!session) {
    activeRoute = '';
    renderRoute({ focus: false });
  }
});

for (const element of document.querySelectorAll('[data-icon]')) element.innerHTML = iconDrawing(element.dataset.icon);
if (audioAvailable) window.speechSynthesis.getVoices();
updateHeader();
renderRoute({ focus: false });
