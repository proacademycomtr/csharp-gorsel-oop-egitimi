using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace alg2Boyut2Dizi
{
    class Program
    {
        static void Main(string[] args)
        {
            //iki boyutlu diziyi tanımlayalim
            //dizi 2 satır 3 sütün
            int i, j, k, l, m, n;
            int[,] dizi1 = new int[2, 3];
            int[,] dizi2 = new int[2, 3];
            int[,] dizi3 = new int[2, 3];

            //dizi1 değerlerini konsoldan okuyalım
            for ( i = 0; i < 2; i++)
            {
                for ( j = 0; j < 3; j++)
                {
                    Console.Write("eleman i=" + i + " j=" + j + ":");
                    dizi1[i, j] = Convert.ToInt32(Console.ReadLine());
                }
            }

            //dizi2 değerlerini konsoldan okuyalım
            for ( k = 0; k < 2; k++)
            {
                for ( l = 0; l < 3; l++)
                {
                    Console.Write("eleman k=" + k + " l=" + l + ":");
                    dizi2[k, l] = Convert.ToInt32(Console.ReadLine());
                }
            }

            //dizi3 elemanlarını hesaplayalım
            for ( m = 0; m < 2; m++)
            {
                for ( n = 0; n < 3; n++)
                {
                    dizi3[m, n] = dizi1[m, n] + dizi2[m, n];
                }
            }
            Console.WriteLine(""); //boş satır
            //dizi3 elemanlarını yazdıralım
            Console.WriteLine("işlem sonucu:");
            for (m = 0; m < 2; m++)
            {
                if (m % 1 == 0) Console.Write("\n"); //satır sonunda alta geç
                for (n = 0; n < 3; n++)
                {
                    Console.Write("d"+m+n+":"+dizi3[m, n]+"\t");
                }
            }
            Console.ReadLine(); //bekle
        }
    }
}
