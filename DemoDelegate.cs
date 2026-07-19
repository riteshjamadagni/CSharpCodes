using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class DemoDelegate
    {
        delegate void MyDel(int a,int b);

        static void Add(int a, int b)
        {
            Console.WriteLine("Addition: " + (a + b));
        }

        static void Subtract(int a, int b)
        {
            Console.WriteLine("Subtraction: " + (a - b));
        }

        static void Main(string[] args)
        {
            //singlecast delegate
            MyDel del = Add;
            del(10, 5);

            //multicast delegate
            del += Subtract;
            del(10, 5);

        }
    }
}
