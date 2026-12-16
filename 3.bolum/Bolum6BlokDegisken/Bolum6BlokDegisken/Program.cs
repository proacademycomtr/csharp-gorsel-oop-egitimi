using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bolum6BlokDegisken
{
    class Program
    {
        static void Main(string[] args)
        {
            int s1=5, s2=10, top = 0;
            top = s1 + s2;
            Console.Write("toplam=" + top);
            //hesapla metodunu çalıştır
            hesapla();
            Console.ReadLine();
        }

        static int hesapla()
        {
            top = s1 + s2;
            return top;
        }
    }
}
