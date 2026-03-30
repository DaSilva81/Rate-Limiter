using System;
using RateLimiter.Core;

class Program
{
    static void Main()
    {
        
        var bucket = new TokenBucket(5, 1);

        for (int i = 0; i < 10; i++)
        {
            bool permitido = bucket.TryConsume();
            Console.WriteLine($"Intento {i + 1}: {(permitido ? "Permitido" : "Bloqueado")}");
            System.Threading.Thread.Sleep(500);
        }
    }
}