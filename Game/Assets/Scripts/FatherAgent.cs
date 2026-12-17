using UnityEngine;

// Puts the FatherBrain (the agent) into the scene: moves the sprite, plays the reactions.
public class FatherAgent : MonoBehaviour
{
    public FatherBrain Brain { get; private set; }
    SpriteRenderer visual;
    float baseScale, bobTime;

    public void Build(LevelBuilder.Level level)
    {
        Brain = new FatherBrain(level.fatherStart, level.patrolMinX, level.patrolMaxX, level.fatherEntries);
        visual = Art.AddVisual(transform, "father", Tuning.FatherVisualHeight, 11);
        baseScale = visual.transform.localScale.x;
        transform.position = level.fatherStart;
    }

    public void Tick(float dt, Vector2 playerPos, int strikes)
    {
        var before = Brain.State;
        Brain.Step(dt, playerPos, strikes);
        transform.position = Brain.Position;
        if (Brain.JustEntered) GameManager.Instance.Popup("DAD!", Brain.Position + Vector2.up * 3f);
        if (before != FatherBrain.Mode.Chase && Brain.State == FatherBrain.Mode.Chase)
            GameManager.Instance.Popup("THAT'S IT!", Brain.Position + Vector2.up * 3f);

        // code animation: walk bob, faster and angrier in a chase, frozen while alert
        bool moving = Brain.State != FatherBrain.Mode.Alert;
        float speed = Brain.State == FatherBrain.Mode.Chase ? 18f : 8f;
        bobTime += moving ? dt : 0f;
        visual.transform.localPosition = new Vector3(0f, Mathf.Abs(Mathf.Sin(bobTime * speed)) * 0.08f, 0f);
        visual.transform.localRotation = Quaternion.Euler(0, 0, Brain.State == FatherBrain.Mode.Chase ? -8f * Brain.Facing : 0f);
        visual.flipX = Brain.Facing < 0;
        visual.color = Brain.State == FatherBrain.Mode.Chase ? new Color(1f, 0.75f, 0.75f) : Color.white;
        float pulse = Brain.State == FatherBrain.Mode.Alert ? 1f + Mathf.Sin(Time.time * 20f) * 0.03f : 1f;
        visual.transform.localScale = new Vector3(baseScale * pulse, baseScale * pulse, 1f);
    }
}
