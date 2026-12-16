using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace algOnluIkili
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkenleri tanımlayalım
            int sayi;
            string ikili = "";

            //konsoldan sayıyı okuyalım
            Console.Write("sayı:");
            sayi = Convert.ToInt32(Console.ReadLine());

            //sayı sıfırdan büyük olduğu sürece
            //sayının ikiye bölümünden kalanını 
            //ikili değişkenine ekleyelim
            //ve sayıyı da ikiye bölelim
            while (sayi > 0)
            {
                ikili = (sayi % 2) + ikili;
                sayi = sayi / 2;
            }

            //sonucu konsola yazdıralım
            Console.Write(ikili);

            Console.ReadLine();//bekle
        }

    }
}
