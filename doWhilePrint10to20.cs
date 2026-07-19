using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class doWhilePrint10to20
    {
        static void Main(string[] args)
        {
            int i = 10;
            Console.WriteLine("10 to 20:");

            do
            {
                Console.WriteLine(i);
                i++;
            } while (i < 21);
        }
    }
}
