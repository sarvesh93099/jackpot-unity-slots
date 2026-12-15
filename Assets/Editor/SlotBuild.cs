using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class SlotBuild
{
    private const string ScenePath = "Assets/Scenes/Jackpot.unity";

    [MenuItem("Slots/Verify rounds")]
    public static void Verify()
    {
        VerifyMotion();
        int[] prizes = { 30, 6, 10, 14 };
        for (int bet = 1; bet <= 100; bet++)
        for (int n = 0; n < 64; n++)
        {
            int[] stops = { n / 16, n / 4 % 4, n % 4 };
            int cursor = 0;
            var round = new SlotRound(() => stops[cursor++]);
            round.SelectBet(bet);
            round.SelectBet(0);
            round.SelectBet(101);
            if (round.Bet != bet || !round.Begin() || round.Begin() || round.Credits != 100 - bet)
                throw new Exception("Wager validation failed");
            round.SelectBet(bet == 1 ? 2 : 1);
            if (round.Bet != bet) throw new Exception("Bet changed during a spin");
            for (int i = 0; i < 3; i++)
            {
                var reel = new ReelMotion(3);
                reel.Start(i, round.Stop(i));
                reel.Sample(.8f);
                if (!reel.Moving) throw new Exception("Premature stop");
                reel.Sample(3);
                if (reel.Position != stops[i] || reel.Moving) throw new Exception("Incorrect stop");
            }
            round.Settle();
            round.Settle();
            // Equal base-four digits give 000, 111, 222, 333 (decimal 0, 21, 42, 63).
            int expected = n % 21 == 0 ? bet * prizes[stops[0]] : 0;
            if (round.Credits != 100 - bet + expected || round.Award != expected ||
                round.LastWin != expected || round.BestWin != expected || round.Spins != 1 || round.LastBet != bet ||
                round.Bet != Math.Min(bet, 100 - bet + expected) ||
                round.Payout(stops[0]) != round.Bet * prizes[stops[0]])
                throw new Exception($"Incorrect payout for triple {n}, bet {bet}");
        }
        int draw = 0;
        var balance = new SlotRound(() => draw++ % 4);
        balance.SelectBet(9);
        for (int i = 0; i < 11; i++)
        {
            if (!balance.Begin()) throw new Exception("Affordable wager rejected");
            balance.Settle();
        }
        balance.SelectBet(2);
        if (balance.Credits != 1 || balance.Bet != 1 || balance.OutOfCredits || !balance.Begin())
            throw new Exception("Low balance limit failed");
        if (balance.OutOfCredits) throw new Exception("Replay before settlement");
        balance.Settle();
        if (!balance.OutOfCredits || balance.Begin()) throw new Exception("Empty balance accepted");
        var wins = new SlotRound(() => 0);
        for (int i = 0; i < 8; i++)
        {
            var stake = wins.BetLimit;
            wins.SelectBet(stake);
            if (!wins.Begin()) throw new Exception("Max bet rejected");
            wins.Settle();
            if (wins.OutOfCredits || wins.Credits != stake * 30) throw new Exception("Large win failed");
        }
        Debug.Log("Verified all 6400 combinations of bets and stops, spin locks and balance limits");
    }

    private static void VerifyMotion()
    {
        for (int index = 0; index < SlotRound.Reels; index++)
        for (int start = 0; start < SlotRound.Symbols; start++)
        for (int end = 0; end < SlotRound.Symbols; end++)
        {
            var reel = new ReelMotion(start);
            reel.Start(index, end);
            for (int frame = 1; frame <= 144 && reel.Moving; frame++)
            {
                float previous = reel.Position;
                reel.Sample(frame / 60f);
                // At rest Position wraps to the displayed symbol index.
                if (reel.Moving && Mathf.Abs(previous - reel.Position) > .32f)
                    throw new Exception($"Discontinuous reel {index} at frame {frame}");
            }
            if (reel.Moving || reel.Position != end) throw new Exception("Reel did not settle");
        }
        Debug.Log("Verified 48 reel paths at 60 Hz");
    }

    public static void Create()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        new GameObject("Camera", typeof(Camera));
        var game = new GameObject("Jackpot", typeof(Jackpot));
        PrefabUtility.SaveAsPrefabAssetAndConnect(game, "Assets/Prefabs/Jackpot.prefab", InteractionMode.AutomatedAction);
        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        PlayerSettings.productName = "Jackpot";
        PlayerSettings.companyName = "Slot Arcade";
        PlayerSettings.defaultWebScreenWidth = 1440;
        PlayerSettings.defaultWebScreenHeight = 760;
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
        AssetDatabase.SaveAssets();
        Build();
    }

    [MenuItem("Slots/Build WebGL")]
    public static void Build()
    {
        Verify();
        PlayerSettings.WebGL.template = "PROJECT:Jackpot";
        AssetDatabase.SaveAssets();
        var report = BuildPipeline.BuildPlayer(new[] { ScenePath }, "Build/WebGL",
            BuildTarget.WebGL, BuildOptions.None);
        if (report.summary.result != BuildResult.Succeeded) throw new Exception("WebGL build failed");
    }
}
