using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RevisedCSharpCode
{
    internal class PrimeFindByPosition
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter Position of Prime Number:");
            int pos = int.Parse(Console.ReadLine());

            int i = 2;
            int Num = 0;
            int count = 0;

            while (count < pos)
            {
                bool isPrime = true;

                for (int j = 2; j <= i/2; j++)
                {
                    if (i % j == 0)
                    {
                        isPrime = false;
                        break;
                    }
                }

                if (isPrime)
                {
                    count++;

                    if (count == pos)
                        Num = i;
                }

                i++;
            }

            Console.WriteLine("Prime Number at Position " + pos + " is: " + Num);
        }
    }
}
