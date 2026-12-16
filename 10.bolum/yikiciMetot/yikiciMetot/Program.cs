using System;
namespace yikiciMetot
{
    class Personel
    {
        public Personel() //yapıcı metot
        {
            Console.WriteLine("YAPICI metot çalıştı!!!");
        }

        ~Personel() //yıkıcı metot
        {
            Console.WriteLine("YIKICI metot çalıştı!!!");
            Console.Read(); //yıkıcı metot çalıştıktan sonra kapanma
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Personel p = new Personel();    //nesne oluşturuldu
            Console.WriteLine("Main metodu tarafından yazıldı...");
        }
    }
}
