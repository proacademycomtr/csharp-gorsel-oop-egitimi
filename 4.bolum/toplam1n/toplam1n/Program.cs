using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace toplam1n
{
    class Program
    {
        static void Main(string[] args)
        {
            //önce değişkenleri tanımlayalım
            int adet, sayi, top=0, sayac=0;

            //okunacak sayı adetini alalım
            Console.Write("adet:");
            adet = Convert.ToInt32(Console.ReadLine());

            oku:
            //konsoldan sayıyı okuyalım
            Console.Write("sayı gir:");
            sayi = Convert.ToInt32(Console.ReadLine());

            //sayacın değerini 1 artıralım
            sayac = sayac + 1;

            //okunan sayıyı top değişkenine ekleyelim
            top = top + sayi;

            //sayacın durumunu kontrol edelim
            if (sayac < adet)
                goto oku;
            else
                Console.WriteLine("toplam="+top);

            Console.ReadLine();//bekle
        }
    }
}
