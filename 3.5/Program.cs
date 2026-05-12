using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3._5
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("n=");
            int n5s = int.Parse(Console.ReadLine());
            double sum35 = 0;
            for (int i = 1; i <= n5s; i++) if (i % 2 == 1) sum35 += 1.0 / i;
            else sum35 -= 1.0 / i;
            Console.WriteLine(sum35);
        }
    }
}
