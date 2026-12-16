using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace adYaz
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkenleri tanımlayalım
            string ad;

            //konsola "Adınızı yazınız" yazdıralım
            Console.Write("Adınızı yazınız:");

            //konsola yazılan veriyi okuyalım ve
            //ad değişkenine atayalım
            ad=Console.ReadLine();

            //"merhaba ad" yazdıralım
            Console.Write("merhaba " + ad);

            //pencerenin kapanmasını engelleyelim
            Console.ReadLine();
        }
    }
}
