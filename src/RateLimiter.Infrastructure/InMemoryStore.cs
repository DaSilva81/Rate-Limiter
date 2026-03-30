using System.Collections.Concurrent;
using RateLimiter.Core;

namespace RateLimiter.Infrastructure;

public interface ITokenBucketStore
{
    TokenBucket GetOrCreate(string key);
}

public class InMemoryTokenBucketStore : ITokenBucketStore
{
    private readonly ConcurrentDictionary<string, TokenBucket> _store = new();

    public TokenBucket GetOrCreate(string key)
    {
        return _store.GetOrAdd(key, _ => new TokenBucket(5, 5));
    }
}
