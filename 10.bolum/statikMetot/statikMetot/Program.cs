using System;
namespace statikMetot
{
    class Kedi
    {
        public static void Miyav()
        {
            Console.WriteLine("Miyaaaavvvv");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Kedi sarman = new Kedi();
            sarman.Miyav();
            Console.Read();
        }
    }
}
