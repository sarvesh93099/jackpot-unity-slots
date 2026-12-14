using UnityEngine;

public sealed class Jackpot : MonoBehaviour
{
    private readonly int[] bets = { 1, 5, 10 };
    private readonly Texture2D[] symbols = new Texture2D[4];
    private readonly ReelMotion[] reels = new ReelMotion[3];
    private Texture2D background, cabinet, glass, lever, panel, left, right;
    private SlotRound round;
    private int bet;
    private float start, finish;
    private string message = "Match all three on the center line";
    private GUIStyle label;
    private static readonly Color Gold = new Color(1, .76f, .28f);
    private static readonly Color Lilac = new Color(.73f, .76f, 1);

    private static Texture2D Art(string key) => Resources.Load<Texture2D>(key);

    private void Awake()
    {
        background = Art("bg_gradient");
        cabinet = Art("slot-machine4");
        glass = Art("slot-machine5");
        lever = Art("slot-machine2");
        panel = Art("popup");
        left = Art("slot_machine_buttons-04");
        right = Art("slot_machine_buttons-03");
        for (int i = 0; i < symbols.Length; i++) symbols[i] = Art("slot-symbol" + (i + 1));
        ResetGame();
    }

    private void ResetGame()
    {
        round = new SlotRound(() => Random.Range(0, SlotRound.Symbols));
        for (int i = 0; i < reels.Length; i++) reels[i] = new ReelMotion(round.Stop(i));
        bet = 0;
        message = "Match all three on the center line";
    }

    private void Spin()
    {
        if (round.Running) return;
        if (round.Credits == 0) { ResetGame(); return; }
        if (!round.Begin(bets[bet])) return;
        start = Time.unscaledTime;
        for (int i = 0; i < reels.Length; i++) reels[i].Start(i, round.Stop(i));
        message = "Good luck!";
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)) Spin();
        if (!round.Running) return;
        foreach (var reel in reels) reel.Sample(Time.unscaledTime - start);
        if (reels[2].Moving) return;
        round.Settle();
        finish = Time.unscaledTime;
        message = round.Award > 0 ? "WIN   +" + round.Award + "   CREDITS" :
            round.Credits == 0 ? "Out of credits" : "No match • Try again";
        while (bet > 0 && bets[bet] > round.Credits) bet--;
    }

    private void Text(Rect rect, string value, int size, Color color)
    {
        label.fontSize = size;
        label.normal.textColor = color;
        GUI.Label(rect, value, label);
    }

    private static void Box(Rect rect, Color color)
    {
        GUI.color = color;
        GUI.DrawTexture(rect, Texture2D.whiteTexture);
        GUI.color = Color.white;
    }

    private void DrawReel(int index, bool win)
    {
        float x = 229 + index * 130;
        float position = reels[index].Position;
        GUI.BeginGroup(new Rect(x, 246, 108, 210));
        for (int row = -2; row <= 1; row++)
        {
            float offset = row + position - Mathf.Floor(position);
            int symbol = (Mathf.FloorToInt(position) - row + 4) % 4;
            float scale = 86 - Mathf.Abs(offset) * 12;
            if (win && row == 0) scale += 6 * Mathf.Sin((Time.unscaledTime - finish) * 8);
            GUI.color = new Color(1, 1, 1, Mathf.Clamp01(1.15f - .78f * Mathf.Abs(offset)));
            GUI.DrawTexture(new Rect(54 - scale/2, 105 + offset * 96 - scale/2, scale, scale), symbols[symbol]);
        }
        GUI.color = Color.white;
        GUI.EndGroup();
    }

    private void OnGUI()
    {
        label ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter,
            fontStyle = FontStyle.Bold, padding = new RectOffset() };
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), background, ScaleMode.ScaleAndCrop);
        float scale = Mathf.Min(Screen.width / 1140f, Screen.height / 760f);
        GUI.matrix = Matrix4x4.TRS(new Vector3(Screen.width/2f - 412*scale, Screen.height/2f - 330*scale),
            Quaternion.identity, Vector3.one * scale);
        var machine = new Rect(0, 0, 816, 624);
        bool win = !round.Running && round.Award > 0;
        GUI.DrawTexture(machine, glass);
        GUI.DrawTexture(machine, cabinet);
        float pull = Mathf.Clamp01((Time.unscaledTime - start) * 2);
        float shift = round.Running ? 115 * Mathf.Pow(Mathf.Sin(pull * Mathf.PI), 2) : 0;
        GUI.BeginGroup(new Rect(687, 200, 110, 329));
        GUI.DrawTexture(new Rect(-687, shift - 200, 816, 624), lever);
        GUI.EndGroup();
        for (int i = 0; i < 3; i++) DrawReel(i, win);
        foreach (int y in new[] { 301, 398 }) Box(new Rect(213, y, 400, 3), Gold);
        Text(new Rect(184, 321, 36, 60), ">", 32, Gold);
        Text(new Rect(607, 321, 36, 60), "<", 32, Gold);
        Box(new Rect(197, 487, 431, 49), new Color(.08f,.04f,.23f));
        Text(new Rect(197, 487, 431, 49), message, 21, win ? Gold : Color.white);

        GUI.DrawTexture(new Rect(-150, 138, 304, 402), panel);
        Text(new Rect(-110, 186, 224, 36), "PAYOUTS", 24, Gold);
        Text(new Rect(-110, 222, 224, 28), "THREE OF A KIND", 15, Lilac);
        for (int i = 0; i < 4; i++)
        {
            int id = (4 - i) % 4;
            GUI.DrawTexture(new Rect(-72, 258 + i*57, 48, 48), symbols[id]);
            Text(new Rect(-10, 258 + i*57, 95, 48), SlotRound.Multiplier(id) + "x", 26, Color.white);
        }

        GUI.DrawTexture(new Rect(776, 187, 220, 209), panel);
        Text(new Rect(786, 230, 200, 30), "CREDITS", 19, Lilac);
        Text(new Rect(786, 262, 200, 68), round.Credits.ToString(), 38, Gold);
        GUI.DrawTexture(new Rect(119, 550, 586, 170), panel);
        Text(new Rect(215, 590, 125, 32), "BET", 17, Lilac);
        Text(new Rect(215, 620, 125, 53), bets[bet].ToString(), 31, Color.white);
        GUI.enabled = !round.Running && round.Credits > 0;
        Arrow(183, left, -1);
        Arrow(322, right, 1);
        GUI.enabled = !round.Running;
        var button = new Rect(399, 598, 221, 74);
        Box(button, Gold);
        Box(new Rect(403, 602, 213, 66), new Color(.71f,.13f,.04f));
        Text(button, round.Running ? "SPINNING" : round.Credits == 0 ? "REPLAY" : "SPIN", 30, Color.white);
        if (GUI.Button(button, "", GUIStyle.none) || GUI.Button(new Rect(687, 284, 104, 243), "", GUIStyle.none)) Spin();
        GUI.enabled = true;
    }

    private void Arrow(int x, Texture2D texture, int step)
    {
        var rect = new Rect(x, 619, 48, 48);
        GUI.DrawTextureWithTexCoords(rect, texture, new Rect(0, .75f, 1, .25f));
        if (GUI.Button(rect, "", GUIStyle.none))
        {
            do bet = (bet + step + bets.Length) % bets.Length;
            while (bets[bet] > round.Credits);
        }
    }
}
