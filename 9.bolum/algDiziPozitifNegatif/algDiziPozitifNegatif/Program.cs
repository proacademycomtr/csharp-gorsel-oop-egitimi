using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace algDiziPozitifNegatif
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkenleri tanımlayalım
            int pozitif = 0, negatif = 0, n;

            //dizinin eleman sayısını okuyalım
            Console.Write("eleman sayısı:");
            n = Convert.ToInt32(Console.ReadLine());

            //diziyi oluşturalım ve elemanlarını okuyalım
            int[] dizi=new int[n];
            for(int s=0; s<n; s++)
            {
                Console.Write("dizinin " + (s + 1) + ". elemanı:");
                dizi[s]=Convert.ToInt32(Console.ReadLine());
            }

            //dizinin elemanlarını konrol edelim
            for (int i = 0; i <= dizi.Length - 1; i++)
            {
                if (dizi[i] > 0) pozitif++;
                if(dizi[i]<0) negatif++;
            }
            //eleman sayılarını yazdıralım
            Console.Write("eleman sayısı:" + n+ "\n pozitif:"+pozitif+"\n negatif:"+negatif);
            Console.WriteLine("sıfır sayısı:" + (n - pozitif - negatif));
            
            Console.ReadLine(); //bekle
        }
    }
}
