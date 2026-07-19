using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class EmpBonus
    {
        static void Main(string[] args)
        {
            double sal,bonus=0;
            int y;
          

            Console.WriteLine("Enter years of experience:");
            y = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter Salary:");
            sal = double.Parse(Console.ReadLine());

            if (y < 2)
                 bonus = 0;
            else
                if (y >= 2 && y <= 5)
                     bonus = sal * 0.10;
                else
                    if(y>5 && y<=10)
                        bonus = sal*0.20;
                    else
                        if(y>10)
                            bonus = sal*0.30;

            Console.WriteLine("Bonus of Employee:" + bonus);




        }
    }
}
