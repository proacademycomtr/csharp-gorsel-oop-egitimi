using System;
namespace yapiciParametreli
{
    class Ucgen
    {
        public int yukseklik, genislik;
        public Ucgen(int y=1, int g=1)
        {
            yukseklik = y;
            genislik = g;
        }
        public int alan()
        {
            return yukseklik * genislik / 2;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Ucgen u = new Ucgen(4, 3);  //genişlik 4, yükseklik 3
            Console.WriteLine("Yükseklik=" + u.yukseklik);
            Console.WriteLine("Genişlik=" + u.genislik);
            Console.WriteLine("Alan=" + u.alan());
            Console.Read();
        }
    }
}
