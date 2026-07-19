using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class SearchNumArray
    {
        static void Main(string[] args)
        {
            int[] a = new int[5];
            bool flag = true;
            int n;
            Console.WriteLine("Enter 5 numbers of array:");
            for (int i = 0; i < 5; i++)
            {
                a[i] = int.Parse(Console.ReadLine());

            }

            Console.WriteLine("Enter Number for search:");
            n = int.Parse(Console.ReadLine());

            for (int i = 0; i < 5; i++)
            {
                if (n == a[i])
                    flag = true;
                else
                    flag = false;
            }

            if (flag)
                Console.WriteLine("Number is found");
            else
                Console.WriteLine("Number is not found");

        }
    }
}

