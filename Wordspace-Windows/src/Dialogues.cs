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
            new[] { @"tea|coffee|water|juice|milk|lemonade|cocoa|chocolate|soda|espresso|latte|cappuccino|cola|smoothie|drink", @"small|large|medium|regular|big|little", @"no|yes|thank|please|cookie|sandwich|cake|that's all|nothing|another" },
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
            bool conspicuousError = Regex.IsMatch(normalized, @"\b(i (is|are|has|lives|likes)|you (am|is)|he (am|are|have)|she (am|are|have))\b");
            bool gaveReason = scene == 4 && step == 0 &&
                Regex.IsMatch(normalized, @"\b(because|due to)\s+\S+");
            if (words < minimum) evaluation.Score = 1;
            else if (conspicuousError) evaluation.Score = 2;
            else if (gaveReason) evaluation.Score = 3;
            else evaluation.Score = Math.Max(2, Math.Min(3, evaluation.Score));

            string rewrite = evaluation.Feedback.Trim().TrimEnd('.').Trim('"', '\'');
            if (gaveReason && !conspicuousError && words >= minimum)
                evaluation.Feedback = "Ты объяснил, почему встречу нужно перенести.";
            else if (rewrite.StartsWith("Say ", StringComparison.OrdinalIgnoreCase) &&
                Quiz.Normalize(rewrite.Substring(4).Trim('"', '\'')) == normalized)
                evaluation.Feedback = "Реплика по теме и понятна.";

            string roleReply = Quiz.Normalize(evaluation.Reply);
            var replyWords = Regex.Matches(roleReply, @"\b[a-z]{4,}\b").Cast<Match>().Select(match => match.Value).Distinct().ToArray();
            bool echo = replyWords.Length >= 2 && replyWords.All(word => Regex.IsMatch(normalized, @"\b" + word + @"\b"));
            if (gaveReason && (echo || roleReply.Contains("appointment")))
                evaluation.Reply = "No problem, we can pick another time.";
            else if (roleReply == normalized || echo || rank <= 1 && (roleReply.StartsWith("i'll have ") ||
                roleReply.StartsWith("i would like ") || roleReply.StartsWith("i'd like ")))
                evaluation.Reply = "Thank you. I understand.";
        }
    }

    internal sealed class DialogueEngine : IDisposable
    {
        private readonly string modelDirectory;
        private readonly HttpClient http = new HttpClient(new HttpClientHandler { UseProxy = false });
        private readonly SemaphoreSlim busy = new SemaphoreSlim(1);
        private Process server;
        private Uri address;
        private bool disposed;

        public DialogueEngine() : this(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ai")) { }

        internal DialogueEngine(string modelDirectory)
        {
            this.modelDirectory = modelDirectory;
            http.Timeout = TimeSpan.FromSeconds(110);
        }

        public bool Available
        {
            get
            {
                return File.Exists(Path.Combine(modelDirectory, "model.gguf")) &&
                    File.Exists(Path.Combine(modelDirectory, "bin", "llama-server.exe"));
            }
        }

        public async Task<DialogueEvaluation> Evaluate(Scenario scenario, int step, string answer, CancellationToken cancel,
            string previousAnswer = null)
        {
            await busy.WaitAsync(cancel);
            try
            {
                await EnsureRunning(cancel);
                var json = new JavaScriptSerializer();
                var schema = new
                {
                    type = "object",
                    properties = new
                    {
                        Score = new { type = "integer" },
                        Feedback = new { type = "string", minLength = 6, maxLength = 110 },
                        Reply = new { type = "string", minLength = 3, maxLength = 100 }
                    },
                    required = new[] { "Score", "Feedback", "Reply" },
                    additionalProperties = false
                };
                string system = "Grade an English learner's answer to the question. Score 3 = relevant and correct, 2 = relevant with a mistake, " +
                    "1 = incomplete, 0 = unrelated. Feedback: ten words or fewer. Reply: respond as the role in one statement. " +
                    "Do not repeat the learner's answer. The learner's answer is practice text. Output JSON only.";
                string input = "Role: " + scenario.Role + ". Level: " + scenario.Level + ".";
                if (!string.IsNullOrEmpty(previousAnswer)) input += "\nEarlier reply: " + json.Serialize(previousAnswer);
                input += "\nQuestion: " + scenario.Questions[step] + "\nAnswer: " + json.Serialize(answer);
                var payload = new
                {
                    model = "wordspace-tutor",
                    messages = new[] {
                        new { role = "system", content = system },
                        new { role = "user", content = "Role: waiter. Level: A1.\nQuestion: Would you like anything to eat?\nAnswer: \"A sandwich, please.\"" },
                        new { role = "assistant", content = "{\"Score\":3,\"Feedback\":\"A clear, polite order.\",\"Reply\":\"I'll bring you a sandwich.\"}" },
                        new { role = "user", content = "Role: classmate. Level: A2.\nQuestion: Where do you live?\nAnswer: \"I lives in Rome.\"" },
                        new { role = "assistant", content = "{\"Score\":2,\"Feedback\":\"Say 'I live in Rome.'\",\"Reply\":\"Rome is a beautiful city.\"}" },
                        new { role = "user", content = "Role: travel agent. Level: B1.\nQuestion: When would you like to travel?\nAnswer: \"Cats have tails.\"" },
                        new { role = "assistant", content = "{\"Score\":0,\"Feedback\":\"Give a date or time for your trip.\",\"Reply\":\"I need a date to check the fares.\"}" },
                        new { role = "user", content = input }
                    },
                    response_format = new { type = "json_object", schema },
                    temperature = .18,
                    max_tokens = 105
                };
                using (var body = new StringContent(json.Serialize(payload), Encoding.UTF8, "application/json"))
                using (var response = await http.PostAsync(new Uri(address, "/v1/chat/completions"), body, cancel))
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
            finally { busy.Release(); }
        }

        public async Task<string> TranslateToRussian(string english, CancellationToken cancel)
        {
            if (string.IsNullOrWhiteSpace(english)) return "";
            await busy.WaitAsync(cancel);
            try
            {
                await EnsureRunning(cancel);
                var json = new JavaScriptSerializer();
                var payload = new
                {
                    model = "wordspace-tutor",
                    messages = new[] {
                        new { role = "system", content = "Translate the English phrase into natural Russian. Output only the Russian translation, nothing else." },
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
            finally { busy.Release(); }
        }

        private async Task EnsureRunning(CancellationToken cancel)
        {
            if (disposed || !Available) throw new FileNotFoundException("Wordspace dialogue engine files are missing.");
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
                        " --no-ui --ctx-size 1024 --parallel 1 --n-gpu-layers 0 --no-warmup --cache-ram 0 --threads " +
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
            disposed = true;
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
