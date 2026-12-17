using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// Drives the real FatherBrain step by step, like the game does every frame.
public class FatherBrainTests
{
    const float Dt = 0.02f;

    static FatherBrain MakeBrain()
    {
        var entries = new List<Vector2> { new Vector2(0.6f, 16f), new Vector2(33.6f, 8f), new Vector2(61.6f, 0f) };
        return new FatherBrain(new Vector2(70f, 0f), 64f, 79f, entries);
    }

    [Test]
    public void Patrol_TurnsAtBothEnds_AndNeverLeavesHisStrip()
    {
        var brain = MakeBrain();
        float min = float.MaxValue, max = float.MinValue;
        for (int i = 0; i < 2000; i++) // 40 seconds
        {
            brain.Step(Dt, new Vector2(2f, 16f), 0);
            min = Mathf.Min(min, brain.Position.x);
            max = Mathf.Max(max, brain.Position.x);
            Assert.That(brain.Position.x, Is.InRange(64f, 79f));
        }
        Assert.That(max, Is.EqualTo(79f).Within(0.01f), "never reached the right end");
        Assert.That(min, Is.EqualTo(64f).Within(0.01f), "never reached the left end");
        Assert.AreEqual(FatherBrain.Mode.Patrol, brain.State);
    }

    [Test]
    public void StrikeBelowMax_MakesHimAlert_ThenPatrolAgain()
    {
        var brain = MakeBrain();
        brain.Step(Dt, new Vector2(60f, 0f), 1);
        Assert.AreEqual(FatherBrain.Mode.Alert, brain.State);
        Assert.AreEqual(-1, brain.Facing, "should turn to face the player");
        for (int i = 0; i < (int)(Tuning.FatherAlertTime / Dt) + 2; i++) brain.Step(Dt, new Vector2(60f, 0f), 1);
        Assert.AreEqual(FatherBrain.Mode.Patrol, brain.State);
    }

    [Test]
    public void ThirdStrike_StartsChase_AndMovesTowardsThePlayer()
    {
        var brain = MakeBrain();
        var player = new Vector2(90f, 0f);
        float startX = brain.Position.x;
        for (int i = 0; i < 50; i++) brain.Step(Dt, player, 3); // 1 second
        Assert.AreEqual(FatherBrain.Mode.Chase, brain.State);
        Assert.That(brain.Position.x - startX, Is.EqualTo(Tuning.FatherChaseSpeed * 1f).Within(0.05f));
        Assert.That(brain.Position.x - startX, Is.GreaterThan(Tuning.MoveSpeed * Tuning.CrouchSpeedMultiplier),
            "a chasing father must be faster than a crouching player");
    }

    [Test]
    public void Chase_BurstsInOnThePlayersFloor_AndCatchesHim()
    {
        var brain = MakeBrain();
        var player = new Vector2(40f, 8f); // upstairs hall
        brain.Step(Dt, player, 3);
        Assert.AreEqual(8f, brain.Position.y, "should re-enter through the hall door");
        int steps = 0;
        while (!brain.Caught && steps++ < 1000) brain.Step(Dt, player, 3);
        Assert.IsTrue(brain.Caught);
    }
}
