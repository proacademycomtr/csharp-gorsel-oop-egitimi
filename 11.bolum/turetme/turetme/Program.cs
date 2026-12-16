using System;
namespace turetme
{
    class Sekil
    {
        public int yukseklik;
        public int genislik;
        public int alan()
        {
            return yukseklik * genislik;
        }
    }

    class Ucgen:Sekil
    {
     
    }

    class Program
    {
        static void Main(string[] args)
        {
            Ucgen u = new Ucgen();
            u.yukseklik = 1;
            u.genislik = 2;
            Console.WriteLine("Alan=" + u.alan());
        }
    }
}
