using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace xyYaz
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkenleri tanımlayalım
            int x, y;
            
            //değerleri okuyalım
            Console.Write("x değeri:");
            x = Convert.ToInt32(Console.ReadLine());
            Console.Write("y değeri:");
            y = Convert.ToInt32(Console.ReadLine());
            
            //kodları for ile yazalım
            for (; x <= y; x++)
                Console.WriteLine(x);

            Console.ReadLine();//bekle
        }
    }
}
