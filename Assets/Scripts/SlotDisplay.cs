using UnityEngine;
using static ArcadeSkin;

internal sealed class SlotDisplay
{
    // Map the supplied textures to descending payout order.
    private static readonly int[] PayOrder = { 0, 3, 2, 1 };
    private readonly Texture2D background = Resources.Load<Texture2D>("bg_gradient");
    private readonly Jackpot game;
    private readonly ArcadeSkin ui = new ArcadeSkin();
    private readonly CabinetView cabinet;
    private SlotRound Round => game.Round;

    public SlotDisplay(Jackpot game)
    {
        this.game = game;
        cabinet = new CabinetView(game, ui);
    }

    public void Dispose() => ui.Dispose();

    public void Draw()
    {
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), background, ScaleMode.ScaleAndCrop);
        bool portrait = Screen.width < Screen.height * 1.08f;
        bool tall = Screen.height > Screen.width * 1.76f;
        float width = portrait ? 744 : 1472;
        float height = tall ? 1436 : portrait ? 1192 : 784;
        float scale = Mathf.Min(Screen.width / width, Screen.height / height);
        var previous = GUI.matrix;
        var origin = new Vector3((Screen.width - width * scale) / 2, (Screen.height - height * scale) / 2);
        GUI.matrix = Matrix4x4.TRS(origin, Quaternion.identity, Vector3.one * scale);

        // Both layouts keep the full pay table visible while operating the controls.
        float machineX = portrait ? -64 : 324;
        float machineY = portrait ? 183 : 44;
        GUI.BeginGroup(new Rect(machineX, machineY, 816, 624));
        cabinet.Draw();
        GUI.EndGroup();
        float deckScale = tall ? 1.14f : 1;
        var layout = GUI.matrix;
        GUI.matrix = layout * Matrix4x4.TRS(new Vector3((width - 612 * deckScale) / 2, machineY + 548),
            Quaternion.identity, new Vector3(deckScale, deckScale, 1));
        Controls(new Rect(0, 0, 612, 148));
        GUI.matrix = layout;
        if (portrait)
        {
            CompactBalance(new Rect(18, 14, 708, 151));
            if (tall) PayTable(new Rect(18, 921, 708, 494), false);
            else PayTable(new Rect(18, 898, 708, 273), true);
        }
        else
        {
            Balance(new Rect(1128, 172, 312, 458));
            PayTable(new Rect(32, 172, 380, 458), false);
        }
        GUI.matrix = previous;
    }

    private void Controls(Rect area)
    {
        ui.Panel(area);
        GUI.BeginGroup(area);
        bool idle = !Round.Running;
        bool canRaise = idle && Round.Bet < Round.BetLimit;
        ui.Text(new Rect(20, 18, 228, 30), game.Draft == null ? "BET • TYPE A NUMBER" : game.ValidDraft ? "ENTER TO SET" : "BET 1 TO " + Round.BetLimit, 17, game.ValidDraft ? Lilac : Gold);
        Fill(new Rect(88, 51, 92, 71), Ink, 10);
        ui.Text(new Rect(88, 51, 92, 43), game.Draft ?? Round.Bet.ToString(), 34, game.Draft == null ? Milk : game.ValidDraft ? Mint : Amber);
        ui.Text(new Rect(88, 90, 92, 25), game.Draft != null ? "ESC CANCEL" : Round.Bet == 1 ? "CREDIT" : "CREDITS", 15, Gold);
        if (ui.Button(new Rect(22, 53, 62, 73), "-", 36, idle && Round.Bet > 1))
            game.SelectBet(Round.Bet - 1);
        if (ui.Button(new Rect(184, 53, 62, 73), "+", 34, canRaise))
            game.SelectBet(Round.Bet + 1);
        if (ui.Button(new Rect(257, 29, 110, 96), "MAX\nBET", 23, canRaise))
            game.SelectBet(Round.BetLimit);

        string action = !idle ? "SPINNING" : Round.OutOfCredits ? "REPLAY" : "SPIN";
        if (ui.Button(new Rect(376, 25, 214, 104), action, idle ? 38 : 27, idle && game.ValidDraft, true))
            game.Spin();
        GUI.EndGroup();
    }

    private void PayTable(Rect area, bool compact)
    {
        ui.Panel(area);
        GUI.BeginGroup(area);
        bool large = !compact && area.width > 500;
        if (compact)
        {
            ui.Text(new Rect(26, 18, 190, 47), "PAY TABLE", 26, Gold);
            ui.Text(new Rect(224, 18, 460, 47), "Match 3 on the center line", 23, Milk);
        }
        else
        {
            ui.Heading(area.width, "PAY TABLE", large ? 29 : 27, 23);
            ui.Text(new Rect(0, 60, area.width, 30), "Match 3 on the center line", large ? 23 : 19, Milk);
            float w = area.width - 44;
            int size = large ? 21 : 15;
            ui.Text(new Rect(22, 98, w * .5f, 29), "COMBINATION", size, Lilac);
            ui.Text(new Rect(22 + w * .5f, 98, w * .19f, 29), "PAYS", size, Lilac);
            ui.Text(new Rect(22 + w * .69f, 98, w * .31f, 29), "CREDITS", size, Lilac);
        }

        for (int i = 0; i < PayOrder.Length; i++)
        {
            float stride = large ? 85 : 76;
            var row = compact ? new Rect(21 + i % 2 * 337, 72 + i / 2 * 92, 329, 83)
                              : new Rect(22, 132 + i * stride, area.width - 44, stride - 8);
            PayRow(row, PayOrder[i], large);
        }
        GUI.EndGroup();
    }

    private void PayRow(Rect row, int symbol, bool large)
    {
        bool won = game.Won && Round.LastBet == Round.Bet && Round.Stop(0) == symbol;
        Fill(row, won ? Gold : new Color32(66, 57, 135, 255), 12);
        Fill(Inset(row, won ? 3 : 1), won ? new Color32(70, 43, 51, 255) : Ink, 10);
        float y = row.center.y;
        float size = large ? 61 : 46;
        float w = row.width;
        for (int i = 0; i < SlotRound.Reels; i++)
        {
            float x = row.x + w * .25f + (i - 1) * (large ? 88 : 52);
            cabinet.Symbol(new Rect(x - size / 2, y - size / 2, size, size), symbol);
        }
        Fill(new Rect(row.x + w * .5f, y - 18, 1, 36), Violet);
        ui.Text(new Rect(row.x + w * .5f, row.y, w * .19f, row.height),
            SlotRound.Multiplier(symbol) + "x", large ? 28 : 20, Lilac);
        if (Round.Payout(symbol) < 1000) ui.Coin(row.x + w * .75f, y, large ? 34 : 24);
        float left = Round.Payout(symbol) < 1000 ? .78f : .70f;
        ui.Text(new Rect(row.x + w * left, row.y, w * (.98f - left), row.height),
            Round.Payout(symbol).ToString(), large ? 35 : 26, Gold);
    }

    private void Balance(Rect area)
    {
        ui.Panel(area);
        GUI.BeginGroup(area);
        ui.Heading(area.width, "DEMO BALANCE", 23, 23);
        Fill(new Rect(23, 72, 266, 106), Ink, 14);
        BalanceReadout(156, 119);
        Stat(26, 181, 260, "Last win", Round.LastWin);
        Stat(26, 216, 260, "Best win", Round.BestWin);
        Stat(26, 251, 260, "Total spins", Round.Spins);
        Fill(new Rect(26, 294, 260, 2), Violet);
        Settings(23, 305, 266, 41);
        GUI.EndGroup();
    }

    private void CompactBalance(Rect area)
    {
        ui.Panel(area);
        GUI.BeginGroup(area);
        ui.Text(new Rect(15, 14, 234, 35), "DEMO BALANCE", 22, Gold);
        BalanceReadout(132, 81);
        Stat(262, 16, 202, "Last win", Round.LastWin);
        Stat(262, 55, 202, "Best win", Round.BestWin);
        Stat(262, 94, 202, "Total spins", Round.Spins);
        Settings(490, 11, 194, 38);
        GUI.EndGroup();
    }

    private void BalanceReadout(float x, float y)
    {
        string amount = Round.Credits.ToString();
        int size = Mathf.Min(47, 285 / amount.Length);
        float span = 52 + amount.Length * size * .56f;
        ui.Coin(x - span / 2 + 19, y - 7, 39);
        ui.Text(new Rect(x - span / 2 + 44, y - 42, span - 39, 68), amount, size, Gold);
        ui.Text(new Rect(x - 90, y + 20, 180, 28), Round.Credits == 1 ? "CREDIT" : "CREDITS", 17, Lilac);
    }

    private void Stat(int x, int y, int width, string name, System.Numerics.BigInteger value)
    {
        var rect = new Rect(x, y, width, 40);
        ui.Text(rect, name, 21, Lilac, TextAnchor.MiddleLeft, false);
        rect.xMin += 105;
        ui.Text(rect, value.ToString(), 24, Milk, TextAnchor.MiddleRight);
    }

    private void Settings(int x, int y, int width, int height)
    {
        if (ui.Switch(new Rect(x, y, width, height), "Sound", game.SoundOn, true)) game.ToggleSound();
        if (ui.Switch(new Rect(x, y + height + 7, width, height), "Music", game.MusicOn, true)) game.ToggleMusic();
        if (ui.Switch(new Rect(x, y + 2 * (height + 7), width, height), "Turbo", game.Turbo, !Round.Running))
            game.ToggleTurbo();
    }
}
