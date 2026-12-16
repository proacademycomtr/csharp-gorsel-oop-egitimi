using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace metotikistopla
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkenleri tanımlayalım
            double a=1.1234, b=2.4321, t=0 ;

            //metot ile a ve b değişkenlerini toplayalım
            //ve sonucu t değişkenine atayalım
            t = topla(a, b);

            //sonucu yazalım
            Console.WriteLine("t değeri:" + t);

            //işlem kısaca şöyle de olabilirdi
            Console.Write("toplama sonucu=" + topla(a, b));
            Console.ReadLine();//bekle
        }

        //ana programa double tipinde veri gönderen metot
        //metodun double tipinde iki parametresi var
        static double topla(double x, double y)
        {
            //ana programdan gelen x ve y parametrelerini topla
            double top = x + y;

            //toplama sonucunu ana programa gönder
            return top;
        }
    }
}
