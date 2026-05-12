using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1._5
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("binary=");
            string binStr = Console.ReadLine();
            int dec = 0, pow = 1;
            for (int i = binStr.Length - 1; i >= 0; i--) { if (binStr[i] == '1') dec += pow; pow *= 2; }
            Console.WriteLine(dec);
        }
    }
}
