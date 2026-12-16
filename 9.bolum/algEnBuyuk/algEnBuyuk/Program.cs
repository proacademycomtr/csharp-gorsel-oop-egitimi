using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace algEnBuyuk
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkenleri tanımlayalım
            int sayi, enbuyuk = 0, sayac = 0, n;

            //konsoldan n değerini okuyalım
            Console.Write("n değeri:");
            n = Convert.ToInt32(Console.ReadLine());

            //döngüyü oluşturalım
            while (sayac < n)
            {
                Console.Write("sayı giriniz:");
                sayi = Convert.ToInt32(Console.ReadLine());
                if (sayi > enbuyuk)
                    enbuyuk = sayi;
                sayac++;
            }

            //en büyük değeri yazdıralım
            Console.Write("en büyük değer=" + enbuyuk);

            //pencereyi kapatma
            Console.ReadLine();
        }
    }
}
