using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3._10
{
    class Program
    {
        static void Main(string[] args)
        {
            double km = 10, tot = 10;
            for (int day = 2; day <= 10; day++) { km *= 1.1;
            Console.WriteLine("день " + day + ": " + km);
            if (day <= 7) tot += km; }
            Console.WriteLine("за 7 дней: " + tot);
        }
    }
}
