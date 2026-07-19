using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class FindMissingNum
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter size of an array:");
            int n = int.Parse(Console.ReadLine());
            int[] a = new int[n];

            Console.WriteLine("Enter Numbers of an Array:");
            for (int i = 0; i < n; i++)
            {
                a[i] = int.Parse(Console.ReadLine());
            }

            int m=a[0];

            for (int i = 0; i < n - 1; i++)
            {
               
                for (int j = i+1; j < n; j++)
                {
                    if (a[j] - a[i]!=1)
                    {
                        m = a[j] - 1;
                        break;
                    }
                }
            }

            Console.WriteLine("Missing Number:"+m);

        }
    }
}
