using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2._4
{
    class Program
    {
        static void Main(string[] args)
        {
            Random rnd = new Random();
            int r, attempts = 0;
            do { r = rnd.Next(1, 11); Console.Write(r + " "); attempts++; } while (r != 7);
            Console.WriteLine("\nпопыток=" + attempts);
        }
    }
}
