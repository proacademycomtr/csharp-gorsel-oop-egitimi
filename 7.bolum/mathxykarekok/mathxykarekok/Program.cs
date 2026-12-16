using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mathxykarekok
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkenleri tanımlayalım
            int x, y;

            //konsoldan sayıları okuyalım
            Console.Write("x değeri:");
            x = Convert.ToInt32(Console.ReadLine());
            Console.Write("y değeri:");
            y = Convert.ToInt32(Console.ReadLine());

            //x ile y arası sayıların kendilerini ve köklerini yazdıralım
            for (; x <= y; x++)
                Console.WriteLine("sayı=" + x + "\t karekökü=" + Math.Sqrt(x));
            
            Console.ReadLine();//bekle
        }
    }
}
