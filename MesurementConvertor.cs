using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class MesurementConvertor
    {
        static void Main(string[] args)
        {
            float feet, inch, cm, mtr;
            int n, i = 0;

            do
            {
                Console.WriteLine("Enter feet:");
                feet = int.Parse(Console.ReadLine());
                Console.WriteLine("");
                inch = feet * 12;
                cm = feet * 30;
                mtr = feet / 2.8F;
                Console.WriteLine("Converts: \n1.Feet into Inch. \n2.Feet into cm.\n3.Feet into meter.");
                n = int.Parse(Console.ReadLine());
                Console.WriteLine("");


                switch (n)
                {
                    case 1:
                        Console.WriteLine($"{feet} Feet: {inch} inches.");
                        break;

                    case 2:
                        Console.WriteLine($"{feet} Feet: {cm} cms.");
                        break;

                    case 3:
                        Console.WriteLine($"{feet} Feet: {mtr} meters.");
                        break;

                    default:
                        Console.WriteLine("Invalid Choosen Option.");
                        break;
                }
                Console.WriteLine("");
                Console.WriteLine("if you want to Repeat then press 1");
                i = int.Parse(Console.ReadLine());
                Console.WriteLine("--------------------------------------------------------");

            } while (i == 1);

        }
    }
}
