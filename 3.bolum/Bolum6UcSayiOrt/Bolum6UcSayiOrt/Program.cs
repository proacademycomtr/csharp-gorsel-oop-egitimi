using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bolum6UcSayiOrt
{
    class Program
    {
        static void Main(string[] args)
        {
            //önce değişkenleri tanımlayalım
            int s1, s2, s3, ort;

            //konsoldan her değişkene değer alalım
            Console.Write("s1 değeri:");
            s1 = Convert.ToInt32(Console.ReadLine());

            Console.Write("s2 değeri:");
            s2 = Convert.ToInt32(Console.ReadLine());

            Console.Write("s3 değeri:");
            s3 = Convert.ToInt32(Console.ReadLine());

            //ortalama hesabını yapalım
            ort = (s1 + s2 + s3) / 3;

            //ortalamayı konsola yazdıralım
            Console.Write("ortalama=" + ort);

            //konsolu kapatmayalım
            Console.ReadLine();
        }
    }
}
