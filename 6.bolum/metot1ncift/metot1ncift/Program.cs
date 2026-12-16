using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace metot1ncift
{
    class Program
    {
        static void Main(string[] args)
        {
            //n değerini okuyalım
            int n;
            Console.Write("n değeri:");
            n = Convert.ToInt32(Console.ReadLine());

            //1'den n'e kadar olan sayıları yazan metodu çağıralım
            yazCiftSayi(n);
            
            Console.ReadLine();//bekle
        }

        //ana programa değer döndürmeyen void metot tanımlanır
        static void yazCiftSayi(int n)
        {
            for (int i = 2; i <= n; i = i + 2)
                Console.WriteLine(i);
        }
    }
}
