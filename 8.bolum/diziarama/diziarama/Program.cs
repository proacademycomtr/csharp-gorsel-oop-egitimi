using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace diziarama
{
    class Program
    {
        static void Main(string[] args)
        {
            //önce değişkenleri tanımlayalım
            string anahtar, sonuc="bulunamadı"; int indeks=0;
            string[] isimler = new string[5];
            isimler[0]= "ali";
            isimler[1]= "veli";
            isimler[2]= "ahmet";
            isimler.SetValue("mehmet", 3);
            isimler.SetValue("osman", 4);

            //konsoldan aranacak anahtar kelimeyi alalım
            Console.Write("anahtar kelime:");
            anahtar = Console.ReadLine();
            anahtar = anahtar.Trim();//varsa boşluk karakterlerini silelim

            //anahtar kelimeyi arayalım, bulunursa indeksini değişkene atalım
            do
            {
                if (isimler[indeks] == anahtar)
                {
                    sonuc = indeks + ". indekste!";
                    break;
                }
                indeks++;

            } while (indeks < isimler.Length);
            Console.Write(sonuc);
            Console.ReadLine();//bekle
        }
    }
}
