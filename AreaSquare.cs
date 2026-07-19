using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class AreaSquare
    {
        static void Main(string[] args)
        {
            float l,a;
            Console.WriteLine("Enter Length of Square:");
            l = float.Parse(Console.ReadLine());
            a = l * l;
            Console.WriteLine("Area of Square:" + a);

        }
    }
}
