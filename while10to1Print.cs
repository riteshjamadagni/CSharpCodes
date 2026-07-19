using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class while10to1Print
    {
        static void Main(string[] args)
        {
            int i = 10;
            Console.WriteLine("10 to 1:");
            while(i>0)
            {
                Console.WriteLine(i);
                i--;
            }
        }
    }
}
