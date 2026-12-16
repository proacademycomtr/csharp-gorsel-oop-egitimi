using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace yaz1n
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkenleri tanımlayalım
            int n, s = 0;

            //konsoldan n değerini okuyalım
            Console.Write("n değeri:");
            n = Convert.ToInt32(Console.ReadLine());

        art:
            //sayacı 1 arttıralım
            s = s + 1;

            //sayacın değerini konsola yazalım
            Console.WriteLine(s);

            //sayacın değerini kontrol edelim
            //eğer n'den küçükse "art" etiketine gitsin
            if (s < n) goto art;

            Console.ReadLine(); //bekle
        }
    }
}
