using UnityEngine;

// The mother stands at a tricky spot; GameUI shows her hint when the player is near.
public class MotherHint : MonoBehaviour
{
    public string hint;
    public bool useBubbleSprite; // the "Mind the lamp!" bubble from the character sheet

    public bool IsNear(Vector2 player) => Vector2.Distance(player, transform.position) <= Tuning.MotherHintRadius;

    void Update()
    {
        // small idle bob so she looks alive
        var v = transform.GetChild(0);
        v.localPosition = new Vector3(0f, Mathf.Abs(Mathf.Sin(Time.time * 3f + transform.position.x)) * 0.05f, 0f);
    }
}
