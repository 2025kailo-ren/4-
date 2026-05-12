using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3._15
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("n=");
            int n = int.Parse(Console.ReadLine());
            double sum = 1;
            int fact = 1;
            for (int i = 1; i <= n; i++)
            {fact *= i; sum += 1.0 / fact;}
            Console.WriteLine(sum);

        }
    }
}
