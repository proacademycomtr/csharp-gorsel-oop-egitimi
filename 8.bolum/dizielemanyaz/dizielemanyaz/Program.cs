using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dizielemanyaz
{
    class Program
    {
        static void Main(string[] args)
        {
            //takim isimli 5 elemanlı diziyi tanımlayalım
            //dizi bir basket takımının isimlerini barındırıyor
            string[] takim = new string[5];

            //dizinin elemanlarını atayalım
            takim[0] = "ali"; //0. indeks elemanı ali
            takim[1] = "veli"; //1. indeks elemanı veli
            takim[2] = "ahmet"; //2. indeks elemanı ahmet
            takim[3] = "mehmet"; //3. indeks elemanı mehmet
            takim[4] = "osman"; //4. indeks elemanı osman

            //dizi elemanlarını alt alta konsola yazdıralım
            foreach (string eleman in takim)
                Console.WriteLine(eleman);

            //dizi elemanlarını yan yana konsola yazdıralım
            foreach (string eleman in takim)
                Console.Write(eleman + "-");

            Console.WriteLine("\n");//boş satır
            //dizi elemanlarını for döngüsü ile yazalım
            for (int i = 0; i < takim.Length; i++)
                Console.WriteLine(takim[i]);

            //bekle, pencereyi kapatma
            Console.ReadLine();
        }
    }
}
