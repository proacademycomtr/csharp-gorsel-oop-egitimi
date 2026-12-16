using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace algTahminOyunu
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkenleri tanımlayalım
            int s, rs;

            //rasgele sayı üretelim
            Random ras = new Random();
            rs = ras.Next(1, 10);

            //rs sayısını kontrol edelim
            do
            {
                Console.Write("sayı giriniz:");
                s = Convert.ToInt32(Console.ReadLine());
                if (s > rs) Console.WriteLine("daha küçük sayı giriniz!");
                if (s < rs) Console.WriteLine("daha büyük sayı giriniz!");
            } while (s != rs);

            //doğru tahmin
            Console.Write("tebrikler! " + s + " doğru tahmin...");
            
            //bekle
            Console.ReadLine();
        }
    }
}
