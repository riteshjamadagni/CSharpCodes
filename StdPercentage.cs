using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class StdPercentage
    {
        static void Main(string[] args)
        {
            int p, c, m, total;
            float per;
            Console.WriteLine("Enter Marks of Student:");
            p = int.Parse(Console.ReadLine());
            c = int.Parse(Console.ReadLine());
            m = int.Parse(Console.ReadLine());

            total = p + c + m;
            per = total / 3;
            Console.WriteLine("Percentage:"+ per);
        }
    }
}
