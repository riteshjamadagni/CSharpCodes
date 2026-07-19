using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class ArmstrongNum
    {
        static void Main(string[] args)
        {
            int n,temp, d, sum = 0;
            Console.WriteLine("Enter The Number:");
            n = int.Parse(Console.ReadLine());
            temp = n;
            
            while (n > 0)
            {
                d = n % 10;
                sum += (d*d*d);
                n /= 10;
            }

            if (sum == temp)
                Console.WriteLine($"{temp} is Armstrong Number.");
            else
                Console.WriteLine($"{temp} is not a Armstrong Number.");
        }
    }
}
