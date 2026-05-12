using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2._5
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("M=");
            int M = int.Parse(Console.ReadLine());
            int a = 0, b = 1, c = 0;
            while (a <= M) { Console.Write(a + " "); c = a + b; a = b; b = c; }
            Console.WriteLine();
        }
    }
}
