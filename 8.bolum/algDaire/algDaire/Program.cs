using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace algDaire
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkenleri tanımlayalım
            double r, a, dilimalan, alan;
            const double pi = Math.PI;

            //konsoldan verileri alalım
            Console.Write("r değeri:");
            r = Convert.ToDouble(Console.ReadLine());

            Console.Write("açı değeri:");
            a = Convert.ToDouble(Console.ReadLine());

            //hesapları yapalım
            alan = pi * r * r;
            dilimalan = pi * r * r * a / 360;

            //sonuçları yazalım
            Console.Write("alan=" + alan + " dilim alan=" + dilimalan);

            //pencereyi kapatma
            Console.ReadLine();
        }
    }
}
