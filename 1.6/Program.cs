using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1._6
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("base7=");
            string sept = Console.ReadLine();
            int dec7 = 0, p7 = 1;
            for (int i = sept.Length - 1; i >= 0; i--) { dec7 += (sept[i] - '0') * p7; p7 *= 7; }
            Console.WriteLine(dec7);
        }
    }
}
