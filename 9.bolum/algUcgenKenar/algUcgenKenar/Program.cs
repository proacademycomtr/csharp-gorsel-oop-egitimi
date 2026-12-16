using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace algUcgenKenar
{
    class Program
    {
        static void Main(string[] args)
        {
            //gereken değişkenleri tanımlayalım
            double a, b, hipo, h, aci;

            //konsoldan değerleri okuyalım
            Console.Write("a açısı:");
            aci = Convert.ToInt32(Console.ReadLine());
            Console.Write("a uzunluğu:");
            a = Convert.ToDouble(Console.ReadLine());
            Console.Write("b uzunluğu:");
            b = Convert.ToDouble(Console.ReadLine());

            //hesaplamaları yapalım
            hipo = Math.Sqrt(a * a + b * b);
            h = Math.Sqrt(a * a + b * b - 2 * a * b * Math.Cos(aci * Math.PI / 180));

            //Sonuçları yazdıralım
            Console.Write("Hipotenüs=" + hipo + " h=" + h);

            Console.ReadLine();
        }
    }
}
