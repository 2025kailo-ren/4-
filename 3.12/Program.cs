using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3._12
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("n=");
            int n12 = int.Parse(Console.ReadLine());
            int sq = 0;
            for (int i = 1; i <= n12; i++) sq += 2 * i - 1;
            Console.WriteLine(n12 + "^2=" + sq);
        }
    }
}
