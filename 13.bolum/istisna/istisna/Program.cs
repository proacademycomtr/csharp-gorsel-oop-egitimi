using System;
namespace istisna
{
    class Program
    {
        static void Main(string[] args)
        {
            try 
            {
                int[] dizi = { 1, 2, 3 };
                Console.WriteLine(dizi[5]);
            }    

            catch(Exception e) 
            {
                Console.WriteLine("Bir hata oluştu. Açıklama:" + e.Message);
            }
        }
    }
}




