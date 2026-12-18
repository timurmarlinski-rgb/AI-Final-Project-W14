using UnityEngine;

// All screens and the HUD, drawn with IMGUI (rough on purpose: menus are a declared placeholder).
public class GameUI : MonoBehaviour
{
    const float RefH = 720f;
    GameManager gm;
    GUIStyle big, mid, small, bubble, shadow;
    Texture2D[] hands;
    Texture2D bubbleTex, playerTex, fatherTex, motherTex, shade;
    float scale;

    void Start()
    {
        gm = GetComponent<GameManager>();
        hands = new Texture2D[4];
        for (int i = 0; i < 4; i++) hands[i] = Art.Get("hand_" + i).texture;
        bubbleTex = Art.Get("bubble_lamp").texture;
        playerTex = Art.Get("player").texture;
        fatherTex = Art.Get("father").texture;
        motherTex = Art.Get("mother").texture;
        shade = new Texture2D(1, 1);
        shade.SetPixel(0, 0, new Color(0.08f, 0.05f, 0.04f, 0.75f));
        shade.Apply();
    }

    void MakeStyles()
    {
        if (big != null) return;
        big = new GUIStyle(GUI.skin.label) { fontSize = 64, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, richText = true };
        big.normal.textColor = new Color(1f, 0.92f, 0.7f);
        mid = new GUIStyle(big) { fontSize = 30 };
        small = new GUIStyle(big) { fontSize = 22, fontStyle = FontStyle.Normal };
        shadow = new GUIStyle(big);
        shadow.normal.textColor = new Color(0, 0, 0, 0.8f);
        bubble = new GUIStyle(GUI.skin.box) { fontSize = 20, fontStyle = FontStyle.Bold, wordWrap = true, alignment = TextAnchor.MiddleCenter, padding = new RectOffset(10, 10, 8, 8) };
        bubble.normal.background = Texture2D.whiteTexture;
        bubble.normal.textColor = Color.black;
    }

    void OnGUI()
    {
        if (gm == null || gm.Level == null) return;
        MakeStyles();
        scale = Screen.height / RefH;
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
        float W = Screen.width / scale;

        if (gm.Current == GameManager.State.Title) { DrawTitle(W); return; }

        DrawWorldText();
        DrawHud(W);

        if (gm.Current == GameManager.State.Paused)
            Panel(W, "PAUSED", "Esc - resume     R - restart     M - menu");
        else if (gm.Current == GameManager.State.Won)
            Panel(W, "DELIVERED!",
                $"Time {gm.RunTime:0.0}s    Strikes {gm.Strikes}/{Tuning.MaxStrikes}    Try {gm.Tries}\n" +
                $"Score {gm.LastScore}{(gm.NewBest ? "  NEW BEST!" : "")}    Best {gm.BestScore}\n" +
                $"{Stars(gm.Strikes)}\n\nR - play again     M - menu");
        else if (gm.Current == GameManager.State.Lost)
            Panel(W, "OOPS!", gm.LoseReason + $"\nThat was try {gm.Tries}.\n\nR - try again     M - menu");
    }

    static string Stars(int strikes) => new string('*', Mathf.Max(0, 3 - strikes)) + new string('-', Mathf.Min(3, strikes));

    void DrawTitle(float W)
    {
        GUI.DrawTexture(new Rect(0, 0, W, RefH), shade);
        Label(new Rect(0, 60, W, 90), "MIND THE CORNERS", big);
        Label(new Rect(0, 140, W, 40), "Moving Day: The Box", mid);
        float y = 200;
        GUI.DrawTexture(new Rect(W / 2 - 380, y, 200, 280), fatherTex, ScaleMode.ScaleToFit);
        GUI.DrawTexture(new Rect(W / 2 - 100, y - 20, 200, 300), playerTex, ScaleMode.ScaleToFit);
        GUI.DrawTexture(new Rect(W / 2 + 180, y, 220, 280), motherTex, ScaleMode.ScaleToFit);
        Label(new Rect(0, 500, W, 30), "Carry the box of plates out of the house to the van. Don't let it touch ANYTHING.", small);
        Label(new Rect(0, 530, W, 30), "3 bumps or hard landings and Dad chases you. The open cellar is a long way down.", small);
        Label(new Rect(0, 570, W, 30), "A/D or Arrows - move     Space/W - jump     hold S, Down or Shift - lower the box     R - restart     Esc - pause", small);
        if (Mathf.Repeat(Time.unscaledTime, 1f) < 0.7f) Label(new Rect(0, 615, W, 50), "Press ENTER to start", mid);
        if (gm.BestScore > 0) Label(new Rect(0, 665, W, 30), "Best score: " + gm.BestScore, small);
    }

    void DrawHud(float W)
    {
        int n = Mathf.Clamp(gm.Strikes, 0, 3);
        float pop = Mathf.Max(0f, 1f - (Time.time - gm.LastStrikeTime) * 2f);
        float size = 110f * (1f + pop * 0.5f);
        GUI.DrawTexture(new Rect(20 - (size - 110) / 2, 14 - (size - 110) / 2, size, size), hands[n], ScaleMode.ScaleToFit);
        var left = new GUIStyle(mid) { alignment = TextAnchor.MiddleLeft };
        Label(new Rect(140, 30, 400, 40), $"Strikes {gm.Strikes}/{Tuning.MaxStrikes}", left);
        if (gm.Father.Brain.State == FatherBrain.Mode.Chase)
            Label(new Rect(140, 70, 500, 34), "<color=#ff6655>DAD IS COMING - RUN!</color>", new GUIStyle(small) { alignment = TextAnchor.MiddleLeft, fontStyle = FontStyle.Bold });
        var right = new GUIStyle(mid) { alignment = TextAnchor.MiddleRight };
        Label(new Rect(W - 320, 30, 300, 40), $"{gm.RunTime:0.0}s", right);
        Label(new Rect(W - 320, 70, 300, 30), $"Try {gm.Tries}", new GUIStyle(small) { alignment = TextAnchor.MiddleRight });
        if (gm.Player.IsCrouching) Label(new Rect(W - 320, 100, 300, 30), "box lowered", new GUIStyle(small) { alignment = TextAnchor.MiddleRight });
        if (gm.RunTime < 6f && gm.Current == GameManager.State.Playing)
            Label(new Rect(0, RefH - 60, W, 40), "Get the box to the van: go right and down through the house!", small);
    }

    void DrawWorldText()
    {
        Vector2 p = gm.Player.transform.position;
        foreach (var m in gm.Level.mothers)
        {
            if (m == null || !m.IsNear(p)) continue;
            Vector2 s = ToGui((Vector2)m.transform.position + new Vector2(0.6f, Tuning.MotherVisualHeight + 0.2f));
            if (m.useBubbleSprite) GUI.DrawTexture(new Rect(s.x, s.y - 110, 170, 110), bubbleTex, ScaleMode.ScaleToFit);
            else GUI.Box(new Rect(s.x, s.y - 80, 260, 80), m.hint, bubble);
        }
        foreach (var l in gm.Level.labels)
        {
            Vector2 s = ToGui(l.pos);
            Label(new Rect(s.x - 150, s.y - 15, 300, 30), l.text, new GUIStyle(small) { fontStyle = FontStyle.Bold });
        }
        foreach (var pt in gm.popups)
        {
            float age = Time.time - pt.born;
            Vector2 s = ToGui(pt.pos + Vector2.up * age * 1.5f);
            var st = new GUIStyle(mid) { fontSize = 34 };
            st.normal.textColor = new Color(1f, 0.35f, 0.25f, 1f - age / 1.2f);
            Label(new Rect(s.x - 150, s.y - 25, 300, 50), pt.text, st);
        }
    }

    void Panel(float W, string title, string body)
    {
        GUI.DrawTexture(new Rect(W / 2 - 360, 170, 720, 360), shade);
        Label(new Rect(0, 190, W, 80), title, big);
        Label(new Rect(W / 2 - 340, 270, 680, 240), body, mid);
    }

    Vector2 ToGui(Vector2 world)
    {
        Vector3 sp = gm.Cam.WorldToScreenPoint(world);
        return new Vector2(sp.x, Screen.height - sp.y) / scale;
    }

    void Label(Rect r, string text, GUIStyle style)
    {
        shadow.fontSize = style.fontSize;
        shadow.alignment = style.alignment;
        shadow.fontStyle = style.fontStyle;
        shadow.wordWrap = style.wordWrap;
        GUI.Label(new Rect(r.x + 3, r.y + 3, r.width, r.height), StripColor(text), shadow);
        GUI.Label(r, text, style);
    }

    static string StripColor(string s) => System.Text.RegularExpressions.Regex.Replace(s, "<.*?>", "");
}
