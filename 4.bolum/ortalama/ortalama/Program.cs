using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ortalama
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkenleri tanımlayalım
            int n1, n2, ort;

            //n1 değerini alalım
        n1:
            Console.Write("n1:");
            n1 = Convert.ToInt32(Console.ReadLine());
            if (n1 < 0 || n1 > 100) goto n1;

            //n2 değerini alalım
        n2:
            Console.Write("n2:");
            n2 = Convert.ToInt32(Console.ReadLine());
            if (n2 < 0 || n2 > 100) goto n2;

            //ortalama hesabı
            ort=(n1+n2)/2;

            //sonuç
            if (ort >= 50) Console.Write("geçti");
            else Console.Write("kaldı");

            Console.ReadLine();//bekle
        }
    }
}
