using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class PosNeg
    {
        static void Main(string[] args)
        {
            int n;
            Console.WriteLine("Enter a number:");
            n = int.Parse(Console.ReadLine());
            if (n > 0)
                Console.WriteLine(n + " is Positive Number.");
            else
                Console.WriteLine(n + " is Negative Number.");
        }
    }
}
