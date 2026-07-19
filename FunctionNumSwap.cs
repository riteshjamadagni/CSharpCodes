using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class FunctionNumSwap
    {

        //call by value
        static void Swap(int a,int b)
        {
            a = a + b;
            b = a - b;
            a = a - b;
            
            Console.WriteLine("After swapping: a = " + a + " b = " + b);
        }


        //call by referance

        static void SwapRef(ref int x, ref int y)
        {
            x = x + y;
            y = x - y;
            x = x - y;
            Console.WriteLine("After swapping: x = " + x + " y = " + y);
        }

        static void Main(string[] args)
        {
            int a =5;
            int b = 18;
            Swap(a, b);

            Console.WriteLine("a = "+ a + " b = " + b);

            //-------------------------------------------------------
            int x = 15;
            int y = 25;
            Console.WriteLine("Values of x and y before swapping: x = " + x + " y = " + y);
            SwapRef(ref x, ref y);
            

        }
    }
}
