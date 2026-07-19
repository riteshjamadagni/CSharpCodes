using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class RotateMatrix
    {
        static void Main(string[] args)
        {
            int[,] a = new int[3, 3];
            Console.WriteLine("Enter Values of Matrix:");

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    a[i, j] = int.Parse(Console.ReadLine());
                }
            }
            Console.WriteLine("Matrix:");

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    Console.Write(a[i, j] + " ");

                }
                Console.WriteLine();
            }

            Console.WriteLine("After 90 Degree Rotation:");

            for (int j = 0; j < 3; j++)
            {
                for (int i = 2; i >= 0; i--)
                {
                    Console.Write(a[i, j] + " ");

                }
                Console.WriteLine();
            }


        }
    }
}
