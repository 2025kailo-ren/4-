using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3._6
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("x="); double x36 = double.Parse(Console.ReadLine());
            double sum36 = 0;
            for (int i = 1; i <= 11; i += 2) sum36 += Math.Pow(x36, i) / i;
            Console.WriteLine(sum36);
        }
    }
}
