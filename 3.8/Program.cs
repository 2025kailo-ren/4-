using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3._8
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("кол-во=");
            int cnt8 = int.Parse(Console.ReadLine());
            double sum8 = 0;
            for (int i = 0; i < cnt8; i++) { Console.Write("масса=");
            sum8 += double.Parse(Console.ReadLine()); }
            Console.WriteLine("средняя=" + sum8 / cnt8);
        }
    }
}
