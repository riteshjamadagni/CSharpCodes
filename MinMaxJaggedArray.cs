using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class MinMaxJaggedArray
    {
        static void Main(string[] args)
        {
            int[][] a = new int[3][];
            a[0] = new int[2];
            a[1] = new int[3];
            a[2] = new int[4];

            
            Console.WriteLine("Enter 2 numbers:");
            for (int i = 0; i < 2; i++)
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
                Console.Write(a[0][i] + " ");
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

            int max = a[0][0], min = a[0][0], sum = 0;

            for (int i = 0; i < 2; i++)
            {
               
                if (max < a[0][i])
                        max = a[0][i];

                if (min > a[0][i])
                    min = a[0][i];

                sum += a[0][i];

            }

            for (int i = 0; i < 3; i++)
            {

                if (max < a[1][i])
                    max = a[1][i];

                if (min > a[1][i])
                    min = a[1][i];

                sum += a[1][i];
            }

            for (int i = 0; i < 4; i++)
            {

                if (max < a[2][i])
                    max = a[2][i];

                if (min > a[2][i])
                    min = a[2][i];

                sum += a[2][i];

            }



            Console.WriteLine($"\n\nMax:{max} Min:{min} Sum:{sum}");
        }
    }
}
