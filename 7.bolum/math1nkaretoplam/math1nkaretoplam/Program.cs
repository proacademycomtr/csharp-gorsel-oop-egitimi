using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace math1nkaretoplam
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkenleri tanımlayalım
            int n;
            double i, ntop=0;
            
            //konsoldan n değerini okuyalım
            Console.Write("n değeri:");
            n = Convert.ToInt32(Console.ReadLine());

            //1'den n'e kadar sayıların kareleri toplamı
            for (i = 1; i <= n; i++)
                ntop = ntop + Math.Pow(i, 2);

            //işlem sonucunu yazdıralım
            Console.Write("sayı:" + n + "\t toplam=" + ntop);
            Console.ReadLine();//bekle
        }
    }
}
