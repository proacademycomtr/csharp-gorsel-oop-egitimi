using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace algCarpTopla
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkenleri tanımlayalım
            int x, y, s, top = 0;

            //x ve y değerlerini okuyalım
            Console.Write("x değeri:");
            x = Convert.ToInt32(Console.ReadLine());
            Console.Write("y değeri:");
            y = Convert.ToInt32(Console.ReadLine());

            //çarpmayı hesaplayalım
            for (s = 1; s <= x; s++)
                top = top + y;

            //işlem sonucunu yaz
            Console.Write(x + "*" + y + "=" + top);

            //pencereyi kapatma
            Console.ReadLine();
        }
    }
}
