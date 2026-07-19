using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class LoginValidation
    {
        static void Main(string[] args)
        {
            string userName;
            double  passWord;
            Console.WriteLine("Enter the Username:");
            userName = Console.ReadLine();
            Console.WriteLine("Enter the Password:");
            passWord = double.Parse(Console.ReadLine());

            if (userName == "admin" && passWord == 12345)
                Console.WriteLine("Login Successful");
            else
                if(userName!= "admin" && passWord == 12345)
                    Console.WriteLine("Invalid Username");
                else
                    if (userName == "admin" && passWord != 12345)
                         Console.WriteLine("Invalid Password");
                    else
                        if (userName != "admin" && passWord != 12345)
                             Console.WriteLine("Invalid Username & Password");

        }
    }
}
