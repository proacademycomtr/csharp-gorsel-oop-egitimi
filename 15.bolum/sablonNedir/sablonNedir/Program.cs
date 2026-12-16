using System;

namespace sablonNedir
{
    class Program
    {
        public static void Yaz<T>(T a)
        {
            Console.WriteLine(a);
        }
    
        static void Main(string[] args)
        {
            Yaz(1);
            Yaz(3.14);
            Yaz(true);
            Yaz("ali");
        }
    }
}



