using System;

namespace accountmanage
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("ACCOUNT MANAGING");

            string user = "burgeruiwowo1092034";
            string pass = "burger0912";

            Console.WriteLine("Enter Username: ");
            string userInput = Console.ReadLine();
            Console.WriteLine("Enter Password: ");
            string passInput = Console.ReadLine();

            if (userInput == user && passInput == pass)
            {
                Console.WriteLine("Login Succesful Congrats!");
            }
            else
            { 
                Console.WriteLine("Mali ka boi");
            }
        }
    }
}
