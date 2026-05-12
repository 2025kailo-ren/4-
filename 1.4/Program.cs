using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1._4
{
    class Program
    {
        static void Main(string[] args)//1.4
        {
            Console.Write("N=");
            int n5 = int.Parse(Console.ReadLine());
            string base5 = "";
            int t5 = n5;
            while (t5 > 0) { base5 = (t5 % 5) + base5; t5 /= 5; }
            Console.WriteLine(base5 == "" ? "0" : base5);
        }
    }
}
