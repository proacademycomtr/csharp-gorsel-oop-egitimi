using System;
namespace statikNormalMetot
{
    class Metot
    {
        public static void Elma()       //statik metot
        {
            Console.WriteLine("Elma");
            //Portakal();               //hata! normal metot çalışmaz
        }

        public void Portakal()          //normal metot
        {
            Console.WriteLine("Portakal");
            Elma();                     //statik metot çalışır
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Metot.Elma();               //statik metot doğrudan çalıştırıldı
            Metot m = new Metot();
            m.Portakal();               //normal metot nesne ile çalıştırıldı 
            Console.Read();
        }
    }
}
