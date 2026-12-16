using System;
namespace setGet
{
    class Personel
    {
        private int yas;    //alan ya da değişken
        public bool hata = false;
        public int Yas      //özellik
        {
            get { return yas; }
            set { if (value < 0) hata = true; else yas = value; }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Personel p = new Personel();
            Console.Write("Yaşınızı giriniz:");
            p.Yas = Convert.ToInt16(Console.ReadLine());
            if (!p.hata)
                Console.WriteLine("Personel Yaşı:" + p.Yas);
            else
                Console.WriteLine("Hatalı giriş!!!");
            Console.Read();
        }
    }
}
