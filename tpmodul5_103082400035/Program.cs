using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tpmodul5_103082400035
{
    internal class Program
    {
        static void Main(string[] args)
        {
            HaloGeneric halo = new HaloGeneric();
            halo.SapaUser<string>("Alif Akbar Ramadhan"); 

            DataGeneric<string> data = new DataGeneric<string>("103082400035"); 
            data.PrintData();
        }
    }
}
