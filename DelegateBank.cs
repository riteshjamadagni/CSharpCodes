using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class DelegateBank
    {
        delegate void BankOperation(double amount);

        static void Deposit(double amount)
        {
            Console.WriteLine("Deposited: " + amount);
        }

        static void Withdraw(double amount)
        {
            Console.WriteLine("Withdrawl: " + amount);
        }

        static void CheckBalance(double amount)
        {
            Console.WriteLine("Current Balance: " + amount);
        }

        static void Main(string[] args)
        {
            double total = 0;
            BankOperation d = Deposit;
            BankOperation w = Withdraw;
            BankOperation c = CheckBalance;



            
            int flag = 0;

            do
            {
                Console.WriteLine("Choose Option \n1. Deposit \n2.Withdraw \n3.Check Balance");
                int n = int.Parse(Console.ReadLine());
                switch (n)
                {
                    case 1:
                        Console.WriteLine("Enter amount to deposit:");
                        double depAmount = double.Parse(Console.ReadLine());
                        total += depAmount;
                        d(depAmount);
                        break;
                    case 2:
                        Console.WriteLine("Enter amount to withdraw:");
                        double withAmount = double.Parse(Console.ReadLine());
                        total -= withAmount;
                        w(withAmount);
                        break;
                    case 3:
                        c(total);
                        break;
                    default:
                        Console.WriteLine("Invalid option");
                        break;
                }

                Console.WriteLine("Enter 1 if you want to repeat");
                flag = int.Parse(Console.ReadLine());

            } while(flag == 1);
            

        }
    }
}
