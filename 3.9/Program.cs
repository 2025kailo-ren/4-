using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3._9
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("N="); int N9 = int.Parse(Console.ReadLine());
            double dicta = 1, put = 1;
            for (int i = 2; i <= N9; i++) { dicta += (i % 2 == 0 ? -1.0 / i : 1.0 / i); put += 1.0 / i; }
            Console.WriteLine("расстояние от дома=" + dicta);
            Console.WriteLine("общий путь=" + put);
        }
    }
}
