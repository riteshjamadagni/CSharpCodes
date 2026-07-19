using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class Max3Num
    {
        static void Main(string[] args)
        {
            int a, b, c;
            Console.WriteLine("Enter 3 numbers:");
            a = int.Parse(Console.ReadLine());
            b = int.Parse(Console.ReadLine());
            c = int.Parse(Console.ReadLine());
            if (a > b && a > c)
            {
                Console.WriteLine(a + " is Maximum Number.");
            }
            else if(b > a && b > c)
            {
                Console.WriteLine(b + " is Maximum Number.");
            }
            else
            {
                Console.WriteLine(c + " is Maximum Number.");
            }
           




        }
    }
}
