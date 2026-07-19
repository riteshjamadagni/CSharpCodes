using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class JaggedArray
    {
        static void Main(string[] args)
        {
            int[][] a = new int[3][];
            a[0] = new int[2];
            a[1] = new int[3];
            a[2] = new int[4];

            Console.WriteLine("Enter 2 numbers:");
            for(int i=0;i<2;i++)
            {
                a[0][i] = int.Parse(Console.ReadLine());
            }

            Console.WriteLine("Enter 3 numbers:");
            for (int i = 0; i < 3; i++)
            {
                a[1][i] = int.Parse(Console.ReadLine());
            }

            Console.WriteLine("Enter 4 numbers:");
            for (int i = 0; i < 4; i++)
            {
                a[2][i] = int.Parse(Console.ReadLine());
            }

            Console.WriteLine("Array Values:");

            for (int i = 0; i < 2; i++)
            {
                Console.Write(a[0][i]+" ");
            }
            Console.WriteLine();
            for (int i = 0; i < 3; i++)
            {
                Console.Write(a[1][i] + " ");
            }
            Console.WriteLine();
            for (int i = 0; i < 4; i++)
            {
                Console.Write(a[2][i] + " ");
            }
        }
    }
}
