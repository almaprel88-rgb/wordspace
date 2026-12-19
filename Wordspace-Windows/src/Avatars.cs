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
        private static readonly string[] PortraitNames = { "Инициалы", "Луна", "Спектр", "Оракул", "Ронин",
            "Импульс", "Затмение", "Аметист", "Карантин", "Фараон", "Андроид", "Пепел", "Сингулярность" };
        private static readonly int[] PortraitCosts = { 0, 25, 100, 300, 600, 1200, 2500, 100, 200, 350, 500, 800, 1200 };
        private static readonly BitmapSource[] Portraits = new BitmapSource[13];
        private static BitmapSource atlas;
        private bool changingAvatar;

        private static ImageBrush PortraitBrush(int id)
        {
            if (atlas == null) atlas = (BitmapSource)ReadBitmap("Wordspace.avatars");
            if (Portraits[id] == null)
            {
                int w = atlas.PixelWidth / 4, h = atlas.PixelHeight / 3;
                Portraits[id] = new CroppedBitmap(atlas, new Int32Rect((id-1)%4*w, (id-1)/4*h, w, h));
                Portraits[id].Freeze();
            }
            return new ImageBrush(Portraits[id]) { Stretch = Stretch.UniformToFill };
        }

        private bool OwnsPortrait(int id)
        {
            return id <= 6 ? progress.Data.Points >= PortraitCosts[id] : (progress.Data.Wallet.owned & (1 << id)) != 0;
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
                for (int n = 1; n <= 6; n++)
                {
                    int id = n + section * 6;
                    int cost = PortraitCosts[id];
                    bool owned = OwnsPortrait(id);
                    bool chosen = progress.Data.Wallet.selected == id;
                    string label = chosen ? "Выбрано" : owned ? "Выбрать" : shop ? "Купить · " + cost : "От " + cost;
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
            if (buy && id <= 6)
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
            catch (Exception) { ShowNotice("Не удалось обновить аватарку. Проверь подключение и повтори вход."); }
            finally { changingAvatar = false; }
        }
    }
}
