using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tekBilinmeyenSurum2
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkenleri tanımlayalım
            double x, a, b;

            //b değişkenini 1-5 arası değiştirelim
            for (b = 1; b <= 5; b++)
            { 
            //her b değeri için
            //a değerini 1-5 arası değiştirelim
                for (a = 1; a <= 5; a++)
                {
                    x = -b / a;
                    Console.WriteLine("b=" + b + "\t a=" + a + "\t x=" + x);
                }
            }
            
            Console.ReadLine();
        }
    }
}
