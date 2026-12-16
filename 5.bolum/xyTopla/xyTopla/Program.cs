using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace xyTopla
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkenleri tanımlayalım
            int x, y, top = 0;

            //değerleri okuyalım
            Console.Write("x değeri:");
            x = Convert.ToInt32(Console.ReadLine());
            Console.Write("y değeri:");
            y = Convert.ToInt32(Console.ReadLine());

            //işlemi yapalım
            for (; x <= y; x++)
                top = top + x;

            //sonucu yazalım
            Console.Write("toplam=" + top);

            Console.ReadLine(); //bekle
        }
    }
}
