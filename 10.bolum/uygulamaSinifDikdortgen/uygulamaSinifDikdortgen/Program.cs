using System;
namespace uygulamaSinifDikdortgen
{
    static class Dikdortgen
    {
        public static int yukseklik;       //alan
        public static int genislik;        //alan

        public static int Yukseklik        //özellik
        {
            get { return yukseklik; }
            set { if (value > 0) yukseklik = value; }
        }

        public static int Genislik         //özellik
        {
            get { return genislik; }
            set { if (value > 0) genislik = value; }
        }

        //dikdörtgenin alanını hesaplamaya yarayan metot
        public static void alan(int genislik, int yukseklik)
        {
            Console.WriteLine("Alan:" +genislik * yukseklik);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            //Yükseklik değerinin okuyalım
            Console.Write("Yükseklik:");
            Dikdortgen.Yukseklik = Convert.ToInt16(Console.ReadLine());

            //Genişlik değerini okuyalım
            Console.Write("Genişlik:");
            Dikdortgen.Genislik = Convert.ToInt16(Console.ReadLine());

            //Dikdörtgenin alanını hesaplayalım
            Dikdortgen.alan(Dikdortgen.Genislik, Dikdortgen.Yukseklik);
        }
    }
}
