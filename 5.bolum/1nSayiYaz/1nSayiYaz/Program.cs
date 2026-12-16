using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1nSayiYaz
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkenleri tanımlayalım
            int n, s=0;

            //n değerini okyalım
            Console.WriteLine("n:");
            n = Convert.ToInt32(Console.ReadLine());
          
            //kodları if ile yazalım
        art:
            s++;
            if (s <= n)
            {
                Console.WriteLine(s);
                goto art;
            }

            //kodları for ile yazalım
            for (s = 1; s <= n; s++)
                Console.WriteLine(s);

            //kodları while ile yazalım



        }
    }
}
