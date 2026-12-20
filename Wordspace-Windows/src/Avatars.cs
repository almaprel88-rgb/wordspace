using System;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Wordspace
{
    public sealed class TrophyWallet
    {
        public int earned { get; set; }
        public int spent { get; set; }
        public int owned { get; set; }
        public int selected { get; set; }
        public int renames { get; set; }
        public int revision { get; set; }
    }

    internal sealed partial class LearningProgress
    {
        public int Balance { get { return Math.Max(0, Data.Points - Data.Wallet.spent); } }

        public void StoreWallet(TrophyWallet wallet)
        {
            if (wallet == null || wallet.revision < Data.Wallet.revision) return;
            Data.Wallet = wallet;
            Data.Points = Math.Max(Data.Points, wallet.earned);
            Data.NicknameChanges = Math.Max(Data.NicknameChanges, wallet.renames);
            Save();
        }
    }

    internal sealed partial class MainWindow
    {
        private static readonly string[] PortraitNames = {
            "Инициалы",
            "Луна", "Спектр", "Оракул", "Ронин", "Импульс", "Затмение",
            "Аметист", "Карантин", "Фараон", "Андроид", "Пепел", "Сингулярность",
            "Сатурн", "Гея", "Кратер", "Комета", "Скафандр", "Туманность",
            "Гелиос", "Звездолёт", "Бабочка", "Орбиталь", "Двойная звезда", "Горизонт событий",
            "Одиссей", "Небесный кит", "Красное затмение", "Монолит", "Аврора", "Цитадель",
            "Метеорит", "Притяжение", "Клён и Луна", "Титан", "Квазар", "Вихрь"
        };
        private static readonly int[] PortraitCosts = {
            0,
            25, 100, 300, 600, 1200, 2500,
            100, 200, 350, 500, 800, 1200,
            0, 50, 150, 450, 900, 1800,
            75, 150, 300, 450, 700, 1000,
            0, 75, 250, 750, 1500, 3000,
            125, 250, 400, 650, 950, 1500
        };
        private static readonly int[] MilestoneIds = { 13, 25, 1, 14, 26, 2, 15, 27, 3, 16, 4, 28, 17, 5, 29, 18, 6, 30 };
        private static readonly int[] ShopIds = { 7, 8, 9, 10, 11, 12, 19, 20, 21, 22, 23, 24, 31, 32, 33, 34, 35, 36 };
        private static readonly int[] ShopDisplayOrder = { 19, 7, 31, 20, 8, 32, 21, 9, 33, 22, 10, 23, 34, 11, 35, 24, 12, 36 };
        private static readonly BitmapSource[] Portraits = new BitmapSource[37];
        private static readonly BitmapSource[] Atlases = new BitmapSource[3];
        private static readonly string[] AtlasNames = { "Wordspace.avatars", "Wordspace.cosmic", "Wordspace.voyager" };
        private bool changingAvatar;

        private static ImageBrush PortraitBrush(int id)
        {
            int sheet = (id - 1) / 12;
            int cell = (id - 1) % 12;
            if (Atlases[sheet] == null) Atlases[sheet] = (BitmapSource)ReadBitmap(AtlasNames[sheet]);
            if (Portraits[id] == null)
            {
                BitmapSource src = Atlases[sheet];
                int w = src.PixelWidth / 4, h = src.PixelHeight / 3;
                Portraits[id] = new CroppedBitmap(src, new Int32Rect(cell % 4 * w, cell / 4 * h, w, h));
                Portraits[id].Freeze();
            }
            return new ImageBrush(Portraits[id]) { Stretch = Stretch.UniformToFill };
        }

        private static int ShopBitIndex(int id)
        {
            int idx = Array.IndexOf(ShopIds, id);
            return idx >= 0 ? idx + 7 : -1;
        }

        private bool OwnsPortrait(int id)
        {
            int bit = ShopBitIndex(id);
            return bit < 0 ? progress.Data.Points >= PortraitCosts[id] : (progress.Data.Wallet.owned & (1 << bit)) != 0;
        }

        private void ShowAvatars()
        {
            Page("avatars", 1000);
            body.Children.Add(Button("Мой профиль", ShowProgress, "Nav", "back"));
            var top = Columns(GridLength.Auto, new GridLength(14), Star(), GridLength.Auto);
            Put(top, AvatarCircle(progress.Data.RankingName, "mint", 58), 0, 0);
            Put(top, Stack(Text("Аватарки", 25, null, true),
                Caption("Заработано за всё время · " + progress.Data.Points + " кубков", 3),
                Text("Доступно для покупок · " + progress.Balance, 15, Theme("Mint"), true)), 0, 2);
            var reset = Button("Инициалы", () => ChangeAvatar(0), "Action");
            reset.VerticalAlignment = VerticalAlignment.Center;
            reset.IsEnabled = progress.Data.Wallet.selected != 0;
            Put(top, reset, 0, 3);
            body.Children.Add(Card(top, 16));
            for (int section = 0; section < 2; section++)
            {
                bool shop = section == 1;
                var title = Text(shop ? "Магазин" : "За достижения", 21, null, true);
                title.Margin = new Thickness(0, 16, 0, 0);
                body.Children.Add(title);
                body.Children.Add(Caption(shop ? "Только за кубки. Покупки не меняют место в рейтинге."
                    : "Открываются навсегда. Кубки не списываются.", 2));
                var grid = new UniformGrid { Columns = compact ? 3 : 6, Margin = new Thickness(-5, 6, -5, 0) };
                int[] ids = shop ? ShopDisplayOrder : MilestoneIds;
                for (int n = 0; n < ids.Length; n++)
                {
                    int id = ids[n];
                    int cost = PortraitCosts[id];
                    bool owned = OwnsPortrait(id);
                    bool chosen = progress.Data.Wallet.selected == id;
                    string label = chosen ? "Выбрано" : owned ? "Выбрать" : shop ? "Купить · " + cost : cost > 0 ? "От " + cost : "Бесплатно";
                    var tile = Button("", () => ChangeAvatar(id), "Tile");
                    tile.Margin = new Thickness(5);
                    tile.Padding = new Thickness(5, 12, 5, 10);
                    var picture = AvatarCircle("", chosen ? "mint" : "violet", 82, portrait: id);
                    picture.HorizontalAlignment = HorizontalAlignment.Center;
                    if (!owned && !shop) picture.Opacity = .65;
                    var name = Text(PortraitNames[id], 14, null, true);
                    name.TextAlignment = TextAlignment.Center;
                    name.Margin = new Thickness(0, 7, 0, 4);
                    var action = Row(Text(label, 13, owned ? Theme("Mint") : Accent("yellow"), true));
                    if (!owned)
                    {
                        var cup = Glyph("trophy", Accent("yellow"), 14);
                        cup.Margin = new Thickness(4, 0, 0, 0);
                        action.Children.Add(cup);
                    }
                    action.HorizontalAlignment = HorizontalAlignment.Center;
                    var content = Stack(picture, name, action);
                    if (!owned && !shop)
                    {
                        var meter = Meter(progress.Data.Points, cost, Theme("Mint"), PortraitNames[id], 4);
                        meter.Margin = new Thickness(7, 8, 7, 0);
                        content.Children.Add(meter);
                    }
                    tile.Content = content;
                    if (chosen) tile.BorderBrush = Theme("Mint");
                    AutomationProperties.SetName(tile, PortraitNames[id] + " · " + label);
                    grid.Children.Add(tile);
                }
                body.Children.Add(grid);
            }
        }

        private async void ChangeAvatar(int id)
        {
            if (changingAvatar || id == progress.Data.Wallet.selected) return;
            bool buy = !OwnsPortrait(id);
            bool isShop = ShopBitIndex(id) >= 0;
            if (buy && !isShop)
            {
                ShowNotice("Осталось заработать кубков: " + (PortraitCosts[id] - progress.Data.Points));
                return;
            }
            if (buy && progress.Balance < PortraitCosts[id])
            {
                ShowNotice("Не хватает кубков: " + (PortraitCosts[id] - progress.Balance));
                return;
            }
            if (buy && MessageBox.Show(this, "Купить «" + PortraitNames[id] + "» за " + PortraitCosts[id] +
                " кубков и установить в профиль?", "Магазин аватарок", MessageBoxButton.YesNo,
                MessageBoxImage.Question, MessageBoxResult.No) != MessageBoxResult.Yes) return;
            changingAvatar = true;
            try
            {
                if (!progress.PrepareRankingIdentity())
                {
                    ShowNotice("Не удалось сохранить профиль на устройстве.");
                    return;
                }
                var data = progress.Data;
                var wallet = await rankingClient.Publish(data, data.RankingName, RankingLevel(), false);
                if (!IsLoaded) return;
                progress.StoreWallet(wallet);
                var result = await rankingClient.Account("avatar", new { playerId = data.RankingId, id, action = buy ? "buy" : "equip" }, data.RankingToken);
                if (!IsLoaded) return;
                progress.StoreWallet(result.collection);
                cachedRankingPlayers = null;
                if (currentPage == "avatars") ShowAvatars();
                else if (currentPage == "progress") ShowProgress();
                else UpdateHeader();
                if (result.error != null) ShowNotice(result.error == "insufficient" ? "Недостаточно кубков." : "Не удалось изменить аватарку. Повтори вход.");
                else ShowNotice(buy ? "Аватарка куплена и установлена." : "Аватарка обновлена.");
            }
            catch (Exception)
            {
                if (!buy && IsLoaded)
                {
                    progress.Data.Wallet.selected = id;
                    progress.StoreWallet(progress.Data.Wallet);
                    if (currentPage == "avatars") ShowAvatars();
                    else if (currentPage == "progress") ShowProgress();
                    else UpdateHeader();
                    ShowNotice("Аватарка обновлена локально (сервер недоступен).");
                }
                else ShowNotice("Не удалось обновить аватарку. Проверь подключение и повтори вход.");
            }
            finally { changingAvatar = false; }
        }
    }
}
