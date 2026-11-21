using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftTechPractice
{
    class FindArrayLeaders
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter Size of an Array:");
            int size = int.Parse(Console.ReadLine());
            int[] arr = new int[size];

            Console.WriteLine("Enter Numbers in an Array:");
            for (int i = 0; i < size; i++)
            {
                arr[i] = int.Parse(Console.ReadLine());
            }

            Console.WriteLine("Array:");
            for (int i = 0; i < size; i++)
            {
                Console.Write(arr[i] + " ");
            }

            Console.WriteLine("\nArray Leaders:");
            for (int i = 0; i < size; i++)
            {
                bool isLeader = true;
                for (int j = i + 1; j < size; j++)
                {
                    if (arr[i] < arr[j])
                    {
                        isLeader = false;
                        break;
                    }
                }
                if (isLeader)
                    Console.Write(arr[i] + " ");
            }


        }
    }
}
