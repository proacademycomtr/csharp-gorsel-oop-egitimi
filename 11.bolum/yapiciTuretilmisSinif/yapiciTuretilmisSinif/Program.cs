using System;
namespace yapiciTuretilmisSinif
{
    class Hayvan    //Temel Sınıf
    {
        public Hayvan() { Console.WriteLine("Hayvan Yapıcı Metot"); }
        ~Hayvan() { Console.WriteLine("Hayvan Yıkıcı Metot"); }
    }

    class Kedi:Hayvan   //Türetilmiş Sınıf
    {
        public Kedi() { Console.WriteLine("Kedi Yapıcı Metot"); }
        ~Kedi() { Console.WriteLine("Kedi Yıkıcı Metot"); }
    }

    class Program
    {
        static void Main(string[] args)
        {
            //türetilmiş sınıftan oluşturulan nesne
            Kedi k = new Kedi();
        }
    }
}
