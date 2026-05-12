using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1._2
{
    class Program
    {
        static void Main(string[] args)//1.2
        {
            Console.Write("вклад=");
            double vklad = double.Parse(Console.ReadLine());
            int mes = 0;
            while (vklad < 100000) { vklad *= 1.02; mes++; }
            Console.WriteLine("месяцев: " + mes);

        }
    }
}
