using System;
using System.Collections.Generic;
using System.Linq;

namespace Wordspace
{
    public sealed class PlacementStageScore
    {
        public string Level { get; set; }
        public int Correct { get; set; }
        public int Total { get; set; }
        public bool Passed { get; set; }
    }

    public sealed class PlacementResult
    {
        public string Level { get; set; }
        public PlacementStageScore[] Stages { get; set; }
        public PlacementSkillScore[] Skills { get; set; }
        public PlacementMistake[] Mistakes { get; set; }
    }

    public sealed class PlacementMistake
    {
        public string Level { get; set; }
        public string Skill { get; set; }
        public string Context { get; set; }
        public string Prompt { get; set; }
        public string Audio { get; set; }
        public string UserAnswer { get; set; }
        public string CorrectAnswer { get; set; }
    }

    public sealed class PlacementSkillScore
    {
        public string Name { get; set; }
        public int Correct { get; set; }
        public int Total { get; set; }
    }

    internal sealed class PlacementQuestion
    {
        public readonly string Skill;
        public readonly string Context;
        public readonly string Prompt;
        public readonly string[] Choices;
        public string Audio { get; private set; }
        public string[] Tokens { get; private set; }
        public string CorrectAnswer { get { return Choices[0]; } }

        private PlacementQuestion(string skill, string context, string prompt, string correct, string wrongOne,
            string wrongTwo, string wrongThree)
        {
            Skill = skill;
            Context = context;
            Prompt = prompt;
            Choices = new[] { correct, wrongOne, wrongTwo, wrongThree };
        }

        private static PlacementQuestion Grammar(string prompt, string a, string b, string c, string d)
        {
            return new PlacementQuestion("Грамматика", null, prompt, a, b, c, d);
        }

        private static PlacementQuestion Vocabulary(string context, string prompt, string a, string b, string c, string d)
        {
            return new PlacementQuestion("Словарь в контексте", context, prompt, a, b, c, d);
        }

        private static PlacementQuestion Reading(string context, string prompt, string a, string b, string c, string d)
        {
            return new PlacementQuestion("Понимание текста", context, prompt, a, b, c, d);
        }

        private static PlacementQuestion Listen(string audio, string prompt, string a, string b, string c, string d)
        {
            return new PlacementQuestion("Аудирование", null, prompt, a, b, c, d) { Audio = audio };
        }

        private static PlacementQuestion Arrange(string context, string sentence)
        {
            return new PlacementQuestion("Сборка фразы", context, "Собери английское предложение", sentence, null, null, null)
            {
                Tokens = sentence.Split(' ')
            };
        }

        private static PlacementQuestion Dialogue(string context, string a, string b, string c, string d)
        {
            return new PlacementQuestion("Диалог", context, "Выбери реплику для этой ситуации", a, b, c, d);
        }

        public static readonly PlacementQuestion[][] Activities = {
            new[] {
                Listen("placement-a1-1", "Во сколько нужно встретиться у пекарни?", "В девять", "В восемь", "В семь", "В десять"),
                Arrange("«Она каждый день пьёт чай». Начни с She.", "She drinks tea every day."),
                Listen("placement-a1-2", "Что находится рядом с автобусной остановкой?", "Библиотека", "Супермаркет", "Пекарня", "Вокзал"),
                Dialogue("Собеседник: “How are you today?”", "I’m fine, thanks.", "It’s ten o’clock.", "My name is Alex.", "It’s on the table."),
            },
            new[] {
                Listen("placement-a2-1", "Какую куртку просят принести к кассе?", "Синюю", "Красную", "Обе", "Ни одну"),
                Dialogue("Магазин. Продавец: “Are you looking for anything in particular?”",
                    "Yes, I’m looking for a warm jacket.", "I looked for it tomorrow.", "Yes, the shop is looking at me.", "No, I don’t look my jacket."),
                Listen("placement-a2-2", "На какое время перенесли приём?", "На 16:30", "На 15:00", "На 14:30", "На 16:00"),
                Arrange("«Мой поезд прибыл на десять минут позже». Начни с My train.", "My train arrived ten minutes late."),
            },
            new[] {
                Listen("placement-b1-1", "Что нужно сделать, если к полудню отчёт ещё не готов?", "Отправить собеседнику первые две страницы",
                    "Отправить всей команде весь отчёт", "Перенести встречу на следующий день", "Дождаться вечера и никому не писать"),
                Arrange("«Она предложила встретиться после работы». Начни с She.", "She suggested meeting after work."),
                Listen("placement-b1-2", "Почему выбрали экскурсию после обеда?", "На утреннюю не осталось мест", "Утром ожидался дождь",
                    "Утренняя экскурсия дороже", "Экскурсия после обеда начинается раньше"),
                Dialogue("Коллега: “I’m sorry I missed your call. What was it about?”",
                    "I wanted to check when the meeting starts.", "I’ll miss your call yesterday.", "It started while I will check it.", "You were about my call."),
            },
            new[] {
                Listen("placement-b2-1", "От чего зависит окончательная стоимость кейтеринга?", "От числа гостей",
                    "От доступности помещения", "От времени встречи", "От выбора звукового оборудования"),
                Dialogue("Коллега: “We can cut costs by switching suppliers, but delivery might take longer.” Ты хочешь предложить пробный период.",
                    "Could we try the new supplier on one order before switching completely?",
                    "Then we’ve agreed to switch every order immediately.",
                    "I don’t see how a trial could be cheaper than last year.",
                    "Let’s keep the current supplier and cancel the comparison."),
                Listen("placement-b2-2", "В чём главное преимущество прототипа при работе вне лаборатории?", "Его реже нужно обслуживать",
                    "Он работает быстрее всего в любых условиях", "Его проще перевозить", "Для него требуется меньше электричества"),
                Arrange("«Отчёт был бы убедительнее с большей выборкой». Начни с The report.", "The report would be more convincing with a larger sample."),
            },
            new[] {
                Listen("placement-c1-1", "При каком условии собеседник готов поддержать предложение?",
                    "Если выделят достаточно времени на оценку последствий", "Если голосование перенесут на конкретную дату",
                    "Если последствия уже доказали заранее", "Если предложение поддержат все остальные"),
                Arrange("«Лишь позже стало ясно, отчего задержалось решение». Начни с Only later.",
                    "Only later did the reason for the delay become clear."),
                Listen("placement-c1-2", "Какую оговорку делает автор отчёта?", "Он не утверждает, что новая политика вызвала снижение числа жалоб",
                    "Он ставит под сомнение само снижение числа жалоб", "Он считает старую политику более успешной", "Он исключает любые другие объяснения"),
                Dialogue("Исследователь: “The data suggest a link, but they don’t establish causation.” Как осторожно сформулировать вывод?",
                    "The association is worth investigating further.", "The data prove that one factor caused the other.",
                    "The data demonstrate that there is no association.", "The link can be treated as an established mechanism."),
            },
            new[] {
                Listen("placement-c2-1", "Что собеседник считает результатом переговоров?",
                    "Стало ясно, какие вопросы другая сторона отказывается обсуждать", "Стороны согласились обсуждать все спорные вопросы",
                    "Стороны заключили предварительную сделку", "Стало ясно, кто возглавит следующий раунд"),
                Dialogue("Редактор: “Your response is accurate, but it gives short shrift to the strongest objection.” Ты хочешь признать замечание и уточнить, как переработать текст.",
                    "Fair point. Would a fuller treatment of the objection address your concern?",
                    "Then I’ll omit the objection altogether to keep the response accurate.",
                    "Since the response is accurate, the objection must be beside the point.",
                    "You’ve confirmed that the objection already receives enough attention."),
                Listen("placement-c2-2", "Как слушатели, скорее всего, поняли слова председателя?", "Как дипломатический отказ",
                    "Как обещание вернуться с одобрением", "Как просьбу о дополнительных документах", "Как приглашение немедленно проголосовать"),
                Arrange("«Лишь с оговоркой она согласилась подписать заявление». Начни с Only with.",
                    "Only with that caveat did she agree to sign the statement."),
            },
        };

        public static readonly PlacementQuestion[][] ByLevel = {
            new[] {
                Grammar("My brother _____ a student.", "is", "am", "are", "be"),
                Grammar("Emma _____ tea every morning.", "drinks", "drink", "drinking", "to drink"),
                Vocabulary("At a café: “A glass of water, _____.”", "Выбери вежливое завершение просьбы.",
                    "please", "goodbye", "again", "tomorrow"),
                Reading("The museum is closed on Mondays. It opens at ten on Tuesday.", "When can you visit the museum?",
                    "Tuesday at ten", "Monday at ten", "Monday evening", "Tuesday at eight"),
                Reading("Nina has a small bag. Her keys are in the bag, and her phone is on the table.", "Where are Nina’s keys?",
                    "In the bag", "On the table", "Under the table", "In her hand"),
                Grammar("There _____ two chairs in the kitchen.", "are", "is", "am", "be"),
                Vocabulary("I go to work by _____. It stops near my house.", "Какое слово описывает транспорт?",
                    "bus", "chair", "window", "kitchen"),
            },
            new[] {
                Grammar("We _____ a new jacket yesterday.", "bought", "buy", "buyed", "are buying"),
                Grammar("Have we got _____ bread for breakfast?", "any", "many", "a few", "an"),
                Vocabulary("These shoes are too small. Can I _____ a larger pair?", "Выбери выражение для примерки одежды.",
                    "try on", "turn on", "give up", "look after"),
                Reading("The 9:15 train has been cancelled. Tickets for it are valid on the next train, which leaves at 9:45.",
                    "What can a passenger with a 9:15 ticket do?", "Take the 9:45 train with the same ticket",
                    "Take the 9:15 train from another platform", "Buy a new ticket for the 9:45 train", "Only use the ticket tomorrow"),
                Reading("Tom wanted to meet Sara on Friday, but she was working late. They agreed to have lunch together on Saturday.",
                    "Why did they change the day?", "Sara was working late on Friday", "Tom was busy on Saturday",
                    "They wanted dinner instead", "The café was closed on Saturday"),
                Grammar("This exercise is _____ than the last one.", "easier", "easy", "easiest", "most easy"),
                Vocabulary("“Here is your change,” said the shop assistant.", "What did the assistant give back?",
                    "Money left over after the payment", "A different item of clothing", "A gift for the customer", "A new list of prices"),
            },
            new[] {
                Grammar("I _____ Maya since we were at school.", "have known", "know", "knew", "am knowing"),
                Grammar("If I finish early, I _____ you at the station.", "will meet", "would have met", "met", "have met"),
                Vocabulary("The deadline is next week, but we can’t put off the decision for much longer.", "What does “put off” mean?",
                    "Delay", "Announce", "Reverse", "Share"),
                Reading("I was going to cycle to work, but the weather forecast changed my mind. I took the bus. On the way home, it was sunny, so I decided to walk.",
                    "What did the writer do on the way home?", "Walked", "Cycled", "Took the bus", "Stayed at work"),
                Reading("The workshop usually finishes at four. This week, the first session will be shorter so that participants can spend more time on their group projects.",
                    "Why is the first session shorter this week?", "To leave more time for group projects", "To finish the whole workshop early",
                    "To give participants a longer lunch break", "To let more people join the session"),
                Grammar("I don’t mind _____ for a few minutes.", "waiting", "wait", "to waiting", "waited"),
                Vocabulary("Marta used to work from home, but her new job requires her to be in the office most days.",
                    "What is true about Marta now?", "She goes to the office most days", "She still works from home every day",
                    "She has stopped working", "She is looking for a new job"),
            },
            new[] {
                Grammar("If we had checked the figures, we _____ the mistake before the meeting.", "would have noticed",
                    "will notice", "had noticed", "would notice"),
                Grammar("Nora denied _____ the confidential file.", "having shared", "to share", "had shared", "have shared"),
                Vocabulary("The cheaper system is much faster to install, but it requires more maintenance. That’s the main trade-off.",
                    "What is “the trade-off” here?", "Gaining speed at the cost of more maintenance", "Paying more to gain easier installation",
                    "Choosing two systems with identical costs", "Avoiding installation by cancelling maintenance"),
                Reading("The pilot project reduced waiting times in the first month. However, the report warns that demand was unusually low during that period, and recommends running the trial for another quarter.",
                    "Why does the report recommend a longer trial?", "The early results may not reflect normal demand",
                    "Waiting times became longer in the first month", "The team forgot to record the waiting times",
                    "The pilot project was never started"),
                Reading("The council approved more bus services, although several members questioned whether ticket revenue would cover the additional cost.",
                    "Which statement captures the decision and the concern?", "The services were approved despite uncertainty about funding",
                    "The plan was rejected because ticket sales had fallen", "Everyone agreed the service would pay for itself",
                    "Ticket prices were raised before the vote"),
                Grammar("The new rules are expected _____ into force next month.", "to come", "coming", "come", "having come"),
                Vocabulary("The manual tells you how to prevent the error. This workaround only gets the program running again.",
                    "What does the workaround do?", "Provides a temporary way around the problem", "Stops the underlying error permanently",
                    "Replaces the program with a new one", "Makes the manual unnecessary"),
            },
            new[] {
                Grammar("Only after the interviews _____ how misleading the original figures had been.", "did the team realise",
                    "the team realised", "had the team realise", "the team did realised"),
                Grammar("_____ for the contingency fund, the project would have stalled.", "Had it not been",
                    "Were it had not", "If it would not be", "Should it not have"),
                Vocabulary("The author acknowledges differences in the samples but stops short of claiming that they invalidate the findings.",
                    "What does the author do?", "Recognises a limitation without drawing a stronger conclusion",
                    "Argues that the differences invalidate the findings", "Denies that the two samples differ at all",
                    "Treats the findings as proof that the samples match"),
                Reading("The new policy is often presented as a way to increase flexibility. In practice, employees largely swap one kind of constraint for another: they gain freedom over where they work, but their hours are tracked more closely.",
                    "What is the writer’s main point?", "Flexibility in one area comes with tighter control in another",
                    "Employees would rather work in the office", "The policy gives employees complete autonomy",
                    "The policy was introduced to reduce working hours"),
                Reading("The report does not dispute that spending fell. Its objection is to the inference that the department became more efficient, since several responsibilities were transferred elsewhere at the same time.",
                    "Which inference does the report challenge?", "That lower spending demonstrates greater efficiency",
                    "That the department spent less than before", "That some responsibilities moved to another department",
                    "That the transfer and the spending reduction happened together"),
                Grammar("So little _____ about the long-term effects that a firm recommendation would be premature.",
                    "is known", "known is", "does know", "has known"),
                Vocabulary("“This is not an entirely unwelcome outcome,” she remarked.", "What does her wording suggest?",
                    "A cautious or qualified welcome", "A firm rejection", "Complete indifference", "Unreserved enthusiasm"),
            },
            new[] {
                Grammar("The panel requested that every conflicting account _____ before the decision was made.",
                    "be examined", "was examining", "had examined", "would examine"),
                Grammar("The report’s greatest strength is _____ it leaves unsaid as in what it states explicitly.",
                    "as much in what", "what as much in", "as much in that", "more in what"),
                Vocabulary("Its tone was ostensibly conciliatory, yet the last paragraph quietly shifted responsibility back to the reader.",
                    "What does “ostensibly” imply here?", "The conciliatory tone may have been only an appearance",
                    "The reader openly rejected a genuine apology", "The tone became increasingly friendly",
                    "The writer unintentionally sounded conciliatory"),
                Reading("The ordinance was defended as a modest administrative correction. Its opponents did not deny its limited immediate effects; what alarmed them was the precedent that a change of this kind could be made without consultation.",
                    "What, precisely, were the opponents objecting to?", "The future latitude implied by the process used",
                    "The scale of the ordinance’s immediate consequences", "The claim that the ordinance was administrative",
                    "The time taken to consult on a later proposal"),
                Reading("When pressed to offer a verdict, the reviewer conceded that the adaptation was faithful, a quality she elsewhere called “the least demanding of virtues”.",
                    "How should the concession be read?", "As grudging praise that carries an implied reservation",
                    "As full approval based on a quality she values highly", "As a claim that the adaptation departs from its source",
                    "As a refusal to identify any quality in the adaptation"),
                Grammar("Rarely _____ so much weight been placed on so slender a piece of evidence.",
                    "has", "is", "does", "was"),
                Vocabulary("The witness provided an equivocal statement whose wording left room for both interpretations.",
                    "Which alternative preserves the meaning and register of “equivocal”?",
                    "Open to more than one interpretation", "Firmly and explicitly in favour", "Erroneous because of a factual mix-up",
                    "Detailed enough to settle the dispute"),
            },
        };
    }

    internal sealed class PlacementSession
    {
        private readonly List<ScheduledQuestion> schedule = new List<ScheduledQuestion>();
        private readonly PlacementStageScore[] stages;
        private readonly Dictionary<string, PlacementSkillScore> skills = new Dictionary<string, PlacementSkillScore>();
        private readonly List<PlacementMistake> mistakes = new List<PlacementMistake>();
        private readonly Random random;

        private sealed class ScheduledQuestion
        {
            public readonly int Rank;
            public readonly PlacementQuestion Question;

            public ScheduledQuestion(int rank, PlacementQuestion question)
            {
                Rank = rank;
                Question = question;
            }
        }

        public PlacementResult Result { get; private set; }
        public int Answered { get; private set; }
        public int Total { get { return schedule.Count; } }
        public PlacementQuestion Current { get { return Result == null ? schedule[Answered].Question : null; } }
        public string CurrentLevel { get { return Result == null ? stages[schedule[Answered].Rank].Level : Result.Level; } }
        public int CurrentStageNumber { get { return Result == null ? schedule[Answered].Rank + 1 : stages.Length; } }
        public int TotalStages { get { return stages.Length; } }
        public int QuestionInStage { get { return Result == null ? stages[schedule[Answered].Rank].Total : 0; } }
        public int QuestionsPerStage { get { return 5; } }
        public string[] Choices { get; private set; }

        public PlacementSession(Random random)
        {
            this.random = random;
            stages = CourseLevel.All.Select(level => new PlacementStageScore { Level = level.Id }).ToArray();
            for (int rank = 0; rank < stages.Length; rank++)
            {
                var existing = PlacementQuestion.ByLevel[rank];
                var activities = PlacementQuestion.Activities[rank];
                var stageQuestions = new[] {
                    existing[random.Next(2)],
                    activities[1],
                    activities[random.Next(2) * 2],
                    existing[2],
                    existing[3 + random.Next(2)]
                };
                for (int index = stageQuestions.Length - 1; index > 0; index--)
                {
                    int other = random.Next(index + 1);
                    var item = stageQuestions[index];
                    stageQuestions[index] = stageQuestions[other];
                    stageQuestions[other] = item;
                }
                Add(rank, stageQuestions);
            }
            ShuffleCurrentChoices();
        }

        private void Add(int rank, params PlacementQuestion[] questions)
        {
            foreach (var question in questions) schedule.Add(new ScheduledQuestion(rank, question));
        }

        public void Answer(int index)
        {
            if (Result != null || index < -1 || index >= Choices.Length) return;
            if (index >= 0 && Current.Tokens != null) return;
            string given = index >= 0 ? Choices[index] : null;
            Score(index >= 0 && Choices[index] == Current.CorrectAnswer, given);
        }

        public void AnswerOrder(int[] indices)
        {
            if (Result != null || Current.Tokens == null || indices.Length != Choices.Length ||
                indices.Any(index => index < 0 || index >= Choices.Length) || indices.Distinct().Count() != Choices.Length) return;
            var picked = indices.Select(index => Choices[index]).ToArray();
            Score(picked.SequenceEqual(Current.Tokens), string.Join(" ", picked));
        }

        private void Score(bool correct, string userAnswer)
        {
            int rank = schedule[Answered].Rank;
            var stage = stages[rank];
            var question = Current;
            stage.Total++;
            if (correct) stage.Correct++;
            else
            {
                mistakes.Add(new PlacementMistake
                {
                    Level = stage.Level,
                    Skill = question.Skill,
                    Context = question.Context,
                    Prompt = question.Prompt,
                    Audio = question.Audio,
                    UserAnswer = userAnswer,
                    CorrectAnswer = question.CorrectAnswer
                });
            }
            PlacementSkillScore skill;
            if (!skills.TryGetValue(question.Skill, out skill))
            {
                skill = new PlacementSkillScore { Name = question.Skill };
                skills.Add(skill.Name, skill);
            }
            skill.Total++;
            if (correct) skill.Correct++;
            Answered++;

            bool stageFinished = stage.Total == QuestionsPerStage || Answered == schedule.Count;
            if (stageFinished)
            {
                int cumulativeCorrect = 0;
                int cumulativeTotal = 0;
                for (int i = 0; i <= rank; i++)
                {
                    cumulativeCorrect += stages[i].Correct;
                    cumulativeTotal += stages[i].Total;
                }
                int minimum = stage.Level == "C2" ? 4 : 3;
                stage.Passed = stage.Correct >= minimum && cumulativeCorrect * 4 >= cumulativeTotal * 3;
                if (!stage.Passed || Answered == schedule.Count)
                {
                    int passedLevels = 0;
                    foreach (var score in stages)
                    {
                        if (!score.Passed) break;
                        passedLevels++;
                    }
                    Result = new PlacementResult
                    {
                        Level = CourseLevel.All[Math.Max(0, passedLevels - 1)].Id,
                        Stages = stages,
                        Skills = skills.Values.ToArray(),
                        Mistakes = mistakes.ToArray()
                    };
                    Choices = new string[0];
                    return;
                }
            }
            ShuffleCurrentChoices();
        }

        private void ShuffleCurrentChoices()
        {
            var source = Current.Tokens ?? Current.Choices;
            Choices = source.ToArray();
            for (int index = Choices.Length - 1; index > 0; index--)
            {
                int other = random.Next(index + 1);
                string text = Choices[index];
                Choices[index] = Choices[other];
                Choices[other] = text;
            }
            if (Current.Tokens != null && Choices.SequenceEqual(source))
            {
                Choices[0] = source[1];
                Choices[1] = source[0];
            }
        }
    }
}
