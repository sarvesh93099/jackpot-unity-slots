using System;

public sealed class SlotRound
{
    public const int Symbols = 4;
    public const int Reels = 3;
    public const int MaxBet = 10;
    private readonly Func<int> draw;
    private readonly int[] stops = { 1, 0, 2 };
    public int Credits { get; private set; } = 100;
    public int Bet { get; private set; } = 1;
    public int BetLimit => Math.Min(Credits, MaxBet);
    public int Spins { get; private set; }
    public int LastBet { get; private set; }
    public int LastWin { get; private set; }
    public int BestWin { get; private set; }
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

    public void SelectBet(int amount)
    {
        if (!Running && amount >= 1 && amount <= BetLimit) Bet = amount;
    }

    // The pay table and settlement must always quote the same gross award.
    public int Payout(int symbol) => Bet * Multiplier(symbol);

    public bool Begin()
    {
        if (Running || Credits < Bet) return false;
        Running = true;
        Credits -= Bet;
        for (int i = 0; i < Reels; i++) stops[i] = draw();
        Award = stops[0] == stops[1] && stops[1] == stops[2]
            ? Payout(stops[0]) : 0;
        return true;
    }

    public void Settle()
    {
        if (!Running) return;
        Running = false;
        Credits += Award;
        LastBet = Bet;
        Spins++;
        if (Award > 0)
        {
            LastWin = Award;
            BestWin = Math.Max(BestWin, Award);
        }
        if (Credits > 0) Bet = Math.Min(Bet, Credits);
    }
}
