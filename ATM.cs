using System;

namespace ATM
{
    internal class Program
    {
        double balance = 1000;
        int password = 12345;
        int choice;

        void ShowMenu()
        {
            Console.WriteLine("\n====== ATM MENU ======");
            Console.WriteLine("1. Check Balance");
            Console.WriteLine("2. Withdraw");
            Console.WriteLine("3. Deposit");
            Console.WriteLine("4. Exit");
            Console.WriteLine("======================");
        }

        void CheckBalance()
        {
            Console.WriteLine("Your Balance is: " + balance);
        }

        void Withdraw()
        {
            Console.Write("Enter amount to withdraw: ");
            if (double.TryParse(Console.ReadLine(), out double amount))
            {
                if (amount > balance)
                {
                    Console.WriteLine(" Not enough balance");
                }
                else if (amount <= 0)
                {
                    Console.WriteLine(" Invalid amount");
                }
                else
                {
                    balance -= amount;
                    Console.WriteLine(" Withdraw successful");
                }
            }
            else
            {
                Console.WriteLine(" Invalid input");
            }
        }

        void Deposit()
        {
            Console.Write("Enter amount to deposit: ");
            if (double.TryParse(Console.ReadLine(), out double amount))
            {
                if (amount <= 0)
                {
                    Console.WriteLine(" Invalid amount");
                }
                else
                {
                    balance += amount;
                    Console.WriteLine(" Deposit successful");
                }
            }
            else
            {
                Console.WriteLine(" Invalid input");
            }
        }

        bool Login()
        {
            int attempts = 3;

            while (attempts > 0)
            {
                Console.Write("Enter Password: ");
                if (int.TryParse(Console.ReadLine(), out int input))
                {
                    if (input == password)
                    {
                        Console.WriteLine(" Login Successful\n");
                        return true;
                    }
                    else
                    {
                        attempts--;
                        Console.WriteLine($" Wrong Password - Attempts left: {attempts}");
                    }
                }
                else
                {
                    Console.WriteLine(" Invalid input");
                }
            }

            Console.WriteLine(" Card Blocked!");
            return false;
        }

        void StartATM()
        {
            if (!Login()) return;

            do
            {
                ShowMenu();
                Console.Write("Choose: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine(" Invalid choice");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        CheckBalance();
                        break;
                    case 2:
                        Withdraw();
                        break;
                    case 3:
                        Deposit();
                        break;
                    case 4:
                        Console.WriteLine(" Thank you for using ATM");
                        break;
                    default:
                        Console.WriteLine(" Wrong option");
                        break;
                }

            } while (choice != 4);
        }

        static void Main(string[] args)
        {
            Program atm = new Program();
            atm.StartATM();
        }
    }
}