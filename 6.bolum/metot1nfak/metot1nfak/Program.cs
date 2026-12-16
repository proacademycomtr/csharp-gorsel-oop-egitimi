using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace metot1nfak
{
    class Program
    {
        static void Main(string[] args)
        {
            //n değerini alalım
            int n;
            Console.Write("n değeri:");
            n = Convert.ToInt32(Console.ReadLine());

            //1'den n'e kadar olan sayılar ve faktöriyeli
            for (int i = 1; i <= n; i++)
                Console.WriteLine("n=" + i + " n!=" + fk(i));
            Console.ReadLine();//bekle
        }

        //faktöriyel hesaplayan metot
        static int fk(int x)
        {
            int f = 1;
            for (int i = 1; i <= x; i++)
                f = f * i;
            return f;
        }
    }
}
