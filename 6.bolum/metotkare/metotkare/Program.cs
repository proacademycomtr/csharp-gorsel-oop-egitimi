using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace metotkare
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkenleri tanımlayalım
            int s;
            
            //konsoldan sayıyı okuyalım
            Console.Write("sayı:");
            s = Convert.ToInt32(Console.ReadLine());
            
            //sayıyı ve karesini yaz
            Console.Write("sayı=" + s + "\t" + "karesi=" + kare(s));

            //pencereyi kapatma
            Console.ReadLine();
        }

        static int kare(int x) //kare isimli int tipinde metot
        {
            //ana programdan gönderilen x parametresi ile kare hesabı
            int k = x * x;

            //işlem sonucunu (x'in karesini) ana programa gönder
            return k; 
        }
    }
}
