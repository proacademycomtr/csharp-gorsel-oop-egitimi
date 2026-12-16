using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mathcesitli
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkenleri tanımlayalım
            double x, y;

            //konsoldan değerleri okuyalım
            Console.Write("x:");
            x = Convert.ToDouble(Console.ReadLine());
            Console.Write("y:");
            y = Convert.ToDouble(Console.ReadLine());

            //metotları kullanalım
            Console.WriteLine("x\'in karesi:"+Math.Pow(x,2));
            Console.WriteLine("x\'in küpü:" + Math.Pow(x, 3));
            Console.WriteLine("x\'in karekökü:" + Math.Sqrt(x));
            Console.WriteLine("x\'in mutlak değeri:" + Math.Abs(x));
            Console.WriteLine("küçük olan:" + Math.Min(x, y));
            Console.WriteLine("büyük olan:" + Math.Max(x, y));
            Console.WriteLine("x\'i küçük tamsayıya yuvarla:" + Math.Floor(x));
            Console.WriteLine("x\'i büyük tamsayıya yuvarla:" + Math.Ceiling(x));
            Console.WriteLine("x\'i tamsayıya yuvarla:" + Math.Round(x));
            Console.WriteLine("Log10(x):" + Math.Log10(x));
            Console.WriteLine("Sin(x):" + Math.Sin(x));
            Console.WriteLine("Cos(x):" + Math.Cos(x));

            Console.ReadLine();
        }
    }
}
