using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class TransposeMatrix
    {

        static void Main(string[] args)
        {
            int[,] a = new int[3, 2];
            Console.WriteLine("Enter Values of Matrix:");

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    a[i, j] = int.Parse(Console.ReadLine());
                }
            }
            Console.WriteLine("Matrix:");

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    Console.Write(a[i, j] + " ");

                }
                Console.WriteLine();
            }

            Console.WriteLine("After Transpose Matrix:");


            for (int j = 0; j < 2; j++)
            {
                for (int i = 0; i < 3; i++)
                {
                    Console.Write(a[i, j] + " ");

                }
                Console.WriteLine();
            }

        }


    }
}