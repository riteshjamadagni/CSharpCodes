using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class VowelsConsonent
    {
        static void Main(string[] args)
        {
            char a;
            Console.WriteLine("Enter a character:");
            a = char.Parse(Console.ReadLine());

            switch (a)
            {
                case 'a':
                  

                case 'e':
                   

                case 'i':
                  

                case 'o':
                   

                case 'u':
                    Console.WriteLine("Vowels");
                    break;

                default:
                    Console.WriteLine("Consonent");
                    break;
            }
        }
    }
}
