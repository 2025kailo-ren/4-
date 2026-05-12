using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3._7
{
    class Program
    {
        static void Main(string[] args)
        {
            double sum37 = 0;
            for (int i = 0; i < 10; i++) { Console.Write("оценка=");
            sum37 += double.Parse(Console.ReadLine()); }
            Console.WriteLine("средняя=" + sum37 / 10);
        }
    }
}
