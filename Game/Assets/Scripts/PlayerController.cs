using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// The removals man. The box above his head is a second collider on the same body,
// so a low beam or a lamp really stops it, and every hard touch is reported as a bump.
public class PlayerController : MonoBehaviour
{
    public bool controlsEnabled;
    public bool IsCrouching { get; private set; }
    public bool IsGrounded { get; private set; }
    public Vector2 Velocity => rb.linearVelocity;

    Rigidbody2D rb;
    BoxCollider2D body, box;
    SpriteRenderer visual;
    int facing = 1;
    float coyote, jumpBuffer, fallSpeed, landSquash, walkTime;
    float moveInput;
    bool crouchHeld;
    readonly List<Collider2D> hits = new List<Collider2D>();

    public void Build()
    {
        rb = gameObject.AddComponent<Rigidbody2D>();
        rb.gravityScale = Tuning.GravityScale;
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        var slippery = new PhysicsMaterial2D("NoFriction") { friction = 0f, bounciness = 0f };
        rb.sharedMaterial = slippery;

        body = gameObject.AddComponent<BoxCollider2D>();
        box = gameObject.AddComponent<BoxCollider2D>();
        body.sharedMaterial = box.sharedMaterial = slippery;
        visual = Art.AddVisual(transform, "player", Tuning.PlayerVisualHeight, 10);
        SetCrouch(false);
    }

    public void ResetTo(Vector2 pos)
    {
        transform.position = pos;
        rb.linearVelocity = Vector2.zero;
        rb.simulated = true;
        facing = 1;
        SetCrouch(false);
    }

    public void Freeze()
    {
        rb.linearVelocity = Vector2.zero;
        rb.simulated = false;
        controlsEnabled = false;
    }

    void Update()
    {
        var kb = Keyboard.current;
        moveInput = 0f;
        crouchHeld = false;
        if (controlsEnabled && kb != null)
        {
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) moveInput -= 1f;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) moveInput += 1f;
            crouchHeld = kb.sKey.isPressed || kb.downArrowKey.isPressed || kb.shiftKey.isPressed;
            if (kb.spaceKey.wasPressedThisFrame || kb.wKey.wasPressedThisFrame || kb.upArrowKey.wasPressedThisFrame)
                jumpBuffer = Tuning.JumpBufferTime;
        }
        jumpBuffer -= Time.deltaTime;
        Animate();
    }

    void FixedUpdate()
    {
        if (!rb.simulated) return;
        IsGrounded = CheckGrounded();
        coyote = IsGrounded ? Tuning.CoyoteTime : coyote - Time.fixedDeltaTime;

        if (crouchHeld != IsCrouching && (crouchHeld || CanStandUp())) SetCrouch(crouchHeld);

        float speed = Tuning.MoveSpeed * (IsCrouching ? Tuning.CrouchSpeedMultiplier : 1f);
        var v = rb.linearVelocity;
        v.x = moveInput * speed;
        if (moveInput != 0f) facing = moveInput > 0 ? 1 : -1;

        if (jumpBuffer > 0f && coyote > 0f)
        {
            v.y = Tuning.JumpSpeed * (IsCrouching ? Tuning.CrouchJumpMultiplier : 1f);
            jumpBuffer = 0f;
            coyote = 0f;
            Sfx.Play(Sfx.Jump, 0.6f);
        }
        rb.linearVelocity = v;
        fallSpeed = -v.y; // speed just before this physics step, used to judge landings
    }

    void OnCollisionEnter2D(Collision2D c)
    {
        if (!controlsEnabled) return;
        if (c.otherCollider == box)
        {
            if (c.relativeVelocity.magnitude < Tuning.BumpMinSpeed) return;
            var hazard = c.collider.GetComponentInParent<Hazard>();
            Vector2 at = c.contactCount > 0 ? c.GetContact(0).point : (Vector2)box.bounds.center;
            Debug.Log($"Box hit {c.collider.name} at {at} speed {c.relativeVelocity.magnitude:0.0}");
            GameManager.Instance.ReportStrike(hazard != null ? hazard.word : "BONK!", at);
            if (hazard != null) hazard.React(rb.linearVelocity); // reacts even inside the strike cooldown
        }
        else if (c.otherCollider == body && fallSpeed >= Tuning.HardLandingSpeed && LandedOnTop(c))
        {
            Debug.Log($"Hard landing on {c.collider.name} at {fallSpeed:0.0}");
            GameManager.Instance.ReportStrike("CLINK!", (Vector2)box.bounds.center);
        }
        if (c.otherCollider == body && LandedOnTop(c)) landSquash = Mathf.Clamp01(fallSpeed / 20f);
    }

    static bool LandedOnTop(Collision2D c)
    {
        for (int i = 0; i < c.contactCount; i++)
            if (c.GetContact(i).normal.y > 0.5f) return true;
        return false;
    }

    void SetCrouch(bool crouch)
    {
        IsCrouching = crouch;
        float bh = crouch ? Tuning.CrouchBodyHeight : Tuning.BodyHeight;
        body.size = new Vector2(Tuning.BodyWidth, bh);
        body.offset = new Vector2(0f, bh / 2f);
        box.size = new Vector2(Tuning.BoxWidth, Tuning.BoxHeight);
        box.offset = new Vector2(0f, crouch ? Tuning.CrouchBoxCenterY : Tuning.BoxCenterY);
    }

    bool CanStandUp()
    {
        Vector2 center = (Vector2)transform.position + new Vector2(0f, Tuning.BoxCenterY);
        return !Blocked(center, new Vector2(Tuning.BoxWidth * 0.95f, Tuning.BoxHeight));
    }

    bool CheckGrounded()
    {
        if (rb.linearVelocity.y > 0.1f) return false;
        Vector2 feet = (Vector2)transform.position + new Vector2(0f, -0.04f);
        return Blocked(feet, new Vector2(Tuning.BodyWidth * 0.9f, 0.1f));
    }

    bool Blocked(Vector2 center, Vector2 size)
    {
        hits.Clear();
        Physics2D.OverlapBox(center, size, 0f, new ContactFilter2D(), hits);
        foreach (var h in hits)
            if (!h.isTrigger && h.attachedRigidbody != rb) return true;
        return false;
    }

    // Code-driven animation: walk bob, tilt, landing squash, crouch squash, facing.
    void Animate()
    {
        if (visual == null) return;
        bool walking = IsGrounded && Mathf.Abs(moveInput) > 0f && controlsEnabled;
        walkTime = walking ? walkTime + Time.deltaTime : 0f;
        float bob = walking ? Mathf.Abs(Mathf.Sin(walkTime * 12f)) * 0.08f : 0f;
        landSquash = Mathf.MoveTowards(landSquash, 0f, Time.deltaTime * 4f);
        float sy = (IsCrouching ? Tuning.CrouchVisualScaleY : 1f) * (1f - landSquash * 0.25f);
        float sx = 1f + landSquash * 0.2f;
        float baseScale = Tuning.PlayerVisualHeight / visual.sprite.bounds.size.y;
        visual.transform.localScale = new Vector3(baseScale * sx, baseScale * sy, 1f);
        visual.transform.localPosition = new Vector3(0f, bob, 0f);
        float tilt = walking ? Mathf.Sin(walkTime * 12f) * 3f : (!IsGrounded ? -rb.linearVelocity.y * 0.4f * facing : 0f);
        visual.transform.localRotation = Quaternion.Euler(0, 0, Mathf.Clamp(tilt, -8f, 8f));
        visual.flipX = facing < 0;
    }
}
