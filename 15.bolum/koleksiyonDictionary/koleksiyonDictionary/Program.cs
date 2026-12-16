using System;
using System.Collections.Generic;

namespace koleksiyonDictionary
{
    class Program
    {
        static void Main(string[] args)
        {
            Dictionary<string, int> di = new Dictionary<string, int>();
            di.Add("adana", 01);
            di.Add("istanbul", 34);
            di["izmir"] = 35;

            if (di.ContainsKey("izmir"))
                Console.WriteLine("var");

            Console.WriteLine("Eleman Sayısı:" + di.Count);
            di.Remove("adana");
            di.Clear();
        }
    }
}



