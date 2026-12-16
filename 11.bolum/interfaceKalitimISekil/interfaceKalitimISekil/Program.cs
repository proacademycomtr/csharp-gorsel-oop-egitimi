using System;
namespace interfaceKalitimISekil
{
    interface ISekil
    {
        int Genislik { set; get; }
        int Yukseklik { set; get; }
        int Ciz();
    }

    class Dikdortgen : ISekil
    {
        public int Genislik { set; get; }
        public int Yukseklik { set; get; }
        public int Ciz() { return Yukseklik * Genislik; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            ISekil d = new Dikdortgen();
            d.Genislik = 2;
            d.Yukseklik = 3;
            Console.WriteLine("Alan=" + d.Ciz());
        }
    }
}
