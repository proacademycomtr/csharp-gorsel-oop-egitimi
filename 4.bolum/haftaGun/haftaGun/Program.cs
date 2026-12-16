using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace haftaGun
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkeni tanımlayalım
            byte gun_no;

            //haftanın kaçıncı günde olduğunu alalım
        gunoku:
            Console.Write("Gün No:");
            gun_no = Convert.ToByte(Console.ReadLine());

            //alınan gün numarasını sorgulayalım ve işlem yapalım
            switch (gun_no)
            {
                case 1: Console.WriteLine("Pazartesi"); break;
                case 2: Console.WriteLine("Salı"); break;
                case 3: Console.WriteLine("Çarşamba"); break;
                case 4: Console.WriteLine("Perşembe"); break;
                case 5: Console.WriteLine("Cuma"); break;
                case 6: Console.WriteLine("Cumartesi"); break;
                case 7: Console.WriteLine("Pazar"); break;
                default: goto gunoku;
            }

            Console.ReadLine(); //bekle
        }
    }
}
