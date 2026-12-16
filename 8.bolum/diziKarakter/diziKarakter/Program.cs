using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace diziKarakter
{
    class Program
    {
        static void Main(string[] args)
        {
            string ad = "bilimsel";
            for (int i = 0; i < ad.Length; i++)
                Console.WriteLine(ad[i]);
            Console.ReadLine();
        }
    }
}
