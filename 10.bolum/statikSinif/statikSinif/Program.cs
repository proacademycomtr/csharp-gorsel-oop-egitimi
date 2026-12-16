using System;
namespace statikSinif
{
    static class Hesap
    {
        static public int Kare(int sayi)
        {
            return sayi * sayi;
        }

        static public int Faktoriyel(int sayi)
        {
            int fakto = 1;
            for (int i = 1; i <= sayi; i++)
                fakto = fakto * i;
            return fakto;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(Hesap.Kare(2));
            Console.WriteLine(Hesap.Faktoriyel(3));
        }
    }
}
