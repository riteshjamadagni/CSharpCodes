using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class Multiplication10to1
    {
        static void Main(string[] args)
        {
            int mul = 1;

            for (int i = 10; i > 0; i--)
            {
                mul *= i;
            }
            Console.WriteLine("Mul 10 to 1: " + mul);
        }
    }
}
