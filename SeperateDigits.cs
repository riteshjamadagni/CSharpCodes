using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class SeperateDigits
    {
        static void Main(string[] args)
        {
            int n, d;
            Console.WriteLine("Enter The Number:");
            n = int.Parse(Console.ReadLine());
            Console.WriteLine("Digits Of Number:");
            while(n>0)
            {
                d = n % 10;
                Console.WriteLine(d);
                n /= 10;
            }
        }
    }
}
