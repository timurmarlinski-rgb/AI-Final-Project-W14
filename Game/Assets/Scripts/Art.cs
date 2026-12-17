using System.Collections.Generic;
using UnityEngine;

// Loads the sliced sprites from Resources/Art (bottom-centre pivot, set by Editor/ArtImporter).
public static class Art
{
    static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();

    public static Sprite Get(string name)
    {
        if (cache.TryGetValue(name, out var s) && s != null) return s;
        s = Resources.Load<Sprite>("Art/" + name);
        if (s == null)
        {
            Debug.LogError("Missing sprite Resources/Art/" + name);
            var t = new Texture2D(4, 4);
            s = Sprite.Create(t, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0f), 4f);
        }
        cache[name] = s;
        return s;
    }

    // Child sprite scaled to a world height, feet (bottom) at the parent's origin.
    public static SpriteRenderer AddVisual(Transform parent, string name, float height, int order)
    {
        var go = new GameObject(name + "_visual");
        go.transform.SetParent(parent, false);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = Get(name);
        sr.sortingOrder = order;
        float scale = height / sr.sprite.bounds.size.y;
        go.transform.localScale = new Vector3(scale, scale, 1f);
        return sr;
    }

    public static float Aspect(string name)
    {
        var b = Get(name).bounds.size;
        return b.x / b.y;
    }
}
