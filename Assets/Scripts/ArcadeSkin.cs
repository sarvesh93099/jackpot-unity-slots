using UnityEngine;

// Shared IMGUI drawing primitives for the cabinet, payout card and credit meter.
internal sealed class ArcadeSkin
{
    public static readonly Color Gold = new Color32(255, 209, 82, 255);
    public static readonly Color Milk = new Color32(255, 252, 236, 255);
    public static readonly Color Lilac = new Color32(197, 199, 247, 255);
    public static readonly Color Violet = new Color32(97, 86, 181, 255);
    public static readonly Color Ink = new Color32(15, 10, 52, 255);
    public static readonly Color Navy = new Color32(30, 24, 78, 255);
    public static readonly Color Mint = new Color32(103, 251, 202, 255);
    public static readonly Color Amber = new Color32(245, 125, 20, 255);

    private readonly Texture2D shading = new Texture2D(1, 32, TextureFormat.RGBA32, false);
    private GUIStyle label;

    public ArcadeSkin()
    {
        shading.wrapMode = TextureWrapMode.Clamp;
        for (int y = 0; y < 32; y++)
        {
            float v = .56f + .44f * y / 31f;
            shading.SetPixel(0, y, new Color(v, v, v));
        }
        shading.Apply(false, true);
    }

    public void Dispose() => Object.Destroy(shading);

    public static void Fill(Rect area, Color color, float radius = 0)
    {
        GUI.DrawTexture(area, Texture2D.whiteTexture, ScaleMode.StretchToFill,
            true, 0, color, 0, radius);
    }

    public void Fade(Rect area, Color color, float radius)
    {
        GUI.DrawTexture(area, shading, ScaleMode.StretchToFill, true, 0, color, 0, radius);
    }

    public static Rect Inset(Rect r, float amount) =>
        new Rect(r.x + amount, r.y + amount, r.width - 2 * amount, r.height - 2 * amount);

    public void Text(Rect rect, string text, int size, Color color,
        TextAnchor anchor = TextAnchor.MiddleCenter, bool bold = true)
    {
        label ??= new GUIStyle(GUI.skin.label) { padding = new RectOffset(), wordWrap = false };
        label.fontSize = size;
        label.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
        float width = label.CalcSize(new GUIContent(text)).x;
        if (width > rect.width)
            label.fontSize = Mathf.Max(1, Mathf.FloorToInt(size * rect.width / width));
        label.alignment = anchor;
        label.normal.textColor = color;
        GUI.Label(rect, text, label);
    }

    public void Panel(Rect area)
    {
        Fill(new Rect(area.x, area.y + 8, area.width, area.height), new Color(.025f,.01f,.1f,.72f), 24);
        Fade(area, new Color32(185, 177, 255, 255), 24);
        Fill(Inset(area, 3), Ink, 21);
        Fade(Inset(area, 6), new Color32(65, 51, 143, 255), 18);
        Fill(Inset(area, 10), new Color32(26, 20, 70, 255), 14);
    }

    public void Heading(float width, string title, int size, float y)
    {
        Text(new Rect(0, y + 2, width, 36), title, size, Ink);
        Text(new Rect(0, y, width, 36), title, size, Gold);
        for (int i = 0; i < 2; i++)
        {
            float x = i == 0 ? 33 : width - 33;
            Fill(new Rect(x - 5, y + 13, 10, 10), Amber, 5);
            Fill(new Rect(x - 4, y + 13, 8, 7), Gold, 4);
        }
    }

    public void Coin(float x, float y, float d)
    {
        var coin = new Rect(x - d / 2, y - d / 2, d, d);
        Fill(coin, Amber, d * .5f);
        Fill(Inset(coin, d * .06f), Gold, d * .44f);
        Fill(Inset(coin, d * .15f), Amber, d * .35f);
        Fill(Inset(coin, d * .21f), new Color32(255, 184, 36, 255), d * .29f);
        Fill(new Rect(x - d * .06f, y - d * .19f, d * .12f, d * .38f), Milk, d * .04f);
    }

    // Control IDs remain stable between input and repaint, even at the bet limits.
    public static bool Hit(Rect rect, bool enabled)
    {
        GUI.enabled = enabled;
        bool clicked = GUI.Button(rect, GUIContent.none, GUIStyle.none);
        GUI.enabled = true;
        return clicked;
    }

    public bool Button(Rect rect, string title, int size, bool enabled, bool primary = false)
    {
        bool clicked = Hit(rect, enabled);
        bool hover = enabled && rect.Contains(Event.current.mousePosition);
        bool down = hover && Input.GetMouseButton(0);
        float depth = down ? 2 : 6;
        Fill(rect, Ink, 17);
        rect = Inset(rect, 3);
        Fill(rect, primary ? new Color32(153, 49, 12, 255) : new Color32(37, 24, 101, 255), 14);
        rect.y += 6 - depth;
        rect.height -= 6;
        Fill(rect, primary ? Gold : enabled ? Lilac : Violet, 13);
        Color face = primary ? new Color32(255, 107, 38, 255) : new Color32(112, 97, 229, 255);
        if (hover) face = Color.Lerp(face, Color.white, .13f);
        Fade(Inset(rect, 2), enabled ? face : Navy, 11);
        Fill(new Rect(rect.x + 10, rect.y + 4, rect.width - 20, 2), new Color(1,1,1,.27f), 1);
        Text(new Rect(rect.x, rect.y + 2, rect.width, rect.height), title, size,
            primary && enabled ? new Color32(140, 41, 9, 255) : Ink);
        Text(rect, title, size, enabled ? Milk : Lilac);
        return clicked;
    }

    public bool Switch(Rect rect, string title, bool on, bool enabled)
    {
        bool hover = enabled && rect.Contains(Event.current.mousePosition);
        Fill(rect, hover ? Violet : Navy, 12);
        Text(new Rect(rect.x + 16, rect.y, rect.width - 92, rect.height), title,
            21, enabled ? Milk : Lilac, TextAnchor.MiddleLeft);
        var track = new Rect(rect.xMax - 69, rect.center.y - 15, 54, 30);
        Fill(track, on ? Mint : new Color32(99, 95, 155, 255), 15);
        Fill(new Rect(track.x + (on ? 27 : 3), track.y + 3, 24, 24), on ? Ink : Milk, 12);
        return Hit(rect, enabled);
    }
}
