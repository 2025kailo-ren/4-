using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3._14
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("n="); int n14 = int.Parse(Console.ReadLine());
            int fact = 1, sumFact = 0;
            for (int i = 1; i <= n14; i++) { fact *= i; sumFact += fact; }
            Console.WriteLine("сумма=" + sumFact);
        }
    }
}
