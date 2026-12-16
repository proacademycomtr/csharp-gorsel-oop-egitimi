using System;
namespace uygulamaAbstract
{
    abstract class Sekil {
        public abstract double Alan(); }

    class Daire : Sekil {
        public double Yaricap;
        public Daire(double r) { this.Yaricap = r; }    //Yapıcı metot
        public override double Alan() { return Math.PI * Yaricap * Yaricap; }
    }

    class Dikdortgen : Sekil {
        public double Genislik;
        public double Yukseklik;
        public Dikdortgen(double g, double y) { this.Genislik = g;  this.Yukseklik = y; }
        public override double Alan() { return Genislik * Yukseklik; }
    }

    class Program {
        static void Main(string[] args) {
            Sekil d = new Daire(2.0); //Yapıcı metot ile yarıçap al
            Console.WriteLine("Daire Alanı=" + d.Alan());

            Sekil dik = new Dikdortgen(2.0, 3.0); //Yapıcı metoto ile genişlik, yükseklik al
            Console.WriteLine("Dikdörtgen Alanı=" + dik.Alan());
        }
    }
}



