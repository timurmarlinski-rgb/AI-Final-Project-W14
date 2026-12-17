using UnityEngine;

// Something in the house that reacts when the box hits it.
public class Hazard : MonoBehaviour
{
    public enum Kind { Solid, Lamp, Vase }
    public Kind kind = Kind.Solid;
    public string word = "BONK!";

    float swing;     // lamp swing amplitude in degrees
    bool broken;

    public void React(Vector2 boxVelocity)
    {
        if (kind == Kind.Lamp) swing = Mathf.Clamp(boxVelocity.x * 6f, -35f, 35f) + (boxVelocity.x == 0 ? 25f : 0f);
        if (kind == Kind.Vase && !broken)
        {
            broken = true;
            foreach (var c in GetComponentsInChildren<Collider2D>()) c.enabled = false;
            var rb = gameObject.AddComponent<Rigidbody2D>();
            rb.gravityScale = 2f;
            rb.linearVelocity = new Vector2(Mathf.Sign(boxVelocity.x + 0.01f) * 2f, 3f);
            rb.angularVelocity = 400f;
            Destroy(gameObject, 2f);
        }
    }

    void Update()
    {
        if (kind != Kind.Lamp) return;
        swing *= Mathf.Exp(-1.5f * Time.deltaTime);
        transform.localRotation = Quaternion.Euler(0, 0, swing * Mathf.Sin(Time.time * 7f));
    }
}
