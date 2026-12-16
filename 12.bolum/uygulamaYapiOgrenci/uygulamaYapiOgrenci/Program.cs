using System;
namespace uygulamaYapiOgrenci
{
    class Program
    {
        struct Ogrenci {
            public string Ad;
            public string Soyad;
            public int No;

            public Ogrenci(string ad, string soyad, int no) {
                Ad = ad;
                Soyad = soyad;
                No = no;
            }
        }        
    
        static void Main(string[] args)
        {
            Ogrenci o3 = new Ogrenci("Ceyda","Erdinç",132);

            Console.WriteLine("Ad Soyad:" + o3.Ad + " " + o3.Soyad+" No:"+o3.No);
        }
    }
}






