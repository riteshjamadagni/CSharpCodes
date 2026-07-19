using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class AreaReactangle
    {
        static void Main(string[] args)
        {
            float a, l, b;
            Console.WriteLine("Enter Length and Breadth:");
            l=float.Parse(Console.ReadLine());
            b = float.Parse(Console.ReadLine());
            a = l * b;
            Console.WriteLine("Area of Rectangle:" + a);

        }
    }
}
