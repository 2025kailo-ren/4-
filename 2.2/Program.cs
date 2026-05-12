using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2._2
{
    class Program
    {
        static void Main(string[] args)
        {
            int sum = 0, count = 0, x;
            do
            { x = int.Parse(Console.ReadLine());
                sum += x;
                if (x != 0) count++;
            } while (x != 0);
            Console.WriteLine((double)sum / count);

        }
    }
}
