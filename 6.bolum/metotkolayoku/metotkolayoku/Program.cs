using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace metotkolayoku
{
    class Program
    {
        static void Main(string[] args)
        {
            //oku() metodunu çalıştırarak
            //s1 ve s2 değişkenlerine değer ata
            int s1 = oku();
            int s2 = oku();
            
            //s1 ile s2 değişkenlerini topla
            int top = s1 + s2;
            
            //sonucu yaz
            Console.Write("toplam=" + top);
            Console.ReadLine();//pencereyi kapatma
        }

        static int oku()//geriye int tipinde değer döndüren oku metodu
        {
            Console.Write("sayı giriniz:");//konsola yaz

            //konsoldan değeri oku ve int tipine
            //dönüştürdükten sonra s değişkenine ata
            int s = Convert.ToInt32(Console.ReadLine());

            //konsoldan okunan değeri ana programa gönder
            return s;//
        }
    }
}
