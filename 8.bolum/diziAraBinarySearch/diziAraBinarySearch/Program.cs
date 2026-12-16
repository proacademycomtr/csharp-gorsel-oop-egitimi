using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace diziAraBinarySearch
{
    class Program
    {
        static void Main(string[] args)
        {
            //önce değişkenleri tanımlayalım
            string anahtar; int indeks = 0;
            string[] isimler = new string[5];
            isimler[0] = "ali";
            isimler[1] = "veli";
            isimler[2] = "ahmet";
            isimler.SetValue("mehmet", 3);
            isimler.SetValue("osman", 4);

            //dizi elemanlarını A'dan Z'ye sıralayalım (ahmet,ali,mehmet, osman,veli)
            Array.Sort(isimler);
                        
            //konsoldan aranacak anahtar kelimeyi alalım
            Console.Write("anahtar kelime:");
            anahtar = Console.ReadLine();
            anahtar = anahtar.Trim();//varsa boşluk karakterlerini silelim

            //anahtar kelimeyi arayalım,kelime bulunursa indeksini değişkene atalım
            indeks = Array.BinarySearch(isimler, anahtar);

            //ahantar kelime bulunduysa BinarySearch() elemanın ikdeksini döndürü
            //bulunamadıysa -1 döner
            if (indeks <= -1) Console.Write("aranan metin bulunamadı");
            else Console.Write("aranan metin dizinin "+(indeks+1)+ ". elemanı");

            Console.ReadLine();
        }
    }
}
