using System;
namespace statikSinifOrnek
{
    class Program
    {
        static void Main(string[] args)
        {
            string metin = "deneme";
            int sayi = 2;

            Console.WriteLine("Pi Değeri:" + Math.PI);
            Console.WriteLine("Sayının Karesi:" + Math.Pow(sayi, 2));
            Console.WriteLine("Metin Uzunluğu:" + metin.Length);
            Console.WriteLine("Tarih & Saat:" + DateTime.Now);
        }
    }
}


