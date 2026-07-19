using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class StdPassFail
    {
        static void Main(string[] args)
        {
            float per;
            Console.WriteLine("Enter Percentage:");
            per = float.Parse(Console.ReadLine());
            if (per >= 35)
                Console.WriteLine("Student is Pass");
            else
                Console.WriteLine("Student is Fail");
        }
    }
}
