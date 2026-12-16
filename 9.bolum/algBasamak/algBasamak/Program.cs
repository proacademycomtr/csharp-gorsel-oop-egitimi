using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace algBasamak
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkenleri tanımlayalım
            int sayi, s = 1;

            //konsoldan sayıyı okuyalım
            Console.Write("sayı giriniz:");
            sayi = Convert.ToInt32(Console.ReadLine());

            //alınan sayıyı 10'dan büyük olduğu
            //sürece 10'a bölelim
            while (sayi > 10) //sayı 10'dan büyükse
            { 
                sayi=sayi/10; //sayıyı 10'a böl
                s++; //sayacı arttır
            }

            //sayacı yani basamak sayısını yazalım
            Console.Write("sayının basamak sayısı=" + s);

            //pencereyi kapatma
            Console.ReadLine();
        }
    }
}
