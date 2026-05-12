using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1._1
{
    class Program
    {
        static void Main(string[] args)//1.1
        {
            Console.Write("N="); int N = int.Parse(Console.ReadLine());
            int n1 = N;
            while (n1 > 0) { Console.Write(n1 % 10 + " "); n1 /= 10; }
            Console.WriteLine();
        }
    }
}
