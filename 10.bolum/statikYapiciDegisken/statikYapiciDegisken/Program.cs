using System;
namespace statikYapiciDegisken
{
    class Kedi
    {
        public static int kediSayisi;
        
        //statik yapıcı metot ile statik değişken sıfırlanır
        static Kedi() { kediSayisi = 0; }
        
        //yapıcı metot ile her nesne oluşturulduğunda kedi sayısı artar
        public Kedi() { Console.WriteLine("Kedi geldi..."); kediSayisi++; }
        
        //yıkıcı metot ile her nesnenin işi bittiğinde kedi sayısı azalır
        ~Kedi() { Console.WriteLine("Kedi gitti..."); kediSayisi--;}
    }
    class Program
    {
        static void Main(string[] args)
        {
            //ilk nesne oluşturulduğunda önce statik sonra normal yapıcı çalışır 
            Kedi k1 = new Kedi();
            Console.WriteLine("Toplam " + Kedi.kediSayisi + " kedi oldu...");
            //ikinci ve diğer nesnelerde sadece normal yapıcılar çalışır
            Kedi k2 = new Kedi();
            Console.WriteLine("Toplam " + Kedi.kediSayisi + " kedi oldu...");
        }
    }
}
