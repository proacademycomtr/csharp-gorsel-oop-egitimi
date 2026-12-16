using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sealedSinifKalitim
{
    sealed class Temel
    {
        public int s;
    }

    class Turet : Temel
    {

    }

    class Program
    {
        static void Main(string[] args)
        {
            Temel t = new Temel();
            t.s = 2;
        }
    }
}
