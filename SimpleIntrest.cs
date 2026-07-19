using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class SimpleIntrest
    {
        static void Main(string[] args)
        {
            double p, n, r, si;
            Console.WriteLine("Enter Values of p, n and r:");
            p = double.Parse(Console.ReadLine());
            n = double.Parse(Console.ReadLine());
            r = double.Parse(Console.ReadLine());
            si = p * n * r / 100;
            Console.WriteLine("Simple Intrest:" + si);
        }
    }
}
