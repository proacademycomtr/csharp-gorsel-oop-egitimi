using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kelimeTersYaz
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkenleri tanımlayalım
            string kelime = "";
            int s;

            //kelimeyi konsoldan okuyalım
            Console.Write("kelime:");
            kelime = Console.ReadLine();

            //kelime uzunluğu-1 (dizi indeksi)
            s = kelime.Length-1;

            while (s >= 0)
            {
                Console.Write(kelime[s]);
                s--;
            }

            //pencereyi kapatma
            Console.ReadLine();
        }
    }
}
