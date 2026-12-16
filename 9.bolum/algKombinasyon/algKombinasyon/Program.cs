using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace algKombinasyon
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkenleri tanımlayalım
            int n, r; double c;

            //konsoldan değerleri okuyalım
            Console.Write("n değeri:");
            n = Convert.ToInt32(Console.ReadLine());
            Console.Write("r değeri:");
            r = Convert.ToInt32(Console.ReadLine());

            //işlemi yapalım
            c = f(n) / (f(r) * f(n-r));

            //sonucu yazdıralım
            Console.Write("Kombinasyon=" + c);
            Console.ReadLine();//pencereyi kapatma
        }

        static int f(int x)
        {
            int fk = 1;
            for (int i = 1; i <= x; i++)
                fk = fk * i;
            
            //hesaplanan faktöriyeli ana programa gönder/döndür
            return fk;
        }
    }
}
