using System;
using System.Threading;
using RateLimiter.Core;
using RateLimiter.Infrastructure;

class Program
{
    static void Main()
    {
        var store = new InMemoryTokenBucketStore();

        var bucket = store.GetOrCreate("usuario1");

        for (int i = 0; i < 10; i++)
        {
            bool permitido = bucket.TryConsume();
            Console.WriteLine($"Intento {i + 1}: {(permitido ? "Permitido" : "Bloqueado")}");
            Thread.Sleep(500);
        }

        var otroBucket = store.GetOrCreate("usuario2");
        Console.WriteLine("Probando otro bucket para 'usuario2':");
        for (int i = 0; i < 6; i++)
        {
            bool permitido = otroBucket.TryConsume();
            Console.WriteLine($"Intento {i + 1}: {(permitido ? "Permitido" : "Bloqueado")}");
        }
    }
}