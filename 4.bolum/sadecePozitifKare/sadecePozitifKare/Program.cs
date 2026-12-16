using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sadecePozitifKare
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkenleri tanımlayalım
            int x, kare;

        sayi_al: //etiket

            //sayıyı alıp x'e atayalım
            Console.Write("Sayı:");
            x = Convert.ToInt32(Console.ReadLine());

            //okunan sayıyı sorgulayalım
            //sıfırdan küçükse yeniden alalım
            if (x < 0)
                goto sayi_al;

            //kareyi hesaplayalım
            kare = x * x;

            //sayıyı ve karesini yazalım
            Console.Write("sayı=" + x + " karesi=" + kare);

            //pencereyi kapatma
            Console.ReadLine();  
        }
    }
}
