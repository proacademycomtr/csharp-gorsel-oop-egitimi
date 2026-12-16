using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace algTekCift
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkenleri tanımlayalım
            int sayi;

            //konsoldan sayıyı okuyalım
            Console.Write("sayı giriniz:");
            sayi = Convert.ToInt32(Console.ReadLine());

            //sayının modunu alıp kontrol edelim
            if (sayi % 2 == 0)
                Console.Write("sayı çift");
            else
                Console.Write("sayı tek");

            Console.ReadLine();//pencereyi kapatma
        }
    }
}
