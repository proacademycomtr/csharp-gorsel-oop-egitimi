using System;
namespace interfaceKalitim
{
    interface ISekil
    {
        int Genislik { set; get; }
        int Yukseklik { set; get; }
        int Alan();
    }

    class Dikdortgen : ISekil
    {
        public int Genislik { get { return Genislik; } set { Genislik = value; } }
        public int Yukseklik { get { return Yukseklik; } set { Yukseklik = value; } }
        public int Alan() { return Genislik * Yukseklik; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            ISekil d = new Dikdortgen();
            d.Genislik = 2;
            d.Yukseklik = 3;
            Console.WriteLine("Alan=" + d.Alan());
        }
    }
}
