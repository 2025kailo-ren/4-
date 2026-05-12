using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1._3
{
    class Program
    {
        static void Main(string[] args)//1.3
        {
            Console.Write("N=");
            int n10 = int.Parse(Console.ReadLine());
            string bin = "";
            int t = n10;
            while (t > 0) { bin = (t % 2) + bin; t /= 2; }
            Console.WriteLine(bin == "" ? "0" : bin);
        }
    }
}
