using System;
namespace statik
{
    class Art
    {
        public static int top = 0;
        public Art()
        {
            top++;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            //herhangi bir nesne tanımlamadan "top" değişkenini yazalım
            Console.Write("Toplam=" + Art.top);
            Console.Read();
        }
    }
}
