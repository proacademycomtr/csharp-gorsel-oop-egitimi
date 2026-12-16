using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tekBilinmeyen
{
    class Program
    {
        static void Main(string[] args)
        {
            double a, b, x;

            //a değerini alalım
            Console.Write("a:");
            a = Convert.ToDouble(Console.ReadLine());

            //b değerini alalım
            Console.Write("b:");
            b = Convert.ToDouble(Console.ReadLine());

            //x değerini hesaplayalım
            x = -b / a;

            //x değerini ekrana yazalım
            Console.Write("x=" + x);

            Console.ReadLine();//bekle
        }
    }
}
