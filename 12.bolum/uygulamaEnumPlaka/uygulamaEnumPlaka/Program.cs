using System;
namespace uygulamaEnumPlaka
{
    enum Plaka { Adana=01, Ankara=06, Bursa=16, İstanbul=34, İzmir=35 }

    struct Araba {
        public string Marka;
        public int Sehir;
    }

    class Program
    {
        static void Main(string[] args)
        {
            Araba a1;
            a1.Marka = "Ford";
            a1.Sehir = (int)Plaka.İzmir;

            Console.WriteLine("Marka:" + a1.Marka + " Plaka:" + a1.Sehir);
        }
    }
}



