using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace algDiziSira
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkenleri tanımlayalım
            int yardimci;
            
            //diziyi oluşturalım
            int[] dizi = { 5, 1, 4, 2, 8 };

            //diziyi sıralayalım
            for (int x = 0; x < dizi.Length - 1; x++) //0 indisli elemandan son elemana kadar
            { 
            for(int y=x+1; y<dizi.Length; y++)//x'in sağındaki eleman
                if(dizi[x]>dizi[y]) //eğer soldaki eleman büyükse
                {
                    yardimci = dizi[y]; //yerdeğiştirme gerçekleştir
                    dizi[y] = dizi[x];
                    dizi[x] = yardimci;
                }
            }
            
            //dizinin sıralanmış halini yazalım
            foreach (int eleman in dizi)
                Console.WriteLine(eleman); 

            Console.Read(); //bekle
        }
    }
}
