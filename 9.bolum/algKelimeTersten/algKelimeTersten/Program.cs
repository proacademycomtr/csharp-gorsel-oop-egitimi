using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace algKelimeTersten
{
    class Program
    {
        static void Main(string[] args)
        {
            string kelime; //değişkenleri tanımlayalım

            Console.Write("kelime giriniz:"); //konsoldan kelimeyi ıkuyalım
            kelime = Console.ReadLine();

            int s = kelime.Length - 1; //kelimenin son indisi

            while (s >= 0) //kelime 0 indisine gelinceye kadar Elemanlarını yazdıralım
            {
                Console.Write(kelime[s]);
                s--;
            }

            Console.ReadLine(); //pencereyi kapatma
        }
    }
}
