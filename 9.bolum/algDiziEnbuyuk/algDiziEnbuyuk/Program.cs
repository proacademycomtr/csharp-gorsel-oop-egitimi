using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace algDiziEnbuyuk
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkenleri tanımlayalım
            int enbuyuk=0;
            int[] dizi = { 1, 9, 2, 7, 3, 6, 4, 5 };

            //for döngüsüyle dizinin tüm elemanlarını
            //enbuyuk değişkeni ile karşılaştıralım.
            //eğer dizi elemanı daha büyükse enbuyuk değişkenine atayalım
            for (int s = 0; s < dizi.Length - 1; s++)
            {
                if (dizi[s] > enbuyuk)
                    enbuyuk = dizi[s];
            }         
            //enbuyuk değişkenini/sayıyı yazdıralım
            Console.WriteLine("dizideki en büyük sayı=" + enbuyuk);

            //dizinin en küçük elemanını bulmak için
            int enkucuk=1000000;
            for (int s = 0; s < dizi.Length - 1; s++)
            {
                if (dizi[s] < enkucuk)
                    enkucuk = dizi[s];
            } 
            //enkucuk değişkenini/sayıyı yazdıralım
            Console.WriteLine("dizideki en küçük sayı=" + enkucuk);
            Console.Read(); //bekle 
        }
    }
}
