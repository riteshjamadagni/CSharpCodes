using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class CountFreqArray
    {
        static void Main(string[] args)
        {
            int[] a = new int[5];
            Console.WriteLine("Enter Numbers of Array:");
            for (int i = 0; i < 5; i++)
            {
                a[i] = int.Parse(Console.ReadLine());
            }

            for(int i=0;i<5;i++)
            {
                int f = 0;
                for(int j=0;j<5;j++)
                {
                    if (a[i] == a[j])
                        f++;

                   
                    
                }
                Console.WriteLine($"{a[i]}:{f}");
            }

           

        }
    }
}
