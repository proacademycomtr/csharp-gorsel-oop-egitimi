using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dikdortgen
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkenleri tanımlayalım
            double a, c, g, y;

            //genişliği okuyalım
        g_oku:
            Console.Write("genişlik:");
            g = Convert.ToDouble(Console.ReadLine());
            if (g <= 0) goto g_oku;

            //yüksekliği okuyalım
        y_oku:
            Console.Write("yükseklik:");
            y = Convert.ToDouble(Console.ReadLine());
            if (y <= 0) goto y_oku;

            //alan ve çevreyi hesaplayalım
            a = g * y;
            c = 2 * (g + y);

            //alan ve çevreyi yazalım
            Console.Write("alan=" + a + " çevre=" + c);

            Console.ReadLine(); //pencereyi kapatma
        }
    }
}
