using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MathSinifi
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkenleri tanımlayalım
            double sayi, karekok;

            //konsoldan sayıyı okuyalım
            Console.Write("sayı:");
            sayi = Convert.ToDouble(Console.ReadLine());

            //sayının karekökünü hesaplayalım
            karekok = Math.Sqrt(sayi);

            //işlem sonucunu konsola yazalım
            Console.Write("sayı=" + sayi + " karekökü=" + karekok);

            //pencere kapanmasın
            Console.ReadLine();
        }
    }
}
