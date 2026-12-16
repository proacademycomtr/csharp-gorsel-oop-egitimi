using System;
namespace hayvanKediSinif
{
    class Hayvan
    {
        public string ad;
        public int yas;
    }

    class Kedi : Hayvan
    {
        //kalıtım yoluyla Hayvan sınıfının alanları bu sınıfa aktarıldı 
        public void Kimlik()
        {
            Console.WriteLine("Ad:" + ad + " Yaş:" + yas);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Kedi k = new Kedi();
            k.ad = "tırtıl";        //ad değişkeni Hayvan ana/temel sınıfından
            k.yas = 2;              //yas değişkeni Hayvan ana/temel sınıfından
            k.Kimlik();             //Kimlik() metodu türetilmiş Kedi sınıfından 
        }
    }
}
