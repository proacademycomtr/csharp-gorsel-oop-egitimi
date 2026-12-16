using System;
namespace statikPersonel
{
    class Personel
    {
        public static int personelSayisi = 0;
        public Personel()
        {
            //Personel nesnesi oluşturulduğunda Personel()
            //yapıcı metodu çalışır ve değişkeni 1 arttırır
            personelSayisi++;
        }

    }

    class Program
    {
        static void Main(string[] args)
        {
            Personel p1 = new Personel();
            Personel p2 = new Personel();
            Console.WriteLine("Personel Sayısı:" + Personel.personelSayisi);
            Console.Read();
        }
    }
}
