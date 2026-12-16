using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace algDiziOrt
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkenlerini tanımlayalım
            int s, top = 0, ort=0, n;

            //n değerini okuyalım
            Console.Write("n değeri:");
            n=Convert.ToInt32(Console.ReadLine());

            //diziyi tanımlayalım
            int[] dizi = new int[n];
            
            //dizi elemanlarını alalım
            for (s = 0; s < n; s++)
            {
                Console.Write("dizinin " + s + " indisli elemanı:");
                dizi[s] = Convert.ToInt32(Console.ReadLine());
                top = top + dizi[s];
            }

            //ortalama
            ort = top / n;

            //toplam ve ortalamayı yazdıralım
            Console.Write("toplam=" + top + " ortalama=" + top / n);

            Console.ReadLine(); //bekle
        }
    }
}
