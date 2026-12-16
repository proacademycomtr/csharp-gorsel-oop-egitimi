using System;
namespace varsayilanYapiciMetot
{
    class Personel
    {
        Personel()
        {
            //varsayılan yapıcı metot
        }

        public string ad;
        public int yas;
        public bool evlimi;
    }

    class Program
    {
        static void Main(string[] args)
        {
            Personel p1 = new Personel();
            Console.WriteLine("Ad:" + p1.ad);
            Console.WriteLine("Yaş:" + p1.yas);
            Console.WriteLine("Evli mi?:" + p1.evlimi);
            Console.Read();
        }
    }
}
