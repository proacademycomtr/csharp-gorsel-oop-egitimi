using System;
namespace uygulamaPolimorfizmAlan {
    class Sekil {
        public double Genislik;
        public double Yukseklik;
        virtual public  double Alan() { return Genislik * Yukseklik; }
    }

    class Ucgen : Sekil {
        public Ucgen(double g, double y) { this.Genislik = g; this.Yukseklik = y; }
        override public double Alan() { return Genislik * Yukseklik/2; }
    }

    class Kare : Sekil {
        public Kare(double g) { this.Genislik = g; }
        override public double Alan() { return Genislik * Genislik; }
    }

    class Program {
        static void Main(string[] args) {
            Sekil u = new Ucgen(2.0, 3.0);
            Console.WriteLine("Alan=" + u.Alan());

            Sekil k = new Kare(3.0);
            Console.WriteLine("Alan=" + k.Alan());
        }
    }
}


