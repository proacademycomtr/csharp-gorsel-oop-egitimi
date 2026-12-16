using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace algCarpimTablosu
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkenleri tanımlayalım
            int x, y;

            //x ile y değerlerini çarpalım
            for (x = 1; x <= 10; x++) //x=1'den 10'a kadar
            {
                for (y = 1; y <= 10; y++) //her x için y=1'den 10'a kadar
                    Console.WriteLine(x + "*" + y + "=" + x * y);
            }

            //pencereyi kapatma
            Console.ReadLine();
        }
    }
}
