using Xunit;
using RateLimiter.Core;

public class TokenBucketTests
{
    [Fact]
    public void ConcurrencyTest()
    {
        var bucket = new TokenBucket(5, 5);
        int success = 0;

        Parallel.For(0, 100, _ => {
            if (bucket.TryConsume())
                Interlocked.Increment(ref success);
        });

        Assert.True(success <= 5);
    }
}
