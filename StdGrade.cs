using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class StdGrade
    {
        static void Main(string[] args)
        {
            float per;
            Console.WriteLine("Enter Percentage of Student");
            per = float.Parse(Console.ReadLine());

            if (per < 35)
                Console.WriteLine("Fail");
            else
                if (per < 50)
                     Console.WriteLine("Pass");
                else
                    if(per<65)
                        Console.WriteLine("Second Class");
                    else
                        if (per < 75)
                             Console.WriteLine("First Class");
                        else
                             Console.WriteLine("Distinction");
        }
    }
}
