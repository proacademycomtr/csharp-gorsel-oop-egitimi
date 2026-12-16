using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace metotnfak
{
    class Program
    {
        static void Main(string[] args)
        {
            //n değerini okuyalım
            int n;
            Console.Write("n değeri:");
            n = Convert.ToInt32(Console.ReadLine());

            //n faktoriyel değerini yazdıralım
            Console.Write("n=" + n + "  n!=" + fk(n));
            Console.ReadLine();
        }

        //fk isimli faktoriyel hesaplayan metot
        static int fk(int x)
        {
        int f=1;
        for(int i=1; i<=x; i++)
            f=f*i;
        return f;
        }
    }
}
