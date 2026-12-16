using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace algBolCikar
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkenleri tanımlayalım
            int bolen, bolunen, s=0;

            //değerleri konsoldan okuyalım
            Console.Write("bölünen sayı:");
            bolunen = Convert.ToInt32(Console.ReadLine());
            Console.Write("bölen sayı:");
            bolen = Convert.ToInt32(Console.ReadLine());

            //ilk bölünen sayı(yazdırırken kullanılacak)
            int ilkbolunen = bolunen;

            //işlemi yapalım
            while (bolunen >= bolen)
            {
                bolunen = bolunen - bolen;
                s++;
            }

            //İşlem sonucunu yazdıralım
            Console.Write(ilkbolunen + "/" + bolen + "=" + s);

            //pencereyi kapatma
            Console.ReadLine();
        }
    }
}
