using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace metotxyyaz
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkenleri tanımlayalım
            int x, y;

            //x ve y değerlerini okuyalım
            Console.Write("x değeri:");
            x = Convert.ToInt32(Console.ReadLine());
            Console.Write("y değeri:");
            y = Convert.ToInt32(Console.ReadLine());

            //metodu çağıralım ve sayıları yazdıralım
            xyyaz(x, y);
            Console.ReadLine();//bekle

        }

        //geri değer döndürmeyen iki parametreli metot
        static void xyyaz(int x, int y)
        {
            for (; x <= y; x++)
                Console.WriteLine(x);
        }
    }
}
