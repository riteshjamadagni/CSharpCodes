using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class DoWhileOdd
    {
        static void Main(string[] args)
        {
            int i = 10;
            Console.WriteLine("Odd 10 to 1:");

            do
            {
                if(i%2!=0)
                    Console.WriteLine(i);
                    i--;
            } while (i>0);
        }
    }
}
