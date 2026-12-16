using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nFakt
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkenleri tanımlayalım
            int n, f = 1;

            //n değerini okuyalım
            Console.Write("n değeri:");
            n = Convert.ToInt32(Console.ReadLine());
            //------------------------------------------
            //kodları for ile yazalım
            for (int s = 1; s <= n; s++)
                f = f * s;
            Console.WriteLine("for ile " + n + "!=" + f);
            //---------------------------------------------
            //kodları while ile yazalım
            int say = 1;
            f = 1;
            while (say <= n)
            {
                f = f * say;
                say++;
            }
            Console.WriteLine("while ile " + n + "!=" + f);

            Console.ReadLine();
        }
    }
}
