using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;

namespace ATM
{
    internal class Program
    {
        static int menuinput;
        static int balance = 1000;
        static string correctpin = "1234";
        static int amountdeposit;
        static int withdraw;
        static string enterpin;
        static string newpin1;
        static string newpin2;
        static bool running = true;
        static void Main()
        {


            accessmethod();


        }
        static void accessmethod()
        {

            Console.WriteLine("enter the pin to accesss menu (you have only 3 attempts)");
            int attempts = 1;
            while(attempts <= 3)
            {
                Console.WriteLine("Enter attempt {0} of 3",attempts);
                enterpin = Console.ReadLine();
                attempts++;
                while (enterpin.Length != 4 || !int.TryParse(enterpin, out _))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("PIN must contain exactly 4 digits.");
                    Console.ResetColor();

                    enterpin = Console.ReadLine();
                }
                if (enterpin == correctpin)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("successully logged in");
                    Console.ResetColor();
                    Console.WriteLine("press any key to access menu method");
                    Console.ReadKey();
                    Console.Clear();
                    while(running)
                    {
                        MainMethod();
                    }

                    return;
                }
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("incorrect password . . .try again\n");
                Console.ResetColor();
            }
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("you used all your attempts ");
            Console.ResetColor();
            Console.WriteLine("press any key to exit the program . . .");
            Console.ReadKey();
            exit();


        }
        static void MainMethod()
        {
            
   
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("=========================\r\n       ATM SYSTEM\r\n=========================");
            Console.WriteLine("1. Check Balance");
            Console.WriteLine("2. Deposit Money");
            Console.WriteLine("3. Withdraw Money");
            Console.WriteLine("4. Change PIN");
            Console.WriteLine("5. Exit");
            Console.WriteLine();
            Console.ResetColor();
            Console.WriteLine("enter menu input");
            while (!int.TryParse(Console.ReadLine(), out menuinput)
             || menuinput < 1 || menuinput > 5)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("invalid input . . . enter  '1' to '5'");
                Console.ResetColor();

            }
            switch(menuinput)
            {
                case 1:
                    Checkbalance();
                    break;
                case 2:
                    Depositmoney();
                    break;
                case 3:
                    withrawmoney();
                    break;
                case 4:
                    changepin();
                    break;
                case 5:
                    exit();
                    break;
            }

        }
        static void Checkbalance()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("Current Balance:R{0}\n", balance);
            Console.ResetColor();
            Console.WriteLine("press any key to return to main menu");
            Console.ReadKey();
            Console.Clear();
           
        }
        static void Depositmoney()
        {
            
            Console.WriteLine();
            Console.Write("Enter amount to deposit: ");
            while (!int.TryParse(Console.ReadLine(), out amountdeposit)
            || amountdeposit < 1 || amountdeposit < 10)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("  enter a value greater than zero less than ten");
                Console.ResetColor();

            }
                balance = balance + amountdeposit;
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Deposit successful!");
                Console.ResetColor();
               
            
            Console.WriteLine("current balance:R{0}",balance);
            Console.WriteLine();
            Console.WriteLine("returning to main menu  . . . press any key");
            Console.ReadKey();
            Console.Clear();
            
        }
        static void withrawmoney()
        {
            Console.WriteLine("Enter amount to withdraw:");
           
            while (!int.TryParse(Console.ReadLine(), out withdraw) || withdraw <= 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Please enter a number greater than zero.");
                Console.ResetColor();
            }

            if (withdraw > balance)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Insufficient funds.");
                Console.ResetColor();
            }
            else
            {
                    balance -= withdraw;
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Withdrawal successful!\n");
                    Console.ResetColor();
                    Console.WriteLine("Remaining balance:R{0}", balance);
                  
            }
            Console.WriteLine("returning to main menu . . .press any key");
            Console.ReadKey();
            Console.Clear();
        }
        static void changepin()
        {
           
            int count = 0;
            while (count < 3)
            {
                count++;
                Console.WriteLine("Enter current pin ");

                enterpin = Console.ReadLine();

                while (enterpin.Length != 4 || !int.TryParse(enterpin, out _))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("PIN must contain exactly 4 digits.");
                    Console.ResetColor();

                    Console.Write("Enter current pin: ");
                    enterpin = Console.ReadLine();
                }

                if (enterpin == correctpin)
                {
                    while (true)
                    {
                        Console.Write("Enter new PIN: ");
                        newpin1 = Console.ReadLine();

                        while (newpin1.Length != 4 || !int.TryParse(newpin1, out _))
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("PIN must contain exactly 4 digits.");
                            Console.ResetColor();

                            Console.Write("Enter new PIN: ");
                            newpin1 = Console.ReadLine();
                        }

                        if (newpin1 == correctpin)
                        {
                            Console.WriteLine("New PIN cannot be the same as the old PIN.");
                            continue;
                        }

                        Console.Write("Confirm new PIN: ");
                        newpin2 = Console.ReadLine();

                        while (newpin2.Length != 4 || !int.TryParse(newpin2, out _))
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("PIN must contain exactly 4 digits.");
                            Console.ResetColor();

                            Console.Write("Confirm new PIN: ");
                            newpin2 = Console.ReadLine();
                        }

                        if (newpin1 == newpin2)
                        {
                            break;
                        }

                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("PINs do not match. Try again.\n");
                        Console.ResetColor();
                    }

                    correctpin = newpin1;

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("PIN successfully created.\n");
                    Console.ResetColor();

                    Console.WriteLine("Press any key to return to the main menu.");
                    Console.ReadKey();
                    Console.Clear();
                    return;
                }

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Incorrect password... try again.\n");
                Console.ResetColor();
                
            }

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Account blocked");
            Console.ResetColor();
            Console.Clear();
            exit();
        }
        static void exit()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("press any key to exit the program . . . ");
            Console.ResetColor();
            Console.ReadKey();
            running = false;
        }
    }
}