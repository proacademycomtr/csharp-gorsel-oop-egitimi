using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nFakto
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkenleri tanımlayalım
            int s = 0, f = 1, n;

            //n değerini okuyalım
            Console.Write("n:");
            n = Convert.ToInt32(Console.ReadLine());

            art:
            //sayacı 1 arttıralım
            s = s + 1;

            //sayacın durumunu sorgulayalım
            if (s <= n)
            {
                f = f * s;
                goto art;
            }

            //n faktoriyeli yazalım
            Console.Write(n + " faktoriyel=" + f);

            Console.ReadLine(); //bekle
        }
    }
}
