using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3._2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("число=");
            int ch = int.Parse(Console.ReadLine());
            Console.Write("раз=");
            int rpt = int.Parse(Console.ReadLine());
            for (int i = 0; i < rpt; i++) Console.Write(ch + " ");
            Console.WriteLine();
        }
    }
}
