using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class EvenOdd
    {
        static void Main(string[] args)
        {
            int n;
            Console.WriteLine("Enter a number:");
            n = int.Parse(Console.ReadLine());
            if (n % 2 == 0)
                Console.WriteLine(n + " is Even Number.");
            else
                Console.WriteLine(n + " is Odd Number.");
        }
    }
}
