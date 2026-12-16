using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tekBoyutluDiziElemanOku
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkenleri tanımlayalım
            int[] dizi = new int[5];
            int i; //dizi indeksi

            //konsoldan dizi elemanlarını okuyalım
            //dizi indeksi 0,1,2,3,4 olacak
            for (i = 0; i < 5; i++)
            {
                Console.Write("gir dizi indeksi " + i + ":");
                
                //okunan her değeri dizinin i. indeksine atayalım
                dizi[i] = Convert.ToInt32(Console.ReadLine());
            }

            //bekle
            Console.ReadLine();
        }
    }
}
