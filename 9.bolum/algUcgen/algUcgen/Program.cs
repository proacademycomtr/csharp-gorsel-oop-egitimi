using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace algUcgen
{
    class Program
    {
        static void Main(string[] args)
        {
            //gereken değişkenleri tanımlayalım
            double a, b, h, alan1, alan2;
            int aci;

            //konsoldan değerleri okuyalım
            Console.Write("a açısı:");
            aci = Convert.ToInt32(Console.ReadLine());
            Console.Write("a uzunluğu:");
            a = Convert.ToDouble(Console.ReadLine());
            Console.Write("b uzunluğu:");
            b = Convert.ToDouble(Console.ReadLine());
            Console.Write("h uzunluğu:");
            h = Convert.ToDouble(Console.ReadLine());

            //hesaplamaları yapalım
            alan1 = a * h;
            alan2 = a * b * Math.Sin(aci * Math.PI / 180) / 2;

            //Sonuçları yazdıralım
            Console.WriteLine("Alan1=" + alan1+" Alan2="+alan2);

            Console.ReadLine();

        }
    }
}
