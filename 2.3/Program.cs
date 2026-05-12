using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2._3
{
    class Program
    {
        static void Main(string[] args)
        {
            int num;
            do { num = int.Parse(Console.ReadLine());
            } while (num < 1 || num > 100);
            Console.WriteLine(num);
        }
    }
}
