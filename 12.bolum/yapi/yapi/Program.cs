using System;
namespace yapi
{
    struct Ogrenci
    {
        public string adsoyad;
        public string tckn;
        public int bolumNo;
        public int okulNo;
        public void Yaz()
        {
            Console.WriteLine("Ad Soyad:" + adsoyad + " No:" + okulNo);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Ogrenci o1 = new Ogrenci();
            o1.adsoyad = "Fahrettin Erdinç";
            o1.tckn = "9159292929";
            o1.bolumNo = 2;
            o1.okulNo = 31213;
            o1.Yaz();
        }
    }
}


