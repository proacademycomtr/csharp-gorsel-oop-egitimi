using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace s1s2Durum
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkenleri tanımlayalım
            int s1, s2;

            //s1 ile s2 değerlerini okuyalım
            Console.Write("s1:");
            s1 = Convert.ToInt32(Console.ReadLine());

            Console.Write("s2:");
            s2 = Convert.ToInt32(Console.ReadLine());

            //s1 ile s2 değerlerinin sınanması
            if (s1 == s2)
                Console.Write("s1=s2");
            else if
                (s1 < s2) Console.Write("s2 büyük");
            else
                Console.Write("s1 büyük");

            Console.ReadLine();//bekle
        }
    }
}
