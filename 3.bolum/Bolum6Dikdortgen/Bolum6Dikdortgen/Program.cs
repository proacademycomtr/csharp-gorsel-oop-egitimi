using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bolum6Dikdortgen
{
    class Program
    {
        static void Main(string[] args)
        {
            //önce değişkenleri tanımlayalım
            //girilen değerler ve işlem sonuçları 
            //ondalıklı olabileceği için değişkenleri
            //double veri tipinde tanımlayacağız
            double g, y, a, c;

            //dikdörtgenin genişliğini ve yüksekliğini
            //konsoldan okuyalım ve okunan değerleri 
            //double veritipine dönüştürüp
            //ilgili değişkenlere atayalım
            Console.Write("genişlik:");
            g = Convert.ToDouble(Console.ReadLine());

            Console.Write("yükseklik:");
            y = Convert.ToDouble(Console.ReadLine());

            //alan ve çevreyi hesaplayalım
            a = g * y;
            c = 2 * g+2 * y;

            //sonuçları konsola yazdıralım
            Console.Write("alan=" + a + " çevre=" + c);

            //pencereyi kapatmayalım
            Console.ReadLine();
        }
    }
}
