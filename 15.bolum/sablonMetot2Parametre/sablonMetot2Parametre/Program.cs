using System;

namespace sablonMetot2Parametre
{
    class Program
    {
        static void Degistir<T>(T x, T y)
        {
            T gecici = x;
            x = y;
            y = gecici;
            Console.WriteLine("Yeni x=" + x + " Yeni y=" + y);
        }
    
        static void Main(string[] args)
        {
            Degistir(1, 2);
            Degistir("3.14", "1.31");
            Degistir("ali", "veli");
        }
    }
}



