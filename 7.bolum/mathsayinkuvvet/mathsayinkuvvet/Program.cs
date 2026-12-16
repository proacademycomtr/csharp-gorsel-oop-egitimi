using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mathsayinkuvvet
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkenleri tanımlayalım
            double s, k;

            //konsoldan sayıyı okuyalım
            Console.Write("sayı:");
            s = Convert.ToDouble(Console.ReadLine());

            //konsoldan sayının kuvvetini okuyalım
            Console.Write("kuvvet:");
            k = Convert.ToDouble(Console.ReadLine());

            //sayı ve kuvvetini konsola yazdıralım
            Console.Write("sayı="+s+"\t"+k+".kuvveti="+Math.Pow(s,k));

            //bekle
            Console.ReadLine();
        }
    }
}
