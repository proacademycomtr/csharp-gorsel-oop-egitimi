using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace diziElemanOku
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkenleri tanımlayalım
            int[,] dizim=new int[2,3];
            int i; //satırlar
            int j; //sütunlar

            //dizinin elemanlarını okumayı s[satır][sütun]şeklinde yapacağız
            //dizi 2 satır 3 sütun olduğuna göre aşağıdaki gibi okuyacağız
            //e00, e01, e02
            //e10, e11, e12
            //okumayı döngü ile yapacağız
            for(i=0; i<2;i++) //satırları oku
                {
                for(j=0; j<3;j++)//her satır için sütunları oku
                    {
                    Console.Write("e"+i+j+":");
                    dizim[i, j] = Convert.ToInt32(Console.ReadLine());
                    }
                }
            Console.ReadLine(); //bekle
        }
    }
}
