using UnityEngine;
using static ArcadeSkin;

internal sealed class CabinetView
{
    private readonly Jackpot game;
    private readonly ArcadeSkin ui;
    private readonly Texture2D cabinet = Resources.Load<Texture2D>("slot-machine4");
    private readonly Texture2D glass = Resources.Load<Texture2D>("slot-machine5");
    private readonly Texture2D lever = Resources.Load<Texture2D>("slot-machine2");
    private readonly Texture2D[] symbols = new Texture2D[SlotRound.Symbols];

    public CabinetView(Jackpot game, ArcadeSkin ui)
    {
        this.game = game;
        this.ui = ui;
        for (int i = 0; i < symbols.Length; i++)
            symbols[i] = Resources.Load<Texture2D>("slot-symbol" + (i + 1));
    }

    public void Symbol(Rect r, int id) => GUI.DrawTexture(r, symbols[id]);

    // All coordinates here are in the supplied 816 x 624 cabinet artwork.
    public void Draw()
    {
        var machine = new Rect(0, 0, 816, 624);
        // Soft reflected light behind the cabinet.
        for (int i = 0; i < 6; i++)
            Fill(new Rect(116 + i * 8, 8 + i * 6, 592 - i * 16, 550 - i * 10),
                game.Won ? new Color(.25f, 1, .8f, .035f) : new Color(.58f, .36f, 1, .055f), 170);
        GUI.DrawTexture(machine, glass);
        GUI.DrawTexture(machine, cabinet);
        DrawMarquee();
        DrawLever();
        for (int i = 0; i < SlotRound.Reels; i++) DrawReel(i);

        Color line = game.Won ? Mint : Gold;
        Fill(new Rect(218, 300, 390, 3), line, 1);
        Fill(new Rect(218, 398, 390, 3), line, 1);
        ui.Text(new Rect(185, 320, 34, 60), ">", 32, line);
        ui.Text(new Rect(607, 320, 34, 60), "<", 32, line);
        Fill(new Rect(196, 485, 433, 54), game.Won ? Gold : Violet, 9);
        Fill(new Rect(198, 487, 429, 50), Ink, 7);
        ui.Text(new Rect(200, 486, 425, 52), Status(), game.Won ? 24 : 21, game.Won ? Gold : Milk);
        if (game.Won && game.SinceStop < 2.4f) Celebrate();
    }

    private string Status()
    {
        SlotRound round = game.Round;
        if (round.Running) return "Good luck!";
        if (round.OutOfCredits) return "Out of credits. Replay for 100.";
        if (game.Draft != null) return game.ValidDraft ? "Press Enter to set bet or Space to spin" : "Bet must be between 1 and " + round.BetLimit;
        if (game.Won && round.LastBet != round.Bet)
            return "Won " + round.Award + " credits on bet " + round.LastBet;
        if (game.Won) return (game.Sevens ? "JACKPOT!   +" : "WIN!   +") + round.Award + " CREDITS";
        if (round.Spins > 0) return "No match on the center line";
        return "Press SPIN or pull the red lever";
    }

    private void DrawMarquee()
    {
        float clock = Time.unscaledTime;
        int chase = Mathf.FloorToInt(clock * (game.Round.Running ? 11 : 4));
        for (int i = -9; i <= 9; i++)
        {
            // Leave room at both ends of the JACKPOT lettering.
            float angle = Mathf.Abs(i) <= 5 ? i * .135f : Mathf.Sign(i) * (.93f + (Mathf.Abs(i) - 6) * .12f);
            float x = 412 + Mathf.Sin(angle) * 251;
            float y = 210 - Mathf.Cos(angle) * 180;
            bool lit = game.Won || (i + chase) % 3 == 0;
            if (lit) Fill(new Rect(x - 17, y - 17, 34, 34), new Color(1,.65f,.16f,.11f), 17);
            if (lit) Fill(new Rect(x - 10, y - 10, 20, 20), new Color(1,.6f,.12f,.23f), 10);
            Fill(new Rect(x - 5, y - 5, 10, 10), lit ? Milk : Amber, 5);
            Fill(new Rect(x - 3, y - 4, 6, 6), lit ? Color.white : Gold, 3);
        }
    }

    private void DrawLever()
    {
        float pull = Mathf.Clamp01(game.Elapsed * 2);
        float shift = game.Round.Running ? 115 * Mathf.Pow(Mathf.Sin(pull * Mathf.PI), 2) : 0;
        GUI.BeginGroup(new Rect(670, 200, 124, 329));
        GUI.DrawTexture(new Rect(-670, shift - 200, 816, 624), lever);
        GUI.EndGroup();
        if (Hit(new Rect(670, 284, 110, 243), !game.Round.Running)) game.Spin();
    }

    private void DrawReel(int index)
    {
        float position = game.Position(index);
        int step = Mathf.FloorToInt(position);
        GUI.BeginGroup(new Rect(229 + index * 130, 246, 108, 210));
        for (int row = -2; row <= 1; row++)
        {
            float offset = row + position - step;
            int symbol = (step - row + SlotRound.Symbols) % SlotRound.Symbols;
            float size = 86 - Mathf.Abs(offset) * 12;
            if (game.Won && row == 0 && game.SinceStop < 2)
                size += 6 * Mathf.Sin(game.SinceStop * Mathf.PI * 4);

            GUI.color = new Color(1, 1, 1, Mathf.Clamp01(1.12f - .79f * Mathf.Abs(offset)));
            Symbol(new Rect(54 - size / 2, 105 + offset * 96 - size / 2, size, size), symbol);
        }
        GUI.color = Color.white;
        for (int band = 0; band < 8; band++)
        {
            var shade = new Color(.08f, .04f, .24f, .32f - band * .04f);
            Fill(new Rect(0, band * 6, 108, 6), shade, 0);
            Fill(new Rect(0, 204 - band * 6, 108, 6), shade, 0);
        }
        Fill(new Rect(3, 57, 102, 4), new Color(1,1,1,.32f), 2);
        GUI.EndGroup();
    }

    private void Celebrate()
    {
        // The two fountains stay outside the payline and never consume game RNG.
        int count = game.Sevens ? 34 : 14;
        for (int i = 0; i < count; i++)
        {
            float t = game.SinceStop - (i % 7) * .09f;
            if (t < 0 || t > 1.7f) continue;
            float side = i % 2 == 0 ? -1 : 1;
            float x = 412 + side * (223 + t * (36 + i * 29 % 109));
            float y = 453 - (660 + i * 37 % 320) * t + 625 * t * t;
            if (y > 497) continue;
            ui.Coin(x, y, 12 + i * 7 % 15);
        }
    }
}
