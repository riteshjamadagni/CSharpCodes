using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class PositionOfPrime
    {
        static void Main(string[] args)
        {
            int pos = 1;
            int i=1, j=1;
            for (i=2 ; i <=234; i++)
            {
                for ( j=2; j <= i; j++)
                {
                    if (i % j == 0)
                        break;
                }

                if (i == j)
                {
                    pos++;
                    if (i == 131)

                        break;
                }
            }

            Console.WriteLine("Position:"+pos);
        }
    }
}
