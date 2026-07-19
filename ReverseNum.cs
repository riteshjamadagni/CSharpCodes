using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class ReverseNum
    {
        static void Main(string[] args)
        {
            int n, d, rev = 0;
            Console.WriteLine("Enter The Number:");
            n = int.Parse(Console.ReadLine());
            while (n > 0)
            {
                d = n % 10;
                rev = (rev * 10) + d;
                n /= 10;
            }
            Console.WriteLine($"Reversed Number: {rev}");
                  
        }
    }
}
