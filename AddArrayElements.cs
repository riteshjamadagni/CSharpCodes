using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class AddArrayElements
    {
        static void Main(string[] args)
        {
            int[] a = new int[5];
            int sum = 0;
            Console.WriteLine("Enter 5 numbers:");
            for(int i=0;i<5;i++)
            {
                a[i] = int.Parse(Console.ReadLine());
                sum += a[i];
            }

            Console.WriteLine($"Addition of Array Elements: {sum}");
        }
    }
}
