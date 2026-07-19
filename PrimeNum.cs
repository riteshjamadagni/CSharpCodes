using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class PrimeNum
    {
        static void Main(string[] args)
        {
            int n,a=1;
            Console.WriteLine("Enter The Number:");
            n = int.Parse(Console.ReadLine());
           
            for(int i=2;i<=n/2;i++)
            {
                if (n % i == 0)
                    a++;
            }

            if (a == 1)
                Console.WriteLine($"{n} is Prime Number.");
            else
                Console.WriteLine($"{n} is not Prime Number.");

        }
    }
}
