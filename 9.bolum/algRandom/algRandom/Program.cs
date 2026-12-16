using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace algRandom
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkenleri oluşturalım
            //elde edilen sayılar 6 elemanlı dizide saklanacak
            int[] sayisal = new int[6];

            //Random sınıfından ras isimli bir nesne oluşturalım
            Random ras = new Random(); 

            //1-49 arası 6 adet sayı oluşturalım
            for (int i = 0; i <= sayisal.Length-1; i++)
                sayisal[i] = ras.Next(1, 49);

            //istersek dizi elemalarını sıralayabiliriz
            Array.Sort(sayisal);
            
            //oluşturulan sayıları yani dizi elemanlarını yazdıralım
            for (int j = 0; j<=sayisal.Length-1; j++)
                Console.WriteLine(j + 1+". sayı: " + sayisal[j]);

            //bekle
            Console.ReadLine();
        }
    }
}
