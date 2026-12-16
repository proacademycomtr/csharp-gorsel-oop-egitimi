using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dizi
{
    class Program
    {
        static void Main(string[] args)
        {
            //diziyi tanımlayalım
            string[] dizi = new string[4];
            string ara;
            int indeks;

            //dizi değerlerini atayalım
            dizi.SetValue("ali", 0);
            dizi[1] = "veli";
            dizi.SetValue("ahmet", 2);
            dizi[3] = "mehmet";

            string eleman = dizi.GetValue(0);

            //Array.Clear(dizi,0,dizi.Length);

            //konsoldan aranacak adı alalım
            Console.Write("adı giriniz:");
            ara = Console.ReadLine();

            //diziyi sıralayalım
            //Array.Sort(dizi);
            //dizi.Reverse();

            //adın kaçıncı indekste olduğunu bulalım
            indeks = Array.BinarySearch(dizi, ara);

            if (indeks <= -1)
                Console.WriteLine("girilen ad bulunamadı");
            else
                Console.WriteLine("girilen ad " + indeks + ". indekste bulundu");

            foreach (string ad in dizi)
                Console.WriteLine(ad);

            Console.ReadLine();

        }
    }
}
