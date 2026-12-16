using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace yaz1ncift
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
            //sayacı 2 arttıralım
            s = s + 2;

            //sayacın değerini konsola yazalım
            Console.WriteLine(s);

            //sayacın değerini kontrol edelim
            //eğer n-1'den küçükse "art" etiketine gitsin
            if (s < n-1) goto art;

            Console.ReadLine(); //bekle
        }
    }
}
