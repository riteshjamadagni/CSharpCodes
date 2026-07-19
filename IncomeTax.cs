using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class IncomeTax
    {
        static void Main(string[] args)
        {
            double sal, tax=0, cess=0;
            Console.WriteLine("Enter Salary:");
            sal = double.Parse(Console.ReadLine());

            if (sal <= 400000)
                tax = 0;
            else
                if (sal > 400000 && sal <= 800000)
                    tax = sal * 0.10;
                else
                    if(sal>800000 && sal<=1200000)
                        tax = (800000*0.10) + ((sal- 800000) * 0.20);
                    else
                         tax = (800000 * 0.10)+ (1200000 * 0.20)+ ((sal - 1200000) * 0.30);

            cess = (tax * 0.04)+tax;

            Console.WriteLine("Income Tax:" + tax + "\nIncome Tax with 4% Cess:" + cess);

        }
    }
}
