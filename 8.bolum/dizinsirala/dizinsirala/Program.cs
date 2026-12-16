using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dizinsirala
{
    class Program
    {
        static void Main(string[] args)
        {
            //n değerini yani dizinin eleman sayısını alalım
            Console.Write("n değeri:");
            int n = Convert.ToInt32(Console.ReadLine());

            //sayıların atanacağı diziyi tanımlayalım
            int[] sayilar=new int[n];
            
            //n adet sayıyı teker teker okuyup sayilar[] dizisine atayalım
            for (int i = 0; i < sayilar.Length; i++)//dizinin her i değeri için
            {
                Console.Write(i + " indeksli elemanı giriniz:");
                sayilar[i] = Convert.ToInt32(Console.ReadLine());
            }

            //dizinin elemanlarını sıralayalım ve yazdıralım
            Array.Sort(sayilar);//dizi elemanlarını küçükten büyüğe sırala
            foreach (int eleman in sayilar) //dizinin her elemanı için
                Console.WriteLine(eleman); //elemanı konsala yaz ve alt satıra geç

            //dizinin elemanlarını ters sıralayalım ve yazdıralım
            Array.Reverse(sayilar);//sayilar dizisinin elemanlarını tesr çevir
            foreach (int terseleman in sayilar)
                Console.WriteLine(terseleman);

            Console.ReadLine();//bekle
        }
    }
}
