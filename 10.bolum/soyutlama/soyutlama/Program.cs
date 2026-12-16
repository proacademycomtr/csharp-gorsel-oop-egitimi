using System;
namespace soyutlama
{
    class Hesap
    {
        private double toplam = 0;
        public void Ekle(double b) { toplam = toplam + b; }
        public void Cikar(double b) { toplam = toplam - b; }
        public double toplamGoster() { return toplam; }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Hesap h = new Hesap();
            h.Ekle(5);
            h.Cikar(2);
            Console.WriteLine("Toplam="+h.toplamGoster());
            Console.Read();
        }
    }
}
