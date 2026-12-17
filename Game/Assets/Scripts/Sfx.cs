using UnityEngine;

// Sound effects synthesised in code at start-up (no audio files to import or log).
public static class Sfx
{
    public static AudioClip Jump, Bump, Clink, Strike, Win, Lose, Chase, Click;
    static AudioSource source;
    const int Rate = 44100;

    public static void Init(GameObject host)
    {
        source = host.AddComponent<AudioSource>();
        Jump = Make("jump", 0.15f, t => Square(220 + 900 * t / 0.15f, t) * 0.25f * Fade(t, 0.15f));
        Bump = Make("bump", 0.18f, t => (Sine(90 - 200 * t, t) * 0.8f + Noise() * 0.3f) * Fade(t, 0.18f));
        Clink = Make("clink", 0.35f, t => (Sine(2093, t) + Sine(2637, t) * 0.6f + Sine(3520, t) * 0.4f) * 0.25f * Mathf.Exp(-t * 14f));
        Strike = Make("strike", 0.6f, t => (Noise() * Mathf.Exp(-t * 8f) * 0.5f + (Sine(1760, t) + Sine(2349, t)) * 0.2f * Mathf.Exp(-t * 6f)));
        Win = Make("win", 0.9f, t => Square(Note(t, new[] { 523f, 659f, 784f, 1047f }, 0.18f), t) * 0.18f * Fade(t, 0.9f));
        Lose = Make("lose", 0.9f, t => Square(Note(t, new[] { 392f, 330f, 262f, 196f }, 0.22f), t) * 0.2f * Fade(t, 0.9f));
        Chase = Make("chase", 0.7f, t => Saw(160 + 40 * Mathf.Sin(t * 40f), t) * 0.25f * Fade(t, 0.7f));
        Click = Make("click", 0.05f, t => Square(880, t) * 0.15f * Fade(t, 0.05f));
    }

    public static void Play(AudioClip clip, float volume = 1f)
    {
        if (source != null && clip != null) source.PlayOneShot(clip, volume);
    }

    delegate float Wave(float t);

    static AudioClip Make(string name, float length, Wave wave)
    {
        int n = (int)(length * Rate);
        var data = new float[n];
        for (int i = 0; i < n; i++) data[i] = Mathf.Clamp(wave(i / (float)Rate), -1f, 1f);
        var clip = AudioClip.Create(name, n, 1, Rate, false);
        clip.SetData(data, 0);
        return clip;
    }

    static float Sine(float f, float t) => Mathf.Sin(2f * Mathf.PI * f * t);
    static float Square(float f, float t) => Sine(f, t) >= 0f ? 1f : -1f;
    static float Saw(float f, float t) => 2f * (f * t - Mathf.Floor(f * t + 0.5f));
    static float Noise() => Random.Range(-1f, 1f);
    static float Fade(float t, float len) => Mathf.Clamp01(1f - t / len);
    static float Note(float t, float[] notes, float each) => notes[Mathf.Min(notes.Length - 1, (int)(t / each))];
}
