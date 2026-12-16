using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace xyBuyuk
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkenleri oluşturalım
            int x, y;

            //x değerini okuyalım
            Console.Write("x:");
            x = Convert.ToInt32(Console.ReadLine());

            //y değerini alalım
            Console.Write("y:");
            y = Convert.ToInt32(Console.ReadLine());

            //x ile y durumunu sorgulayalım
            if (x > y)
                Console.Write("x büyük");
            else
                Console.Write("y büyük");

            //pencereyi kapatma
            Console.ReadLine();
        }
    }
}
