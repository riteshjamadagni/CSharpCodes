using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class Prime15
    {
        static void Main(string[] args)
        {
            int pos = 1;
            int i = 1, j = 1;
            for (i = 2; i <= 235; i++)
            {
                for (j = 2; j <= i; j++)
                {
                    if (i % j == 0)
                        break;
                }

                if (i == j)
                {
                    pos++;
                    if (pos == 15)
                        break;
                }

                
            }
            Console.WriteLine("15th Prime Number:" + i);

        }
    }
}
