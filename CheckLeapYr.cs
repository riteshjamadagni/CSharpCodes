using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class CheckLeapYr
    {
        static void Main(string[] args)
        {
            int y;
            Console.WriteLine("Enter Year:");
            y = int.Parse(Console.ReadLine());
            if (y % 4 == 0)
                Console.WriteLine(y + " is Leap Year");
            else
                Console.WriteLine(y + " is not Leap Year");
        }
    }
}
