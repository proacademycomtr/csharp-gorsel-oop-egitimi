using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace algDiziSiraDogrusal
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkenlerimizi tanımlayalım
            bool durum=true; //elemanın bulunup bulunmadı durumu
            int s=0, anahtar;
            int[] dizi = { 2, 3, 5, 7, 11, 13, 17 };

            //anahtarı yani aranacak değeri alalım
            Console.Write("anahtar:");
            anahtar = Convert.ToInt32(Console.ReadLine());

            //dizi elemanlarını arayalım
            for (; s <= dizi.Length - 1; s++)
            {
                Console.WriteLine(dizi[s]);

                if (dizi[s] == anahtar)
                {
                    durum = true; //bulundu
                    break; //döngüden çık
                }
                else
                {
                    durum = false;//bulunamadı
                }
            }

            if (durum==true)
                Console.Write("aranan değer " + s + ". indekste bulundu");
            else
                Console.Write("aranan değer bulunamadı");

            Console.Read();//bekle
        }
    }
}
