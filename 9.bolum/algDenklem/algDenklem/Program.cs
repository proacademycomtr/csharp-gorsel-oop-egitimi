using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace algDenklem
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkenleri tanımlayalım
            double a, b, c, x1, x2, d;

            //konsoldan değerleri alalım
            Console.Write("a değeri:");
            a = Convert.ToDouble(Console.ReadLine());
            Console.Write("b değeri:");
            b = Convert.ToDouble(Console.ReadLine());
            Console.Write("c değeri:");
            c = Convert.ToDouble(Console.ReadLine());

            //diskriminantı hesaplayalım
            d = b * b - 4 * a * c;

            //diskriminant durumuna göre işlem yapalım
            if (d < 0)
                Console.Write("Sanal Kök Var");
            else if (d == 0)
            {
                x1 = -b / 2 * a;
                Console.Write("Tek Kök Var:" + x1);
            }
            else
            {
                x1 = -b - Math.Sqrt(d) / 2 * a;
                x2 = -b + Math.Sqrt(d) / 2 * a;
                Console.Write("Çift Kök Var. X1=" + x1 + " X2=" + x2);
            }
            Console.ReadLine();//bekle
        }
    }
}
