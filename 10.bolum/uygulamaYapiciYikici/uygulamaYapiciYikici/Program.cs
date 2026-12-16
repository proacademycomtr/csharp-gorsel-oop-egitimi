using System;
namespace uygulamaYapiciYikici
{
    class Daire
    {
        //yapıcı metot nesne oluşturulduğunda çalıştırılır
        public Daire()
        {
            Console.WriteLine("Daire oluşturuldu...");
        }

        //yıkıcı metot nesnenin çalışması bittiğinde çalıştrılır
        ~Daire()
        {
            Console.WriteLine("Daire hafızadan silindi...");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Daire d = new Daire();
        }
    }
}


