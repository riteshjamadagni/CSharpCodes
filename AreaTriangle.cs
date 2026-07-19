using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class AreaTriangle
    {
        static void Main(string[] args)
        {
            float b,h,a;
            Console.WriteLine("Enter breadth and height:");
            b = float.Parse(Console.ReadLine());
            h = float.Parse(Console.ReadLine());
            a = 0.5F * b * h;
            Console.WriteLine("Area of Triangle:" + a);


        }
    }
}
