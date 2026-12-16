using System;

namespace sablonMetot2VeriTipi
{
    class Program
    {
        static void Yaz<T,U>(T a, U b)
        {
            Console.WriteLine(a + " " + b);
        }
    
        static void Main(string[] args)
        {
            Yaz(1, "ali");
            Yaz(3.14, 3);
            Yaz(true, "veli");
        }
    }
}



