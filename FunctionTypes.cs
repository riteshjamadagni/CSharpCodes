using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class FunctionTypes
    {
        static int Sum(int a, int b)
        {
            return a + b;
        }

        static int SetValue()
        {
            return 10;
        }

        static void Multiplication()
        {
            int a = 5;
            int b = 15;
            Console.WriteLine("Multiplication of " + a + " and " + b + ":" + a * b);
        }

        static void Division(int a, int b)
        {
            Console.WriteLine("Division of " + a + " and " + b + ":" + a / b);
        }

        static void Main(string[] args)
        {
            int x = SetValue();
            int y = 20;

            Console.WriteLine("Sum of " + x + " and " + y + ":" + Sum(x, y));
            Multiplication();
            Division(x, y);



        }
    }
}
