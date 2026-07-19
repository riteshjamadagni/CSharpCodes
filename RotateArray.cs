using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class RotateArray
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter Size Of an Array:");
            int n = int.Parse(Console.ReadLine());

            int[] a = new int[n];

            Console.WriteLine("Enter Numbers in Array:");
            for (int i = 0; i < n; i++)
            {
                a[i] = int.Parse(Console.ReadLine());
            }

            Console.WriteLine("Enter k:");
            int k = int.Parse(Console.ReadLine());
            Console.WriteLine("New Array:");
            for(int i=k+1;i<n;i++)
            {
                Console.Write(a[i]+" ");
            }

            for (int i = 0; i <=k; i++)
            {
                Console.Write(a[i] + " ");
            }

        }
    }
}
