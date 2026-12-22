using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;

namespace Wordspace
{
    internal sealed class TopicLink
    {
        public string word { get; set; }
        public string en { get; set; }
        public string ru { get; set; }
        public string root { get; set; }
        public string previous { get; set; }
    }

    internal sealed class TopicData
    {
        public string id { get; set; }
        public string title { get; set; }
        public string level { get; set; }
        public string theme { get; set; }
        public string icon { get; set; }
        public string description { get; set; }
        public TopicLink link { get; set; }
        public string[][] words { get; set; }
    }

    internal sealed class Topic
    {
        public readonly string Id;
        public readonly string Title;
        public readonly string Level;
        public readonly string Theme;
        public readonly string Icon;
        public readonly string Description;
        public readonly TopicLink Link;
        public readonly Word[] Words;

        public Topic(TopicData data)
        {
            Id = data.id;
            Title = data.title;
            Level = data.level;
            Theme = data.theme;
            Icon = data.icon;
            Description = data.description;
            Link = data.link;
            Words = data.words.Select(entry => new Word(this, entry)).ToArray();
        }
    }

    internal sealed class Word
    {
        public readonly Topic Topic;
        public readonly string Id;
        public readonly string English;
        public readonly string Russian;
        public readonly string Example;
        public readonly string ExampleTranslation;

        public Word(Topic topic, string[] data)
        {
            Topic = topic;
            English = data[0];
            Id = English.Replace(' ', '-');
            Russian = data[1];
            Example = data[2];
            ExampleTranslation = data[3];
        }
    }

    internal sealed class Catalog
    {
        public readonly Topic[] Topics;
        public readonly Word[] Words;

        public Catalog()
        {
            using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("Wordspace.words"))
            using (var reader = new StreamReader(stream, Encoding.UTF8))
            {
                var data = new JavaScriptSerializer().Deserialize<TopicData[]>(reader.ReadToEnd());
                Topics = data.Select(topic => new Topic(topic)).ToArray();
            }
            Words = Topics.SelectMany(topic => topic.Words).ToArray();
        }

        public Word WordOfDay(DateTime today, string level)
        {
            var words = Words.Where(word => word.Topic.Level == level).ToArray();
            return words[(today.Date - new DateTime(2000, 1, 1)).Days % words.Length];
        }
    }

    internal sealed class CourseLevel
    {
        public readonly string Id;
        public readonly string Title;
        public readonly string Description;
        public readonly string Theme;
        public readonly int Rank;
        public readonly int LessonPoints;
        public readonly int AnswerPoints;

        private CourseLevel(string id, string title, string description, string theme, int rank, int lessonPoints)
        {
            Id = id;
            Title = title;
            Description = description;
            Theme = theme;
            Rank = rank;
            LessonPoints = lessonPoints;
            AnswerPoints = rank + 2;
        }

        public static readonly CourseLevel[] All = {
            new CourseLevel("A1", "Начальный", "Знаю отдельные слова и простые фразы.", "mint", 0, 10),
            new CourseLevel("A2", "Базовый", "Могу объясниться в знакомых ситуациях.", "peach", 1, 12),
            new CourseLevel("B1", "Средний", "Рассказываю о планах, работе и впечатлениях.", "blue", 2, 15),
            new CourseLevel("B2", "Выше среднего", "Поддерживаю разговор и аргументирую мнение.", "violet", 3, 18),
            new CourseLevel("C1", "Продвинутый", "Понимаю сложные тексты и выражаюсь точно.", "pink", 4, 22),
            new CourseLevel("C2", "Владение в совершенстве", "Улавливаю тон, идиомы и тонкие оттенки.", "yellow", 5, 25),
        };

        public static CourseLevel Find(string id)
        {
            return All.FirstOrDefault(level => level.Id == id);
        }

        public static CourseLevel Next(string id)
        {
            var current = Find(id);
            if (current == null) return null;
            int idx = Array.IndexOf(All, current);
            return idx >= 0 && idx + 1 < All.Length ? All[idx + 1] : null;
        }
    }

    internal sealed class Reward
    {
        public readonly int Points;
        public readonly string Title;
        public readonly string Icon;
        public readonly string Theme;

        private Reward(int points, string title, string icon, string theme)
        {
            Points = points;
            Title = title;
            Icon = icon;
            Theme = theme;
        }

        public static readonly Reward[] All = {
            new Reward(25, "Первый полёт", "plane", "mint"),
            new Reward(75, "На орбите", "orbit", "violet"),
            new Reward(150, "Исследователь", "globe", "blue"),
            new Reward(300, "Звёздный словарь", "sparkle", "pink"),
            new Reward(600, "Мастер Wordspace", "trophy", "yellow"),
            new Reward(1200, "Легенда орбиты", "bolt", "mint"),
            new Reward(2000, "Навигатор смыслов", "target", "blue"),
            new Reward(3000, "Голос галактики", "message", "pink"),
            new Reward(5000, "Командор Wordspace", "flame", "yellow"),
        };
    }

    internal enum WordStatus { New, Seen, Due, Mastered }

    public sealed class WordProgress
    {
        public int Level { get; set; }
        public string Due { get; set; }
        public bool Difficult { get; set; }
    }

    public sealed class CloudWordState
    {
        public int level { get; set; }
        public string due { get; set; }
        public bool difficult { get; set; }
    }

    public sealed class CloudProgressDto
    {
        public Dictionary<string, CloudWordState> words { get; set; }
        public Dictionary<string, int> days { get; set; }
        public string[] favorites { get; set; }
        public string[] completedTopics { get; set; }
        public string[] passedExams { get; set; }
        public string level { get; set; }
        public string maxUnlockedLevel { get; set; }
        public int answers { get; set; }
        public int correct { get; set; }
        public int dialogueReplies { get; set; }
        public int dailyGoal { get; set; }
        public bool autoSpeak { get; set; }
        public string theme { get; set; }
        public bool guideDone { get; set; }
    }

    public sealed class CloudProgressEnvelope
    {
        public int revision { get; set; }
        public long updatedAt { get; set; }
        public CloudProgressDto progress { get; set; }
        public string error { get; set; }
    }

    public sealed class ProgressData
    {
        public Dictionary<string, WordProgress> Words { get; set; }
        public Dictionary<string, int> Days { get; set; }
        public int Xp { get; set; }
        public int Version { get; set; }
        public PlacementResult Placement { get; set; }
        public int Points { get; set; }
        public int DialogueReplies { get; set; }
        public TrophyWallet Wallet { get; set; }
        public string AccountEmail { get; set; }
        public bool EmailVerified { get; set; }
        public long SessionExpires { get; set; }
        public string RankingId { get; set; }
        public string RankingToken { get; set; }
        public string EncryptedRankingToken { get; set; }
        public string RankingName { get; set; }
        public int NicknameChanges { get; set; }
        public bool GuideCompleted { get; set; }
        public List<string> CompletedTopics { get; set; }
        public List<string> PassedLevelExams { get; set; }
        public List<string> Favorites { get; set; }
        public bool AutoPronounce { get; set; }
        public string SelectedLevel { get; set; }
        public string ThemeId { get; set; }
        public int DailyGoalCount { get; set; }
        public int SpeechRate { get; set; }
        public int Correct { get; set; }
        public int Answers { get; set; }
        public int ProgressRevision { get; set; }
        public bool ProgressDirty { get; set; }

        public ProgressData()
        {
            Wallet = new TrophyWallet();
            Words = new Dictionary<string, WordProgress>(StringComparer.Ordinal);
            Days = new Dictionary<string, int>(StringComparer.Ordinal);
            CompletedTopics = new List<string>();
            PassedLevelExams = new List<string>();
            Favorites = new List<string>();
            ThemeId = "violet";
            DailyGoalCount = 12;
            SpeechRate = -1;
        }
    }

    internal sealed partial class LearningProgress
    {
        private static readonly int[] Intervals = { 0, 1, 3, 7, 14, 30 };

        private readonly string filePath;
        private readonly Func<DateTime> clock;
        private readonly JavaScriptSerializer json = new JavaScriptSerializer();
        public ProgressData Data { get; private set; }
        public const int DailyGoal = 12;
        public const int RenameCostPoints = 100;
        public bool Saved { get; private set; }
        public event Action ScoreOrLevelChanged;
        public event Action ProgressChanged;
        public event Action<Reward> RewardUnlocked;
        public event Action<int, int> PointsEarned;
        public DateTime Today { get { return clock().Date; } }
        public CourseLevel Level { get { return Data.Placement == null ? null : CourseLevel.Find(Data.Placement.Level); } }
        public int NextRenameCost { get { return Data.NicknameChanges > 0 ? RenameCostPoints : 0; } }
        public bool CanAffordRename { get { return Balance >= NextRenameCost; } }
        public int MaxUnlockedRank
        {
            get
            {
                int rank = Level != null ? Level.Rank : 0;
                if (Data.PassedLevelExams != null)
                {
                    foreach (var passedId in Data.PassedLevelExams)
                    {
                        var lvl = CourseLevel.Find(passedId);
                        if (lvl != null) rank = Math.Max(rank, Math.Min(CourseLevel.All.Length - 1, lvl.Rank + 1));
                    }
                }
                return rank;
            }
        }
        public CourseLevel MaxUnlockedLevel { get { return CourseLevel.All[MaxUnlockedRank]; } }
        public bool IsLevelUnlocked(string levelId)
        {
            var lvl = CourseLevel.Find(levelId);
            return lvl != null && lvl.Rank <= MaxUnlockedRank;
        }

        public LearningProgress(string filePath, Func<DateTime> clock)
        {
            this.filePath = filePath;
            this.clock = clock;
            Data = Read();
            if (Data.Wallet == null) Data.Wallet = new TrophyWallet();
            if (Data.CompletedTopics == null) Data.CompletedTopics = new List<string>();
            if (Data.PassedLevelExams == null) Data.PassedLevelExams = new List<string>();
            if (Data.Favorites == null) Data.Favorites = new List<string>();
            if (Data.Version < 2)
            {
                Data.Points = Math.Max(Data.Points, Data.Xp);
                Data.Version = 2;
            }
            Saved = true;
        }

        private static readonly byte[] TokenEntropy = Encoding.UTF8.GetBytes("Wordspace.RankingToken.v1");

        private static string EncryptToken(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return null;
            try
            {
                return Convert.ToBase64String(ProtectedData.Protect(Encoding.UTF8.GetBytes(raw), TokenEntropy, DataProtectionScope.CurrentUser));
            }
            catch (CryptographicException) { return null; }
        }

        private static string DecryptToken(string encrypted)
        {
            if (string.IsNullOrEmpty(encrypted)) return null;
            try
            {
                return Encoding.UTF8.GetString(ProtectedData.Unprotect(Convert.FromBase64String(encrypted), TokenEntropy, DataProtectionScope.CurrentUser));
            }
            catch (CryptographicException) { return null; }
            catch (FormatException) { return null; }
        }

        private ProgressData Read()
        {
            if (!File.Exists(filePath)) return new ProgressData();
            try
            {
                var loaded = json.Deserialize<ProgressData>(File.ReadAllText(filePath));
                if (loaded != null && loaded.Words != null && loaded.Days != null)
                {
                    if (!string.IsNullOrEmpty(loaded.EncryptedRankingToken))
                    {
                        var decrypted = DecryptToken(loaded.EncryptedRankingToken);
                        if (!string.IsNullOrEmpty(decrypted)) loaded.RankingToken = decrypted;
                        loaded.EncryptedRankingToken = null;
                    }
                    if (!string.IsNullOrEmpty(loaded.RankingToken) && !Regex.IsMatch(loaded.RankingToken, @"\A[0-9a-f]{64}\z"))
                        loaded.RankingToken = null;
                    return loaded;
                }
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
            catch (ArgumentException) { }
            catch (InvalidOperationException) { }
            return new ProgressData();
        }

        private static string Key(DateTime date)
        {
            return date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }

        public int ActivityOn(DateTime day)
        {
            int count;
            return Data.Days.TryGetValue(Key(day), out count) ? count : 0;
        }

        public int TodayCount { get { return ActivityOn(Today); } }

        public int CurrentStreak()
        {
            int streak = 0;
            DateTime cursor = ActivityOn(Today) > 0 ? Today : Today.AddDays(-1);
            while (ActivityOn(cursor) > 0)
            {
                streak++;
                cursor = cursor.AddDays(-1);
            }
            return streak;
        }

        public bool IsFavorite(Word word)
        {
            return word != null && Data.Favorites != null && Data.Favorites.Contains(word.Id);
        }

        public bool ToggleFavorite(Word word)
        {
            if (word == null) return false;
            if (Data.Favorites == null) Data.Favorites = new List<string>();
            bool added;
            if (Data.Favorites.Contains(word.Id))
            {
                Data.Favorites.Remove(word.Id);
                added = false;
            }
            else
            {
                Data.Favorites.Add(word.Id);
                added = true;
            }
            Save();
            return added;
        }

        public int Goal { get { return Data.DailyGoalCount > 0 ? Data.DailyGoalCount : DailyGoal; } }

        public string ActiveThemeId { get { return string.IsNullOrEmpty(Data.ThemeId) ? "violet" : Data.ThemeId; } }

        public int ActiveSpeechRate { get { return Data.SpeechRate < -5 || Data.SpeechRate > 5 ? -1 : Data.SpeechRate; } }

        public void SetAutoPronounce(bool enabled)
        {
            Data.AutoPronounce = enabled;
            Save();
        }

        public void SetSelectedLevel(string levelId)
        {
            Data.SelectedLevel = levelId;
            Save();
        }

        public void SetTheme(string themeId)
        {
            Data.ThemeId = string.IsNullOrEmpty(themeId) ? "violet" : themeId;
            Save();
        }

        public void SetDailyGoal(int count)
        {
            Data.DailyGoalCount = Math.Max(3, Math.Min(100, count));
            Save();
        }

        public void SetSpeechRate(int rate)
        {
            Data.SpeechRate = Math.Max(-4, Math.Min(4, rate));
            Save();
        }

        public void RecordPlacement(PlacementResult result)
        {
            Data.Placement = result;
            if (result != null) Data.SelectedLevel = result.Level;
            Save();
            NotifyScoreOrLevelChanged();
        }

        public bool HasSeen(Word word)
        {
            return Data.Words.ContainsKey(word.Id);
        }

        public bool IsDifficult(Word word)
        {
            WordProgress state;
            return Data.Words.TryGetValue(word.Id, out state) && state != null && state.Difficult;
        }

        public bool IsMastered(Word word)
        {
            WordProgress state;
            return Data.Words.TryGetValue(word.Id, out state) && state != null && state.Level >= 3;
        }

        public WordStatus Status(Word word)
        {
            WordProgress state;
            if (!Data.Words.TryGetValue(word.Id, out state) || state == null) return WordStatus.New;
            if (string.CompareOrdinal(state.Due, Key(Today)) <= 0) return WordStatus.Due;
            return state.Level >= 3 ? WordStatus.Mastered : WordStatus.Seen;
        }

        public void CompleteCard(Word word, bool difficult)
        {
            WordProgress state;
            bool seen = Data.Words.TryGetValue(word.Id, out state) && state != null;
            if (!seen || difficult || state.Difficult)
            {
                Data.Words[word.Id] = new WordProgress
                {
                    Level = seen && !difficult ? Math.Max(1, state.Level) : 0,
                    Difficult = difficult,
                    Due = Key(Today.AddDays(difficult ? 0 : 1))
                };
            }
            RecordActivity(0);
        }

        public int FinishLesson(Topic topic)
        {
            if (Data.CompletedTopics.Contains(topic.Id) || topic.Words.Any(word => !HasSeen(word))) return 0;
            int prev = Data.Points;
            int points = CourseLevel.Find(topic.Level).LessonPoints;
            Data.CompletedTopics.Add(topic.Id);
            Data.Points += points;
            Save();
            CheckRewards(prev);
            NotifyScoreOrLevelChanged();
            return points;
        }

        public bool IsLevelLessonsComplete(Catalog catalog, string levelId)
        {
            if (catalog == null || string.IsNullOrEmpty(levelId)) return false;
            var levelTopics = catalog.Topics.Where(topic => topic.Level == levelId).ToArray();
            return levelTopics.Length > 0 && levelTopics.All(topic => topic.Words.All(HasSeen));
        }

        public bool IsLevelExamPassed(string levelId)
        {
            return !string.IsNullOrEmpty(levelId) && Data.PassedLevelExams != null && Data.PassedLevelExams.Contains(levelId);
        }

        public int RecordLevelExamPassed(string levelId)
        {
            var level = CourseLevel.Find(levelId);
            if (level == null) return 0;
            if (Data.PassedLevelExams == null) Data.PassedLevelExams = new List<string>();
            if (Data.PassedLevelExams.Contains(levelId)) return 0;
            int prev = Data.Points;
            Data.PassedLevelExams.Add(levelId);
            int bonus = level.LessonPoints * 3;
            Data.Points += bonus;
            Save();
            CheckRewards(prev);
            NotifyScoreOrLevelChanged();
            return bonus;
        }

        public CourseLevel AdvanceFromLevel(string levelId)
        {
            var next = CourseLevel.Next(levelId);
            if (next == null) return null;
            Data.SelectedLevel = next.Id;
            if (Data.Placement != null)
            {
                var placed = CourseLevel.Find(Data.Placement.Level);
                if (placed == null || placed.Rank < next.Rank) Data.Placement.Level = next.Id;
            }
            Save();
            NotifyScoreOrLevelChanged();
            return next;
        }

        public int Answer(Word word, bool correct, int streakBonus = 0, int hintsUsed = 0, bool exam = false)
        {
            WordProgress past;
            Data.Words.TryGetValue(word.Id, out past);
            int level = correct ? Math.Min(Math.Max(0, past == null ? 0 : past.Level) + 1, Intervals.Length - 1) : 0;
            if (exam && correct && hintsUsed == 0) level = Math.Max(3, level);
            Data.Words[word.Id] = new WordProgress
            {
                Level = level,
                Difficult = !correct,
                Due = Key(Today.AddDays(Intervals[level]))
            };
            Data.Answers++;
            if (correct) Data.Correct++;
            int points = 0;
            if (correct)
            {
                int basePoints = CourseLevel.Find(word.Topic.Level).AnswerPoints;
                if (hintsUsed > 0)
                    points = Math.Max(1, (int)Math.Floor(basePoints / Math.Pow(2, hintsUsed)));
                else
                    points = basePoints + Math.Max(0, streakBonus);
            }
            RecordActivity(points);
            return points;
        }

        public int ScoreDialogue(CourseLevel level, int correctness)
        {
            int score = Math.Max(0, Math.Min(3, correctness));
            int points = score == 0 ? 0 : score + level.Rank;
            Data.DialogueReplies++;
            RecordActivity(points);
            return points;
        }

        private static string RandomHex(int byteCount)
        {
            var bytes = new byte[byteCount];
            using (var rng = new RNGCryptoServiceProvider())
                rng.GetBytes(bytes);
            return BitConverter.ToString(bytes).Replace("-", "").ToLowerInvariant();
        }

        public bool HasAnyStudyData()
        {
            return (Data.Words != null && Data.Words.Count > 0) ||
                (Data.Favorites != null && Data.Favorites.Count > 0) ||
                (Data.PassedLevelExams != null && Data.PassedLevelExams.Count > 0) ||
                (Data.CompletedTopics != null && Data.CompletedTopics.Count > 0) ||
                (Data.Days != null && Data.Days.Count > 0);
        }

        public CloudProgressDto BuildCloudProgressDto()
        {
            var wordsOut = new Dictionary<string, CloudWordState>(StringComparer.Ordinal);
            if (Data.Words != null)
            {
                foreach (var kv in Data.Words)
                {
                    if (string.IsNullOrEmpty(kv.Key) || kv.Value == null) continue;
                    wordsOut[kv.Key] = new CloudWordState
                    {
                        level = kv.Value.Level,
                        due = string.IsNullOrEmpty(kv.Value.Due) ? "1970-01-01" : kv.Value.Due,
                        difficult = kv.Value.Difficult
                    };
                }
            }
            string activeLvl = !string.IsNullOrEmpty(Data.SelectedLevel) && CourseLevel.Find(Data.SelectedLevel) != null
                ? Data.SelectedLevel
                : (Level != null ? Level.Id : "");
            return new CloudProgressDto
            {
                words = wordsOut,
                days = Data.Days != null ? new Dictionary<string, int>(Data.Days, StringComparer.Ordinal) : new Dictionary<string, int>(StringComparer.Ordinal),
                favorites = Data.Favorites != null ? Data.Favorites.ToArray() : new string[0],
                completedTopics = Data.CompletedTopics != null ? Data.CompletedTopics.ToArray() : new string[0],
                passedExams = Data.PassedLevelExams != null ? Data.PassedLevelExams.ToArray() : new string[0],
                level = activeLvl,
                maxUnlockedLevel = MaxUnlockedLevel != null ? MaxUnlockedLevel.Id : activeLvl,
                answers = Math.Max(0, Data.Answers),
                correct = Math.Max(0, Math.Min(Data.Answers, Data.Correct)),
                dialogueReplies = Math.Max(0, Data.DialogueReplies),
                dailyGoal = Goal,
                autoSpeak = Data.AutoPronounce,
                theme = ActiveThemeId,
                guideDone = Data.GuideCompleted
            };
        }

        public bool ApplyCloudProgress(CloudProgressDto cloud, int revision)
        {
            if (cloud == null) return false;
            var wordsOut = new Dictionary<string, WordProgress>(StringComparer.Ordinal);
            if (cloud.words != null)
            {
                foreach (var kv in cloud.words)
                {
                    if (string.IsNullOrEmpty(kv.Key) || kv.Value == null) continue;
                    wordsOut[kv.Key] = new WordProgress
                    {
                        Level = Math.Max(0, Math.Min(10, kv.Value.level)),
                        Due = string.IsNullOrEmpty(kv.Value.due) ? "1970-01-01" : kv.Value.due,
                        Difficult = kv.Value.difficult
                    };
                }
            }
            Data.Words = wordsOut;
            Data.Days = cloud.days != null ? new Dictionary<string, int>(cloud.days, StringComparer.Ordinal) : new Dictionary<string, int>(StringComparer.Ordinal);
            Data.Favorites = cloud.favorites != null ? cloud.favorites.Where(s => !string.IsNullOrEmpty(s)).Distinct(StringComparer.Ordinal).ToList() : new List<string>();
            Data.CompletedTopics = cloud.completedTopics != null ? cloud.completedTopics.Where(s => !string.IsNullOrEmpty(s)).Distinct(StringComparer.Ordinal).ToList() : new List<string>();
            Data.PassedLevelExams = cloud.passedExams != null ? cloud.passedExams.Where(s => CourseLevel.Find(s) != null).Distinct(StringComparer.Ordinal).ToList() : new List<string>();
            if (!string.IsNullOrEmpty(cloud.level) && CourseLevel.Find(cloud.level) != null)
                Data.SelectedLevel = cloud.level;
            string placementLvl = !string.IsNullOrEmpty(cloud.maxUnlockedLevel) && CourseLevel.Find(cloud.maxUnlockedLevel) != null
                ? cloud.maxUnlockedLevel
                : (!string.IsNullOrEmpty(cloud.level) && CourseLevel.Find(cloud.level) != null ? cloud.level : "");
            if (!string.IsNullOrEmpty(placementLvl))
            {
                if (Data.Placement == null) Data.Placement = new PlacementResult { Level = placementLvl };
                else
                {
                    var curPl = CourseLevel.Find(Data.Placement.Level);
                    var nextPl = CourseLevel.Find(placementLvl);
                    if (curPl == null || (nextPl != null && nextPl.Rank > curPl.Rank))
                        Data.Placement.Level = placementLvl;
                }
            }
            if (cloud.answers > Data.Answers) Data.Answers = cloud.answers;
            if (cloud.correct > Data.Correct) Data.Correct = Math.Min(Data.Answers, cloud.correct);
            if (cloud.dialogueReplies > Data.DialogueReplies) Data.DialogueReplies = cloud.dialogueReplies;
            if (cloud.dailyGoal >= 3 && cloud.dailyGoal <= 100) Data.DailyGoalCount = cloud.dailyGoal;
            Data.AutoPronounce = cloud.autoSpeak;
            if (!string.IsNullOrEmpty(cloud.theme)) Data.ThemeId = cloud.theme;
            if (cloud.guideDone) Data.GuideCompleted = true;
            if (revision > Data.ProgressRevision) Data.ProgressRevision = revision;
            Data.ProgressDirty = false;
            Save(false);
            return Saved;
        }

        public bool PrepareRankingIdentity()
        {
            if (string.IsNullOrEmpty(Data.RankingId) || !Regex.IsMatch(Data.RankingId, @"\A[0-9a-f]{32}\z") ||
                string.IsNullOrEmpty(Data.RankingToken) || !Regex.IsMatch(Data.RankingToken, @"\A[0-9a-f]{64}\z"))
            {
                Data.RankingId = RandomHex(16);
                Data.RankingToken = RandomHex(32);
            }
            Save(false);
            return Saved;
        }

        public void SetRankingName(string name)
        {
            Data.RankingName = name;
            Save();
        }

        public void SetGuideCompleted(bool completed = true)
        {
            Data.GuideCompleted = completed;
            Save();
        }

        private void RecordActivity(int points)
        {
            int prev = Data.Points;
            var today = Today;
            Data.Days[Key(today)] = ActivityOn(today) + 1;
            Data.Points += points;
            Save();
            if (points > 0)
            {
                CheckRewards(prev);
                NotifyScoreOrLevelChanged();
            }
        }

        private void CheckRewards(int previousPoints)
        {
            var pointsEarned = PointsEarned;
            if (pointsEarned != null) pointsEarned(previousPoints, Data.Points);
            var handler = RewardUnlocked;
            if (handler == null || Data.Points <= previousPoints) return;
            foreach (var reward in Reward.All)
            {
                if (previousPoints < reward.Points && Data.Points >= reward.Points)
                    handler(reward);
            }
        }

        private void NotifyScoreOrLevelChanged()
        {
            var handler = ScoreOrLevelChanged;
            if (handler != null) handler();
        }

        private void Save()
        {
            Save(true);
        }

        private void Save(bool markDirty)
        {
            Saved = false;
            if (markDirty) Data.ProgressDirty = true;
            string plainToken = Data.RankingToken;
            string encrypted = EncryptToken(plainToken);
            try
            {
                if (!string.IsNullOrEmpty(encrypted))
                {
                    Data.RankingToken = null;
                    Data.EncryptedRankingToken = encrypted;
                }
                Directory.CreateDirectory(Path.GetDirectoryName(filePath));
                string temporary = filePath + ".tmp";
                File.WriteAllText(temporary, json.Serialize(Data), new UTF8Encoding(false));
                if (File.Exists(filePath)) File.Replace(temporary, filePath, null);
                else File.Move(temporary, filePath);
                Saved = true;
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
            finally
            {
                Data.RankingToken = plainToken;
                Data.EncryptedRankingToken = null;
            }
            if (Saved && markDirty)
            {
                var handler = ProgressChanged;
                if (handler != null) handler();
            }
        }
    }

    internal sealed class Lesson
    {
        public readonly Topic Topic;
        public readonly Word[] Queue;
        public readonly bool IsSingleCard;
        public readonly Action Back;
        public int Index;
        public bool Revealed;
        public int PointsEarned;

        public Lesson(Topic topic, Word single, LearningProgress progress, Action back)
        {
            Topic = topic;
            IsSingleCard = single != null;
            Back = back;
            var remaining = topic.Words.Where(word => !progress.HasSeen(word)).ToArray();
            Queue = single != null ? new[] { single } : remaining.Length > 0 ? remaining : topic.Words;
        }
    }

    internal enum Mode
    {
        ToRussian, ToEnglish, Writing, Listening, Context, Dictation, GapWriting,
        Matching, Scramble, SentenceBuilder, TrueFalse,
        Sprint, Favorites,
        Mixed, Review, LevelExam
    }

    internal sealed class Format
    {
        public readonly Mode Mode;
        public readonly string Title;
        public readonly string Description;
        public readonly string Icon;
        public readonly string Theme;

        public Format(Mode mode, string title, string description, string icon, string theme)
        {
            Mode = mode;
            Title = title;
            Description = description;
            Icon = icon;
            Theme = theme;
        }

        public static readonly Format[] All = {
            new Format(Mode.Matching, "Найди пары", "Соедини английские слова с их переводами на интерактивной доске.", "grid", "mint"),
            new Format(Mode.Scramble, "Собери слово", "Сложи английское слово или выражение из перемешанных плиток.", "sparkle", "pink"),
            new Format(Mode.SentenceBuilder, "Конструктор фраз", "Собери английское предложение из слов по его переводу.", "message", "blue"),
            new Format(Mode.TrueFalse, "Блиц: Верно / Нет", "Скоростной раунд с таймером и комбо: проверь, верный ли перевод.", "bolt", "yellow"),
            new Format(Mode.ToRussian, "Перевод на русский", "Выбери перевод английского слова.", "globe", "mint"),
            new Format(Mode.ToEnglish, "Перевод на английский", "Найди английское слово по переводу.", "message", "violet"),
            new Format(Mode.Writing, "Письменный ответ", "Напиши английское слово по переводу с подсказками по буквам.", "pencil", "peach"),
            new Format(Mode.Listening, "Аудирование", "Послушай слово и выбери его перевод.", "headset", "blue"),
            new Format(Mode.Context, "Слово в контексте", "Выбери слово, которое подходит к предложению.", "book", "yellow"),
            new Format(Mode.Dictation, "Диктант", "Послушай запись и напечатай слово или выражение по-английски.", "headset", "violet"),
            new Format(Mode.GapWriting, "Восстанови фразу", "Впиши пропущенное английское слово или выражение по переводу предложения.", "pencil", "mint"),
            new Format(Mode.Review, "Работа над ошибками", "Повтори сложные слова и те, для которых пришло время.", "repeat", "pink"),
            new Format(Mode.Sprint, "Спринт дня · 5 слов", "Быстрая разминка на 5 заданий: блиц, сборка слова, аудирование и перевод.", "flame", "peach"),
            new Format(Mode.Favorites, "Избранные слова", "Тренируй только те слова, которые ты отметил звёздочкой ★.", "star", "yellow"),
            new Format(Mode.Mixed, "Смешанная контрольная", "До 16 интерактивных заданий: сборка слов, конструктор фраз, блиц, перевод и письмо.", "bolt", "violet"),
            new Format(Mode.LevelExam, "Итоговая контрольная уровня", "Краткое повторение всех тем уровня: по два слова и одной общей фразе на тему.", "trophy", "yellow")
        };
    }

    internal sealed class Question
    {
        public readonly Word Word;
        public readonly Mode Format;
        public readonly Word[] Options;
        public readonly string Gap;
        public readonly Word[] MatchWords;
        public readonly Word[] MatchChoices;
        public readonly string[] ScrambleTokens;
        public readonly string[] ScrambleAnswer;
        public readonly bool Linked;
        public string Example { get { return Linked ? Word.Topic.Link.en : Word.Example; } }
        public string Translation { get { return Linked ? Word.Topic.Link.ru : Word.ExampleTranslation; } }
        public readonly string[] SentenceTokens;
        public readonly string[] SentenceAnswer;
        public readonly Word BlitzShown;
        public readonly bool BlitzIsTrue;

        public Question(Word word, Mode format, Word[] options, string gap,
            Word[] matchWords = null, Word[] matchChoices = null,
            string[] scrambleTokens = null, string[] scrambleAnswer = null,
            string[] sentenceTokens = null, string[] sentenceAnswer = null,
            Word blitzShown = null, bool blitzIsTrue = false, bool linked = false)
        {
            Word = word;
            Format = format;
            Options = options;
            Gap = gap;
            MatchWords = matchWords;
            MatchChoices = matchChoices;
            ScrambleTokens = scrambleTokens;
            ScrambleAnswer = scrambleAnswer;
            SentenceTokens = sentenceTokens;
            SentenceAnswer = sentenceAnswer;
            BlitzShown = blitzShown;
            BlitzIsTrue = blitzIsTrue;
            Linked = linked;
        }
    }

    internal enum AnswerMatch { None, Exact, Equivalent, Close }

    internal sealed class Quiz
    {
        public readonly Mode Mode;
        public readonly Topic Topic;
        public readonly string ExamLevelId;
        public const int ExamPerTopic = 3;
        public const int ExamPassPercent = 75;
        public readonly Question[] Questions;
        public readonly List<Word> Mistakes = new List<Word>();
        public readonly List<Word> MatchedWords = new List<Word>();
        public readonly List<Word> MatchMistakes = new List<Word>();
        public int Index { get; private set; }
        public int Score { get; private set; }
        public int Points { get; private set; }
        public int LastPoints { get; private set; }
        public int LastHintsUsed { get; private set; }
        public int ExamBonusPoints { get; private set; }
        public bool ExamRecorded { get; private set; }
        public int Streak { get; private set; }
        public int BestStreak { get; private set; }
        public bool TimedOut { get; private set; }
        public Word Picked { get; private set; }
        public string Written { get; private set; }
        public bool? Correct { get; private set; }
        public AnswerMatch Match { get; private set; }
        public Question Current { get { return Index < Questions.Length ? Questions[Index] : null; } }
        public bool IsLevelExam { get { return !string.IsNullOrEmpty(ExamLevelId); } }
        public int ScorePercent { get { return Questions.Length == 0 ? 0 : (int)Math.Round(100.0 * Score / Questions.Length); } }
        public int ExamPassRequired { get { return (int)Math.Ceiling(Questions.Length * (ExamPassPercent / 100.0)); } }
        public bool ExamPassed { get { return IsLevelExam && Questions.Length > 0 && Score >= ExamPassRequired; } }

        public int FinalizeExamIfPassed(LearningProgress progress)
        {
            if (!ExamPassed || ExamRecorded) return ExamBonusPoints;
            ExamRecorded = true;
            ExamBonusPoints = progress.RecordLevelExamPassed(ExamLevelId);
            return ExamBonusPoints;
        }

        public Quiz(Mode mode, Topic topic, IEnumerable<Word> words, LearningProgress progress,
            Random random, IEnumerable<Word> retry, string examLevelId = null)
        {
            Mode = mode;
            Topic = topic;
            ExamLevelId = (mode == Mode.LevelExam && retry == null) ? examLevelId : null;
            var allScope = (words ?? new Word[0]).ToArray();
            var candidates = topic == null ? allScope : topic.Words;
            IEnumerable<Word> eligible;
            if (retry != null)
            {
                eligible = retry;
            }
            else if (mode == Mode.LevelExam)
            {
                var byTopic = Shuffle(allScope.GroupBy(word => word.Topic), random);
                var sampled = new List<Word>();
                foreach (var group in byTopic)
                {
                    var anchor = group.Single(w => w.English == group.Key.Link.word);
                    var picks = Shuffle(group.Where(w => w != anchor), random)
                        .OrderByDescending(w => progress.IsDifficult(w) || progress.Status(w) == WordStatus.Due)
                        .ThenBy(w => progress.IsMastered(w))
                        .Take(ExamPerTopic - 1);
                    sampled.AddRange(picks);
                    sampled.Add(anchor);
                }
                eligible = Shuffle(sampled, random);
            }
            else if (mode == Mode.Favorites)
            {
                eligible = candidates.Where(progress.IsFavorite);
            }
            else if (mode == Mode.Sprint)
            {
                var seenOrFav = candidates.Where(word => progress.HasSeen(word) || progress.IsFavorite(word)).ToArray();
                eligible = seenOrFav.Length > 0 ? seenOrFav : candidates;
            }
            else
            {
                eligible = candidates.Where(word =>
                    mode == Mode.Review ? progress.Status(word) == WordStatus.Due : progress.HasSeen(word));
            }
            if (mode == Mode.Context || mode == Mode.GapWriting) eligible = eligible.Where(word => GapFor(word) != null);
            if (mode == Mode.SentenceBuilder) eligible = eligible.Where(word => SentenceParts(word.Example).Length >= 3);
            IEnumerable<Word> queue = mode == Mode.LevelExam && retry == null ? eligible : Shuffle(eligible, random);
            if (mode == Mode.Review) queue = queue.OrderByDescending(progress.IsDifficult);
            if (mode == Mode.Sprint)
                queue = queue
                    .OrderByDescending(word => progress.Status(word) == WordStatus.Due)
                    .ThenByDescending(progress.IsFavorite)
                    .ThenByDescending(progress.IsDifficult);

            if (mode == Mode.Matching)
            {
                var pool = queue.Take(20).ToArray();
                var rounds = new List<Question>();
                int offset = 0;
                while (offset < pool.Length)
                {
                    int take = Math.Min(5, pool.Length - offset);
                    if (pool.Length - (offset + take) == 1 && take == 5) take = 4;
                    var batch = pool.Skip(offset).Take(take).ToArray();
                    offset += take;
                    if (batch.Length < 2) break;
                    var shuffledRight = ShuffleDistinct(batch, random);
                    rounds.Add(new Question(batch[0], Mode.Matching, batch, null, batch, shuffledRight));
                }
                Questions = rounds.ToArray();
                return;
            }

            var mixedFormats = Shuffle(new[] {
                Mode.ToRussian, Mode.ToEnglish, Mode.Writing, Mode.Listening,
                Mode.Context, Mode.Dictation, Mode.GapWriting,
                Mode.Scramble, Mode.SentenceBuilder, Mode.TrueFalse
            }, random);
            bool useLinks = retry == null && (IsLevelExam || (mode == Mode.Mixed && topic != null));
            var queueArray = queue.ToArray();
            int maxCount = mode == Mode.Sprint ? 5 : mode == Mode.LevelExam ? Math.Max(16, queueArray.Length) : 16;
            Questions = queueArray.Take(maxCount).Select((word, index) =>
            {
                string gap = GapFor(word);
                bool mixed = mode == Mode.Mixed || mode == Mode.Review || mode == Mode.Sprint || mode == Mode.Favorites || mode == Mode.LevelExam;
                var format = mixed ? mixedFormats[index % mixedFormats.Length] : mode;
                if (gap == null && (format == Mode.Context || format == Mode.GapWriting)) format = Mode.ToEnglish;
                bool linked = useLinks && word.English == word.Topic.Link.word;
                if (linked) format = Mode.SentenceBuilder;
                var sentenceAnswer = SentenceParts(linked ? word.Topic.Link.en : word.Example);
                if (format == Mode.SentenceBuilder && sentenceAnswer.Length < 3) format = Mode.Scramble;

                var distractorPool = word.Topic.Words.Where(other => other != word).ToArray();
                if (distractorPool.Length < 3) distractorPool = allScope.Where(other => other != word).ToArray();
                var distractors = Shuffle(distractorPool, random).Take(3).ToArray();
                var options = Shuffle(distractors.Concat(new[] { word }), random);

                string[] scrambleAnswer = null;
                string[] scrambleTokens = null;
                if (format == Mode.Scramble)
                {
                    scrambleAnswer = ScrambleParts(word.English);
                    scrambleTokens = ShuffleDistinct(scrambleAnswer, random);
                }

                string[] sentenceTokens = null;
                if (format == Mode.SentenceBuilder)
                    sentenceTokens = ShuffleDistinct(sentenceAnswer, random);

                Word blitzShown = null;
                bool blitzIsTrue = false;
                if (format == Mode.TrueFalse)
                {
                    blitzIsTrue = random.Next(2) == 0 || distractors.Length == 0;
                    blitzShown = blitzIsTrue ? word : distractors[0];
                }

                return new Question(word, format, options, gap, null, null,
                    scrambleTokens, scrambleAnswer, sentenceTokens, sentenceAnswer, blitzShown, blitzIsTrue, linked);
            }).ToArray();
        }

        public static string[] ScrambleParts(string english)
        {
            string trimmed = (english ?? "").Trim();
            var parts = trimmed.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 3) return parts;
            var letters = new List<string>();
            foreach (char ch in trimmed)
            {
                if (ch != ' ') letters.Add(ch.ToString());
            }
            return letters.ToArray();
        }

        public static string[] SentenceParts(string sentence)
        {
            if (string.IsNullOrWhiteSpace(sentence)) return new string[0];
            return sentence.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        }

        private static T[] ShuffleDistinct<T>(T[] items, Random random)
        {
            if (items == null || items.Length <= 1) return items ?? new T[0];
            T[] result = Shuffle(items, random);
            for (int attempt = 0; attempt < 6; attempt++)
            {
                if (!result.SequenceEqual(items)) return result;
                result = Shuffle(items, random);
            }
            if (result.Length >= 2)
            {
                T first = result[0];
                result[0] = result[1];
                result[1] = first;
            }
            return result;
        }

        public static string GapFor(Word word)
        {
            var matcher = new Regex(@"\b" + Regex.Escape(word.English) + @"\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
            return matcher.IsMatch(word.Example) ? matcher.Replace(word.Example, "_____") : null;
        }

        public string BuildHintMask(Word word, int revealCount)
        {
            if (word == null) return "";
            string text = word.English;
            var sb = new StringBuilder();
            int shown = 0;
            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                if (c == ' ' || c == '-' || c == '\'')
                {
                    sb.Append(c == ' ' ? "   " : c.ToString());
                }
                else if (shown < revealCount)
                {
                    sb.Append(c);
                    sb.Append(' ');
                    shown++;
                }
                else
                {
                    sb.Append("_ ");
                }
            }
            return sb.ToString().Trim();
        }

        private int StreakBonus()
        {
            if (Streak >= 6) return 2;
            if (Streak >= 3) return 1;
            return 0;
        }

        private void RecordMistake(Word word)
        {
            if (word != null && !Mistakes.Contains(word)) Mistakes.Add(word);
        }

        public bool TryMatchPair(Word englishWord, Word russianWord, LearningProgress progress, out bool roundCompleted)
        {
            roundCompleted = false;
            if (Correct.HasValue || Current == null || Current.Format != Mode.Matching) return false;
            if (englishWord == null || russianWord == null || MatchedWords.Contains(englishWord)) return false;

            if (englishWord == russianWord)
            {
                MatchedWords.Add(englishWord);
                Streak++;
                if (Streak > BestStreak) BestStreak = Streak;
                bool clean = !MatchMistakes.Contains(englishWord);
                int earned = progress.Answer(englishWord, clean, clean ? StreakBonus() : 0);
                LastPoints += earned;
                Points += earned;
                if (MatchedWords.Count == Current.MatchWords.Length)
                {
                    Correct = MatchMistakes.Count == 0;
                    Match = Correct.Value ? AnswerMatch.Exact : AnswerMatch.None;
                    if (Correct.Value) Score++;
                    roundCompleted = true;
                }
                return true;
            }

            Streak = 0;
            if (!MatchMistakes.Contains(englishWord)) MatchMistakes.Add(englishWord);
            RecordMistake(englishWord);
            return false;
        }

        public bool RespondTrueFalse(bool userSaidTrue, bool timedOut, LearningProgress progress)
        {
            if (Correct.HasValue || Current == null || Current.Format != Mode.TrueFalse) return false;
            var answer = Current.Word;
            bool correct = !timedOut && userSaidTrue == Current.BlitzIsTrue;
            TimedOut = timedOut;
            Correct = correct;
            Match = correct ? AnswerMatch.Exact : AnswerMatch.None;
            if (correct)
            {
                Score++;
                Streak++;
                if (Streak > BestStreak) BestStreak = Streak;
            }
            else
            {
                Streak = 0;
                RecordMistake(answer);
            }
            LastPoints = progress.Answer(answer, correct, correct ? StreakBonus() : 0, 0, IsLevelExam);
            Points += LastPoints;
            return true;
        }

        private static T[] Shuffle<T>(IEnumerable<T> items, Random random)
        {
            var result = items.ToArray();
            for (int index = result.Length - 1; index > 0; index--)
            {
                int other = random.Next(index + 1);
                T value = result[index];
                result[index] = result[other];
                result[other] = value;
            }
            return result;
        }

        public static string Normalize(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return "";
            string cleaned = text.Trim().ToLowerInvariant()
                .Replace('ё', 'е')
                .Replace('’', '\'').Replace('‘', '\'').Replace('`', '\'')
                .Replace('–', '-').Replace('—', '-')
                .Replace('é', 'e');
            cleaned = Regex.Replace(cleaned, @"\s+", " ");
            return cleaned.Trim('.', '!', '?', ',', ';', ':', '"', '«', '»').Trim();
        }

        public static string StripLeadingGrammar(string normalized)
        {
            if (normalized.StartsWith("to ", StringComparison.Ordinal) && normalized.Length > 3) return normalized.Substring(3).Trim();
            if (normalized.StartsWith("an ", StringComparison.Ordinal) && normalized.Length > 3) return normalized.Substring(3).Trim();
            if (normalized.StartsWith("the ", StringComparison.Ordinal) && normalized.Length > 4) return normalized.Substring(4).Trim();
            if (normalized.StartsWith("a ", StringComparison.Ordinal) && normalized.Length > 2) return normalized.Substring(2).Trim();
            return normalized;
        }

        private static string CompactPunctuation(string normalized)
        {
            return Regex.Replace(normalized.Replace('-', ' ').Replace("'", ""), @"\s+", " ").Trim();
        }

        public static AnswerMatch EvaluateWritten(string expectedRaw, string writtenRaw)
        {
            string expected = Normalize(expectedRaw);
            string answer = Normalize(writtenRaw);
            if (answer.Length == 0) return AnswerMatch.None;
            if (answer == expected) return AnswerMatch.Exact;

            string expectedStripped = StripLeadingGrammar(expected);
            string answerStripped = StripLeadingGrammar(answer);
            if (answerStripped == expected || answer == expectedStripped || answerStripped == expectedStripped)
                return AnswerMatch.Equivalent;
            if (IsAlternateSpelling(expected, answer) || IsAlternateSpelling(expectedStripped, answerStripped))
                return AnswerMatch.Equivalent;

            string expectedCompact = CompactPunctuation(expectedStripped);
            string answerCompact = CompactPunctuation(answerStripped);
            if (CompactPunctuation(answer) == CompactPunctuation(expected) || answerCompact == expectedCompact)
                return AnswerMatch.Equivalent;

            if (IsCloseMatch(expected, answer) || IsCloseMatch(expectedStripped, answerStripped) || IsCloseMatch(expectedCompact, answerCompact))
                return AnswerMatch.Close;

            return AnswerMatch.None;
        }

        private static bool IsCloseMatch(string target, string attempt)
        {
            int len = target.Length;
            if (len <= 3 || attempt.Length == 0) return false;
            if (Math.Abs(len - attempt.Length) > 2) return false;
            int distance = DamerauLevenshtein(target, attempt);
            if (len == 4)
            {
                if (distance != 1 || attempt.Length != 4) return false;
                var a = target.ToCharArray();
                var b = attempt.ToCharArray();
                Array.Sort(a);
                Array.Sort(b);
                return a.SequenceEqual(b);
            }
            if (len <= 8) return distance <= 1;
            return distance <= 2;
        }

        private static int DamerauLevenshtein(string a, string b)
        {
            int n = a.Length;
            int m = b.Length;
            var d = new int[n + 1, m + 1];
            for (int i = 0; i <= n; i++) d[i, 0] = i;
            for (int j = 0; j <= m; j++) d[0, j] = j;
            for (int i = 1; i <= n; i++)
            {
                for (int j = 1; j <= m; j++)
                {
                    int cost = a[i - 1] == b[j - 1] ? 0 : 1;
                    int best = Math.Min(Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1), d[i - 1, j - 1] + cost);
                    if (i > 1 && j > 1 && a[i - 1] == b[j - 2] && a[i - 2] == b[j - 1])
                        best = Math.Min(best, d[i - 2, j - 2] + 1);
                    d[i, j] = best;
                }
            }
            return d[n, m];
        }

        public bool Respond(Word chosen, string written, LearningProgress progress, int hintsUsed = 0)
        {
            if (Correct.HasValue || Current == null) return false;
            var answer = Current.Word;
            bool correct;
            AnswerMatch match = AnswerMatch.None;
            if (Current.Format == Mode.SentenceBuilder)
            {
                var normalized = Normalize(written ?? "");
                if (normalized.Length == 0) return false;
                correct = normalized == Normalize(Current.Example);
                match = correct ? AnswerMatch.Exact : AnswerMatch.None;
            }
            else if (Current.Format == Mode.Scramble)
            {
                var normalized = Normalize(written ?? "");
                if (normalized.Length == 0) return false;
                string expectedCompact = Normalize(answer.English).Replace(" ", "");
                string givenCompact = normalized.Replace(" ", "");
                correct = normalized == Normalize(answer.English) || givenCompact == expectedCompact;
                match = correct ? AnswerMatch.Exact : AnswerMatch.None;
            }
            else if (Current.Format == Mode.Writing || Current.Format == Mode.Dictation || Current.Format == Mode.GapWriting)
            {
                var normalized = Normalize(written ?? "");
                if (normalized.Length == 0) return false;
                match = EvaluateWritten(answer.English, written);
                correct = match != AnswerMatch.None;
            }
            else
            {
                if (chosen == null || !Current.Options.Contains(chosen)) return false;
                correct = chosen == answer;
                match = correct ? AnswerMatch.Exact : AnswerMatch.None;
            }
            Picked = chosen;
            Written = written;
            Correct = correct;
            Match = match;
            LastHintsUsed = Math.Max(0, hintsUsed);
            if (correct)
            {
                Score++;
                Streak++;
                if (Streak > BestStreak) BestStreak = Streak;
            }
            else
            {
                Streak = 0;
                RecordMistake(answer);
            }
            LastPoints = progress.Answer(answer, correct, correct ? StreakBonus() : 0, LastHintsUsed, IsLevelExam);
            Points += LastPoints;
            return true;
        }

        public void Next()
        {
            if (!Correct.HasValue) return;
            Index++;
            Correct = null;
            Match = AnswerMatch.None;
            Picked = null;
            Written = null;
            TimedOut = false;
            LastPoints = 0;
            LastHintsUsed = 0;
            MatchedWords.Clear();
            MatchMistakes.Clear();
        }

        private static bool IsAlternateSpelling(string headword, string answer)
        {
            if (headword.Length >= 5 && (headword.Replace("ize", "ise") == answer || headword.Replace("ise", "ize") == answer)) return true;
            if (headword.Length >= 5 && (headword.Replace("ization", "isation") == answer || headword.Replace("isation", "ization") == answer)) return true;
            if (headword.Length >= 5 && (Regex.Replace(headword, @"our(?=$|s|ed|ing|ite|able|ful|hood)", "or") == answer ||
                Regex.Replace(answer, @"our(?=$|s|ed|ing|ite|able|ful|hood)", "or") == headword)) return true;
            if (headword.Length >= 5 && (headword.EndsWith("tre", StringComparison.Ordinal) && headword.Substring(0, headword.Length - 3) + "ter" == answer ||
                headword.EndsWith("ter", StringComparison.Ordinal) && headword.Substring(0, headword.Length - 3) + "tre" == answer)) return true;
            switch (headword)
            {
                case "instalment": return answer == "installment";
                case "installment": return answer == "instalment";
                case "denouement": return answer == "dénouement";
                case "cancelled": return answer == "canceled";
                case "canceled": return answer == "cancelled";
                case "travelled": return answer == "traveled";
                case "traveled": return answer == "travelled";
                case "traveller": return answer == "traveler";
                case "traveler": return answer == "traveller";
                case "check": return answer == "cheque";
                case "cheque": return answer == "check";
                case "grey": return answer == "gray";
                case "gray": return answer == "grey";
                default: return false;
            }
        }
    }
}
