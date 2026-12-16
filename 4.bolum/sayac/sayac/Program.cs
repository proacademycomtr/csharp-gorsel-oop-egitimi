using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sayac
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkenleri tanımlayalım
            int sayi, sayac = 0;

            oku_sayi:
            //konsoldan bir sayı okuyalım
            Console.Write("sayı giriniz:");
            sayi = Convert.ToInt32(Console.ReadLine());

            //sayacı 1 arttıralım
            sayac = sayac + 1;

            //sayı kontrolü
            if (sayi == 5) Console.Write("sayaç=" + sayac);
            else goto oku_sayi;

            Console.ReadLine(); //bekle
        }
    }
}
