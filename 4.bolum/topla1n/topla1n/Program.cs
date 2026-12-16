using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace topla1n
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkenleri tanımlayalım
            int top = 0, s = 0, n;

            //n değerini alalım
            Console.WriteLine("n:");
            n = Convert.ToInt32(Console.ReadLine());

            art:
            //sayacı 1 arttıralım ve top'a ekleyelim
            s = s + 1;
            top = top + s;

            //sayacı kontrol edelim
            if (s < n)
                goto art;
            else
                Console.WriteLine("toplam=" + top);

            Console.ReadLine(); //bekle
        }
    }
}
