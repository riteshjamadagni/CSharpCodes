using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class FindArrayLeaders
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter Size Of an Array:");
            int n = int.Parse(Console.ReadLine());

            int[] a = new int[n];

            Console.WriteLine("Enter Numbers in Array:");
            for(int i=0;i<n;i++)
            {
                a[i] = int.Parse(Console.ReadLine());
            }
            Console.WriteLine("Leaders:");
            for (int i = 0; i < n-1; i++)
            {
                for (int j = i+1; j < n; j++)
                {
                    if (a[i] < a[j] || j==(n-1))
                        Console.Write($"{a[j]} ");
                        break;
                }
            }

        }
    }
}
