// Counts strikes with a cooldown so one scrape is one strike, not ten.
public class StrikeCounter
{
    public int Count { get; private set; }
    public bool IsMaxed => Count >= Tuning.MaxStrikes;
    float lastStrikeTime = float.NegativeInfinity;

    // Returns true when the hit counted as a new strike.
    public bool TryStrike(float now)
    {
        if (IsMaxed || now - lastStrikeTime < Tuning.StrikeCooldown) return false;
        lastStrikeTime = now;
        Count++;
        return true;
    }

    public void Reset()
    {
        Count = 0;
        lastStrikeTime = float.NegativeInfinity;
    }
}
