using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class NumPattern
    {
        public static void Pattern1(int num)
        {
            //Pattern 1:
            //          1
            //          2 2
            //          3 3 3
            //          4 4 4 4
            //          5 5 5 5 5

            Console.WriteLine("Pattern 1:");
            for (int i = 1; i <= num; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write(i + " ");
                }
                Console.WriteLine();
            }
        }

        public static void Pattern2(int num)
        {
            //Pattern 2:
            //          1
            //          1 2
            //          1 2 3
            //          1 2 3 4
            //          1 2 3 4 5

            Console.WriteLine("Pattern 2:");
            for (int i = 1; i <= 5; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write(j + " ");
                }
                Console.WriteLine();
            }
        }

        public static void Pattern3(int num)
        {
            //Pattern 3:
            //         1
            //         2  3
            //         4  5  6
            //         7  8  9  10
            //         11 12 13 14 15

            Console.WriteLine("Pattern 3:");
            int a = 1;
            for (int i = 1; i <= num; i++)
            {


                for (int j = 1; j <= i; j++)
                {
                    Console.Write(a + " ");
                    a++;
                }
                Console.WriteLine();
            }
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Enter Number:");
            int num = int.Parse(Console.ReadLine());

            NumPattern.Pattern1(num);
            NumPattern.Pattern2(num);
            NumPattern.Pattern3(num);
        }
    }
}
