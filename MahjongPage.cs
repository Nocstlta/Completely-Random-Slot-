using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Maui;
using Microsoft.Maui.Storage;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace Completely_random_slot;

public class MahjongPage : ContentPage
{
    // 牌IDと絵文字の対応表（ID = 配列の番号）
    // 0〜8: 萬子1〜9 9〜17: 索子1〜9 18〜26: 筒子1〜9
    // 27:東 28:南 29:西 30:北 31:白 32:發 33:中
    private static readonly string[] TileImageFiles = {
        "man1.svg", "man2.svg", "man3.svg", "man4.svg", "man5.svg", "man6.svg", "man7.svg", "man8.svg", "man9.svg", 
        "sou1.svg", "sou2.svg", "sou3.svg", "sou4.svg", "sou5.svg", "sou6.svg", "sou7.svg", "sou8.svg", "sou9.svg", 
        "pin1.svg", "pin2.svg", "pin3.svg", "pin4.svg", "pin5.svg", "pin6.svg", "pin7.svg", "pin8.svg", "pin9.svg", 
        "ton.svg", "nan.svg", "shaa.svg", "pei.svg", "haku.svg", "hatsu.svg", "chun.svg",
        "man5dora.svg", "sou5dora.svg", "pin5dora.svg" };
    private Grid[] tileViews = new Grid[14]; // 牌の入れ物（背景色で選択を表示する）
    private Image[] tileImages = new Image[14]; // 牌の画像
    private int[] handIds = new int[14]; // 手牌（IDで持つ）
    private List<int> wall = new List<int>(); // 山（IDのリスト）
    private Label turnLabel;
    private int selectedIndex = -1; // 選択中の牌　(-1 = 未選択)
    private int remainingExchanges = 18; // 本家にちなんだ18回制限
    private Random random = new Random();
    private Action<int> onBonusFinished; // 終了時にスロットへコインを渡す窓口
    private int totalCoins = 0; // 判定で決まった獲得コイン 
    private Button riichiButton;
    private Button tsumoButton;
    private Button helpButton; //遊び方ボタン
    private bool isRiichi = false; //リーチ宣言済みか
    private int doraIndicator; // ドラ表示牌のID
    private int uraIndicator; // 裏ドラ表示牌のID（リーチでアガった時だけ使う）
    private int doraKind; // ドラになる種類ID
    private int uraKind; // 裏ドラになる種類ID
    private Image doraImage; // ドラ表示牌の画像
    private Image uraImage; // 裏ドラ表示牌の画像（結果画面でだけ見せる）
    private HorizontalStackLayout windRow; // 局・自風・ドラ表示の横並び行
    private HorizontalStackLayout handLayout; // 手牌の横並び行
    private HorizontalStackLayout yakuRow; // 結果画面の役の2列並び
    private Label yakuLeftLabel; // 役の左列
    private Label yakuRightLabel; // 役の右列
    private Label titleLabel; // 「麻雀BONUS」のタイトル（結果画面で消す）
    private Label totalLabel; // 結果画面の合計コイン（大きく表示）
    private Label tapLabel; // 結果画面の「タップで戻る」（右下に小さく表示）
    private VerticalStackLayout rootStack; // 画面全体の縦並び
    private bool ippatsuChance = false; // 一発チャンス中か（リーチ宣言直後だけ）
    private bool riichiSelecting = false; // リーチの切り牌を選んでいる途中か
    private bool isFinished = false; // 判定が始まったら交換できない
    private int fieldWindId = 27;// 場風の牌ID（27=東、28=南）
    private int selfWindId = 27;// 自風の牌ID（27=東、28=南、29=西、30=北）
    private Label windLabel;
    private static readonly string[] WindNames = { "東", "南", "西", "北" };
    
    public MahjongPage(Action<int> bonusFinishedCallback)
    {
        onBonusFinished = bonusFinishedCallback;
        BackgroundColor = Color.FromArgb("#0F381E"); //雀卓の緑色
        NavigationPage.SetHasNavigationBar(this, false);
        
        titleLabel = new Label
        {
            Text = "🀄 麻 雀 B O N U S 🀄",
            FontSize = 22,
            FontAttributes = FontAttributes.Bold,
            TextColor = Colors.Gold,
            HorizontalOptions = LayoutOptions.Center
        };
        
        turnLabel = new Label
        {
            Text = $"残り交換回数: {remainingExchanges}回",
            FontSize = 16,
            TextColor = Colors.White,
            HorizontalOptions = LayoutOptions.Center
        };
        
        totalLabel = new Label
        {
            FontSize = 24,
            FontAttributes = FontAttributes.Bold,
            TextColor = Colors.Gold,
            HorizontalOptions = LayoutOptions.Center,
            IsVisible = false
        };
        
        tapLabel = new Label
        {
            Text = "（タップで戻る）",
            FontSize = 12,
            TextColor = Colors.White,
            HorizontalOptions = LayoutOptions.End,
            VerticalOptions = LayoutOptions.End,
            Margin = new Thickness(0, 0, 20, 8),
            IsVisible = false
        };
        
        yakuLeftLabel = new Label
        {
            FontSize = 16,
            TextColor = Colors.White
        };
        
        yakuRightLabel = new Label
        {
            FontSize = 16,
            TextColor = Colors.White
        };
        
        yakuRow = new HorizontalStackLayout
        {
            Spacing = 40,
            HorizontalOptions = LayoutOptions.Center,
            IsVisible = false,
            Children =
            {
                yakuLeftLabel,
                yakuRightLabel
            }
        };
        
        windLabel = new Label
        {
            Text = "",
            FontSize = 16,
            TextColor = Colors.White,
            HorizontalOptions = LayoutOptions.Center,
            VerticalOptions = LayoutOptions.Center
        };
        
        doraImage = new Image
        {
            WidthRequest = 30,
            HeightRequest = 44,
            Aspect = Aspect.AspectFit,
            BackgroundColor = Colors.White,
            VerticalOptions = LayoutOptions.Center
        };
        
        uraImage = new Image
        {
            WidthRequest = 30,
            HeightRequest = 44,
            Aspect = Aspect.AspectFit,
            BackgroundColor = Colors.White,
            VerticalOptions = LayoutOptions.Center
        };
        
        riichiButton = new Button
        {
            Text = "リーチ",
            FontSize = 15,
            FontAttributes = FontAttributes.Bold,
            BackgroundColor = Colors.DarkOrange,
            TextColor = Colors.White,
            HorizontalOptions = LayoutOptions.Center,
            CornerRadius = 15,
            WidthRequest = 220,
            HeightRequest = 45
        };
        riichiButton.Clicked += OnRiichiClicked;
        
        tsumoButton = new Button
        {
            Text = "ツモ",
            FontSize = 15,
            FontAttributes = FontAttributes.Bold,
            BackgroundColor = Color.FromArgb("#B03A2E"),
            TextColor = Colors.White,
            HorizontalOptions = LayoutOptions.Center,
            CornerRadius = 15,
            WidthRequest = 220,
            HeightRequest = 45,
            IsVisible = false
        };
        tsumoButton.Clicked += OnTsumoClicked;
        
        helpButton = new Button
        {
            Text = "遊び方",
            FontSize = 14,
            BackgroundColor = Colors.DarkSlateBlue,
            TextColor = Colors.White,
            HorizontalOptions = LayoutOptions.End,
            VerticalOptions = LayoutOptions.Start,
            Margin = new Thickness(0, 12, 16, 0),
            CornerRadius = 12,
            WidthRequest = 120,
            HeightRequest = 38
        };
        helpButton.Clicked += OnHelpClicked;
        
        // 14枚の手牌を横並びにするレイアウト
        handLayout = new HorizontalStackLayout
        {
            Spacing = 6,
            HorizontalOptions = LayoutOptions.Center,
            VerticalOptions = LayoutOptions.Center
        };
        
        BuildWall(); // 山を作ってから配る
        
        // ドラ表示牌と裏ドラ表示牌を1枚ずつ取り分ける（この2枚は山に戻らない）
        doraIndicator = DrawTile();
        uraIndicator = DrawTile();
        doraKind = DoraKindFromIndicator(doraIndicator);
        uraKind = DoraKindFromIndicator(uraIndicator);
        doraImage.Source = TileImageFiles[doraIndicator];
        uraImage.Source = TileImageFiles[uraIndicator];
        
        for (int i = 0; i < 14; i++)
        {
            handIds[i] = DrawTile();
            tileImages[i] = new Image
            {
                Source = TileImageFiles[handIds[i]], // 表示の時だけ画像に変換
                Aspect = Aspect.AspectFit
            };
            
            tileViews[i] = new Grid
            {
                WidthRequest = 45,
                HeightRequest = 65,
                BackgroundColor = Colors.White
            };
            tileViews[i].Children.Add(tileImages[i]);
            
            //タップで選択/交換できるようになる
            int index = i;
            var tap = new TapGestureRecognizer();
            tap.Tapped += (s, e) => OnTileTapped(index);
            tileViews[i].GestureRecognizers.Add(tap);
            
            // 牌をタップしたらその牌を入れ替えるインタフェース
            handLayout.Children.Add(tileViews[i]);
        }
        
        SortHand();
        RefreshRiichiButton();
        RefreshTsumoButton();
        
        AdvanceRound();
        
        windRow = new HorizontalStackLayout
        {
            Spacing = 10,
            HorizontalOptions = LayoutOptions.Center,
            Children =
            {
                windLabel,
                new Label { Text = "ドラ表示", FontSize = 16, TextColor = Colors.White, VerticalOptions = LayoutOptions.Center},
                doraImage
            }
        };
        
        rootStack = new VerticalStackLayout
        {
            Padding = new Thickness(20),
            Spacing = 15,
            VerticalOptions = LayoutOptions.Center,
            Children =
            {
                titleLabel,
                yakuRow,
                turnLabel,
                totalLabel,
                windRow,
                riichiButton,
                tsumoButton,
                handLayout
            }
        };
        
        Content = new Grid
        {
            Children = {
                rootStack,
                tapLabel,
                helpButton
            }
        };
    }
    
    // 局を1つ進める（初回だけ席をランダムに決める）。表示もここで決める
    private void AdvanceRound()
    {
        int initialSeat;
        int round;
        if (!Preferences.Get("MahjongStarted", false))
        {
            initialSeat = random.Next(4);
            round = 0;
            Preferences.Set("MahjongInitialSeat", initialSeat);
            Preferences.Set("MahjongRound", 0);
            Preferences.Set("MahjongStarted", true);
        }
        else
        {
            initialSeat = Preferences.Get("MahjongInitialSeat", 0);
            round = Preferences.Get("MahjongRound", 0) + 1;
            if (round >= 8) round = 0;
            Preferences.Set("MahjongRound", round);
        }
        fieldWindId = round < 4 ? 27 : 28;
        int kyoku = round % 4 + 1;
        selfWindId = 27 + ((initialSeat + round) % 4);
        windLabel.Text = $"{WindNames[fieldWindId - 27]}{kyoku}局 自風：{WindNames[selfWindId - 27]}";
    }
    
    // 山を作る（34種 × 4枚 = 136枚）
    private void BuildWall()
    {
        wall = new List<int>();
        for (int id = 0; id < 34; id++)
        {
            for (int n = 0; n < 4; n++)
            {
                wall.Add(id);
            }
        }
        
        // 赤ドラ：5萬・5索・5筒を1枚ずつ赤に差し替える（ID 34・35・36）
        wall[wall.IndexOf(4)] = 34;
        wall[wall.IndexOf(13)] = 35;
        wall[wall.IndexOf(22)] = 36;
    }
    
    // 山から1枚引く（引いたら減る）
    private int DrawTile()
    {
        int i = random.Next(wall.Count);
        int id = wall[i];
        wall.RemoveAt(i);
        return id;
    }
    
    // 手牌を種類順（萬→索→筒→字牌）に並べ替えて、表示も全部更新する
    private void SortHand()
    {
        Array.Sort(handIds, Comparer<int>.Create(( a, b) => KindOf(a).CompareTo(KindOf(b))));
        RefreshTiles();
    }
    
    //表示だけを、手牌の並び通りに更新する(並び替えはしない)
    private void RefreshTiles()
    {
        for (int i = 0; i < 14; i++)
        {
            tileImages[i].Source = TileImageFiles[handIds[i]];
            tileViews[i].BackgroundColor = IsDoraTile(handIds[i]) ? Color.FromArgb("#FFD54F") : Colors.White;
        }
        selectedIndex = -1;
    }
    
    // 赤ドラ（34・35・36）を通常の種類IDに読み替える
    private int KindOf(int id)
    {
        if (id == 34) return 4; // 赤5萬
        if (id == 35) return 13; // 赤5索
        if (id == 36) return 22; // 赤5筒
        return id;
    }
    
    // ドラ表示牌から、ドラになる種類を出す（次の牌がドラ）
    private int DoraKindFromIndicator(int indicator)
    {
        int kind = KindOf(indicator);
        if (kind < 27)
        {
            int suitBase = kind / 9 * 9;
            return suitBase + ( kind - suitBase + 1) % 9;
        }
        if (kind < 31) return 27 + ( kind - 27 + 1) % 4;// 風牌：東→南→西→北→東
        return 31 + ( kind - 31 + 1) % 3; // 三元牌：白→發→中→白
    }
    
    // その牌がドラ扱いか（ドラの種類と一致、または赤ドラ）
    private bool IsDoraTile(int id)
    {
        return KindOf(id) == doraKind || id >= 34;
    }
    
    // 牌の背景色を「ドラなら金、違えば白」に戻す（選択解除の時に使う）
    private void ResetTileColor(int index)
    {
        tileViews[index].BackgroundColor = IsDoraTile(handIds[index]) ? Color.FromArgb("#FFD54F") : Colors.White;
    }
    
    // 手牌を「種類ごとの枚数」に変換する（判定は全部この配列でやる）
    private int[] BuildCounts()
    {
        int[] counts = new int[34];
        for (int i = 0; i < 14; i++)
        {
            counts[KindOf(handIds[i])]++;
        }
        return counts;
    }
    
    // 4面子1雀頭（または七対子）に完成しているか
    private bool IsComplete(int[] counts)
    {
        // 七対子も完成形として扱う
        int pairKinds = 0;
        for (int id = 0; id < 34; id++)
        {
            if (counts[id] == 2) pairKinds++;
        }
        if (pairKinds == 7) return true;
        if (IsKokushi(counts)) return true;
        
        // 雀頭を1つ決めて、残りが全部面子になるか試す
        for (int head = 0; head < 34; head++)
        {
            if (counts[head] < 2) continue;
            int[] rest = (int[])counts.Clone();
            rest[head] -= 2;
            if (CanFormMelds(rest)) return true;
        }
        return false;
    }
    
    // 残りの牌が全部、刻子か順子に分解できるか
    private bool CanFormMelds(int[] counts)
    {
        // 最初に残っている牌を探す
        int first = -1;
        for (int id = 0; id < 34 ; id++)
        {
            if (counts[id] > 0) {first = id; break;}
        }
        if (first == -1) return true; // 全部使い切った
        
        // 刻子（同じ牌3枚）として使う
        if (counts[first] >= 3)
        {
            counts[first] -= 3;
            bool ok = CanFormMelds(counts);
            counts[first] += 3;
            if (ok) return true;
        }
        
        // 順子（数牌だけ、1〜7から始まる3連番）
        int suitStart = (first / 9) * 9;
        int rank = first - suitStart; // 0~8
        if (first < 27 && rank <= 6)
        {
            if (counts[first + 1] > 0 && counts[first + 2] > 0)
            {
                counts[first]--; counts[first + 1]--;
                counts[first + 2]--;
                bool ok = CanFormMelds(counts);
                counts[first]++; counts[first + 1]++;
                counts[first + 2]++;
                if (ok) return true;
            }
        }
        
        return false;
    }
    
    // 么九牌（1・9・字牌）かどうか
    private bool IsTerminalOrHonor(int id)
    {
        if (id >= 27) return true;
        int rank = id % 9;
        return rank == 0 || rank == 8;
    }
    
    // 三元牌（白31・發32・中33）かどうか
    private bool IsDragon(int id)
    {
        return id >= 31 && id <= 33;
    }
    
    // タンヤオかどうか（么九牌が1枚も無い）
    private bool IsTanyao(int[] counts)
    {
        for (int id = 0; id < 34; id++)
        {
            if (counts[id] > 0 && IsTerminalOrHonor(id)) return false;
        }
        return true;
    }
    
    // 国士無双かどうか（么九牌13種を1枚ずつ＋どれか1種だけ2枚
    private bool IsKokushi(int[] counts)
    {
        int pairs = 0;
        for (int id = 0; id < 34; id++)
        {
            if (!IsTerminalOrHonor(id))
            {
                if (counts[id] > 0) return false;
            }
            else
            {
                if (counts[id] == 0) return false;
                if (counts[id] == 2) pairs++;
                if (counts[id] > 2) return false;
            }
        }
        return pairs == 1;
    }
    
    // 九蓮宝燈かどうか（1スートで 1112345678999＋1枚）
    private bool IsChuuren(int[] counts)
    {
        int suit = -1;
        for (int s = 0; s < 3; s++)
        {
            bool any = false;
            for (int r = 0; r < 9; r ++) if (counts[s * 9 + r] > 0) any = true;
            if (any)
            {
                if (suit >= 0) return false;
                suit = s;
            }
        }
        if (suit < 0) return false;
        for (int id = 27; id < 34; id++) if (counts[id] > 0) return false;
        for (int r = 0; r < 9; r++)
        {
            int c = counts[suit * 9 + r];
            if (r == 0 || r == 8) { if ( c < 3) return false ;}
            else if ( c < 1) return false;
        }
        return true;
    }
    
    // 字一色かどうか（字牌だけ）
    private bool IsTsuuiisou(int[] counts)
    {
        for (int id = 0; id < 27; id++) if (counts[id] > 0) return false;
        return true;
    }
    
    // 清老頭かどうか（1・9だけ、字牌なし）
    private bool IsChinroutou(int[] counts)
    {
        for (int id = 0; id < 34; id++)
        {
            if (counts[id] == 0) continue;
            if ( id >= 27) return false;
            int rank = id % 9;
            if ( rank != 0 && rank != 8) return false;
        }
        return true;
    }
    
    // 緑一色かどうか（2・3・4・6・8索と發だけ）
    private bool IsRyuuiisou(int[] counts)
    {
        int[] green = { 10, 11, 12, 14, 16, 32};
        for (int id = 0; id < 34; id++)
        {
            if (counts[id] == 0) continue;
            bool ok = false;
            foreach ( int g in green) if (g == id) ok = true;
            if (!ok) return false;
        }
        return true;
    }
    
    // 面子の分解を全部列挙する
    // 分解1つは int[5]：[0]=雀頭のID、[1]〜[4]=面子コード
    // 面子コード：順子は開始ID（0〜24）、刻子は 100＋ID
    private List<int[]> EnumerateDecomuposition(int[] counts)
    {
        var results = new List<int[]>();
        for (int head = 0; head < 34; head++)
        {
            if (counts[head] < 2) continue;
            int[] rest = (int[])counts.Clone();
            rest[head] -= 2;
            CollectMelds(rest, head, new List<int>(), results);
        }
        return results;
    }
    
    private void CollectMelds(int[] counts, int head, List<int> melds, List<int[]> results)
    {
        int first = -1;
        for (int id = 0; id < 34; id++)
        {
            if (counts[id] > 0) {first = id; break;}
        }
        if ( first == -1)
        {
            // 全部使い切った＝分解完成
            int[] one = new int[5];
            one[0] = head;
            for ( int i = 0; i < 4; i++) one[i + 1] = melds[i];
            results.Add(one);
            return;
        }
        
        // 刻子として使う
        if (counts[first] >= 3)
        {
            counts[first] -= 3;
            melds.Add(100 + first);
            CollectMelds(counts, head, melds, results);
            melds.RemoveAt(melds.Count - 1);
            counts[first] += 3;
        }
        
        // 順子として使う
        int suitStart = (first / 9) * 9;
        int rank = first - suitStart;
        if (first < 27 && rank <= 6 && counts[first + 1] > 0 && counts[first + 2] > 0)
        {
            counts[first]--; counts[first + 1]--; counts[first + 2]--;
            melds.Add(first);
            CollectMelds(counts, head, melds, results);
            melds.RemoveAt(melds.Count - 1);
            counts[first]++; counts[first + 1]++; counts[first + 2]++;
        }
    }
    
    // 翻と符から、子のツモアガりの合計点（＝コイン）を出す
    private int ScoreFromHanFu(int han, int fu)
    {
        if (han >= 13) return 32000; // 役満（数え役満）
        if (han >= 11) return 24000; // 三倍満
        if (han >= 8) return 16000; // 倍満
        if (han >= 6) return 12000; // 跳満
        if (han >= 5) return 8000; // 満貫
        
        int basic = fu * (1 << (han + 2)); // 基本点
        if (basic >= 1920) return 8000; // 満貫（切り上げ満貫を含む）
        
        int childPay = ((basic + 99) / 100) * 100; // 子の支払い（100点切り上げ)
        int dealerPay = ((basic * 2 + 99) / 100) * 100; // 親の支払い
        return childPay * 2 + dealerPay;
    }
    
    // 完成手の最高点を計算する（アガりでなければ bestScore は 0）
    private void EvaluateHand(int[] counts, out int bestScore, out int bestHan, out int bestFu, out List<string> bestLines)
    {
        bestScore = 0; bestHan = 0; bestFu = 0; bestLines = new List<string>();
        int winTile = KindOf(handIds[13]); // 一番右＝最後に引いた牌がアガり牌
        
        // ドラの枚数（手牌14枚をそのまま数える。裏ドラはリーチの時だけ）
        int doraCount = 0;
        int akaCount = 0;
        int uraCount = 0;
        for (int i = 0; i < 14; i++)
        {
            int k = KindOf(handIds[i]);
            if (k == doraKind) doraCount++;
            if (handIds[i] >= 34) akaCount++;
            if (isRiichi && k == uraKind) uraCount++;
        }
        
        bool tanyao = IsTanyao(counts);
        
        // スート構成（混一色・清一色・混老頭の判定用）
        int suitKinds = 0;
        bool hasHonor = false;
        for (int s = 0; s < 3; s++)
        {
            bool any = false;
            for (int r = 0; r < 9; r++) if (counts[s * 9 + r] > 0) any = true;
            if (any) suitKinds++;
        }
        for (int id = 27; id < 34; id++) if (counts[id] > 0) hasHonor = true;
        bool honitsu = suitKinds == 1 && hasHonor;
        bool chinitsu = suitKinds == 1 && !hasHonor;
        bool allTorH = true;
        for (int id = 0; id < 34; id++)
        {
            if (counts[id] > 0 && !IsTerminalOrHonor(id)) allTorH = false;
        }
        
        // 国士無双の形
        if (IsKokushi(counts))
        {
            var lines = new List<string>();
            lines.Add("国士無双 役満");
            bestScore = 32000; bestHan = 13; bestFu = 25; bestLines = lines;
        }
        
        // 七対子の形（符は25符固定）
        int pairKinds = 0;
        for (int id = 0; id < 34; id++)
        {
            if (counts[id] == 2) pairKinds++;
        }
        if (pairKinds == 7)
        {
            var lines = new List<string>();
            int han = 2;
            lines.Add("七対子 2翻");
            if (isRiichi) { lines.Add("リーチ 1翻"); han += 1;}
            if (isRiichi && ippatsuChance) { lines.Add("一発 1翻"); han += 1;}
            lines.Add("ツモ 1翻"); han += 1;
            if (tanyao) { lines.Add("タンヤオ 1翻"); han += 1;}
            if (allTorH) { lines.Add("混老頭 2翻"); han += 2;}
            if (honitsu) { lines.Add("混一色 3翻"); han += 3;}
            if (chinitsu) { lines.Add("清一色 6翻"); han += 6;}
            if (IsTsuuiisou(counts)) { lines.Clear(); lines.Add("字一色 役満"); han += 13;}
            if (!IsTsuuiisou(counts))
            {
                if (doraCount > 0) { lines.Add($"ドラ {doraCount}翻"); han += doraCount;}
                if (akaCount > 0) { lines.Add($"赤ドラ {akaCount}翻"); han += akaCount;}
                if (uraCount > 0) { lines.Add($"裏ドラ {uraCount}翻"); han += uraCount;}
            }
            int score = ScoreFromHanFu(han, 25);
            bestScore = score; bestHan = han; bestFu = 25; bestLines = lines;
        }
        
        // 通常の4面子1雀頭：分解と「アガり牌の場所」の組み合わせを全部試す
        foreach (int[] dec in EnumerateDecomuposition(counts))
        {
            int head = dec[0];
            for (int winPos = -1; winPos < 4; winPos++) // -1は雀頭、0〜3は面子
            {
                int meldFu = 0;
                bool allSequences = true;
                for (int i = 0; i < 4; i++)
                {
                    int code = dec[ i + 1];
                    if (code >= 100)
                    {
                        allSequences = false;
                        meldFu += IsTerminalOrHonor(code - 100) ? 8 : 4; // 暗刻の符
                    }
                }
                int pairFu = (IsDragon(head) || head == fieldWindId || head == selfWindId ) ? 2 : 0; // 役牌の雀頭
                
                int waitFu = 0;
                bool ryanmen = false;
                if (winPos == -1)
                {
                    if (head != winTile) continue;
                    waitFu = 2; // 単騎待ち
                }
                else
                {
                    int code = dec[winPos + 1];
                    if (code >= 100)
                    {
                        if (code - 100 != winTile) continue;
                        // シャンポン待ち：待ちの符は0、刻子は暗刻扱い
                    }
                    else
                    {
                        if (winTile < code || winTile > code + 2) continue;
                        int pos = winTile - code;
                        int rank = winTile % 9;
                        if (pos == 1) waitFu = 2; // カンチャン
                        else if (pos == 0 && rank == 6) waitFu = 2; // ペンチャン（789の7）
                        else if (pos == 2 && rank == 2) waitFu = 2; // ペンチャン（123の3）
                        else ryanmen = true; // リャンメン
                    }
                }
                
                bool pinfuForm = allSequences && pairFu == 0 && ryanmen;
                int fu;
                if (pinfuForm)
                {
                    fu = 20; // ピンフ・ツモは20符固定
                }
                else
                {
                    fu = 20 + meldFu + pairFu + waitFu + 2; // 副底＋各符＋ツモ符
                    fu = ((fu + 9) / 10) * 10; // 10符単位に切り上げ
                }
                
                var lines = new List<string>();
                int han = 0;
                if (isRiichi) { lines.Add("リーチ 1翻"); han += 1;}
                if (isRiichi && ippatsuChance) { lines.Add("一発 1翻"); han += 1;}
                lines.Add("ツモ 1翻"); han += 1;
                if (tanyao) { lines.Add("タンヤオ 1翻"); han += 1;}
                if (pinfuForm) { lines.Add("ピンフ 1翻"); han += 1;}
                
                int tripletCount = 0;
                int dragonTriplets = 0;
                int windTripletCount = 0;
                var windTripletIds = new List<int>();
                var seqCodes = new List<int>();
                bool allTouch = IsTerminalOrHonor(head);
                for (int i = 0; i < 4; i++)
                {
                    int code = dec[i + 1];
                    if (code >= 100)
                    {
                        tripletCount++;
                        if (IsDragon(code - 100)) dragonTriplets++;
                        if (code - 100 >= 27 && code - 100 <= 30)
                        {
                            windTripletCount++;
                            windTripletIds.Add(code - 100);
                        }
                        if (!IsTerminalOrHonor(code - 100)) allTouch = false;
                    }
                    else
                    {
                        seqCodes.Add(code);
                        int rank = code % 9;
                        if (rank != 0 && rank != 6) allTouch = false;
                    }
                }
                    
                if (dragonTriplets == 3 || tripletCount == 4
                    || (windTripletCount == 3 && head >= 27 && head <= 30)
                    || IsTsuuiisou(counts) || IsChinroutou(counts) || IsRyuuiisou(counts)
                    || ( chinitsu && IsChuuren(counts)) || tripletCount == 4)
                {
                    // 役満は1つだけ数える（ダブル役満はこのモードでは付けない）
                    lines.Clear();
                    if (dragonTriplets == 3) lines.Add("大三元 役満");
                    else if (windTripletCount == 4) lines.Add("大四喜 役満");
                    else if (windTripletCount == 3 && head >= 27 && head <= 30) lines.Add("小四喜 役満");
                    else if (IsTsuuiisou(counts)) lines.Add("字一色 役満");
                    else if (IsChinroutou(counts)) lines.Add("清老頭 役満");
                    else if (IsRyuuiisou(counts)) lines.Add("緑一色 役満");
                    else if (chinitsu && IsChuuren(counts)) lines.Add("九蓮宝燈 役満");
                    else lines.Add("四暗刻 役満");
                    han = 13;
                }
                else
                {
                    // 役牌（三元牌の刻子1つにつき1翻）
                    for (int d = 0; d < dragonTriplets; d++) {lines.Add("役牌 1翻"); han += 1;}
                    // 役牌（風牌の刻子：場風・自風それぞれ1翻、ダブ風なら2翻）
                    foreach (int wid in windTripletIds)
                    {
                        if (wid == fieldWindId) {lines.Add("役牌（場風）"); han += 1;}
                        if (wid == selfWindId) {lines.Add("役牌（自風）"); han += 1;}
                    }
                    // 小三元（役牌2つ分は上の行で数え済み）
                    if (dragonTriplets == 2 && IsDragon(head)) {lines.Add("小三元 2翻"); han += 2;}
                    // 三暗刻
                    if (tripletCount == 3) {lines.Add("三暗刻 2翻"); han += 2;}
                    // 一盃口・二盃口（同じ順子コードの組を数える）
                    int seqPairs = 0;
                    var counted = new List<int>();
                    foreach (int c in seqCodes)
                    {
                        if (counted.Contains(c)) continue;
                        counted.Add(c);
                        int n = 0;
                        foreach (int c2 in seqCodes) if (c2 == c) n++;
                        if (n == 4) seqPairs += 2;
                        else if (n >= 2) seqPairs += 1;
                    }
                    if (seqPairs >= 2) {lines.Add("二盃口 3翻"); han += 3;}
                    else if (seqPairs == 1) {lines.Add("一盃口 1翻"); han += 1;}
                    // 三色同順（3スートに同じ数字の順子）
                    bool sanshoku = false;
                    for (int r = 0; r <= 6; r++)
                    {
                        if (seqCodes.Contains(r) && seqCodes.Contains(9 + r) && seqCodes.Contains(18 + r)) sanshoku = true;
                    }
                    if (sanshoku) {lines.Add("三色同順 2翻"); han += 2;}
                    // 一気通貫（同スートで 123・456・789）
                    bool ikki = false;
                    for (int s = 0; s < 3; s++)
                    {
                        int b = s * 9;
                        if (seqCodes.Contains(b) && seqCodes.Contains(3 + b) && seqCodes.Contains(6 + b)) ikki = true;
                    }
                    if (ikki) {lines.Add("一気通貫 2翻"); han += 2;}
                    // チャンタ系（全ての面子と雀頭がヤオチュウ牌を含む）
                    if (allTorH) {lines.Add("混老頭 2翻"); han += 2;}
                    else if (allTouch && !hasHonor) {lines.Add("純全帯么九 3翻"); han += 3;}
                    else if (allTouch) {lines.Add("混全帯么九 2翻"); han += 2;}
                    // 混一色・清一色
                    if (honitsu) {lines.Add("混一色 3翻"); han += 3;}
                    if (chinitsu) {lines.Add("清一色 6翻"); han += 6;}
                    // ドラ
                    if (doraCount > 0) { lines.Add($"ドラ {doraCount}翻"); han += doraCount;}
                    if (akaCount > 0) { lines.Add($"赤ドラ {akaCount}翻"); han += akaCount;}
                    if (uraCount > 0) { lines.Add($"裏ドラ {uraCount}翻"); han += uraCount;}
                }
            
                int score = ScoreFromHanFu( han, fu);
                if (score > bestScore)
                {
                bestScore = score; bestHan = han; bestFu = fu; bestLines = lines;
                }
            }
        }
    }
    
    // 13枚の形がテンパイか：何か1枚引けばアガれる形なら true
    // counts は13枚ぶんのカウント配列を受け取る
    private bool IsTenpai13(int[] counts)
    {
        // 宣言後は右端の1枚しか入れ替わらないので、
        // 左13枚＋何か1枚でアガれる形かどうかで判定する
        for (int draw = 0; draw < 34; draw++)
        {
            if (counts[draw] >= 4) continue;
            counts[draw]++;
            if (IsComplete(counts)) return true;
            counts[draw]--;
        }
        return false;
    }
    
    // リーチできるか：完成済みの手は不可
    // どれか1枚を切るとテンパイになる手なら可（本家方式）
    private bool CanRiichi()
    {
        int[] counts = BuildCounts();
        if (IsComplete(counts)) return false;
        for (int cut = 0; cut < 34; cut++)
        {
            if (counts[cut] == 0) continue;
            counts[cut]--;
            bool tenpai = IsTenpai13(counts);
            counts[cut]++;
            if (tenpai) return true;
        }
        return false;
    }
    
    private void RefreshRiichiButton()
    {
        if (riichiSelecting)
        {
            // 切り牌の選択中は、ボタンを出したままにする（取消に使う）
            riichiButton.IsVisible = true;
            riichiButton.IsEnabled = true;
            return;
        }
        if (isRiichi)
        {
            // 宣言済み：姿は見えるけど押せない
            riichiButton.IsVisible = true;
            riichiButton.IsEnabled = false;
        }
        else
        {
            // 押せるタイミング（テンパイ）だけ姿を見せる
            riichiButton.IsVisible = CanRiichi();
            riichiButton.IsEnabled = riichiButton.IsVisible;
        }
    }
    
    // リーチ宣言（1回だけ）。精算は JudgeHand でやる
    private void OnRiichiClicked(object sender, EventArgs e)
    {
        if (isFinished) return;
        if (isRiichi) return;
        if (remainingExchanges <= 0) return;
        
        if (riichiSelecting)
        {
            // もう一度押したら選択モードを取り消す
            riichiSelecting = false;
            riichiButton.Text = "リーチ";
            return;
        }
        
        // 宣言はまだ成立させない。切る牌をタップしてもらう
        riichiSelecting = true;
        riichiButton.Text = "切る牌をタップ";
        
        // 牌の選択中表示が残っていたら消す
        if (selectedIndex >= 0)
        {
            ResetTileColor(selectedIndex);
            selectedIndex = -1;
        }
    }
    
    // リーチ後の自動ツモ切り：3秒ごとに一番右の牌を交換し続ける
    
    private async void StartRiichiAuto()
    {
        while (isRiichi && !isFinished && remainingExchanges > 0)
        {
            await Task.Delay(3000);
            
            // 待っている間に終わっていたら止める
            if (!isRiichi || isFinished || remainingExchanges <= 0) break;
            
            // アガり牌を引いていたら、ツモボタンに任せて止める
            if (IsComplete(BuildCounts())) break;
            
            DoExchange(13); // 一番右＝ツモ切り
            
            // 最初のツモ切りでアガれなかったら、一発チャンスはここで消える
            if (!IsComplete(BuildCounts())) ippatsuChance = false;
        }
    }
    
    private void RefreshTsumoButton()
    {
        // 完成している時だけ姿を見せる
        tsumoButton.IsVisible = ! isFinished && IsComplete(BuildCounts());
    }
    
    private void OnTsumoClicked(object sender, EventArgs e)
    {
        if (isFinished) return;
        JudgeHand();
    }
    
    private void OnTileTapped(int index)
    {
        if (isFinished) return;
        
        // リーチの切り牌を選んでいる時：タップ＝その牌を切って宣言成立
        if (riichiSelecting)
        {
            // その牌を切るとテンパイになる場合だけ受け付ける
            int[] counts = BuildCounts();
            counts[KindOf(handIds[index])]--;
            if (!IsTenpai13(counts)) return;
            
            riichiSelecting = false;
            isRiichi = true;
            helpButton.IsEnabled = false;
            DoExchange(index); // 切る牌は山へ、右端の牌が手に加わり、新しい牌が右端へ（交換回数-1）
            // 本家寄せ：宣言と同時に引いた牌で完成した場合は一発にしない。
            // 完成していない時だけ、最初のツモ切りに一発チャンスを付ける
            ippatsuChance = !IsComplete(BuildCounts());
            riichiButton.Text = "リーチ宣言中！";
            riichiButton.IsEnabled = false;
            StartRiichiAuto();
            return;
        }
        if (remainingExchanges <= 0) return;
        if (isRiichi) return; // リーチ後は手牌を崩せない（自動ツモ切りに任せる）
        
        if (selectedIndex!= index)
        {
            // 選択（前の選択は解除する）
            if (selectedIndex >= 0)
            {
                ResetTileColor(selectedIndex);
            }
            selectedIndex = index;
            tileViews[selectedIndex].BackgroundColor = Colors.LightYellow;
            return;
        }
        
        // 同じ牌を2回タップ → その牌だけ交換
        DoExchange(index);
    }
    
    // 牌を1枚交換する本体（手動タップと、リーチ後の自動ツモ切りで共用）
    private void DoExchange(int index)
    {
        wall.Add(handIds[index]); // 捨てる牌は山に戻す
        int drawnTile = DrawTile(); // 先に新しい牌を引いておく
        
        if (index == 13)
        {
            // ツモ切り：一番右の牌そのものを交換した
            // 左の13枚はもう整っているので並べ替えない。新牌は一番右へ
            handIds[13] = drawnTile;
        }
        else
        {
            // ツモ切りじゃない：一番右にあった牌を左側に組み入れて整える
            handIds[index] = handIds[13];
            handIds[13] = drawnTile; // 新しく引いた牌は一番右に表示
            Array.Sort(handIds, 0, 13, Comparer<int>.Create((a, b) => KindOf(a).CompareTo(KindOf(b)))); // 左の13枚だけ並べ替える
        }
        RefreshTiles();
        RefreshRiichiButton();
        RefreshTsumoButton();
        
        remainingExchanges--;
        turnLabel.Text = $"残り交換回数: {remainingExchanges}回";
        
        // 完成したらツモボタンが出る（押すかどうかはプレイヤー次第）
        // 交換回数が尽きたら、その時点の手で自動判定
        if (remainingExchanges == 0)
        {
            JudgeHand();
        }
    }
    
    private async void JudgeHand()
    {
        if (isFinished) return;
        isFinished = true;
        
        int[] counts = BuildCounts();
        
        EvaluateHand(counts, out int score, out int han, out int fu, out List<string> yakuLines);
        
        string summary;
        if (score > 0)
        {
            // アガり：点数がそのままコインになる
            // リーチ供託は「払って、アガれば戻る」で相殺されるので、点数だけが増える
            totalCoins = score;
            summary = $"{han}翻 {fu}符\n {totalCoins}コイン";
        }
        else if (isRiichi)
        {
            // リーチしてアガれなかった：供託の1,000は戻らない
            totalCoins = -1000;
            yakuLines.Add("リーチ供託 没収 -1,000コイン");
            summary = $"{totalCoins}コイン";
        }
        else
        {
            totalCoins = 0;
            yakuLines.Add("役なし ±0コイン");
            summary = $"{totalCoins}コイン";
        }
        
        // 役を2列に分けて表示する（本家方式）
        int half = (yakuLines.Count + 1) / 2;
        yakuLeftLabel.Text = string.Join("\n", yakuLines.GetRange(0, half));
        yakuRightLabel.Text = string.Join("\n", yakuLines.GetRange(half, yakuLines.Count - half));
        yakuRow.IsVisible = true;
        turnLabel.Text = score > 0 ? $"{han}翻 {fu}符" : "";
        turnLabel.IsVisible = score > 0;
        totalLabel.Text = $"{totalCoins}コイン";
        totalLabel.IsVisible = true;
        
        // 結果を見せて、画面がタップされたらコインを渡してスロットへ戻る
        tsumoButton.IsVisible = false;
        riichiButton.IsVisible = false;
        helpButton.IsVisible = false;
        
        // 結果画面の並び替え：局・ドラと手牌を上に寄せ、結果はその下に置く（本家方式）
        var stack = rootStack;
        stack.VerticalOptions = LayoutOptions.Start;
        stack.Padding = new Thickness(20, 8); // 上下の余白 20→8
        stack.Spacing = 6;                    // 行の間隔 15→6
        titleLabel.IsVisible = false;
        windLabel.IsVisible = false;
        stack.Children.Remove(windRow);
        stack.Children.Remove(handLayout);
        stack.Children.Insert(1, windRow);
        stack.Children.Insert(2, handLayout);
        foreach ( var v in tileViews)
        {
            v.WidthRequest = 30;
            v.HeightRequest = 44;
        }
        
        // リーチでアガった時だけ、裏ドラ表示牌をめくって見せる（本家方式）
        if ( score > 0 && isRiichi)
        {
            windRow.Children.Add(new Label { Text = "裏ドラ表示", FontSize = 16, TextColor = Colors.White, VerticalOptions = LayoutOptions.Center});
            windRow.Children.Add(uraImage);
        }
        
        tapLabel.IsVisible = true;
        var tcs = new TaskCompletionSource();
        var tap = new TapGestureRecognizer();
        tap.Tapped += (s, e) => tcs.TrySetResult();
        Content.GestureRecognizers.Add(tap);
        await tcs.Task;
        
        Content.GestureRecognizers.Remove(tap);
        onBonusFinished?.Invoke(totalCoins);
        await Navigation.PopAsync();
    }
    
    private async void OnHelpClicked(object sender, EventArgs e)
    {
        await DisplayAlertAsync("麻雀BONUSの遊び方",
        "牌を1回タップすると選択、もう1回タップするとその牌を交換します。\n" +
        "一番右の牌を交換するとツモ切りになります。\n\n" +
        "交換は18回まで。尽きたらその手で判定されます。\n" +
        "手が完成したらツモボタンが出ます。点数がそのままコインになります。\n\n" +
        "テンパイしたらリーチできます。リーチボタンを押して、切る牌をタップすると宣言です。\n" +
        "供託1,000コインはアガれば戻り、アガれなければ没収です。リーチ後は自動でツモ切りします。\n",
        "OK");
    }
    
    //麻雀の間だけ横画面にする
    protected override void OnAppearing()
    {
        base.OnAppearing();
        var activity = Microsoft.Maui.ApplicationModel.Platform.CurrentActivity;
        if (activity != null)
        {
            activity.RequestedOrientation = Android.Content.PM.ScreenOrientation.Landscape;
        }
    }
    
    //スロットに戻るときは画面の向きを元に戻す
    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        var activity = Microsoft.Maui.ApplicationModel.Platform.CurrentActivity;
        if (activity != null)
        {
            activity.RequestedOrientation = Android.Content.PM.ScreenOrientation.Unspecified;
        }
    }
}