using System;
using System.IO;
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
        int[] prizes = { 30, 6, 10, 14 };
        for (int n = 0; n < 64; n++)
        {
            int[] stops = { n / 16, n / 4 % 4, n % 4 };
            int cursor = 0;
            var round = new SlotRound(() => stops[cursor++]);
            if (round.Begin(101) || round.Begin(0) || !round.Begin(5) || round.Begin(5))
                throw new Exception("Wager validation failed");
            for (int i = 0; i < 3; i++)
            {
                var reel = new ReelMotion(3);
                reel.Start(i, round.Stop(i));
                reel.Sample(3);
                if (reel.Position != stops[i] || reel.Moving) throw new Exception("Incorrect stop");
            }
            round.Settle();
            round.Settle();
            int expected = n % 21 == 0 ? 5 * prizes[stops[0]] : 0;
            if (round.Credits != 95 + expected) throw new Exception("Incorrect payout " + n);
        }
        Debug.Log("Verified all 64 outcomes");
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
        PlayerSettings.defaultWebScreenWidth = 1140;
        PlayerSettings.defaultWebScreenHeight = 760;
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
        PlayerSettings.WebGL.template = "APPLICATION:Minimal";
        AssetDatabase.SaveAssets();
        Build();
    }

    [MenuItem("Slots/Build WebGL")]
    public static void Build()
    {
        Verify();
        var report = BuildPipeline.BuildPlayer(new[] { ScenePath }, "Build/WebGL",
            BuildTarget.WebGL, BuildOptions.None);
        if (report.summary.result != BuildResult.Succeeded) throw new Exception("WebGL build failed");
        // The built-in Minimal template gives desktop canvases fixed pixel dimensions.
        const string page = "Build/WebGL/index.html";
        const string css = "<style>body{overflow:hidden;background:#100929}#unity-canvas{display:block;width:100vw!important;height:100vh!important}</style>";
        File.WriteAllText(page, File.ReadAllText(page).Replace("</head>", css + "</head>"));
    }
}
