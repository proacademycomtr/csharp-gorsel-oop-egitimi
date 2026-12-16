using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace algFibonacci
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkenleri tanımlayalım
            int s1 = 1, s2 = 1, s3, s = 2, n;

            //n değerini okuyalım
            Console.Write("n değeri:");
            n = Convert.ToInt32(Console.ReadLine());

            //ilk iki sayıyı yazdıralım
            Console.WriteLine(s1);
            Console.WriteLine(s2);

            //s3 hesaplanıp yazdırılacak
            //sayaç n değerinden küçük eşit
            //olduğu sürece aşağıdaki işlem yapılacak
            while (s <= n)
            {
                s3 = s1 + s2; //sonraki değeri hesapla
                Console.WriteLine(s3);//değeri yaz
                s1 = s2; //yeni s1 değeri s2
                s2 = s3; //yeni s2 değeri s3
                s++; //sayacı arttır
            }
            //bekle
            Console.ReadLine();
        }

    }
}
