using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class IdentityMatrix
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

            bool flag = true;

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (i == j && a[i, j] == 1)
                        flag = true;
                    else if (i != j && a[i, j ]== 0)
                        flag = true;
                    else
                        flag = false;
                        break;

                }
               
            }

            if (flag)
                Console.WriteLine("Given Matrix is Identity Matrix");
            else
                Console.WriteLine("Given Matrix is not a Identity Matrix");


        }
    }
}
