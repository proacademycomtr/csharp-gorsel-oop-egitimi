using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace diziNadetisim
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkenleri tanımlayalım
            int n;

            //n değerini (yani dizinin eleman sayısını) alalım
            Console.Write("dizinin eleman sayısı:");
            n = Convert.ToInt32(Console.ReadLine());

            //adlar isimli n elemanlı string dizi tanımlayalım
            string[] adlar = new string[n];
            
            //isimleri okuyup dizi değişkenine atayalım
            for (int i = 0; i <= adlar.Length-1; i++)
            {
                Console.Write(i + ". eleman:");
                adlar[i] = Console.ReadLine();
            }

            //okunan isimleri yazdıralım
            for (int j = 0; j <= adlar.Length - 1; j++)
                Console.WriteLine("dizinin " + j + ". elemanı:" + adlar[j]);

            //bekle
            Console.ReadLine();
        }
    }
}
