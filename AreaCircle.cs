using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class AreaCircle
    {
        static void Main(string[] args)
        {
            float r,a;
            Console.WriteLine("Enter radius of Circle:");
            r = float.Parse(Console.ReadLine());
            a = 3.14F*r*r;
            Console.WriteLine("Area of Circle:" + a);

        }
    }
}
