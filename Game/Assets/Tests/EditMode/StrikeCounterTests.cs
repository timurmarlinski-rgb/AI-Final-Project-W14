using NUnit.Framework;

public class StrikeCounterTests
{
    [Test]
    public void TwoBumpsInsideCooldown_CountAsOneStrike()
    {
        var c = new StrikeCounter();
        Assert.IsTrue(c.TryStrike(10f));
        Assert.IsFalse(c.TryStrike(10f + Tuning.StrikeCooldown * 0.5f));
        Assert.AreEqual(1, c.Count);
        Assert.IsTrue(c.TryStrike(10f + Tuning.StrikeCooldown + 0.01f));
        Assert.AreEqual(2, c.Count);
    }

    [Test]
    public void StopsAtMaxStrikes_AndResetGoesBackToZero()
    {
        var c = new StrikeCounter();
        for (int i = 0; i < 10; i++) c.TryStrike(i * 10f);
        Assert.AreEqual(Tuning.MaxStrikes, c.Count);
        Assert.IsTrue(c.IsMaxed);
        c.Reset();
        Assert.AreEqual(0, c.Count);
        Assert.IsTrue(c.TryStrike(0f));
    }

    [Test]
    public void Score_DropsWithStrikesAndTime()
    {
        Assert.Greater(GameManager.Score(60f, 0), GameManager.Score(60f, 1));
        Assert.Greater(GameManager.Score(60f, 0), GameManager.Score(90f, 0));
        Assert.GreaterOrEqual(GameManager.Score(10000f, 3), 0);
    }
}
