using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3._3
{
    class Program
    {
        static void Main(string[] args)
        {// a)20..35 столбиком
            for (int i = 20; i <= 35; i++) Console.WriteLine(i);
            // б) квадраты от 10 до b
            Console.Write("b="); int b3 = int.Parse(Console.ReadLine());
            for (int i = 10; i <= b3; i++) Console.WriteLine(i * i);
            // в) кубы от a до 50
            Console.Write("a="); int a3 = int.Parse(Console.ReadLine());
            for (int i = a3; i <= 50; i++) Console.WriteLine(i * i * i);
            // г) числа от a до b (b<a)
            Console.Write("a="); int a4 = int.Parse(Console.ReadLine());
            Console.Write("b="); int b4 = int.Parse(Console.ReadLine());
            for (int i = a4; i >= b4; i--) Console.WriteLine(i);

            
        }
    }
}
