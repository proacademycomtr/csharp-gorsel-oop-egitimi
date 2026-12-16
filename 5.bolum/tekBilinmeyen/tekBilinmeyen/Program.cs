using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tekBilinmeyen
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkenleri tanımlayalım
            double x, a , b=1;

            //a değişkenini 1-10 arası değiştirerek
            //x değerini hesaplayalım
            for (a = 1; a <= 10; a++)
            {
                x = -b / a;
                Console.WriteLine("a=" + a + "\t x=" + x);
            }

            //pencere kapanmasın
            Console.ReadLine();
        }
    }
}
