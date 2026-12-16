using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace algRasDizi
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkenleri tanımlayalım
            int n=0;

            //konsoldan n değerini alalım
            Console.Write("n değeri:");
            n = Convert.ToInt32(Console.ReadLine());

            //diziyi tanımlayalım
            int[] rasgele=new int[n];
            
            //Random() sınıfıyla rasgele sayı üretip 
            //diziye atayalım
            Random ras = new Random();
            for(int i=0; i<n;i++)
            {
                //1-100 arası rasgele sayı
                rasgele[i]= ras.Next(1,100);
            }

            //dizinin elemanlarını yazdıralım
            foreach (int eleman in rasgele)
                Console.WriteLine(eleman);

            Console.ReadLine();//bekle
        }
    }
}
