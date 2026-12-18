using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// Game state: Title -> Playing -> (Paused) -> Won / Lost, and restart.
// Created automatically in any scene, so the scene only needs a camera and the 2D global light.
public class GameManager : MonoBehaviour
{
    public enum State { Title, Playing, Paused, Won, Lost }

    public static GameManager Instance { get; private set; }
    public State Current { get; private set; } = State.Title;
    public float RunTime { get; private set; }
    public int Tries { get; private set; } // runs started since the game opened; not part of the score
    public int Strikes => strikes.Count;
    public string LoseReason { get; private set; }
    public int LastScore { get; private set; }
    public int BestScore { get; private set; }
    public bool NewBest { get; private set; }
    public LevelBuilder.Level Level { get; private set; }
    public PlayerController Player { get; private set; }
    public FatherAgent Father { get; private set; }
    public Camera Cam { get; private set; }
    public float LastStrikeTime { get; private set; } = -10f;

    public class PopupText { public string text; public Vector2 pos; public float born; }
    public readonly List<PopupText> popups = new List<PopupText>();

    readonly StrikeCounter strikes = new StrikeCounter();
    CameraFollow follow;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        if (FindAnyObjectByType<GameManager>() == null) new GameObject("Game").AddComponent<GameManager>();
    }

    void Awake()
    {
        Instance = this;
        Sfx.Init(gameObject);
        Cam = Camera.main;
        if (Cam == null) Cam = new GameObject("Main Camera") { tag = "MainCamera" }.AddComponent<Camera>();
        Cam.orthographic = true;
        Cam.orthographicSize = Tuning.CameraSize;
        Cam.clearFlags = CameraClearFlags.SolidColor;
        Cam.backgroundColor = new Color(0.45f, 0.62f, 0.8f);
        follow = Cam.GetComponent<CameraFollow>();
        if (follow == null) follow = Cam.gameObject.AddComponent<CameraFollow>(); // no ?? : Unity fake-null
        gameObject.AddComponent<GameUI>();
        BestScore = PlayerPrefs.GetInt("BestScore", 0);
        BuildWorld();
    }

    void BuildWorld()
    {
        if (Level != null) Destroy(Level.root.gameObject);
        popups.Clear();
        Level = LevelBuilder.Build();

        Player = new GameObject("Player").AddComponent<PlayerController>();
        Player.transform.SetParent(Level.root, false);
        Player.Build();
        Player.ResetTo(Level.playerStart);

        Father = new GameObject("Father").AddComponent<FatherAgent>();
        Father.transform.SetParent(Level.root, false);
        Father.Build(Level);

        follow.target = Player.transform;
        follow.minX = Level.bounds.xMin; follow.maxX = Level.bounds.xMax;
        follow.minY = Level.bounds.yMin; follow.maxY = Level.bounds.yMax;
        follow.SnapToTarget();
    }

    public void StartGame()
    {
        BuildWorld();
        Tries++;
        strikes.Reset();
        RunTime = 0f;
        LastStrikeTime = -10f;
        Time.timeScale = 1f;
        Player.controlsEnabled = true;
        Current = State.Playing;
        Sfx.Play(Sfx.Click);
    }

    void ToTitle()
    {
        Time.timeScale = 1f;
        BuildWorld();
        Current = State.Title;
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;
        bool confirm = kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame;

        switch (Current)
        {
            case State.Title:
                if (confirm || kb.spaceKey.wasPressedThisFrame) StartGame();
                break;
            case State.Playing:
                if (kb.rKey.wasPressedThisFrame) { StartGame(); return; }
                if (kb.escapeKey.wasPressedThisFrame || kb.pKey.wasPressedThisFrame) { Current = State.Paused; Time.timeScale = 0f; return; }
                RunTime += Time.deltaTime;
                Father.Tick(Time.deltaTime, Player.transform.position, strikes.Count);
                CheckEnd();
                break;
            case State.Paused:
                if (kb.escapeKey.wasPressedThisFrame || kb.pKey.wasPressedThisFrame || confirm) { Current = State.Playing; Time.timeScale = 1f; }
                else if (kb.rKey.wasPressedThisFrame) StartGame();
                else if (kb.mKey.wasPressedThisFrame) ToTitle();
                break;
            case State.Won:
            case State.Lost:
                if (kb.rKey.wasPressedThisFrame || confirm) StartGame();
                else if (kb.mKey.wasPressedThisFrame || kb.escapeKey.wasPressedThisFrame) ToTitle();
                break;
        }
        popups.RemoveAll(p => Time.time - p.born > 1.2f);
    }

    void CheckEnd()
    {
        Vector2 p = Player.transform.position;
        if (Level.goal.Contains(p)) Win();
        else if (p.y < Tuning.KillHeightY) Lose("You fell into the open cellar!");
        else if (Father.Brain.Caught) Lose("The father caught you!");
    }

    // Called by the player when the box hits something or lands hard. Returns true if it counted.
    public bool ReportStrike(string word, Vector2 at)
    {
        if (Current != State.Playing || !strikes.TryStrike(Time.time)) return false;
        LastStrikeTime = Time.time;
        Popup(word, at);
        Sfx.Play(word == "CLINK!" ? Sfx.Clink : Sfx.Bump);
        Sfx.Play(Sfx.Strike, 0.7f);
        follow.Shake(Tuning.ShakeOnStrike);
        if (strikes.IsMaxed) Sfx.Play(Sfx.Chase);
        return true;
    }

    public void Popup(string text, Vector2 at) => popups.Add(new PopupText { text = text, pos = at, born = Time.time });

    void Win()
    {
        Current = State.Won;
        Player.Freeze();
        LastScore = Score(RunTime, strikes.Count);
        NewBest = LastScore > BestScore;
        if (NewBest) { BestScore = LastScore; PlayerPrefs.SetInt("BestScore", BestScore); PlayerPrefs.Save(); }
        Sfx.Play(Sfx.Win);
    }

    void Lose(string reason)
    {
        Current = State.Lost;
        LoseReason = reason;
        Player.Freeze();
        Sfx.Play(Sfx.Lose);
    }

    public static int Score(float seconds, int strikeCount)
    {
        int timeBonus = Mathf.Max(0, Tuning.ScoreTimeBonusMax - Mathf.FloorToInt(seconds) * Tuning.ScoreTimePenaltyPerSecond);
        return Mathf.Max(0, Tuning.ScoreBase - strikeCount * Tuning.ScorePerStrike + timeBonus);
    }
}
