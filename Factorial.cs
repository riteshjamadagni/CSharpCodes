using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class Factorial
    {
        static void Main(string[] args)
        {
            /*
            int n,fact = 1;
            Console.WriteLine("Enter Number");
            n = int.Parse(Console.ReadLine());

            for (int i = 1; i <=n; i++)
            {
                fact *= i;
            }
            Console.WriteLine("Factorial:" + fact);
            */


            int n, fact = 1;
            Console.WriteLine("Enter Number");
            n = int.Parse(Console.ReadLine());

            for( ;n>0;n--)
            {
                fact *= n;
            }
            Console.WriteLine("Factorial:" + fact);

        }
    }
}
