using System;
namespace yapiciParametreliPersonel
{
    class Personel
    {
        public string ad, tckn;
        public int bolumNo;

        public Personel(string TC)
        {
            tckn = TC;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Personel p1 = new Personel("64108412000");
            p1.ad = "fahrettin";
            p1.bolumNo = 12;
            Console.WriteLine("TCKN:" + p1.tckn);
            Console.WriteLine("Ad:" + p1.ad);
            Console.WriteLine("Bölüm No:" + p1.bolumNo);
            Console.Read();
        }
    }
}
