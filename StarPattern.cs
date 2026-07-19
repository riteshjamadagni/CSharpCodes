using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class StarPattern
    {
        static void Main(string[] args)
        {

            //for (int i = 1; i <= 5; i++)
            //{
            //    for (int j = 1; j <= i; j++)
            //    {
            //        Console.Write("*");
            //    }
            //    Console.WriteLine();
            //}

            //Console.WriteLine();

            ////---------------------------------------------------

            //for (int i = 5; i >= 1; i--)
            //{
            //    for (int j = 1; j <= i; j++)
            //    {
            //        Console.Write("*");
            //    }
            //    Console.WriteLine();
            //}

            //Console.WriteLine();

            ////-----------------------------------------------------

            //for (int i = 4; i>=0; i--)
            //{
            //    for (int j = 0; j < 5; j++)
            //    {
            //        if(j<i)
            //            Console.Write(" ");
            //        else
            //            Console.Write("*");
            //    }

            //    Console.WriteLine();


            //}
            //Console.WriteLine();
            //--------------------------------------------------

            //for (int i = 0; i<5; i++)
            //{
            //    for (int j = 0; j < 5; j++)
            //    {
            //        if (j <i)
            //            Console.Write(" ");
            //        else
            //            Console.Write("*");
            //    }

            //    Console.WriteLine();


            //}
            //-----------------------------------------

            //for(int i=1;i<=5;i++)
            //{
            //    for(int j=1;j<=5;j++)
            //    {
            //        if (j < i)
            //            Console.Write(" ");
            //        else
            //            Console.Write("*");
            //    }
            //    Console.WriteLine();
            //}

            //------------------------------------------

           //for(int i=1;i<=5;i++)
           // {
           //     for(int j=1;j<=5;j++)
           //     {
           //         if (j == 1 || j == 5 || i == 1 || i == 5)
           //             Console.Write("*");
           //         else
           //             Console.Write(" ");
           //     }
           //     Console.WriteLine();
           // }

            //------------------------------------------------

            for (int i = 1; i <= 5; i++)
            {
                for (int j = 1; j <= 5; j++)
                {
                    if (j == 3 || i == 3)
                        Console.Write("*");
                    else
                        Console.Write(" ");
                }
                Console.WriteLine();
            }
        }
    }
}
