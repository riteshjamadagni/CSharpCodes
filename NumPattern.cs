using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class NumPattern
    {
        static void Main(string[] args)
        {
            //for(int i=1;i<=5;i++)
            //{
            //    for (int j = 1; j <= i; j++)
            //    {
            //        Console.Write(i);
            //    }
            //    Console.WriteLine();
            //}

            //-------------------------------------------------

            //for (int i = 1; i <= 5; i++)
            //{
            //    for (int j = 1; j <= i; j++)
            //    {
            //        Console.Write(j);
            //    }
            //    Console.WriteLine();
            //}

            //--------------------------------------------

            int a = 1;
            for (int i = 1; i <= 5; i++)
            {


                for (int j = 1; j <= i; j++)
                {
                    Console.Write(a);
                    a++;
                }
                Console.WriteLine();
            }
        }
    }
}
