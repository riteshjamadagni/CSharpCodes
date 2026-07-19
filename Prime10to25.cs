using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class Prime10to25
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Prime Number 10 to 25:");
            for(int i=10;i<26;i++)
            {
                int a = 1;
                for (int j = 2; j <= i / 2; j++)
                {
                    if (i % j == 0)
                        a++;
                }
                if (a == 1)
                    Console.WriteLine(i);
            }
        }
    }
}
