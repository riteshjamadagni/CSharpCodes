using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class MaxNum
    {
        static void Main(string[] args)
        {
            int a,b;
            Console.WriteLine("Enter 2 numbers:");
            a = int.Parse(Console.ReadLine());
            b = int.Parse(Console.ReadLine());
            if (a>b)
                Console.WriteLine(a + " is Maximum Number.");
            else
                Console.WriteLine(b + " is Maximum Number.");
        }
    }
}
