using System;

public sealed class SlotRound
{
    public const int Symbols = 4;
    public const int Reels = 3;
    private readonly Func<int> draw;
    private readonly int[] stops = { 1, 0, 2 };
    public int Credits { get; private set; } = 100;
    public bool Running { get; private set; }
    public int Award { get; private set; }
    public int Stop(int reel) => stops[reel];

    public SlotRound(Func<int> drawSymbol) => draw = drawSymbol;

    // Gross returns in artwork order: seven, cherries, bell, BAR.
    public static int Multiplier(int symbol) => symbol switch
    {
        0 => 30, 1 => 6, 2 => 10, 3 => 14,
        _ => throw new ArgumentOutOfRangeException(nameof(symbol))
    };

    public bool Begin(int wager)
    {
        if (Running || wager <= 0 || Credits < wager) return false;
        Running = true;
        Credits -= wager;
        for (int i = 0; i < Reels; i++) stops[i] = draw();
        Award = stops[0] == stops[1] && stops[1] == stops[2]
            ? wager * Multiplier(stops[0]) : 0;
        return true;
    }

    public void Settle()
    {
        if (!Running) return;
        Running = false;
        Credits += Award;
    }
}
