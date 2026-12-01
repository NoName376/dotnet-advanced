using System.Collections;
using Lowering.Iterators;

namespace Lowering;

class Program
{
    static void Main(string[] args)
    {
        var firstBigEven = Fibonacci().Where(x => x % 2 == 0).Take(10).ToList();
        
        Console.WriteLine(firstBigEven.Count);
    }
    
    static IEnumerable<long> Fibonacci()
    {
        long a = 0, b = 1;
        while (true) { yield return a; (a, b) = (b, a + b); }
    }
}