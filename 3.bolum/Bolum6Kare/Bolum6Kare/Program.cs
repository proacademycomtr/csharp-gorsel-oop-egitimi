using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bolum6Kare
{
    class Program
    {
        static void Main(string[] args)
        {
            //önce değişkenleri tanımlayalım
            int sayi, kare;

            //konsola "sayı gir" yazdıralım
            Console.Write("sayı gir:");

            //konsola girilen değeri/sayıyı 
            //32 bitlik Int veritipine çevirip
            //sayi değişkenine aktaralım
            sayi = Convert.ToInt32(Console.ReadLine());

            //sayının karesini hesaplayip kare
            //değişkenine atayalım
            kare = sayi * sayi;

            //bulunan işlem sonucunu konsola yazdıralım
            Console.Write("sayının karesi=" + kare);

            //konsolun kapanmaması için 
            //Console.Read() metodunu kullanalım
            Console.Read();
        }
    }
}
