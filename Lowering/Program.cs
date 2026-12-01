using System.Collections;
using Lowering.Iterators;

namespace Lowering;

class Program
{

    public record Node(string Name)
    {
        public Node? Next { get; set; }
    }
    
    static void Main(string[] args)
    {
        var c = new Node("John");
        c.Next = c;
        
       Console.WriteLine(c);
    }
}