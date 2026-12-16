using System;
using System.Collections.Generic;

namespace koleksiyonQueue
{
    class Program
    {
        static void Main(string[] args)
        {
            Queue<int> qu = new Queue<int>();

            qu.Enqueue(1);
            qu.Enqueue(3);
            qu.Enqueue(5);
            if (qu.Contains(3))
                Console.WriteLine("var");
            Console.WriteLine("Eleman Sayısı:" + qu.Count);
            Console.WriteLine("En Baştaki Eleman:" + qu.Dequeue());
        }
    }
}


