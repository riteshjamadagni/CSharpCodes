using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class ElectricityBill
    {
        static void Main(string[] args)
        {
            int unit;
            double bill=0;
            Console.WriteLine("Enter Units:");
            unit = int.Parse(Console.ReadLine());
            if (unit <= 100)
                bill = unit * 5;
            else
                if (unit <= 200)
                    bill = (100 * 5) + ((unit - 100) * 7);
                else
                     if (unit > 200)
                         bill = (100 * 5) + (100 * 7) + ((unit - 200)*10);

            if (bill > 3000)
                bill += bill * 0.05;
                    
                Console.WriteLine("Electricity Bill:" + bill + "Rs.");
           

        }
    }
}
