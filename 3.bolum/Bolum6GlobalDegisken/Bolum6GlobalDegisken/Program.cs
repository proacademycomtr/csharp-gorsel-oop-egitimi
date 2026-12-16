using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bolum6GlobalDegisken
{
    class Program
    {
        static int s1=5, s2=10, top = 0;
        static void Main(string[] args)
        {
            top = s1 + s2;
            Console.WriteLine("toplam=" + top);
            //hesapla metodunu çalıştır
            Console.Write( hesapla());
            Console.ReadLine();
        }

        static int hesapla()
        {
            top = s1 + s2;
            return top;
        }
    }
}
