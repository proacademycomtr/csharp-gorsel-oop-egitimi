using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace algTamBolunebilme
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkenleri tanımlayalım
            int s1, s2;

            //sayıları konsoldan okuyalım
            Console.Write("s1:");
            s1 = Convert.ToInt32(Console.ReadLine());
            Console.Write("s2:");
            s2 = Convert.ToInt32(Console.ReadLine());

            //bölünebilme durumunu kontrol edelim
            if (s1 % s2 == 0)
                Console.Write("tam bölünüyor");
            else
                Console.Write("tam bölünemiyor");

            //pencere kapanmasın
            Console.ReadLine();
        }
    }
}
