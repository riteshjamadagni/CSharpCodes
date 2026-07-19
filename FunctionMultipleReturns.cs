using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class FunctionMultipleReturns
    {
        static int Cal(int a,int b, out int sum, out int product)
        {
            sum = a + b;
            product = a * b;
            return sum;
        }
        static void Main(string[] args)
        {
            int a = 10,b = 20, sum, product;

            sum = Cal(a, b, out sum, out product);
            Console.WriteLine("Sum = "+sum);
            Console.WriteLine("Product ="+product);
        }
    }
}
