using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace daire
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişken ve sabitleri tanımlayalım
            double r, a, c;
            const double pi = 3.1415;
        r_al:

            //yarıçapı alalım
            Console.Write("yarıçap:");
            r = Convert.ToDouble(Console.ReadLine());

            //yarıçapı kontrol edelim
            //eğer sıfır veya sıfırdan küçükse
            //yeniden okuyalım
            if (r <= 0)
                goto r_al;

            //alan ve çevre hesabı
            a = pi * r * r;
            c = 2 * pi * r;

            //alan ve çevreyi yazalım
            Console.Write("alan=" + a + " çevre=" + c);

            Console.ReadLine(); //bekle
        }
    }
}
