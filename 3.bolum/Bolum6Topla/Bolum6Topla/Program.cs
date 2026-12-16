using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bolum6Topla
{
    class Program
    {
        static void Main(string[] args)
        {
            //önce değişkenleri tanımlayalım
            int s1, s2, toplam = 0;

            //s1 değerini konsoldan alalım
            Console.Write("s1 değeri:");
            s1 = Convert.ToInt32(Console.ReadLine());

            //s2 değerini konsoldan alalım
            Console.Write("s2 değeri:");
            s2 = Convert.ToInt32(Console.ReadLine());

            //toplama işlemini yapalım
            toplam = s1 + s2;

            //toplamı konsola yazdıralım
            Console.Write("toplam=" + toplam);

            //konsol kapanmasın
            Console.ReadLine();
        }
    }
}
