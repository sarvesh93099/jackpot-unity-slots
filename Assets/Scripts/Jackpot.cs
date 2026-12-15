using UnityEngine;
using Cue = ArcadeSound.Cue;

public sealed class Jackpot : MonoBehaviour
{
    private readonly ReelMotion[] reels = new ReelMotion[SlotRound.Reels];
    private ArcadeSound audioBank;
    private SlotDisplay display;
    private float start, finish;
    private bool turbo;

    public SlotRound Round { get; private set; }
    public bool SoundOn => audioBank.Enabled;
    public bool Turbo => turbo;
    public float Elapsed => (Time.unscaledTime - start) * (turbo ? 2f : 1f);
    public float SinceStop => Time.unscaledTime - finish;
    public bool Won => !Round.Running && Round.Award > 0;
    public bool Sevens => Won && Round.Stop(0) == 0;
    public float Position(int reel) => reels[reel].Position;

    private void Awake()
    {
        audioBank = new ArcadeSound(gameObject);
        display = new SlotDisplay(this);
        ResetGame();
    }

    private void ResetGame()
    {
        Round = new SlotRound(() => Random.Range(0, SlotRound.Symbols));
        for (int i = 0; i < reels.Length; i++)
            reels[i] = new ReelMotion(Round.Stop(i));
    }

    public bool MusicOn => audioBank.MusicOn;
    public void ToggleMusic() => audioBank.ToggleMusic();
    public string Draft { get; private set; }
    public bool ValidDraft => Draft == null ||
        (System.Numerics.BigInteger.TryParse(Draft, out var value) && value > 0 && value <= Round.BetLimit);

    private void ReadBet()
    {
        if (Round.Running || Round.BetLimit < 1) return;
        foreach (char key in Input.inputString)
        {
            if (key >= '0' && key <= '9' && (Draft?.Length ?? 0) <= Round.Credits.ToString().Length)
                Draft = (Draft == "0" ? "" : Draft) + key;
        }
        if (Input.GetKeyDown(KeyCode.Backspace) && Draft != null)
            Draft = Draft.Length <= 1 ? null : Draft.Substring(0, Draft.Length - 1);
        if (Input.GetKeyDown(KeyCode.Escape)) Draft = null;
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)) ApplyBet();
    }

    private bool ApplyBet()
    {
        if (!ValidDraft) return false;
        if (Draft != null) SelectBet(System.Numerics.BigInteger.Parse(Draft));
        return true;
    }

    public void SelectBet(System.Numerics.BigInteger amount)
    {
        Draft = null;
        var before = Round.Bet;
        Round.SelectBet(amount);
        if (Round.Bet != before) audioBank.Play(Cue.Select);
    }

    public void ToggleSound() => audioBank.Toggle();

    public void ToggleTurbo()
    {
        if (Round.Running) return;
        turbo = !turbo;
        audioBank.Play(Cue.Select);
    }

    public void Spin()
    {
        if (Round.Running) return;
        if (Round.Credits <= 1)
        {
            ResetGame();
            audioBank.Play(Cue.Select);
            return;
        }
        if (!ApplyBet() || !Round.Begin()) return;
        start = Time.unscaledTime;
        for (int i = 0; i < reels.Length; i++)
            reels[i].Start(i, Round.Stop(i));
        audioBank.Play(Cue.Pull);
    }

    private void Update()
    {
        ReadBet();
        if (Input.GetKeyDown(KeyCode.N)) ToggleMusic();
        if (Input.GetKeyDown(KeyCode.M)) ToggleSound();
        if (Input.GetKeyDown(KeyCode.T)) ToggleTurbo();
        if (Input.GetKeyDown(KeyCode.LeftArrow)) SelectBet(Round.Bet - 1);
        if (Input.GetKeyDown(KeyCode.RightArrow)) SelectBet(Round.Bet + 1);
        if (Input.GetKeyDown(KeyCode.Space)) Spin();
        if (!Round.Running) return;

        // Turbo scales only the visual clock. The three stops are already locked.
        float elapsed = Elapsed;
        foreach (var reel in reels)
        {
            if (!reel.Moving) continue;
            reel.Sample(elapsed);
            if (!reel.Moving) audioBank.Play(Cue.Stop);
        }
        if (reels[reels.Length - 1].Moving) return;
        Round.Settle();
        finish = Time.unscaledTime;
        if (Won) audioBank.Play(Sevens ? Cue.Sevens : Cue.Win);
    }

    private void OnGUI() => display.Draw();
    private void OnDestroy() => display?.Dispose();
}
