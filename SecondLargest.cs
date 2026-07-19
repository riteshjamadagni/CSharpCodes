using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class SecondLargest
    {
        static void Main(string[] args)
        {
            int[] a = new int[5];
            int max,secmax;
            Console.WriteLine("Enter Numbers of Array:");
            for (int i = 0; i < 5; i++)
            {
                a[i] = int.Parse(Console.ReadLine());
            }

            max = a[0];
           
            for (int i = 0; i < 5; i++)
            {
                if (max < a[i])
                    max = a[i];

            }

            secmax = a[0];

            for (int i = 0; i < 5; i++)
            {
                if (secmax < a[i] && (a[i]!=max))
                    secmax = a[i];

            }

            Console.WriteLine("Second Largest:"+secmax);

        }
    }
}
