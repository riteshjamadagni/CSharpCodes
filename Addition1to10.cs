using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class Addition1to10
    {
        static void Main(string[] args)
        {
            int sum = 0;
            
            for (int i = 1; i<11; i++)
            {
                sum += i;
            }
            Console.WriteLine("Addition 1 to 10: "+sum);
        }
    }
}
