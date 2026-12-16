using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace algAsal
{
    class Program
    {
        static void Main(string[] args)
        {
            //önce değişkenleri tanımlayalım
            int sayi, sayac;
            bool sonuc = true; //sayı en başta asal kabul ediliyor

            //sayıyı okuyalım
            Console.Write("sayı:");
            sayi = Convert.ToInt32(Console.ReadLine());

            //2'den sayı-1'e kadar döngü ile sayıyı kontrol edelim
            for (sayac = 2; sayac <= sayi - 1; sayac++)
            {
                if (sayi % sayac == 0) //eğer kalan 0 ise
                {
                    sonuc = false; //sayı asal değil
                    break; //döngüden çık
                }
            }

            //sonuc değişkeninin durumunu kontrol edelim
            if(sonuc==true)
                Console.Write(sayi+" asaldır...");
            else
                Console.Write(sayi+ " asal değildir...");

            Console.ReadLine();//bekle
        }
    }
}
