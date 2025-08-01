using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab.Act._21
{
    internal class Program
    {
        static void Main(string[] args)
        {
           Console.WriteLine("Menu:");
                Console.WriteLine("[1] Greet");
                Console.WriteLine("[2] Show Date");
                Console.WriteLine("[3] Exit");
                Console.Write("Enter your choice: ");

                if (int.TryParse(Console.ReadLine(), out int choice))
                {
                    switch (choice)
                    {
                        case 1:
                            Console.WriteLine("Hello, User!");
                            break;
                        case 2:
                            Console.WriteLine("Current Date: " + DateTime.Now.ToShortDateString());
                            break;
                        case 3:
                            Console.WriteLine("Exiting...");
                            break;
                        default:
                            Console.WriteLine("Invalid choice.");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Invalid input.");
                }
            
        }
    }

}
