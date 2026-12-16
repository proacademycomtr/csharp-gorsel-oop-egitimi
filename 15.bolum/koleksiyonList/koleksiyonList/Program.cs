using System;
using System.Collections.Generic;

namespace koleksiyonList
{
    class Program
    {
        static void Main(string[] args)
        {
            List<int> li = new List<int>();

            li.Add(1);
            li.Add(3);
            li.Add(5);

            if (li.Contains(3))
                Console.WriteLine("var");

            Console.WriteLine("Eleman Sayısı:" + li.Count);
            li.Reverse();
            li.Sort();
            Console.WriteLine("Sıfır İndeksli Eleman:" + li[0]);
        }
    }
}



