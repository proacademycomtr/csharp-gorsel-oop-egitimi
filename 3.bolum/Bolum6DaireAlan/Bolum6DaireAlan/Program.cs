using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bolum6DaireAlan
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkenleri double tipinde tanımlayalım
            double r, a, c;

            //Pi değeri sabit olduğu için
            const double pi=3.14;

            //konsoldan yarıçapı okuyalım
            Console.Write("yarıçap:");
            r = Convert.ToDouble(Console.ReadLine());

            //alan ve çevreyi hesaplayalım
            a = pi * r * r;
            c = 2 * pi * r;

            //işlem sonuçlarını yazdıralım
            Console.Write("alan=" + a + " çevre=" + c);

            //konsolu açık tutalım
            Console.ReadLine();
        }
    }
}
