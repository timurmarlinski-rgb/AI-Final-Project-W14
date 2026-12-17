using System.Collections.Generic;
using UnityEngine;

// Builds the level "Moving Day: The Box" from the sliced furniture sprites.
// The house is a cut-away seen from the side: attic (y 16) -> upstairs hall (y 8) -> living room (y 0) -> front door.
// Positions here are level layout, not tuning; tuning numbers stay in Tuning.cs.
public static class LevelBuilder
{
    public class Level
    {
        public Transform root;
        public Vector2 playerStart;
        public Vector2 fatherStart;
        public float patrolMinX, patrolMaxX;
        public List<Vector2> fatherEntries = new List<Vector2>();
        public Rect goal;
        public Rect bounds;
        public List<MotherHint> mothers = new List<MotherHint>();
        public List<(string text, Vector2 pos)> labels = new List<(string, Vector2)>();
    }

    static Transform root;
    static Sprite white;
    static readonly Color Filler = new Color(0.22f, 0.15f, 0.11f);
    static readonly Color BeamTint = new Color(0.75f, 0.6f, 0.5f);

    public static Level Build()
    {
        var L = new Level();
        root = new GameObject("Level").transform;
        L.root = root;
        L.playerStart = new Vector2(Tuning.PlayerStartX, Tuning.PlayerStartY);
        L.bounds = Rect.MinMaxRect(-2f, -3f, 97f, 21.2f);

        // ---------- shell of the house ----------
        Wallpaper(-1, 16, 28, 20.5f);      // attic
        Wallpaper(28, 8, 32, 20.5f);       // stairwell 1
        Wallpaper(32, 8, 56, 15.3f);       // upstairs hall
        Wallpaper(56, 0, 60, 15.3f);       // stairwell 2
        Wallpaper(60, 0, 95, 7.3f);        // living room
        Dark(81, -6, 83.4f, 0);            // cellar pit

        Block(-2, 15.3f, 28, 16);          // attic floor
        Block(-2, 20.5f, 33, 21.2f);       // attic roof
        Block(-2, 15.3f, -1, 21.2f);       // attic left wall
        Block(32, 15.3f, 60, 16);          // hall ceiling
        Block(32, 16, 33, 21.2f);          // stairwell 1 top wall
        Block(60, 8, 61, 16);              // hall right wall
        Block(-2, 8, 28, 15.3f, Filler);   // solid under the attic
        Block(-2, 7.3f, 56, 8);            // hall floor
        Block(60, 7.3f, 97, 8);            // living room ceiling
        Block(-2, -1, 56, 7.3f, Filler);   // solid under the hall
        Block(56, -1, 81, 0);              // living room floor (left of the cellar)
        Block(83.4f, -1, 97, 0);           // living room floor (right of the cellar)
        Block(-2, -6, 81, -1, Filler);     // ground under the house
        Block(83.4f, -6, 97, -1, Filler);
        Block(95, 2.9f, 97, 7.3f);         // wall above the front door
        Block(96, -1, 97, 8);              // end wall

        // ---------- 1. attic bedroom: learn to crouch under the beams ----------
        Decor("doorway", 0.6f, 16, 2.9f);
        L.fatherEntries.Add(new Vector2(0.6f, 16));
        Decor("window", 4.2f, 17.6f, 1.9f);
        Mother(L, 3.8f, 16, "Hold S (or Down) to lower the box under the beams!", false);
        Furniture("bed", 7f, 16, 1.5f, 0.7f);
        Beam(11f, 12.2f, 18.3f, 20.5f);
        Decor("picture", 14.6f, 18.2f, 1.1f);
        Furniture("cabinet", 14.6f, 16, 1.3f);
        Beam(18.4f, 19.6f, 18.3f, 20.5f);
        Beam(22f, 23.1f, 18.3f, 20.5f);
        Beam(24.3f, 25.4f, 18.3f, 20.5f);
        Lamp(27f, 20.5f, 18.8f);
        Decor("plant", 27.2f, 16, 1.2f);
        L.labels.Add(("Step down, don't jump!", new Vector2(27.6f, 19.6f)));

        // ---------- stairwell 1: broken stairs down to the hall ----------
        Stairs(28f, 16f, 6);

        // ---------- 2. upstairs hall: lamps over the jumps ----------
        Decor("doorway", 35f, 8, 2.9f);
        L.fatherEntries.Add(new Vector2(35f, 8));
        Decor("window", 36.4f, 10.2f, 1.9f);
        Furniture("dresser", 38f, 8, 1.3f);
        Mother(L, 40f, 8, "Mind the lamp!", true);
        Lamp(42f, 15.3f, 10.9f);
        Furniture("bookcase_low", 44.6f, 8, 1.3f);
        Lamp(47.8f, 15.3f, 11.5f);
        Decor("picture", 48.6f, 11.2f, 1.1f);
        Furniture("tv_cabinet", 50f, 8, 1.4f);
        VaseShelf(53f, 10.2f);
        Decor("sconce", 54.6f, 10.4f, 0.9f);
        L.labels.Add(("Duck!", new Vector2(53f, 12.3f)));

        // ---------- stairwell 2 ----------
        Stairs(56f, 8f, 6);

        // ---------- 3. living room: the father patrols, the cellar is open ----------
        Decor("doorway", 62.8f, 0, 2.9f);
        L.fatherEntries.Add(new Vector2(62.8f, 0));
        L.fatherStart = new Vector2(70f, 0);
        L.patrolMinX = 66f;
        L.patrolMaxX = 79f;
        Furniture("tv_cabinet", 65.2f, 0, 1.3f);
        Decor("window", 66.2f, 2.6f, 1.9f);
        Furniture("chair", 68.2f, 0, 1.4f);
        Furniture("table_lamp", 71.2f, 0, 1.4f);
        Furniture("chair", 74f, 0, 1.4f);
        Furniture("bookcase_tall", 76.2f, 0, 2.6f);
        Decor("plant", 79.6f, 0, 1.2f);
        Decor("cellar_hatch", 82.2f, -0.7f, 1.3f, 1);
        L.labels.Add(("OPEN CELLAR!", new Vector2(82.2f, 2.4f)));
        Mother(L, 85.4f, 0, "Duck under the vase, then out the door!", false);
        Furniture("dresser", 87.4f, 0, 1.3f);
        Decor("picture", 88.8f, 4.4f, 1.1f);
        VaseShelf(90.4f, 2.3f);
        Decor("sconce", 92.2f, 3.4f, 0.9f);
        Decor("door", 94.2f, 0, 2.9f);
        L.labels.Add(("EXIT  ->  VAN", new Vector2(94.2f, 4.2f)));
        L.goal = Rect.MinMaxRect(93.4f, -0.5f, 96f, 3f);
        return L;
    }

    // ---------- helpers ----------

    static Sprite White()
    {
        if (white == null)
            white = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f);
        return white;
    }

    static GameObject Box(string name, float x0, float y0, float x1, float y1, bool solid)
    {
        var go = new GameObject(name);
        go.transform.SetParent(root, false);
        go.transform.position = new Vector3((x0 + x1) / 2f, (y0 + y1) / 2f, 0f);
        if (solid) go.AddComponent<BoxCollider2D>().size = new Vector2(x1 - x0, y1 - y0);
        return go;
    }

    static void Tiled(GameObject go, string sprite, float w, float h, float tileScale, int order, Color tint)
    {
        var v = new GameObject("visual");
        v.transform.SetParent(go.transform, false);
        v.transform.localPosition = new Vector3(0f, -h / 2f, 0f); // sprite pivot is bottom-centre
        v.transform.localScale = new Vector3(tileScale, tileScale, 1f);
        var sr = v.AddComponent<SpriteRenderer>();
        sr.sprite = Art.Get(sprite);
        sr.drawMode = SpriteDrawMode.Tiled;
        sr.tileMode = SpriteTileMode.Continuous;
        sr.size = new Vector2(w / tileScale, h / tileScale);
        sr.sortingOrder = order;
        sr.color = tint;
    }

    static void Block(float x0, float y0, float x1, float y1) => Block(x0, y0, x1, y1, Color.white);

    static void Block(float x0, float y0, float x1, float y1, Color tint)
    {
        var go = Box("Block", x0, y0, x1, y1, true);
        Tiled(go, "floor_a", x1 - x0, y1 - y0, 0.5f, 5, tint);
    }

    static void Beam(float x0, float x1, float y0, float y1)
    {
        var go = Box("Beam", x0, y0, x1, y1, true);
        Tiled(go, "floor_b", x1 - x0, y1 - y0, 0.45f, 5, BeamTint);
        go.AddComponent<Hazard>().word = "THUNK!";
    }

    static void Wallpaper(float x0, float y0, float x1, float y1)
    {
        var go = Box("Wallpaper", x0, y0, x1, y1, false);
        Tiled(go, "wallpaper", x1 - x0, y1 - y0, 0.6f, -20, Color.white);
    }

    static void Dark(float x0, float y0, float x1, float y1)
    {
        var go = Box("Pit", x0, y0, x1, y1, false);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = White();
        sr.color = new Color(0.08f, 0.05f, 0.05f);
        sr.sortingOrder = -19;
        go.transform.localScale = new Vector3(x1 - x0, y1 - y0, 1f);
    }

    static GameObject Prop(string sprite, float x, float y, float height, int order)
    {
        var go = new GameObject(sprite);
        go.transform.SetParent(root, false);
        go.transform.position = new Vector3(x, y, 0f);
        Art.AddVisual(go.transform, sprite, height, order);
        return go;
    }

    static void Decor(string sprite, float x, float y, float height, int order = -10) => Prop(sprite, x, y, height, order);

    // Solid furniture you can stand on. colliderFrac trims the top (e.g. the bed's headboard).
    static void Furniture(string sprite, float x, float y, float height, float colliderFrac = 1f)
    {
        var go = Prop(sprite, x, y, height, 0);
        float w = height * Art.Aspect(sprite) * 0.92f, h = height * colliderFrac;
        var c = go.AddComponent<BoxCollider2D>();
        c.size = new Vector2(w, h);
        c.offset = new Vector2(0f, h / 2f);
        go.AddComponent<Hazard>().word = "BONK!";
    }

    // Solid steps going down to the right, 1 unit wide, each 1.25 lower (a safe drop).
    static void Stairs(float x, float topY, int steps)
    {
        for (int i = 0; i < steps; i++)
        {
            float top = topY - 1.25f * (i + 1);
            Block(x + i, topY - 8f, x + i + 1, top);
        }
    }

    // A ceiling lamp on a cord; the pivot is at the ceiling so it swings when hit.
    static void Lamp(float x, float ceilingY, float bottomY)
    {
        const float lampH = 1f;
        var go = new GameObject("Lamp");
        go.transform.SetParent(root, false);
        go.transform.position = new Vector3(x, ceilingY, 0f);
        float drop = ceilingY - bottomY;

        var cord = new GameObject("cord").AddComponent<SpriteRenderer>();
        cord.transform.SetParent(go.transform, false);
        cord.sprite = White();
        cord.color = new Color(0.2f, 0.2f, 0.2f);
        cord.sortingOrder = -1;
        cord.transform.localScale = new Vector3(0.06f, drop - lampH + 0.1f, 1f);
        cord.transform.localPosition = new Vector3(0f, -(drop - lampH) / 2f, 0f);

        var v = Art.AddVisual(go.transform, "lamp_hanging", lampH, 1);
        v.transform.localPosition = new Vector3(0f, -drop, 0f);
        var c = go.AddComponent<BoxCollider2D>();
        c.size = new Vector2(lampH * Art.Aspect("lamp_hanging") * 0.85f, 0.55f);
        c.offset = new Vector2(0f, -drop + 0.3f);
        var hz = go.AddComponent<Hazard>();
        hz.kind = Hazard.Kind.Lamp;
        hz.word = "DONG!";
    }

    // A wall shelf with a vase on it; the box knocks it off.
    static void VaseShelf(float x, float bottomY)
    {
        var go = Prop("vase_shelf", x, bottomY, 1.1f, 1);
        var c = go.AddComponent<BoxCollider2D>();
        c.size = new Vector2(1.1f * Art.Aspect("vase_shelf") * 0.9f, 1.1f);
        c.offset = new Vector2(0f, 0.55f);
        var hz = go.AddComponent<Hazard>();
        hz.kind = Hazard.Kind.Vase;
        hz.word = "CRASH!";
    }

    static void Mother(Level L, float x, float y, string hint, bool useBubbleSprite)
    {
        var go = Prop("mother", x, y, Tuning.MotherVisualHeight, -5);
        var m = go.AddComponent<MotherHint>();
        m.hint = hint;
        m.useBubbleSprite = useBubbleSprite;
        L.mothers.Add(m);
    }
}
