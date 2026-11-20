using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class StarPattern
    {
        public static void Pattern1(int num)
        {
            //Pattern 1:

            //          *
            //          * *
            //          * * *
            //          * * * *
            //          * * * * *

            Console.WriteLine("Pattern 1:");
            for (int i = 1; i <= num; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();
            }

        }

        public static void Pattern2(int num)
        {
            //Pattern 2:

            //          * * * * *
            //          * * * *
            //          * * *
            //          * *
            //          *

            Console.WriteLine("Pattern 2:");
            for (int i = 5; i >= 1; i--)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();
            }

        }

        public static void Pattern3(int num)
        {
            //Pattern 3:

            //          * * * * *
            //            * * * *
            //              * * *
            //                * *
            //                  *
            Console.WriteLine("Pattern 3:");
            for (int i = 1; i <= num; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();
            }

        }

        public static void Pattern4(int num)
        {
            //Pattern 4:

            //           *****
            //           *   *
            //           *   *
            //           *   *
            //           *****

            Console.WriteLine("Pattern 4:");
            for (int i = 1; i <= num; i++)
            {
                for (int j = 1; j <= num; j++)
                {
                    if (j == 1 || j == num || i == 1 || i == num)
                        Console.Write("*");
                    else
                        Console.Write(" ");
                }
                Console.WriteLine();
            }

        }


        public static void Pattern5(int num)
        {
            //Pattern 5:

            //            *
            //            *
            //          *****
            //            *
            //            *
            if (num % 2 != 0)
            {
                Console.WriteLine("Pattern 5:");
                for (int i = 1; i <= num; i++)
                {
                    for (int j = 1; j <= num; j++)
                    {
                        if (j == (num + 1) / 2 || i == (num + 1) / 2)
                            Console.Write("*");
                        else
                            Console.Write(" ");
                    }
                    Console.WriteLine();
                }
            }
            else
            {
                Console.WriteLine("For 5th Pattern enter odd number as input");
            }


        }
        static void Main(string[] args)
        {
            Console.WriteLine("Enter Number:");
            int num = int.Parse(Console.ReadLine());

            StarPattern.Pattern1(num);
            StarPattern.Pattern2(num);
            StarPattern.Pattern3(num);
            StarPattern.Pattern4(num);
            StarPattern.Pattern5(num);
        }
    }
}
