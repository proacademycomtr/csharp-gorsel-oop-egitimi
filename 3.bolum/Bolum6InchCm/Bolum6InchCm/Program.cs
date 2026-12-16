using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bolum6InchCm
{
    class Program
    {
        static void Main(string[] args)
        {
            //önce değişkenleri tanımlayalım
            double i, cm;
            const double oran = 2.54;

            //konsoldan inch değerini okuyalım
            //ve double veritipine çevirip
            //i değişkenine atayalım
            Console.Write("Inch değeri:");
            i = Convert.ToDouble(Console.ReadLine());

            //okunan Inch değerini santimetreye çevirelim
            cm = oran * i;

            //işlem sonucunu konsola yazalım
            Console.Write(i + " inch " + cm + " cm.");

            //konsol açık kalsın
            Console.ReadLine();
        }
    }
}
