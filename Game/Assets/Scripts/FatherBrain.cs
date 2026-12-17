using System.Collections.Generic;
using UnityEngine;

// The father's decision logic, kept free of MonoBehaviour so tests drive the real code.
// Model-based agent: he remembers the strike count (his internal state) and reacts
// differently to the same percept (where the player is) depending on it.
public class FatherBrain
{
    public enum Mode { Patrol, Alert, Chase }

    public Mode State { get; private set; } = Mode.Patrol;
    public Vector2 Position { get; private set; }
    public int Facing { get; private set; } = 1;
    public bool Caught { get; private set; }
    public bool JustEntered { get; private set; } // true on the step he bursts through a door

    readonly float patrolMinX, patrolMaxX;
    readonly List<Vector2> entries; // one door per floor: x and floor height
    int knownStrikes;
    float alertTimer;

    public FatherBrain(Vector2 start, float patrolMinX, float patrolMaxX, List<Vector2> entries)
    {
        Position = start;
        this.patrolMinX = patrolMinX;
        this.patrolMaxX = patrolMaxX;
        this.entries = entries;
    }

    public void Step(float dt, Vector2 playerPos, int strikes)
    {
        JustEntered = false;
        if (Caught) return;

        if (strikes > knownStrikes)
        {
            knownStrikes = strikes;
            if (strikes >= Tuning.MaxStrikes) State = Mode.Chase;
            else { State = Mode.Alert; alertTimer = Tuning.FatherAlertTime; }
        }

        switch (State)
        {
            case Mode.Patrol: Patrol(dt); break;
            case Mode.Alert:
                Facing = playerPos.x >= Position.x ? 1 : -1;
                alertTimer -= dt;
                if (alertTimer <= 0f) State = Mode.Patrol;
                break;
            case Mode.Chase: Chase(dt, playerPos); break;
        }
    }

    void Patrol(float dt)
    {
        float x = Position.x + Facing * Tuning.FatherPatrolSpeed * dt;
        if (x >= patrolMaxX) { x = patrolMaxX; Facing = -1; }
        else if (x <= patrolMinX) { x = patrolMinX; Facing = 1; }
        Position = new Vector2(x, Position.y);
    }

    void Chase(float dt, Vector2 playerPos)
    {
        Vector2 floor = FloorEntryFor(playerPos.y);
        if (!Mathf.Approximately(floor.y, Position.y))
        {
            Position = floor; // bursts in through the door on the player's floor
            JustEntered = true;
        }
        float dx = playerPos.x - Position.x;
        Facing = dx >= 0 ? 1 : -1;
        float step = Mathf.Min(Mathf.Abs(dx), Tuning.FatherChaseSpeed * dt);
        Position += new Vector2(Facing * step, 0f);
        if (Mathf.Abs(playerPos.x - Position.x) <= Tuning.FatherCatchRadius &&
            Mathf.Abs(playerPos.y - Position.y) <= Tuning.FatherCatchHeight)
            Caught = true;
    }

    // The highest door whose floor is at or below the player's feet.
    public Vector2 FloorEntryFor(float playerY)
    {
        Vector2 best = entries[0];
        foreach (var e in entries)
            if (e.y <= playerY + 0.5f && (best.y > playerY + 0.5f || e.y > best.y)) best = e;
        return best;
    }
}
