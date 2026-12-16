using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace metotkarev2
{
    class Program
    {
        static void Main(string[] args)
        {
            //ana program
            int s;

            //sayıyı oku
            Console.Write("sayı:");
            s = Convert.ToInt32(Console.ReadLine());

            //sayının karesini hesapla ve konsola yaz
            Console.Write("sayı=" + s + "\t" + "karesi=" + kare(s));
            Console.ReadLine();//pencereyi kapatma
        }

        static int kare(int x) //kare isimli int tipinde metot
        {
            int k = x * x; //ana programdan gönderilen x parametresi ile kare hesabı
            return k; //işlem sonucunu (x'in karesini) ana programa gönder

        }
    }
}
