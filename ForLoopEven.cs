using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class ForLoopEven
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Even Numbers 1 to 10:");
            for (int i = 1; i<11; i++)
            {
                if(i%2==0)
                    Console.WriteLine(i);
            }
        }
    }
}
