using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mathdairer
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkenleri tanımlayalım
            double r, alan, cevre;

            //konsoldan yarıçapı alalım
            Console.Write("yarıçap:");
            r = Convert.ToDouble(Console.ReadLine());

            //alan ve çevreyi hesaplayalım
            alan = Math.PI * Math.Pow(r, 2); //pi*r*r
            cevre = 2 * Math.PI * r;//2*pi*r

            //işlem sonuçlarını konsola yazdıralım
            Console.WriteLine("yarıçap="+r+"\t çevre="+cevre+"\t alan="+alan);

            Console.ReadLine();//bekle
        }
    }
}
