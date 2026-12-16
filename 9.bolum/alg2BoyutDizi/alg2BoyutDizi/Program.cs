using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace alg2BoyutDizi
{
    class Program
    {
        static void Main(string[] args)
        {
            //iki boyutlu diziyi tanımlayalim
            //dizi 2 satır 3 sütün
            int[,] dizi = new int[2, 3];

            //dizi değerlerini konsoldan okuyalım
            for(int i=0; i<2;i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    Console.Write("eleman i=" + i + " j=" + j+":");
                    dizi[i, j] = Convert.ToInt32(Console.ReadLine());
                }
            }

            //dizi elemanlarını konsola yazalım
            for (int i = 0; i < 2; i++)
            {
                if (i % 1 == 0) Console.Write("\n"); //satır sonunda alta geç
                for (int j = 0; j < 3; j++)
                {
                    Console.Write("e" + i + j+":"+dizi[i,j]+"\t");               
                }
            }

            Console.ReadLine();//bekle
        }
    }
}
