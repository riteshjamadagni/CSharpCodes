using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class AdditionDigits
    {
        static void Main(string[] args)
        {
            int n, d,sum=0;
            Console.WriteLine("Enter The Number:");
            n = int.Parse(Console.ReadLine());
            Console.WriteLine("Addition of Digits Of Number:");
            while (n > 0)
            {
                d = n % 10;
                sum += d;
                n /= 10;
            }
            Console.WriteLine(sum);
        }
    }
}
