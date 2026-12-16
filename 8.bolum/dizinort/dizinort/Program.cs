using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dizinort
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkenleri tanımlayalım
            int n, top=0, ort;

            //konsoldan n değerini okuyalım
            Console.Write("n değeri:"); n = Convert.ToInt32(Console.ReadLine());

            //n elemanlı bir tamsayı dizi tanımlayalım
            int[] sayilar = new int[n];

            //sayıları teker teker okuyalım ve diziye atayalım
            for (int i = 0; i <= sayilar.Length-1; i++)//dizinin her i indeksi için
            {
                //konsala "elemanı gir" yaz
                Console.Write(i + " indeksli elemanı gir:"); 
                //konsoldan okunan değeri tamsayıya çevir ve sayilar[i] değişkenine ata
                sayilar[i] = Convert.ToInt32(Console.ReadLine());
            }

            //girilen sayıların toplamını bul
            for (int i = 0; i <= sayilar.Length - 1; i++)//dizinin her i indeksi için
                top = top + sayilar[i];

            //ortalamayı bulalım ve konsola yazdıralım
            ort = top / n;
            Console.WriteLine("ortalama=" + ort);

            Console.ReadLine();//bekle
        }
    }
}
