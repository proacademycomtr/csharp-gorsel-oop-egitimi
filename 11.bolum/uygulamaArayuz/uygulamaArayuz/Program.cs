using System;
namespace uygulamaArayuz
{
    interface ISekil {
        double Alan();
    }

    class Daire : ISekil {
        public Daire(double y) { this.Yaricap = y; }
        public double Yaricap { set; get; }
        public double Alan() { return Math.PI * Yaricap * Yaricap; }
    }

    class Dikdortgen : ISekil {
        public double Genislik { set; get; }
        public double Yukseklik { set; get; }
        public Dikdortgen(double g, double y) { this.Genislik = g;  this.Yukseklik = y; }
        public double Alan() { return Genislik * Yukseklik; }
    }

    class Program {
        static void Main(string[] args) {
            ISekil d = new Daire(1.0);
            Console.WriteLine("Daire Alanı=" + d.Alan());

            ISekil dik = new Dikdortgen(3.0, 5.0);
            Console.WriteLine("Dikdörtgen Alanı=" + dik.Alan());
        }
    }
}


