using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class Add2Arrays
    {
        static void Main(string[] args)
        {
            int[] a = new int[5];
            int[] b = new int[5];
            int[] c = new int[5];

            Console.WriteLine("Enter 5 numbers of 1st array:");
            for (int i = 0; i < 5; i++)
            {
                a[i] = int.Parse(Console.ReadLine());
              
            }

            Console.WriteLine("Enter 5 numbers of 2nd array:");
            for (int i = 0; i < 5; i++)
            {
                b[i] = int.Parse(Console.ReadLine());

            }

            Console.WriteLine("3rd array:");
            for (int i = 0; i < 5; i++)
            {
                c[i] = a[i] + b[i];
                Console.WriteLine(c[i]);

            }


        }
    }
}
