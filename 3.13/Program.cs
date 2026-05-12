using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3._13
{
    class Program
    {
        static void Main(string[] args)
        {
            int sum = 0;
            for (int i = 1; i <= 10; i++) sum += 2 * i - 1;
            Console.WriteLine("сумма квадратов=" + sum);

        }
    }
}
