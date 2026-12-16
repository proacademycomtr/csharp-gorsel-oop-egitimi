using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace thisGosterici
{
    class Daire
    {
        public double r;
        public double alan(double yaricap)
        {
            double r = yaricap;         //yerel değişken
            this.r = yaricap;           //sınıf değişkeni
            return Math.PI * r * r;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
        }
    }
}
