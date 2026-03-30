using System;

namespace RateLimiter.Core;

public class TokenBucket
{
    private readonly object _lock = new();

    public int Capacity { get; }
    public double Tokens { get; private set; }
    public DateTime LastRefill { get; private set; }
    public double RefillRatePerSecond { get; }

    public TokenBucket(int capacity, double refillRatePerSecond)
    {
        Capacity = capacity;
        Tokens = capacity;
        RefillRatePerSecond = refillRatePerSecond;
        LastRefill = DateTime.UtcNow;
    }

    public bool TryConsume(int tokens = 1)
    {
        lock (_lock)
        {
            Refill();
            if (Tokens >= tokens)
            {
                Tokens -= tokens;
                return true;
            }
            return false;
        }
    }

    private void Refill()
    {
        var now = DateTime.UtcNow;
        var seconds = (now - LastRefill).TotalSeconds;
        Tokens = Math.Min(Capacity, Tokens + seconds * RefillRatePerSecond);
        LastRefill = now;
    }
}
