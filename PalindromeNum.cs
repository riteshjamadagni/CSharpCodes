using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class PalindromeNum
    {
        static void Main(string[] args)
        {
            int n, d,temp, rev = 0;
            Console.WriteLine("Enter The Number:");
            n = int.Parse(Console.ReadLine());
            temp = n;
            while (n > 0)
            {
                d = n % 10;
                rev = (rev * 10) + d;
                n /= 10;
            }
            if (rev == temp)
                Console.WriteLine($"{temp} is Palindrome Number.");
            else
                Console.WriteLine($"{temp} is not Palindrome Number.");

        }
    }
}
