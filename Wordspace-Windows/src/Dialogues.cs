using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace Wordspace
{
    internal sealed class Scenario
    {
        public readonly string Level, Title, Situation, Role, Icon, Theme;
        public readonly string[] Questions, QuestionTranslations, Goals;

        private Scenario(string level, string title, string situation, string role, string icon, string theme,
            string[] questions, string[] questionTranslations, string[] goals)
        {
            Level = level;
            Title = title;
            Situation = situation;
            Role = role;
            Icon = icon;
            Theme = theme;
            Questions = questions;
            QuestionTranslations = questionTranslations;
            Goals = goals;
        }

        public static readonly Scenario[] All = {
            new Scenario("A1", "Заказ в кафе", "Закажи напиток, выбери размер и поблагодари бариста.", "a friendly barista", "coffee", "peach",
                new[] { "Hi! What would you like to drink?", "Small or large?", "Here is your drink. Anything else?" },
                new[] { "Привет! Что будешь пить?", "Маленький или большой?", "Вот твой напиток. Что-нибудь ещё?" },
                new[] { "Назови напиток. Можно начать с I’d like…", "Выбери размер напитка.", "Скажи, нужно ли что-то ещё, и поблагодари." }),
            new Scenario("A1", "Знакомство", "Представься и расскажи пару фактов о себе.", "a new classmate", "message", "mint",
                new[] { "Hello! What's your name?", "Where are you from?", "What do you like to do?" },
                new[] { "Привет! Как тебя зовут?", "Откуда ты?", "Чем ты любишь заниматься?" },
                new[] { "Представься одной простой фразой.", "Назови город или страну.", "Расскажи, что тебе нравится делать." }),
            new Scenario("A2", "В магазине", "Найди нужную вещь и спроси о цене.", "a shop assistant", "briefcase", "pink",
                new[] { "Hello! What are you looking for?", "What size do you need?", "Would you like to try it on?" },
                new[] { "Здравствуйте! Что вы ищете?", "Какой размер вам нужен?", "Хотите примерить?" },
                new[] { "Скажи, какую вещь ищешь.", "Уточни размер или цвет.", "Ответь и вежливо спроси о цене." }),
            new Scenario("A2", "Дорога до вокзала", "Уточни маршрут и время в пути.", "a local helping a visitor", "plane", "violet",
                new[] { "You look lost. Where are you going?", "Would you rather walk or take the bus?", "The bus leaves in ten minutes. Do you have a ticket?" },
                new[] { "Похоже, вы заблудились. Куда вы направляетесь?", "Вы бы предпочли пойти пешком или поехать на автобусе?", "Автобус отправляется через десять минут. У вас есть билет?" },
                new[] { "Скажи, что хочешь добраться до вокзала.", "Выбери, как хочешь добраться, или спроси, что быстрее.", "Ответь и уточни время в пути." }),
            new Scenario("B1", "Перенос встречи", "Объясни, почему планы изменились, и согласуй новое время.", "a friendly colleague", "briefcase", "blue",
                new[] { "Can we still meet at two tomorrow?", "What time would work for you instead?", "That's possible. What should we prepare?" },
                new[] { "Мы всё ещё сможем встретиться завтра в два?", "Какое другое время тебе подойдёт?", "Это возможно. Что нам стоит подготовить?" },
                new[] { "Откажись и коротко объясни причину.", "Предложи новое время и спроси, удобно ли оно.", "Предложи, что подготовить до встречи." }),
            new Scenario("B1", "Расскажи о поездке", "Опиши, что произошло, и порекомендуй одно место.", "a friend asking about a recent trip", "plane", "mint",
                new[] { "How was your last trip?", "What was the best part?", "Would you recommend going there?" },
                new[] { "Как прошла твоя последняя поездка?", "Что понравилось больше всего?", "Ты бы порекомендовал туда съездить?" },
                new[] { "Скажи, где был и что делал.", "Опиши понравившийся момент в прошедшем времени.", "Дай рекомендацию и объясни почему." }),
            new Scenario("B2", "Удалённая работа", "Обоснуй позицию, признай недостаток и предложи компромисс.", "a manager discussing hybrid work", "message", "violet",
                new[] { "Should our team be able to work remotely by default?", "How would you address the risk of weaker collaboration?", "What compromise would you propose?" },
                new[] { "Должна ли наша команда иметь возможность работать удалённо по умолчанию?", "Как бы ты решил проблему риска ослабления командной работы?", "Какой компромисс ты бы предложил?" },
                new[] { "Выскажи позицию и назови аргумент.", "Признай риск и предложи способ уменьшить его.", "Предложи конкретный компромисс." }),
            new Scenario("B2", "Обсуждение данных", "Оцени, что показывают данные, и уточни, чего не хватает.", "a researcher reviewing a survey", "target", "blue",
                new[] { "The survey shows higher satisfaction in one group. What can we infer?", "Could there be a problem with the sample?", "What evidence would you collect next?" },
                new[] { "Опрос показывает более высокую удовлетворённость в одной из групп. Какой вывод мы можем сделать?", "Может ли быть проблема с выборкой?", "Какие данные ты бы собрал дальше?" },
                new[] { "Предложи осторожный вывод без причинно-следственного утверждения.", "Назови одно возможное ограничение выборки.", "Предложи следующий шаг и объясни выбор." }),
            new Scenario("C1", "Политика города", "Оцени регулирование и его возможные последствия.", "a city planner debating transport policy", "globe", "pink",
                new[] { "Should the city introduce a charge for driving in the centre?", "Who could bear the greatest cost of this proposal?", "How would you make the policy more equitable?" },
                new[] { "Стоит ли городу ввести плату за въезд в центр на автомобиле?", "На кого может лечь наибольшая нагрузка от этого предложения?", "Как бы ты сделал эту политику более справедливой?" },
                new[] { "Дай аргументированную позицию с оговоркой.", "Найди возможный перекос и объясни механизм.", "Предложи меру и обозначь её ограничение." }),
            new Scenario("C1", "Правка аргумента", "Ответь на замечание редактора и уточни основной тезис.", "an editor reviewing your article", "pencil", "violet",
                new[] { "Your article says the reform caused the change. Can you justify that?", "How would you qualify the claim?", "What counterargument deserves attention?" },
                new[] { "В твоей статье говорится, что реформа вызвала эти изменения. Можешь это обосновать?", "Как бы ты смягчил и уточнил это утверждение?", "Какой контраргумент заслуживает внимания?" },
                new[] { "Объясни, чего доказательства позволяют утверждать.", "Сформулируй осторожную замену исходного тезиса.", "Назови контраргумент и оцени его." }),
            new Scenario("C2", "Тон переговоров", "Возрази дипломатично, уточни условие и оставь пространство для переговоров.", "a senior negotiator", "briefcase", "yellow",
                new[] { "We regard the proposed timeline as settled. Do you have any reservations?", "Are you rejecting the offer or qualifying your acceptance?", "What precise wording could both parties accept?" },
                new[] { "Мы считаем предложенные сроки согласованными. Есть ли у вас какие-либо сомнения?", "Вы отклоняете предложение или принимаете его с оговорками?", "Какую точную формулировку могли бы принять обе стороны?" },
                new[] { "Возрази сдержанно и выдели главное сомнение.", "Точно различи отказ и согласие с условием.", "Предложи формулировку, которую можно включить в договорённость." }),
            new Scenario("C2", "Тон публичного заявления", "Распознай подтекст и перепиши реплику в нужном регистре.", "a communications editor", "sparkle", "pink",
                new[] { "The statement calls the objections 'somewhat predictable'. What does that imply?", "How would you acknowledge those objections without sounding dismissive?", "What nuance would be lost if we simply deleted the phrase?" },
                new[] { "В заявлении возражения названы «несколько предсказуемыми». Какой в этом подтекст?", "Как бы ты признал эти возражения, не звуча пренебрежительно?", "Какой оттенок смысла потеряется, если просто удалить эту фразу?" },
                new[] { "Объясни возможный подтекст, не выдавая интерпретацию за факт.", "Предложи нейтральную и точную замену.", "Оцени смысловой компромисс после удаления фразы." }),
            new Scenario("A1", "Ужин в ресторане", "Попроси столик, закажи еду и вежливо попроси счёт.", "a friendly waiter", "coffee", "peach",
                new[] { "Good evening! Table for how many?", "What would you like to eat?", "Would you like dessert or the bill?" },
                new[] { "Добрый вечер! Столик на сколько человек?", "Что вы хотели бы поесть?", "Хотите десерт или счёт?" },
                new[] { "Скажи, на сколько человек нужен столик.", "Закажи блюдо или напиток.", "Попроси десерт или счёт." }),
            new Scenario("A1", "Комплимент и кофе", "Сделай простой комплимент и позови на кофе.", "a friendly person you met at a café", "heart", "pink",
                new[] { "Hi! Is this seat free?", "Thanks! You have a nice smile. Are you from here?", "I’d love to chat more. Are you free for coffee tomorrow?" },
                new[] { "Привет! Это место свободно?", "Спасибо! У тебя красивая улыбка. Ты отсюда?", "С удовольствием пообщался бы ещё. Ты свободен завтра на кофе?" },
                new[] { "Ответь, что место свободно, и поприветствуй.", "Поблагодари и скажи, откуда ты или что путешествуешь.", "Согласись или предложи время для встречи." }),
            new Scenario("A2", "В ресторане за границей", "Спроси совет официанта, уточни состав и оплати картой.", "a restaurant waiter", "coffee", "peach",
                new[] { "Welcome! Do you have a reservation?", "Would you like to hear today's house special?", "Everything was good? How would you like to pay?" },
                new[] { "Добро пожаловать! У вас есть бронь?", "Хотите узнать о сегодняшнем фирменном блюде?", "Всё понравилось? Как вы хотели бы оплатить?" },
                new[] { "Ответь про бронь и попроси столик.", "Попроси рекомендацию или уточни про острое/аллергию.", "Скажи, что было вкусно, и уточни про оплату картой или счёт." }),
            new Scenario("A2", "Приглашение на свидание", "Познакомься на вечеринке, сделай комплимент и позови погулять.", "someone you like at a friend's party", "heart", "pink",
                new[] { "Hey! Great music tonight, right? How do you know Alex?", "Haha, nice! What do you usually do on weekends?", "Sounds fun! Maybe we should hang out sometime?" },
                new[] { "Привет! Классная сегодня музыка, правда? Откуда ты знаешь Алекса?", "Ха-ха, здорово! Чем ты обычно занимаешься на выходных?", "Звучит весело! Может, как-нибудь проведём время вместе?" },
                new[] { "Ответь про музыку и скажи, как знаешь друга или откуда ты.", "Расскажи про любимые занятия на выходных и сделай комплимент.", "Поддержи идею и предложи сходить на кофе или погулять." }),
            new Scenario("B1", "Заказ в ресторане", "Выбери столик у окна, закажи ужин и попроси разделить счёт.", "a helpful waiter", "coffee", "peach",
                new[] { "Good evening! Would you prefer a table inside or by the window?", "Can I get you started with drinks or a starter?", "Are you ready for the bill, or would you like anything else?" },
                new[] { "Добрый вечер! Вы предпочтёте столик внутри или у окна?", "Принести вам для начала напитки или закуску?", "Вы готовы к счёту или желаете что-нибудь ещё?" },
                new[] { "Выбери место у окна или внутри и вежливо поблагодари.", "Закажи напиток или попроси посоветовать фирменное блюдо.", "Попроси счёт и уточни, можно ли разделить его или оплатить картой." }),
            new Scenario("B1", "Заселение в отель", "Заселись в номер, уточни про завтрак и попроси трансфер.", "a hotel receptionist", "plane", "blue",
                new[] { "Welcome to our hotel! Do you have a booking under your name?", "We have a quiet room on the fourth floor. Would you like breakfast included?", "Is there anything else I can arrange for your stay?" },
                new[] { "Добро пожаловать в наш отель! У вас есть бронь на ваше имя?", "У нас есть тихий номер на четвёртом этаже. Включить завтрак?", "Могу ли я организовать что-нибудь ещё для вашего проживания?" },
                new[] { "Подтверди бронь и скажи, на сколько ночей приехал.", "Ответь про завтрак и уточни время, когда он подаётся.", "Спроси про Wi-Fi, поздний выезд или трансфер в аэропорт." }),
            new Scenario("B1", "Флирт на вечеринке", "Завяжи лёгкий разговор, пошути и обменяйся контактами.", "a charming person at a party", "heart", "pink",
                new[] { "I noticed you laughing at the bartender's trick. Having a good night?", "You have great energy! Are you visiting the city or living here?", "I’m about to grab another drink — want to join me on the terrace?" },
                new[] { "Я заметил, как ты смеялся над трюком бармена. Хорошо проводишь вечер?", "У тебя отличная энергетика! Ты приехал в гости или живёшь здесь?", "Я как раз собираюсь взять ещё по напитку — составишь компанию на террасе?" },
                new[] { "Ответь с юмором и сделай лёгкий комплимент.", "Расскажи, что ты в поездке или живёшь здесь, и спроси в ответ.", "Согласись пойти на террасу или предложи угостить напитком." }),
            new Scenario("B2", "Ошибка в заказе в ресторане", "Вежливо сообщи, что блюдо перепутали, и попроси замену.", "a restaurant manager", "coffee", "peach",
                new[] { "Good evening, is everything alright with your meal?", "I’m so sorry about the mix-up! Would you like us to prepare the right dish right away?", "May I offer you a complimentary dessert or drink for the wait?" },
                new[] { "Добрый вечер, с вашим блюдом всё в порядке?", "Прошу прощения за путаницу! Хотите, чтобы мы сразу приготовили правильное блюдо?", "Позвольте предложить вам десерт или напиток за счёт заведения за ожидание?" },
                new[] { "Вежливо объясни, что принесли не то блюдо или не ту прожарку.", "Попроси заменить блюдо и уточни, сколько придётся ждать.", "Поблагодари за внимание и выбери комплимент от заведения." }),
            new Scenario("B2", "Стыковка в аэропорту", "Реши вопрос с опозданием на стыковочный рейс и багажом.", "an airline desk agent", "plane", "blue",
                new[] { "Hello! How can I help you with your flight today?", "I can put you on the evening flight. Do you have any checked luggage?", "Since the delay is over four hours, would you like a meal voucher or hotel lounge access?" },
                new[] { "Здравствуйте! Чем я могу помочь вам с вашим рейсом сегодня?", "Я могу пересадить вас на вечерний рейс. У вас есть сданный багаж?", "Поскольку задержка превышает четыре часа, хотите ваучер на питание или доступ в бизнес-зал?" },
                new[] { "Объясни, что твой рейс задержали и ты опоздал на стыковку.", "Ответь про багаж и уточни, перегрузят ли его на новый рейс.", "Поблагодари и выбери ваучер или зал ожидания." }),
            new Scenario("B2", "Консультант в магазине", "Подбери модель, сравни качество и уточни про tax-free.", "a store consultant", "briefcase", "mint",
                new[] { "Hi there! Are you looking for something specific today?", "Both models are great — what matters more to you, battery life or portability?", "This one is in stock. Would you like me to prepare a tax-free form or gift wrap?" },
                new[] { "Здравствуйте! Вы ищете сегодня что-то конкретное?", "Обе модели отличные — что для вас важнее: время работы батареи или портативность?", "Эта модель есть в наличии. Оформить вам форму tax-free или подарочную упаковку?" },
                new[] { "Опиши, что ищешь, и попроси сравнить варианты.", "Объясни свой приоритет и спроси про соотношение цены и качества.", "Подтверди покупку и уточни про гарантию или tax-free." }),
            new Scenario("B2", "Знакомство в баре", "Начни разговор, сделай искренний комплимент и позови на свидание.", "a witty stranger at a rooftop bar", "heart", "pink",
                new[] { "That view beats sitting at home, doesn’t it? First time at this rooftop?", "Smooth answer! What’s been the highlight of your week so far?", "I have to head out soon, but I’d genuinely love to continue this conversation." },
                new[] { "Этот вид точно лучше, чем сидеть дома, правда? Впервые на этой крыше?", "Ловкий ответ! Какой момент стал самым ярким на этой неделе?", "Мне скоро нужно идти, но я бы искренне хотел продолжить этот разговор." },
                new[] { "Поддержи разговор и добавь непринуждённое наблюдение или шутку.", "Расскажи про яркий момент и сделай искренний комплимент.", "Предложи обменяться контактами и сходить на свидание." }),
            new Scenario("C1", "Ужин с друзьями за границей", "Обсуди поездку, расскажи смешной случай и предложи планы.", "a close friend catching up over dinner", "coffee", "peach",
                new[] { "It’s been ages! Tell me honestly, did the trip live up to the hype?", "No way! What was the most unexpected detour or mishap along the way?", "Before we pick up the tab, what should we do for the rest of the weekend?" },
                new[] { "Сто лет не виделись! Скажи честно, поездка оправдала ожидания?", "Не может быть! Какое самое неожиданное приключение или накладка случились в пути?", "Пока мы не закрыли счёт, чем займёмся на оставшихся выходных?" },
                new[] { "Поделись ярким впечатлением, сравнив ожидания и реальность.", "Расскажи короткую живую историю про курьёз или находку в пути.", "Предложи спонтанный план на выходные." }),
            new Scenario("C1", "Обаяние и флирт", "Поддержи остроумный banter и красиво пригласи на второе свидание.", "a sharp, playful date at a jazz bar", "heart", "pink",
                new[] { "Careful — if you keep making me laugh like that, I might think you’re trying to charm me.", "Bold claim! What makes you think you’re good company outside a jazz bar?", "Fair enough, you’ve won me over. What did you have in mind for round two?" },
                new[] { "Осторожнее — если продолжишь так меня смешить, я подумаю, что ты пытаешься меня очаровать.", "Смелое заявление! С чего ты взял, что с тобой так же интересно за пределами джаз-бара?", "Ладно, ты меня убедил. Что ты задумал для второго раунда?" },
                new[] { "Ответь в лёгком игривом тоне с остроумной репликой.", "Пошути уверенно и сделай нестандартный комплимент.", "Предложи конкретную и атмосферную идею для второй встречи." }),
            new Scenario("C2", "Как свой в поездке", "Обсуди нетуристические места с местным жителем в Лондоне.", "a charismatic local you met in London", "plane", "mint",
                new[] { "Most visitors never leave the tourist traps. How did you end up in this neighbourhood?", "Impressive taste. What’s a local haunt back home that’s genuinely worth the detour?", "The night’s still young — care to play it by ear and check out a tiny jazz cellar nearby?" },
                new[] { "Большинство туристов так и не выбираются из туристических ловушек. Как тебя занесло в этот район?", "Впечатляющий вкус. Какое любимое местечко у тебя дома действительно стоит того, чтобы свернуть с маршрута?", "Вечер только начинается — как насчёт действовать по настроению и заглянуть в крошечный джаз-подвал неподалёку?" },
                new[] { "Иронично и живо объясни, как оказался вдали от туристических троп.", "Опиши любимое атмосферное место с живыми деталями.", "Поддержи спонтанное предложение в естественном разговорном стиле." }),
            new Scenario("C2", "Остроумный флирт", "Поиграй с тонкой иронией и обаянием на свидании.", "a quick-witted date over cocktails", "heart", "pink",
                new[] { "I can’t tell if that compliment was sincere or brilliantly tongue-in-cheek.", "You’re dangerously good at banter. Is this your usual strategy, or am I special?", "Well played. Impress me — how would you top tonight if we meet again?" },
                new[] { "Не могу понять, этот комплимент был искренним или блестяще ироничным.", "Ты опасно хорош в остроумных пикировках. Это твоя обычная стратегия или я особенный случай?", "Хороший ход. Удиви меня — как ты переплюнешь сегодняшний вечер, если мы встретимся снова?" },
                new[] { "Обыграй иронию с тонким шармом и уверенностью.", "Ответь остроумно, подчеркнув искренний интерес.", "Нарисуй яркую и нестандартную идею для следующей встречи." }),
        };
    }

    public sealed class DialogueEvaluation
    {
        public int Score { get; set; }
        public string Feedback { get; set; }
        public string Reply { get; set; }
        public string ReplyTranslation { get; set; }
    }

    internal sealed class DialogueTurn
    {
        public string Answer;
        public DialogueEvaluation Evaluation;
        public string ReplyTranslation;
        public int Points;
    }

    internal static class DialogueRubric
    {
        private static readonly string[][] Evidence = {
            new[] { @"tea|coffee|water|juice|milk|lemonade|cocoa|chocolate|soda|espresso|latte|cappuccino|cola|smoothie|drink|americano|matcha|mocha|macchiato|flat white|cider", @"small|large|medium|regular|big|little", @"no|yes|thank|please|cookie|sandwich|cake|that's all|nothing|another" },
            new[] { @"my name|i am|i'm|call me|^[a-z][a-z'\-]+[.!]?$", @"from|live|born|russia|england|ukraine|moscow|petersburg|london|france", @"like|love|enjoy|play|read|draw|music|sport|football|danc|sing|swim|game|cook" },
            new[] { @"look|need|want|buy|shirt|shoe|coat|dress|jeans|trouser|sock|jacket|clothes|hat", @"size|large|small|medium|regular|blue|red|black|white|green|\d", @"yes|no|try|please|cost|price|how much|pay|discount" },
            new[] { @"station|train|rail|transport|going|head|find|bus", @"walk|bus|prefer|faster|fastest|foot|far|take", @"ticket|yes|no|minut|long|ride|fare|buy" },
            new[] { @"can't|cannot|won't|sorry|because|busy|free|appointment|meeting|another|work|reschedule|instead|at two", @"\d|morning|noon|afternoon|evening|monday|tuesday|wednesday|thursday|friday|saturday|sunday|tomorrow|available|instead|after|before", @"prepare|bring|discuss|draft|notes|agenda|document|presentation|list|ready|review|send" },
            new[] { @"went|visited|travel|stayed|was|were|walked|drove|flew|spent|saw|trip|city|town", @"liked|loved|enjoy|best|visited|saw|went|view|museum|beach|food|mountain|people|place", @"recommend|would|because|worth|visit|enjoy|yes|no|travel|suggest" },
            new[] { @"remote|hybrid|office|home|flexib|commut|productiv|work|team|agree", @"collaborat|communicat|team|meeting|call|office|overlap|trust|sync|schedule", @"compromis|hybrid|office|home|day|week|trial|flexib|review|option" },
            new[] { @"survey|satisf|group|correlat|suggest|caus|report|higher|differ|infer|data|result", @"sample|small|bias|random|select|represent|participant|group|diverse|population", @"data|survey|sample|interview|measure|experiment|evidence|collect|test|follow|longitudinal" },
            new[] { @"traffic|charge|pollut|city|centre|center|car|driv|transport|congestion|access", @"resident|income|cost|low|worker|commut|disab|suburb|family|afford|rural|driver", @"exempt|discount|public|transport|income|subsid|invest|rebate|support|equity|equitable|access" },
            new[] { @"evidence|correlat|caus|change|reform|control|data|study|result|compared", @"suggest|may|could|associated|appears|evidence|did not|cannot|less|likely|link|qualif", @"counter|alternativ|factor|coincid|trend|bias|sample|argument|caus|explanat" },
            new[] { @"timeline|schedule|deadline|reserv|concern|timing|feasib|deliver|settled|extension", @"accept|reject|conditional|provided|subject|pending|condition|qualif|confirm|contingent", @"agree|provided|subject|shall|unless|condition|approval|deliver|date|schedule|wording|timeline" },
            new[] { @"imply|suggest|predict|dismiss|tone|assum|object|critic|condescend|foresee|expect", @"acknowledge|recognise|recognize|concern|objection|understand|respond|consider|welcome|appreciat|review", @"nuance|tone|meaning|signal|imply|predict|foresee|anticipat|expect|acknowledg|dismiss|context|lost" },
            new[] { @"one|two|three|four|five|table|person|people|\d", @"eat|like|have|want|order|pasta|salad|soup|steak|fish|chicken|pizza|burger|water|coffee|tea|menu|food", @"bill|check|dessert|cake|ice|pay|card|cash|please|no|yes|thank" },
            new[] { @"yes|free|sure|sit|please|hello|hi|welcome|of course", @"thank|from|visit|travel|live|russia|moscow|city|tourist|here|nice|smile|too", @"yes|sure|love|free|tomorrow|coffee|meet|time|pm|am|clock|afternoon|morning|evening|number" },
            new[] { @"yes|no|book|reserv|table|two|one|three|four|please|name", @"yes|sure|special|recommend|spicy|allerg|vegetar|dish|menu|what|please|fish|meat|pasta", @"good|great|delicious|tasty|card|cash|pay|split|bill|check|tip|thank" },
            new[] { @"music|great|nice|friend|alex|work|school|party|met|know|yeah|yes|love", @"weekend|travel|coffee|walk|movie|sport|music|friend|hang|like|love|enjoy|cute|lovely|nice|smile|dress|great", @"yes|sure|love|coffee|walk|date|dinner|drink|weekend|friday|saturday|number|text|meet|fun" },
            new[] { @"window|inside|outside|terrace|prefer|table|please|great|view", @"drink|water|wine|cocktail|beer|juice|starter|soup|salad|recommend|special|signature|please|like|have", @"bill|check|split|card|cash|service|tip|pay|ready|please|thank|else|dessert" },
            new[] { @"yes|book|reserv|name|night|stay|check|room|here", @"yes|no|breakfast|include|time|morning|when|start|serve|great|thank", @"wifi|wi-fi|checkout|late|shuttle|airport|transfer|taxi|towel|gym|pool|help|thank|no|yes" },
            new[] { @"yes|yeah|great|fun|good|night|laugh|bar|party|drink|nice|smile|love|vibe", @"visit|travel|trip|live|here|from|city|vacation|holiday|what about|and you|yourself", @"yes|sure|love|terrace|drink|buy|join|let|go|number|chat|fun" },
            new[] { @"sorry|excuse|wrong|mix|order|cold|overcook|raw|medium|rare|steak|dish|fish|wait|problem", @"yes|please|replace|change|prepare|how long|minute|wait|appreciat|thank", @"thank|kind|dessert|drink|coffee|cocktail|wine|ice|cake|love|appreciat|great" },
            new[] { @"flight|delay|miss|connect|late|rebook|ticket|gate|airline|cancel", @"luggage|bag|suitcase|check|carry|transfer|arrive|next|flight|yes|no", @"voucher|meal|lounge|hotel|thank|prefer|great|appreciat|access|food" },
            new[] { @"look|need|want|buy|compar|model|phone|laptop|headphone|jacket|shoe|bag|recommend|help", @"battery|portab|light|weight|value|money|quality|price|size|fast|prefer|matter|important", @"stock|tax|free|warranty|gift|wrap|buy|take|card|great|please|thank" },
            new[] { @"first|view|rooftop|bar|great|amazing|city|home|here|time|drink|yes|no", @"week|trip|travel|work|highlight|best|met|meet|meeting|smile|energy|charm|compliment|tonight|now", @"number|contact|instagram|text|coffee|dinner|date|meet|again|drink|love|sure|free" },
            new[] { @"trip|travel|hype|worth|expect|better|amazing|city|food|experience|honest|love", @"detour|flight|train|lost|mishap|funny|unexpected|found|bar|local|hotel|missed|story|happen", @"weekend|plan|tab|beach|bar|jazz|walk|explore|museum|concert|brunch|spontaneous|let|should" },
            new[] { @"charm|laugh|guilty|try|flirt|smile|banter|easy|blame|worth|only|just", @"company|fun|story|adventure|cook|music|travel|coffee|vibe|laugh|curious|find out|promise|witty", @"dinner|walk|rooftop|coffee|cook|wine|concert|exhibition|sunset|beach|place|spot|view|weekend|friday|saturday" },
            new[] { @"tourist|trap|local|wander|walk|friend|detour|recommend|curious|crowd|guide|found|stumble", @"haunt|bar|cafe|bakery|jazz|rooftop|street|hidden|place|spot|coffee|food|music|view|worth", @"ear|jazz|cellar|lead|way|\bin\b|count|spontaneous|night|drink|love|sound|deal|after you" },
            new[] { @"sincere|tongue|cheek|both|guess|honest|compliment|mean|true|flirt|charm|irony", @"special|banter|usual|strategy|exception|only|reserve|depends|charm|easy|company|disarm", @"top|tonight|rooftop|sunrise|jazz|dinner|cook|wine|paris|sea|walk|surprise|secret|spot|promise|wait" },
        };

        public static bool IsRelevant(int scene, int step, string normalized)
        {
            if (scene < 0 || scene >= Evidence.Length || step < 0 || step >= Evidence[scene].Length) return true;
            return Regex.IsMatch(normalized, Evidence[scene][step], RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        }

        public static void Apply(Scenario scenario, int step, string answer, DialogueEvaluation evaluation)
        {
            int scene = Array.IndexOf(Scenario.All, scenario);
            int rank = CourseLevel.Find(scenario.Level).Rank;
            string normalized = Quiz.Normalize(answer);
            bool relevant = Regex.IsMatch(normalized, Evidence[scene][step], RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
            int words = Regex.Matches(normalized, @"[a-z]+(?:['\-][a-z]+)*").Count;
            if (!relevant || words == 0)
            {
                evaluation.Score = 0;
                evaluation.Feedback = "Ответь на вопрос собеседника. " + scenario.Goals[step];
                evaluation.Reply = "Let's stay with this topic.";
                return;
            }

            int minimum = new[] { 1, 3, 5, 6, 8, 9 }[rank];
            string grammarCheck = BuiltInDialogueAI.CheckGrammar(normalized);
            bool conspicuousError = grammarCheck != null ||
                Regex.IsMatch(normalized, @"\b(i (is|are|has|lives|likes)|you (am|is)|he (am|are|have)|she (am|are|have)|didn't (went|came|saw|had))\b");
            bool gaveReason = scene == 4 && step == 0 &&
                Regex.IsMatch(normalized, @"\b(because|due to|since)\s+\S+");
            if (words < minimum) evaluation.Score = 1;
            else if (conspicuousError) evaluation.Score = 2;
            else if (gaveReason) evaluation.Score = 3;
            else evaluation.Score = Math.Max(2, Math.Min(3, evaluation.Score));

            string rewrite = evaluation.Feedback.Trim().TrimEnd('.').Trim('"', '\'');
            if (gaveReason && !conspicuousError && words >= minimum)
                evaluation.Feedback = "Ты ясно объяснил причину переноса встречи — отличная фраза!";
            else if (grammarCheck != null && evaluation.Score == 2)
                evaluation.Feedback = grammarCheck;
            else if (rewrite.StartsWith("Say ", StringComparison.OrdinalIgnoreCase) &&
                Quiz.Normalize(rewrite.Substring(4).Trim('"', '\'')) == normalized)
                evaluation.Feedback = "Реплика звучит естественно и понятно.";

            string roleReply = Quiz.Normalize(evaluation.Reply);
            if (roleReply == normalized)
                evaluation.Reply = BuiltInDialogueAI.NaturalReply(scene, step);
        }
    }

    internal static class BuiltInDialogueAI
    {
        private static readonly string[][,] Replies = {
            // 0: A1 Заказ в кафе
            new[,] {
                { "Great choice! I'll start preparing that right away.", "Отличный выбор! Сейчас же начну готовить." },
                { "Got it — that size is very popular here!", "Понял — этот размер у нас очень популярен!" },
                { "You're very welcome! Enjoy your drink and have a lovely day.", "Пожалуйста! Приятного напитка и отличного дня." }
            },
            // 1: A1 Знакомство
            new[,] {
                { "Nice to meet you! I'm really glad we're in the same class.", "Приятно познакомиться! Очень рад, что мы в одном классе." },
                { "Oh, that sounds like a wonderful place! I'd love to visit someday.", "О, звучит как прекрасное место! С удовольствием бы там побывал." },
                { "That sounds super fun! Maybe we can talk more about it after class.", "Звучит здорово! Может, поболтаем об этом ещё после урока." }
            },
            // 2: A2 В магазине
            new[,] {
                { "Sure! We have a great selection right over here.", "Конечно! У нас отличный выбор прямо здесь." },
                { "Let me check — yes, we have that in stock for you!", "Сейчас проверю — да, это есть в наличии!" },
                { "Of course! The fitting rooms are on the left, and I'll check the price tag for you.", "Конечно! Примерочные слева, а я сейчас подскажу точную цену." }
            },
            // 3: A2 Дорога до вокзала
            new[,] {
                { "Ah, the station isn't far from here — you're heading the right way!", "А, вокзал недалеко отсюда — вы идёте в правильном направлении!" },
                { "Good call! The bus is quick, and the walk is pleasant if you have time.", "Хорошее решение! Автобус быстрый, а пешком приятно пройтись, если есть время." },
                { "You can buy a ticket right from the driver — the ride takes about ten minutes.", "Билет можно купить прямо у водителя — поездка займёт около десяти минут." }
            },
            // 4: B1 Перенос встречи
            new[,] {
                { "No problem at all — thanks for letting me know in advance!", "Никаких проблем — спасибо, что предупредил заранее!" },
                { "That time works well for me. I'll update our calendar invite.", "Это время мне отлично подходит. Обновлю приглашение в календаре." },
                { "Sounds like a solid plan. I'll have everything ready before we meet.", "Звучит как отличный план. Я всё подготовлю до нашей встречи." }
            },
            // 5: B1 Расскажи о поездке
            new[,] {
                { "That sounds like such a memorable trip! I'm glad you went.", "Звучит как очень запоминающаяся поездка! Рад, что ты съездил." },
                { "Wow, I can see why that was the highlight for you!", "Ого, понимаю, почему именно это стало лучшим моментом!" },
                { "Thanks for the tip — I'm definitely adding it to my travel list.", "Спасибо за совет — обязательно добавлю это место в свой список путешествий." }
            },
            // 6: B2 Удалённая работа
            new[,] {
                { "That's a fair point — flexibility really does help people focus.", "Справедливый аргумент — гибкость действительно помогает сосредоточиться." },
                { "Good thinking. Clear sync habits can solve most remote friction.", "Хорошая мысль. Чёткие договорённости по созвонам решают большую часть проблем." },
                { "A structured hybrid trial makes a lot of sense — let's propose it to the team.", "Продуманный гибридный тест выглядит очень разумно — давай предложим команде." }
            },
            // 7: B2 Обсуждение данных
            new[,] {
                { "Good discipline — sticking to what the numbers actually show avoids overclaiming.", "Отличный подход — опираясь только на факты, мы избегаем поспешных выводов." },
                { "Exactly right. Checking sample size and selection bias is always crucial.", "Абсолютно верно. Проверка размера выборки и перекосов всегда критична." },
                { "That follow-up study would give us much stronger evidence. Solid plan.", "Такое дополнительное исследование даст гораздо более веские доказательства. Отличный план." }
            },
            // 8: C1 Политика города
            new[,] {
                { "A balanced stance — weighing congestion relief against practical trade-offs is key.", "Взвешенная позиция — важно сопоставлять разгрузку трафика с реальными издержками." },
                { "Precisely. Lower-income commuters feel flat charges disproportionately.", "Именно так. Фиксированные сборы сильнее всего бьют по людям с невысоким доходом." },
                { "Targeted exemptions and reinvesting revenue in transit make the policy far fairer.", "Адресные льготы и инвестиции в общественный транспорт делают меру куда справедливее." }
            },
            // 9: C1 Правка аргумента
            new[,] {
                { "Fair distinction — acknowledging correlation rather than strict causation strengthens the piece.", "Точное разграничение — признание корреляции вместо жёсткой причинности усиливает статью." },
                { "That phrasing reads much more carefully while keeping your main point intact.", "Эта формулировка звучит гораздо аккуратнее, сохраняя при этом главную мысль." },
                { "Addressing that counterargument head-on will make the article far more persuasive.", "Прямой разбор этого контраргумента сделает статью намного убедительнее." }
            },
            // 10: C2 Тон переговоров
            new[,] {
                { "I appreciate your candour — let's examine that reservation closely.", "Ценю вашу откровенность — давайте внимательно разберём это сомнение." },
                { "Understood. A conditional acceptance gives us a constructive basis to work from.", "Понял. Согласие с условием даёт нам конструктивную основу для дальнейшей работы." },
                { "That wording is crisp and protects both sides. I think we can align on it.", "Эта формулировка точна и защищает обе стороны. Думаю, мы сможем её согласовать." }
            },
            // 11: C2 Тон публичного заявления
            new[,] {
                { "Sharp reading — that phrasing does risk sounding patronising to critics.", "Точное наблюдение — такая формулировка действительно рискует прозвучать снисходительно." },
                { "Much better. That acknowledges the concern directly without escalating tension.", "Гораздо лучше. Так мы прямо признаём обеспокоенность, не усиливая напряжение." },
                { "Good point — removing it entirely would soften the signal but also lose context.", "Верное замечание — полное удаление смягчит тон, но при этом потеряется контекст." }
            },
            // 12: A1 Ужин в ресторане
            new[,] {
                { "Right this way, please! Here is a nice table for you.", "Прошу за мной! Вот отличный столик для вас." },
                { "Delicious choice! I'll bring your order to the kitchen right now.", "Вкусный выбор! Сейчас же передам ваш заказ на кухню." },
                { "Of course! I'll bring that right over for you. Thank you for dining with us!", "Конечно! Сейчас всё принесу. Спасибо, что зашли к нам!" }
            },
            // 13: A1 Комплимент и кофе
            new[,] {
                { "Awesome, thanks! It's so nice to find a good spot here.", "Супер, спасибо! Так приятно найти здесь хорошее место." },
                { "Oh, cool! I love meeting people with different stories.", "О, здорово! Обожаю знакомиться с людьми из разных мест." },
                { "Wonderful! Let's meet here tomorrow — I'm already looking forward to it.", "Прекрасно! Давай встретимся здесь завтра — уже жду с нетерпением." }
            },
            // 14: A2 В ресторане за границей
            new[,] {
                { "No worries at all — I have a great table ready for you right here.", "Никаких проблем — у меня как раз есть для вас отличный столик." },
                { "Our chef's special is freshly prepared and not too spicy — I'd really recommend it!", "Наше фирменное блюдо свежеприготовленное и не слишком острое — очень рекомендую!" },
                { "I'm so glad you enjoyed it! Card is completely fine — I'll bring the terminal.", "Очень рад, что вам понравилось! Картой можно без проблем — сейчас принесу терминал." }
            },
            // 15: A2 Приглашение на свидание
            new[,] {
                { "Haha, small world! I'm glad Alex invited both of us tonight.", "Ха-ха, тесен мир! Рад, что Алекс пригласил нас обоих сегодня." },
                { "That sounds lovely — and thank you, that's really sweet of you to say!", "Звучит здорово — и спасибо, это очень мило с твоей стороны!" },
                { "Count me in! Let's grab coffee or take a walk this weekend.", "Я только за! Давай сходим на кофе или погуляем на этих выходных." }
            },
            // 16: B1 Заказ в ресторане
            new[,] {
                { "Excellent choice — the window seats have the best view tonight. Right this way!", "Прекрасный выбор — у окна сегодня лучший вид. Прошу за мной!" },
                { "Coming right up! Our house starter pairs wonderfully with that.", "Сейчас всё принесу! Наша фирменная закуска отлично к этому подойдёт." },
                { "Certainly! Splitting the bill by card is no trouble at all. Thank you!", "Конечно! Разделить счёт и оплатить картой — никаких проблем. Спасибо!" }
            },
            // 17: B1 Заселение в отель
            new[,] {
                { "Perfect, I see your reservation right here. Welcome to the city!", "Отлично, вижу вашу бронь. Добро пожаловать в город!" },
                { "Noted! Breakfast is served from seven to ten on the ground floor.", "Отметил! Завтрак подаётся с семи до десяти на первом этаже." },
                { "Of course — the Wi-Fi code is on your key card, and we can easily arrange that for you.", "Конечно — пароль от Wi-Fi указан на ключ-карте, а остальное мы с радостью организуем." }
            },
            // 18: B1 Флирт на вечеринке
            new[,] {
                { "Haha, you've got great humour — this party just got way more interesting!", "Ха-ха, отличное чувство юмора — вечеринка только что стала намного интереснее!" },
                { "Love that! I actually live nearby, so I know a few great hidden spots.", "Классно! Я живу неподалёку, так что знаю пару отличных уютных мест." },
                { "Deal! Let's head to the terrace — I'd love to keep chatting with you.", "Договорились! Пошли на террасу — с удовольствием продолжу разговор с тобой." }
            },
            // 19: B2 Ошибка в заказе в ресторане
            new[,] {
                { "Thank you for telling me so politely — that's completely on us.", "Спасибо, что так вежливо сообщили — это полностью наша ошибка." },
                { "I'll ask the kitchen to prioritize it right away — it will only take about ten minutes.", "Я попрошу кухню приготовить это вне очереди — займёт около десяти минут." },
                { "My pleasure! I'll bring that out on the house as soon as your dish is ready.", "С удовольствием! Принесу это за счёт заведения, как только ваше блюдо будет готово." }
            },
            // 20: B2 Стыковка в аэропорту
            new[,] {
                { "I'm sorry about the delay — let's get you rebooked smoothly right away.", "Мне жаль из-за задержки — давайте сразу спокойно переоформим ваш билет." },
                { "Got it. I've flagged your luggage tag so it transfers automatically to the new flight.", "Понял. Я отметил вашу багажную бирку, чтобы чемодан автоматически перегрузили на новый рейс." },
                { "All set! Here is your boarding pass and voucher. Have a much smoother onward journey!", "Всё готово! Вот ваш посадочный талон и ваучер. Желаю спокойного дальнейшего полёта!" }
            },
            // 21: B2 Консультант в магазине
            new[,] {
                { "Great, let's compare the top two options side by side so you can pick the best fit.", "Отлично, давайте сравним два лучших варианта рядом, чтобы выбрать идеальный." },
                { "With that priority, this model definitely gives you the best value and reliability.", "С таким приоритетом эта модель точно даст лучшее соотношение цены и надёжности." },
                { "Wonderful choice! I'll prepare the tax-free form and warranty card at the counter.", "Прекрасный выбор! Сейчас оформлю форму tax-free и гарантийный талон на кассе." }
            },
            // 22: B2 Знакомство в баре
            new[,] {
                { "Haha, well played! You definitely know how to make a good first impression.", "Ха-ха, ловко сказано! Ты точно умеешь произвести хорошее первое впечатление." },
                { "That's genuinely charming — I think tonight just became the highlight of my week too.", "Это по-настоящему очаровательно — похоже, сегодняшний вечер стал лучшим и на моей неделе." },
                { "I'd love that! Let's trade contacts and plan a proper evening together soon.", "С удовольствием! Давай обменяемся контактами и скоро запланируем отличный вечер вместе." }
            },
            // 23: C1 Ужин с друзьями за границей
            new[,] {
                { "I love an honest verdict — the contrast between expectations and reality is always the best part.", "Обожаю честные отзывы — разница между ожиданиями и реальностью всегда самая интересная." },
                { "No way, what a brilliant story! Those unexpected detours always make the best memories.", "Не может быть, какая шикарная история! Такие неожиданные повороты запоминаются лучше всего." },
                { "I'm completely sold on that idea — let's make a weekend of it!", "Я полностью за эту идею — давай проведём так выходные!" }
            },
            // 24: C1 Обаяние и флирт
            new[,] {
                { "Oh, you're smooth — I'll admit, it might actually be working.", "О, ловко заходишь — признаюсь, это, кажется, действительно работает." },
                { "Bold and witty — that's a dangerous combination, and I like it.", "Смело и остроумно — опасное сочетание, и мне оно нравится." },
                { "Now that sounds like an unforgettable round two. It's a date!", "Вот это звучит как незабываемый второй раунд. Договорились — свидание!" }
            },
            // 25: C2 Как свой в поездке
            new[,] {
                { "Ha, wandering off the beaten path is the only real way to get to know a city.", "Ха, свернуть с туристических троп — единственный настоящий способ узнать город." },
                { "You've got impeccable taste — that sounds like exactly the kind of place I'd seek out.", "У тебя безупречный вкус — звучит именно как то место, куда я бы сам заглянул." },
                { "Brilliant — after you! Let's see where the evening takes us.", "Блестяще — после тебя! Посмотрим, куда нас приведёт этот вечер." }
            },
            // 26: C2 Остроумный флирт
            new[,] {
                { "Touché — keeping someone guessing is half the charm, isn't it?", "Туше — сохранять лёгкую интригу и есть половина обаяния, правда?" },
                { "Flattering and disarmingly honest. I'm officially intrigued.", "Лестно и обезоруживающе искренне. Официально заинтригован." },
                { "That's a high bar, and I can't wait to see you pull it off. Count me in.", "Планка высокая, и мне не терпится увидеть это в деле. Я в игре." }
            }
        };

        private static readonly KeyValuePair<string, string>[] GrammarRules = {
            new KeyValuePair<string, string>(@"\bi\s+(is|are)\b", "С местоимением I используется глагол am (I am / I'm)."),
            new KeyValuePair<string, string>(@"\bi\s+has\b", "С местоимением I используется have, а не has (I have…)."),
            new KeyValuePair<string, string>(@"\bi\s+(lives|likes|wants|goes|works|plays|loves|needs|prefers|thinks|drinks|eats|speaks)\b", "После I глагол пишется без окончания -s."),
            new KeyValuePair<string, string>(@"\b(he|she|it)\s+(am|are)\b", "С he / she / it используется глагол is."),
            new KeyValuePair<string, string>(@"\b(he|she|it)\s+have\b", "С he / she / it используется has, а не have."),
            new KeyValuePair<string, string>(@"\b(he|she|it)\s+don't\b", "С he / she / it используется doesn't."),
            new KeyValuePair<string, string>(@"\b(you|we|they)\s+(am|is)\b", "С you / we / they используется are."),
            new KeyValuePair<string, string>(@"\bi\s+(am|'m)\s+agree\b", "По-английски правильно просто I agree (без am)."),
            new KeyValuePair<string, string>(@"\bdid\s+\w+\s+(went|came|saw|ate|took|had|was|were|liked|visited|called|bought|got)\b", "После did глагол ставится в начальной форме (did you go / did you see)."),
            new KeyValuePair<string, string>(@"\bdidn't\s+(went|came|saw|ate|took|had|got|made|bought|spoke|knew)\b", "После didn't глагол используется в начальной форме (didn't go / didn't see)."),
            new KeyValuePair<string, string>(@"\b(can|could|must|should|would|will|might|may)\s+to\s+[a-z]+\b", "После модальных глаголов (can, must, should, will) частица to не ставится."),
            new KeyValuePair<string, string>(@"\bmore\s+(better|faster|cheaper|bigger|smaller|easier|nicer|worse|closer|longer)\b", "Не ставь more перед сравнительной степенью (просто better / faster)."),
            new KeyValuePair<string, string>(@"\ba\s+(apple|orange|umbrella|egg|idea|hour|evening|afternoon|appointment|airport|email|order|espresso|omelette|upgrade)\b", "Перед гласным звуком нужен артикль an, а не a."),
            new KeyValuePair<string, string>(@"\bin\s+(monday|tuesday|wednesday|thursday|friday|saturday|sunday)\b", "С днями недели используется предлог on (on Monday)."),
            new KeyValuePair<string, string>(@"\bhow\s+many\s+(money|water|time|coffee|tea|food|milk|juice|luggage|information)\b", "С неисчисляемыми словами используется how much, а не how many."),
            new KeyValuePair<string, string>(@"\b(informations|advices|luggages|furnitures|moneys|peoples)\b", "Слова information, advice, luggage, furniture, money и people не принимают -s."),
            new KeyValuePair<string, string>(@"\bi\s+very\s+like\b", "Естественнее сказать I really like или I like … very much."),
            new KeyValuePair<string, string>(@"\bfeel\s+(myself|yourself|himself|herself)\b", "В английском говорят просто I feel great (без myself)."),
            new KeyValuePair<string, string>(@"\bexplain\s+(me|him|her|us|them)\b", "После explain нужен предлог to: explain to me."),
            new KeyValuePair<string, string>(@"\bdiscuss\s+about\b", "После глагола discuss предлог about не ставится: просто discuss the plan."),
            new KeyValuePair<string, string>(@"\bdepend\s+(from|of)\b", "С глаголом depend используется предлог on: it depends on…"),
            new KeyValuePair<string, string>(@"\banswer\s+on\s+(the|a|my|your|this)\b", "После глагола answer предлог не нужен: answer the question."),
            new KeyValuePair<string, string>(@"\bwait\s+(me|you|him|her|them|us|the\s+bus)\b", "Ждать кого-то или чего-то — wait for (wait for me / wait for the bus)."),
            new KeyValuePair<string, string>(@"\bsay\s+(me|him|her|us|them)\b", "Сказать кому-то: tell me (или say to me)."),
            new KeyValuePair<string, string>(@"\bgo\s+to\s+home\b", "С домой предлог не нужен: просто go home."),
            new KeyValuePair<string, string>(@"\bin\s+the\s+internet\b", "По-английски правильно on the internet / online."),
            new KeyValuePair<string, string>(@"\bi\s+have\s+\d+\s+years\b", "О возрасте говорят через глагол to be: I am 25 (years old)."),
            new KeyValuePair<string, string>(@"\bthere\s+is\s+(many|several|two|three|four|five|some\s+[a-z]+s)\b", "Во множественном числе используется there are."),
            new KeyValuePair<string, string>(@"\bif\s+(i|you|we|they|he|she|it)\s+will\b", "В условии после if для будущего времени обычно используют Present Simple, а не will."),
        };

        public static string CheckGrammar(string normalized)
        {
            foreach (var rule in GrammarRules)
                if (Regex.IsMatch(normalized, rule.Key, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))
                    return rule.Value;
            return null;
        }

        public static string StyleTip(int scene, string normalized)
        {
            if ((scene == 0 || scene == 2 || scene == 12 || scene == 14 || scene == 16 || scene == 21) &&
                Regex.IsMatch(normalized, @"\bgive me\b"))
                return "Совет носителя: в сервисе вежливее и естественнее звучит «Could I have…, please?» или «I'd like…».";
            if ((scene == 0 || scene == 12 || scene == 14 || scene == 16) &&
                Regex.IsMatch(normalized, @"\bi want\b") && !normalized.Contains("would like"))
                return "Совет носителя: при заказе мягче и естественнее сказать «I'd like…» вместо «I want».";
            if (Regex.IsMatch(normalized, @"\b(i am|it is|it's|feeling)\s+normal\b"))
                return "Совет носителя: вместо «normal» в разговоре естественнее сказать «pretty good» или «not bad».";
            return null;
        }

        public static string NaturalReply(int scene, int step)
        {
            return (scene >= 0 && scene < Replies.Length && step >= 0 && step < 3)
                ? Replies[scene][step, 0]
                : "Got it — that makes complete sense!";
        }

        private static void PersonalizeReply(int scene, int step, string raw, string normalized, ref string reply, ref string ru)
        {
            if (scene == 0 && step == 0)
            {
                var m = Regex.Match(normalized, @"\b(coffee|tea|latte|cappuccino|espresso|juice|water|lemonade|cocoa|smoothie|milk|cola|americano|matcha|mocha|macchiato|flat white)\b");
                if (m.Success)
                {
                    string drink = m.Groups[1].Value;
                    reply = "Great choice! One fresh " + drink + " coming right up.";
                    ru = "Отличный выбор! Один свежий напиток (" + drink + ") сейчас будет готов.";
                }
            }
            else if (scene == 0 && step == 1)
            {
                if (Regex.IsMatch(normalized, @"\blarge|big\b"))
                {
                    reply = "Large it is! Extra energy for the day.";
                    ru = "Большой — принято! Дополнительный заряд энергии на день.";
                }
                else if (Regex.IsMatch(normalized, @"\bsmall|little\b"))
                {
                    reply = "One small coming right up!";
                    ru = "Маленький — уже готовлю!";
                }
                else if (Regex.IsMatch(normalized, @"\bmedium|regular\b"))
                {
                    reply = "Medium is our most popular size — coming right up!";
                    ru = "Средний — наш самый популярный размер, уже готовлю!";
                }
            }
            else if (scene == 1 && step == 0)
            {
                var m = Regex.Match(raw, @"(?:my name is|i am|i'm|call me)\s+([A-Za-z][A-Za-z'\-]{1,18})", RegexOptions.IgnoreCase);
                if (!m.Success && Regex.IsMatch(raw.Trim(), @"^[A-Za-z][A-Za-z'\-]{1,18}[.!]?$"))
                    m = Regex.Match(raw.Trim(), @"^([A-Za-z][A-Za-z'\-]{1,18})");
                if (m.Success)
                {
                    string name = m.Groups[1].Value;
                    name = char.ToUpperInvariant(name[0]) + name.Substring(1);
                    reply = "Nice to meet you, " + name + "! Glad we're in the same class.";
                    ru = "Приятно познакомиться, " + name + "! Рад, что мы в одном классе.";
                }
            }
            else if (scene == 1 && step == 1)
            {
                var m = Regex.Match(raw, @"\bfrom\s+([A-Za-z][A-Za-z\s'\-]{1,22})", RegexOptions.IgnoreCase);
                if (m.Success)
                {
                    string place = m.Groups[1].Value.Trim().TrimEnd('.', '!');
                    if (place.Length > 0 && place.Length <= 22)
                    {
                        reply = "Oh, " + place + " sounds amazing! I'd love to visit someday.";
                        ru = "О, " + place + " звучит потрясающе! С удовольствием бы там побывал.";
                    }
                }
            }
            else if ((scene == 12 || scene == 16) && step == 2)
            {
                if (Regex.IsMatch(normalized, @"\bdessert|cake|ice|tiramisu|pie\b"))
                {
                    reply = "Wonderful! I'll bring our dessert menu right away.";
                    ru = "Прекрасно! Сейчас же принесу десертное меню.";
                }
                else if (Regex.IsMatch(normalized, @"\bbill|check|pay|card|cash|split\b"))
                {
                    reply = "Of course! I'll bring the bill and card terminal right over. Thank you!";
                    ru = "Конечно! Сейчас принесу счёт и терминал. Спасибо!";
                }
            }
            else if (scene == 17 && step == 2)
            {
                if (Regex.IsMatch(normalized, @"\bwifi|wi-fi|internet|password\b"))
                {
                    reply = "The Wi-Fi password is printed right inside your key-card sleeve — fast and unlimited.";
                    ru = "Пароль от Wi-Fi напечатан прямо внутри чехла ключ-карты — быстрый и безлимитный.";
                }
                else if (Regex.IsMatch(normalized, @"\bshuttle|taxi|airport|transfer\b"))
                {
                    reply = "Consider it done — I've booked the airport shuttle for you at the front desk.";
                    ru = "Считайте, готово — я забронировал для вас трансфер в аэропорт на ресепшене.";
                }
            }
            else if (scene == 20 && step == 2)
            {
                if (Regex.IsMatch(normalized, @"\blounge\b"))
                {
                    reply = "Here's your lounge pass — take the escalator on the left for quiet seating and hot coffee.";
                    ru = "Вот ваш пропуск в бизнес-зал — поднимитесь на эскалаторе слева, там тихо и есть горячий кофе.";
                }
                else if (Regex.IsMatch(normalized, @"\bvoucher|meal|food\b"))
                {
                    reply = "Here's your meal voucher — it works at every café past security.";
                    ru = "Вот ваш ваучер на питание — он действует во всех кафе после досмотра.";
                }
            }
        }

        public static DialogueEvaluation Evaluate(Scenario scenario, int step, string answer)
        {
            int scene = Array.IndexOf(Scenario.All, scenario);
            int rank = CourseLevel.Find(scenario.Level).Rank;
            string normalized = Quiz.Normalize(answer);
            int englishWords = Regex.Matches(normalized, @"[a-z]+(?:['\-][a-z]+)*").Count;
            bool hasCyrillic = Regex.IsMatch(answer ?? "", @"[А-Яа-яЁё]");

            if (englishWords == 0)
            {
                return new DialogueEvaluation
                {
                    Score = 0,
                    Feedback = hasCyrillic
                        ? "Напиши ответ на английском языке! " + scenario.Goals[step]
                        : "Введи ответ на английском. " + scenario.Goals[step],
                    Reply = "Could you answer in English, please?",
                    ReplyTranslation = "Не мог бы ты ответить по-английски, пожалуйста?"
                };
            }

            bool relevant = DialogueRubric.IsRelevant(scene, step, normalized);
            if (!relevant)
            {
                return new DialogueEvaluation
                {
                    Score = 0,
                    Feedback = "Ответь ближе к вопросу собеседника. " + scenario.Goals[step],
                    Reply = "Sorry, I didn't quite catch that — could you answer my question?",
                    ReplyTranslation = "Прости, я не совсем понял — можешь ответить на мой вопрос?"
                };
            }

            string reply = (scene >= 0 && scene < Replies.Length && step >= 0 && step < 3)
                ? Replies[scene][step, 0]
                : "Thank you, that makes sense!";
            string ru = (scene >= 0 && scene < Replies.Length && step >= 0 && step < 3)
                ? Replies[scene][step, 1]
                : "Спасибо, всё понятно!";
            PersonalizeReply(scene, step, answer ?? "", normalized, ref reply, ref ru);

            string grammarTip = CheckGrammar(normalized);
            string styleTip = StyleTip(scene, normalized);
            int minimum = new[] { 1, 3, 5, 6, 8, 9 }[rank];
            bool polite = Regex.IsMatch(normalized, @"\b(please|thank|thanks|would like|i'd like|could you|may i|appreciate|sorry|afraid)\b");
            bool reasoned = Regex.IsMatch(normalized, @"\b(because|since|although|however|while|whereas|therefore|provided|unless)\b");

            int score;
            string feedback;
            if (englishWords < minimum)
            {
                score = 1;
                feedback = grammarTip != null
                    ? "По теме, но коротковато. " + grammarTip
                    : "По теме, но слишком коротко для уровня " + scenario.Level + " — попробуй ответить полной фразой.";
            }
            else if (grammarTip != null)
            {
                score = 2;
                feedback = "Смысл понятен! Подсказка: " + grammarTip;
            }
            else
            {
                score = 3;
                if (styleTip != null)
                    feedback = styleTip;
                else if (reasoned && rank >= 2)
                    feedback = "Отличная развёрнутая реплика с аргументацией для уровня " + scenario.Level + "!";
                else if (polite)
                    feedback = "Вежливый, естественный и точный ответ — звучит как у носителя!";
                else
                    feedback = "Отлично! Реплика звучит живо, грамотно и полностью по теме.";
            }

            return new DialogueEvaluation
            {
                Score = score,
                Feedback = feedback,
                Reply = reply,
                ReplyTranslation = ru
            };
        }

        public static string FallbackTranslation(string english)
        {
            if (string.IsNullOrWhiteSpace(english)) return "";
            for (int s = 0; s < Replies.Length; s++)
                for (int k = 0; k < 3; k++)
                    if (string.Equals(Replies[s][k, 0], english.Trim(), StringComparison.OrdinalIgnoreCase))
                        return Replies[s][k, 1];
            if (english.IndexOf("in English", StringComparison.OrdinalIgnoreCase) >= 0)
                return "Не мог бы ты ответить по-английски, пожалуйста?";
            if (english.IndexOf("catch that", StringComparison.OrdinalIgnoreCase) >= 0)
                return "Прости, я не совсем понял — можешь ответить на мой вопрос?";
            return null;
        }
    }

    internal sealed class DialogueEngine : IDisposable
    {
        private readonly string modelDirectory;
        private readonly HttpClient http = new HttpClient(new HttpClientHandler { UseProxy = false });
        private readonly SemaphoreSlim busy = new SemaphoreSlim(1);
        private readonly CancellationTokenSource disposeCts = new CancellationTokenSource();
        private Process server;
        private Uri address;
        private bool disposed;

        public DialogueEngine() : this(FindModelDirectory()) { }

        private static string FindModelDirectory()
        {
            string beside = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ai");
            if (HasModelFiles(beside)) return beside;
            string local = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Wordspace", "ai");
            if (HasModelFiles(local)) return local;
            return beside;
        }

        private static bool HasModelFiles(string dir)
        {
            return !string.IsNullOrEmpty(dir) &&
                File.Exists(Path.Combine(dir, "model.gguf")) &&
                File.Exists(Path.Combine(dir, "bin", "llama-server.exe"));
        }

        internal DialogueEngine(string modelDirectory)
        {
            this.modelDirectory = modelDirectory;
            http.Timeout = TimeSpan.FromSeconds(40);
        }

        public bool HasLocalModel { get { return HasModelFiles(modelDirectory); } }

        // Built-in AI is always available right inside Wordspace.exe with zero downloads required.
        public bool Available { get { return true; } }

        public void Prewarm()
        {
            if (disposed || !HasLocalModel || (server != null && !server.HasExited)) return;
            Task.Run(async () =>
            {
                try
                {
                    if (!await busy.WaitAsync(0, disposeCts.Token).ConfigureAwait(false)) return;
                    try { await EnsureRunning(disposeCts.Token).ConfigureAwait(false); }
                    finally { busy.Release(); }
                }
                catch (Exception) { }
            });
        }

        public async Task<DialogueEvaluation> Evaluate(Scenario scenario, int step, string answer, CancellationToken cancel,
            string previousAnswer = null)
        {
            if (!HasLocalModel)
            {
                await Task.Delay(300, cancel).ConfigureAwait(false);
                return BuiltInDialogueAI.Evaluate(scenario, step, answer);
            }

            await busy.WaitAsync(cancel);
            try
            {
                using (var llmTimeout = CancellationTokenSource.CreateLinkedTokenSource(cancel))
                {
                    llmTimeout.CancelAfter(TimeSpan.FromSeconds(28));
                    await EnsureRunning(llmTimeout.Token);
                    var json = new JavaScriptSerializer();
                    var schema = new
                    {
                        type = "object",
                        properties = new
                        {
                            Score = new { type = "integer" },
                            Feedback = new { type = "string", minLength = 6, maxLength = 160 },
                            Reply = new { type = "string", minLength = 3, maxLength = 150 }
                        },
                        required = new[] { "Score", "Feedback", "Reply" },
                        additionalProperties = false
                    };
                    string system = "You are a native English tutor role-playing in character and coaching a learner at CEFR " + scenario.Level + ". " +
                        "Evaluate the learner's answer: Score 3 = natural, relevant, and grammatically accurate for " + scenario.Level + "; " +
                        "2 = understandable and relevant, with a grammar, preposition, article, or awkwardness flaw; 1 = too brief or incomplete; 0 = off-topic. " +
                        "Feedback (max 18 words): give crisp praise or show the exact natural correction (e.g., \"Say 'I'd like a latte' instead of 'I want'\"). " +
                        "Reply: respond warmly in character as " + scenario.Role + " using authentic, idiomatic spoken English with natural contractions, " +
                        "matching CEFR " + scenario.Level + ", without echoing the learner's words. Output JSON only.";
                    string input = "Role: " + scenario.Role + ". Level: " + scenario.Level + ".";
                    if (!string.IsNullOrEmpty(previousAnswer)) input += "\nEarlier reply: " + json.Serialize(previousAnswer);
                    input += "\nQuestion: " + scenario.Questions[step] + "\nAnswer: " + json.Serialize(answer);
                    var payload = new
                    {
                        model = "wordspace-tutor",
                        messages = new[] {
                            new { role = "system", content = system },
                            new { role = "user", content = "Role: a friendly barista. Level: A1.\nQuestion: What would you like to drink?\nAnswer: \"Give me coffee.\"" },
                            new { role = "assistant", content = "{\"Score\":2,\"Feedback\":\"Polite tip: say 'Could I have a coffee, please?' or 'I'd like a coffee.'\",\"Reply\":\"Sure thing! Would you like milk or sugar with that?\"}" },
                            new { role = "user", content = "Role: a new classmate. Level: A2.\nQuestion: Where are you from?\nAnswer: \"I lives in Rome.\"" },
                            new { role = "assistant", content = "{\"Score\":2,\"Feedback\":\"Use the base verb after I: 'I live in Rome.'\",\"Reply\":\"Oh, Rome's gorgeous! Have you been living there long?\"}" },
                            new { role = "user", content = "Role: a friendly colleague. Level: B1.\nQuestion: Can we still meet at two tomorrow?\nAnswer: \"I'm afraid I can't make it at two because a client called an urgent sync.\"" },
                            new { role = "assistant", content = "{\"Score\":3,\"Feedback\":\"Super natural phrasing with 'can't make it' and a clear reason!\",\"Reply\":\"No worries at all — thanks for the heads-up! What time works better?\"}" },
                            new { role = "user", content = "Role: a senior negotiator. Level: C1.\nQuestion: Do you have any reservations about the timeline?\nAnswer: \"We're keen to sign, provided that QA gets an extra buffer week.\"" },
                            new { role = "assistant", content = "{\"Score\":3,\"Feedback\":\"Crisp conditional framing ('provided that') and natural business tone.\",\"Reply\":\"That's a fair ask — let's build that buffer week into the schedule.\"}" },
                            new { role = "user", content = "Role: a travel agent. Level: B1.\nQuestion: When would you like to travel?\nAnswer: \"Cats have tails.\"" },
                            new { role = "assistant", content = "{\"Score\":0,\"Feedback\":\"Share a preferred date or month for your trip.\",\"Reply\":\"Whenever you're ready, just let me know your travel dates!\"}" },
                            new { role = "user", content = input }
                        },
                        response_format = new { type = "json_object", schema },
                        temperature = .32,
                        max_tokens = 150
                    };
                    using (var body = new StringContent(json.Serialize(payload), Encoding.UTF8, "application/json"))
                    using (var response = await http.PostAsync(new Uri(address, "/v1/chat/completions"), body, llmTimeout.Token))
                    {
                        response.EnsureSuccessStatusCode();
                        var result = json.Deserialize<CompletionResponse>(await response.Content.ReadAsStringAsync());
                        var reply = result != null && result.choices != null ? result.choices.FirstOrDefault() : null;
                        if (reply == null || reply.message == null || string.IsNullOrWhiteSpace(reply.message.content))
                            throw new InvalidDataException("Empty tutor response.");
                        var evaluated = json.Deserialize<DialogueEvaluation>(reply.message.content.Trim());
                        if (evaluated == null || string.IsNullOrWhiteSpace(evaluated.Feedback) || string.IsNullOrWhiteSpace(evaluated.Reply))
                            throw new InvalidDataException("Incomplete tutor response.");
                        DialogueRubric.Apply(scenario, step, answer, evaluated);
                        return evaluated;
                    }
                }
            }
            catch (Exception)
            {
                if (cancel.IsCancellationRequested) throw;
                return BuiltInDialogueAI.Evaluate(scenario, step, answer);
            }
            finally { busy.Release(); }
        }

        public async Task<string> TranslateToRussian(string english, CancellationToken cancel)
        {
            if (string.IsNullOrWhiteSpace(english)) return "";
            string builtIn = BuiltInDialogueAI.FallbackTranslation(english);
            if (!HasLocalModel)
            {
                if (!string.IsNullOrEmpty(builtIn)) return builtIn;
                return "Перевод фразы: " + english;
            }
            await busy.WaitAsync(cancel);
            try
            {
                await EnsureRunning(cancel);
                var json = new JavaScriptSerializer();
                var payload = new
                {
                    model = "wordspace-tutor",
                    messages = new[] {
                        new { role = "system", content = "Translate the English conversational line into natural, idiomatic Russian matching its tone and warmth. Output only the Russian translation, nothing else." },
                        new { role = "user", content = english }
                    },
                    temperature = .15,
                    max_tokens = 120
                };
                using (var body = new StringContent(json.Serialize(payload), Encoding.UTF8, "application/json"))
                using (var response = await http.PostAsync(new Uri(address, "/v1/chat/completions"), body, cancel))
                {
                    response.EnsureSuccessStatusCode();
                    var result = json.Deserialize<CompletionResponse>(await response.Content.ReadAsStringAsync());
                    var reply = result != null && result.choices != null ? result.choices.FirstOrDefault() : null;
                    string text = reply != null && reply.message != null ? (reply.message.content ?? "").Trim().Trim('"', '«', '»') : "";
                    if (text.Length == 0) throw new InvalidDataException("Empty translation.");
                    return text;
                }
            }
            catch (Exception)
            {
                if (cancel.IsCancellationRequested || string.IsNullOrEmpty(builtIn)) throw;
                return builtIn;
            }
            finally { busy.Release(); }
        }

        private async Task EnsureRunning(CancellationToken cancel)
        {
            if (disposed || !HasLocalModel) throw new FileNotFoundException("Wordspace dialogue engine files are missing.");
            if (server == null || server.HasExited)
            {
                if (server != null) server.Dispose();
                var listener = new TcpListener(IPAddress.Loopback, 0);
                listener.Start();
                int port = ((IPEndPoint)listener.LocalEndpoint).Port;
                listener.Stop();

                string key = Guid.NewGuid().ToString("N");
                address = new Uri("http://127.0.0.1:" + port);
                http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", key);
                var bin = Path.Combine(modelDirectory, "bin");
                var launch = new ProcessStartInfo(Path.Combine(bin, "llama-server.exe"))
                {
                    WorkingDirectory = bin,
                    Arguments = "-m ../model.gguf --alias wordspace-tutor --host 127.0.0.1 --port " + port +
                        " --no-ui --ctx-size 1536 --parallel 1 --n-gpu-layers 0 --no-warmup --cache-ram 0 --threads " +
                        Math.Min(6, Math.Max(2, Environment.ProcessorCount / 2)),
                    UseShellExecute = false, CreateNoWindow = true, WindowStyle = ProcessWindowStyle.Hidden,
                    RedirectStandardError = true, RedirectStandardOutput = true
                };
                launch.EnvironmentVariables["LLAMA_API_KEY"] = key;
                server = Process.Start(launch);
                server.BeginErrorReadLine();
                server.BeginOutputReadLine();
            }

            var readyBy = DateTime.UtcNow.AddSeconds(35);
            while (DateTime.UtcNow < readyBy)
            {
                cancel.ThrowIfCancellationRequested();
                if (server.HasExited) throw new InvalidOperationException("The local tutor stopped while starting.");
                try
                {
                    using (var ready = await http.GetAsync(new Uri(address, "/health"), cancel))
                        if (ready.IsSuccessStatusCode) return;
                }
                catch (HttpRequestException) { }
                await Task.Delay(350, cancel);
            }
            throw new TimeoutException("The local tutor is still starting.");
        }

        public void Dispose()
        {
            if (disposed) return;
            disposed = true;
            try { disposeCts.Cancel(); } catch (Exception) { }
            disposeCts.Dispose();
            http.Dispose();
            if (server == null) return;
            try { if (!server.HasExited) server.Kill(); }
            catch (InvalidOperationException) { }
            finally { server.Dispose(); }
        }

        public sealed class CompletionResponse
        {
            public CompletionChoice[] choices { get; set; }
        }

        public sealed class CompletionChoice
        {
            public CompletionMessage message { get; set; }
        }

        public sealed class CompletionMessage
        {
            public string content { get; set; }
        }
    }
}
