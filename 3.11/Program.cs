using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3._11
{
    class Program
    {
        static void Main(string[] args)
        {
            double a = 100, b = 20, t = 0;
            for (int y = 1; y <= 6; y ++)
            {
                if (y >= 2) { a *= 1.05; b *= 1.02; }
                Console.WriteLine("год " + y + ": урожайность=" + b + ", площадь=" + a);
                t += a * b;
            }
            Console.WriteLine("урожай за 6 лет=" + t);
        }
    }
}
