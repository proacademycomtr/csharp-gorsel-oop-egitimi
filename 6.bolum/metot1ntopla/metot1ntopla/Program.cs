using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace metot1ntopla
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkeni tanımlayalım
            int n;
            
            //n değerini alalım
            Console.Write("n değeri:");
            n = Convert.ToInt32(Console.ReadLine());

            //1'den n'e kadar olan sayıların oplamını metotla yazdıralım
            Console.Write("n=" + n + " toplam=" + ntopla(n));
            Console.ReadLine();//bekle
        }

        //ana programa int tipinde değer döndüren metot
        static int ntopla(int x)
        { 
        int toplam=0;
        for (int i = 1; i <= x; i++)
            toplam = toplam + i;
        return toplam;//toplam değerini ana programa gönder
        }
    }
}
