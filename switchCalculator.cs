using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class switchCalculator
    {
        static void Main(string[] args)
        {
            int a, b, n;
           

            int i=0;
            do
            {
                Console.WriteLine("Enter two numbers:");
                a = int.Parse(Console.ReadLine());
                b = int.Parse(Console.ReadLine());
                Console.WriteLine("Choose Option: \n1.Addition \n2.Substraction \n3.Multiplication \n4.Division");
                n = int.Parse(Console.ReadLine());

                switch (n)
                {
                    case 1:
                        Console.WriteLine($"Addition Of {a} and {b}:{a + b}");
                        break;

                    case 2:
                        Console.WriteLine($"Substraction Of {a} and {b}:{a - b}");
                        break;

                    case 3:
                        Console.WriteLine($"Multiplication Of {a} and {b}:{a * b}");
                        break;

                    case 4:
                        if (b > 0)
                            Console.WriteLine($"Division Of {a} and {b}:{a / b}");
                        break;
                    default:
                        Console.WriteLine("Invalid Choosen Option.");
                        break;
                }
                Console.WriteLine("if you want to Repeat then press 1");
                i = int.Parse(Console.ReadLine());
            } while (i == 1);
            


        }
    }
}
