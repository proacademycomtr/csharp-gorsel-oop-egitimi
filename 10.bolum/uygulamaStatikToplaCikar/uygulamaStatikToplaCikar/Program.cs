using System;
namespace uygulamaStatikToplaCikar
{
    class Hesap
    {
        public static int Topla(int a, int b) { return a + b; }
        public static int Cikar(int a, int b) { return a - b; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            int s1, s2;
            
            //ilk sayıyı okuyalım
            Console.Write("Sayı1:"); s1=Convert.ToInt16(Console.ReadLine());
            
            //ikinci sayıyı okuyalım
            Console.Write("Sayı2:"); s2 = Convert.ToInt16(Console.ReadLine());
            
            //toplama işlemi
            Console.WriteLine("Toplam="+ Hesap.Topla(s1, s2));
 
            //çıkarma işlemi
            Console.WriteLine("Toplam=" + Hesap.Cikar(s1, s2));
        }
    }
}


