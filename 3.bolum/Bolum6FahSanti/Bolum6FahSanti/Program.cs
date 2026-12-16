using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bolum6FahSanti
{
    class Program
    {
        static void Main(string[] args)
        {
            //önce değişkenleri tanımlayalım
            double c, f;

            //konsoldan fahrenhayt değerini okuyalım
            Console.Write("F değeri:");
            f = Convert.ToDouble(Console.ReadLine());

            //alınan değeri santigrata çevirelim
            c = (f - 32) / 1.8;

            //işlem sonucunu yazdıralım
            Console.Write("f=" + f + " c=" + c);
 
            //konsolu kapatma
            Console.ReadLine();
        }
    }
}
