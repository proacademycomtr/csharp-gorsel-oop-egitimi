using System;
namespace uygulamaPolimorfizm{
    class Oyuncu
    {
        public virtual void Dovus() { Console.WriteLine("Sanal Metot"); }
    }

    class DemirYumruk : Oyuncu
    {
        public override void Dovus() { Console.WriteLine("Çok iyi yumruk atar!"); }
    }

    class UcanTekme : Oyuncu
    {
        public override void Dovus(){ Console.WriteLine("Çok iyi tekme atar!"); }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Oyuncu o = new DemirYumruk();
            o.Dovus();

            Oyuncu o2 = new UcanTekme();
            o2.Dovus();
        }
    }
}








