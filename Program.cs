using System;
using System.Security.Cryptography.X509Certificates;

namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Title = "Banking Simulator";
            while (true)
            {
                Console.WriteLine("\ta - 'Deposit Money'");
                Console.WriteLine("\tb - 'Withdrawal Money'");
                Console.WriteLine("\tx - 'Exit ATM'");
                Console.Write("Choose an option from the list: ");
                string? input = Console.ReadLine();
                if (input == null)
                {
                    continue;
                }
                input = input.ToLower();
                switch (input)
                {
                    case "a":
                        Deposit.depositMoney();
                        break;
                    case "b":
                        Withdrawal.withdrawalMoney();
                        break;
                    case "x":
                        Console.WriteLine("Goodbye!");
                        break;
                    default:
                        break;
                }  
            }
        }
    }
    internal class Account
    {
        public static int? myBalance = 0;
    }
    internal class Deposit
    {
        static public void depositMoney()
        {
            while (true)
            {
            Console.Write("How much would you like to deposit: ");
            if (!int.TryParse(Console.ReadLine(), out int amount) || amount <= 0)
                {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\tError Occured: Check Input");
                Console.ForegroundColor = ConsoleColor.Green;
                continue;   
                }
            Account.myBalance += amount;
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\tYour new balance is: " + Account.myBalance);
            Console.ForegroundColor = ConsoleColor.Green;
            break;
            }
        }
    }
    internal class Withdrawal
    {
        static public void withdrawalMoney()
        {
            while (true)
            {
            Console.Write("How much would you like to withdrawal: ");
            string? input = Console.ReadLine();
            int numConvert = Convert.ToInt32(input);
            if (numConvert > Account.myBalance)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Insufficient funds. Withdrawal denied. Please try again.");
                Console.ForegroundColor = ConsoleColor.Green;
                return;
            }
            Account.myBalance -= numConvert;
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\tYour remaining balance is: " + Account.myBalance);
            Console.ForegroundColor = ConsoleColor.Green;
            break;
            }

        }
    }
}