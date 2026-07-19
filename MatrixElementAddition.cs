using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class MatrixElementAddition
    {
        static void Main(string[] args)
        {
            int row1=0, row2=0, row3=0, col1=0, col2=0, col3=0, d1=0, d2=0;
            int[,] a = new int[3, 3];
            Console.WriteLine("Enter Values of Matrix:");

            for(int i=0;i<3;i++)
            {
                for(int j=0;j<3;j++)
                {
                    a[i,j] = int.Parse(Console.ReadLine());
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

            for (int i=0;i<3;i++)
            {
                for(int j=0;j<3;j++)
                {
                    if (i == 0)
                        row1 += a[i, j];
                    else
                        if (i == 1)
                            row2 += a[i, j];
                        else
                             if (i == 2)
                                 row3 += a[i, j];


                    if (j == 0)
                        col1 += a[i, j];
                    else
                        if (j == 1)
                            col2 += a[i, j];
                        else
                            if (j == 2)
                                col3 += a[i, j];

                }
            }

            for(int i=0;i<3;i++)
            {
                for(int j=0;j<3;j++)
                {
                    if (i == j)
                        d1 += a[i, j];


                    if (i + j == 2)
                        d2 += a[i, j];
                }
            }

            Console.WriteLine($"Addition of \n1st Row:{row1} \n2nd Row:{row2} \n3rd Row:{row3} \n1st Col:{col1} \n2nd Col:{col2} \n13rd Col:{col3} \n1st Diagonal:{d1} \n2nd Diagonal:{d2}");
        }
    }
}
