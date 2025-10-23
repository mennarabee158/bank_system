using System;
using System.Collections.Generic;
using System.Linq;

namespace bank_system_task
{
    public class Data
    {
        public int Id { get; set; }
        public string First_Name { get; set; }
        public string Last_Name { get; set; }
        public double money { get; set; }
        public int passcode { get; set; }

        public Data(int id, string firstname, string lastname, double money, int passcode)
        {
            this.Id = id;
            this.First_Name = firstname;
            this.Last_Name = lastname;
            this.money = money;
            this.passcode = passcode;
        }
    }

    internal class Program
    {
        static List<Data> data = new List<Data>();

        static void Main(string[] args)
        {
            data.Add(new Data(1, "Menna", "rabee", 5000, 1234));
            data.Add(new Data(2, "abdallrahman", "samy", 8000, 5678));
            data.Add(new Data(3, "Omar", "Hassan", 3000, 2468));


            while (true)
            {
                Console.WriteLine("----------- Welcome -----------");
                Console.WriteLine("1 - New account");
                Console.WriteLine("2 - Log in");
                Console.Write("Choose option: ");
                int choice1 = int.Parse(Console.ReadLine());

                switch (choice1)
                {
                    case 1:
                        Console.Write("Enter your id: ");
                        int id = int.Parse(Console.ReadLine());
                        Console.Write("Enter your first name: ");
                        string firstname = Console.ReadLine();
                        Console.Write("Enter your last name: ");
                        string lastname = Console.ReadLine();
                        Console.Write("How much money you want to deposit?: ");
                        double money = double.Parse(Console.ReadLine());
                        Console.Write("Enter your passcode (4 numbers only): ");
                        int pass = int.Parse(Console.ReadLine());
                        add_account(id, firstname, lastname, money, pass);
                        Console.WriteLine("Account created successfully!");
                        break;

                    case 2:
                        Console.Write("Enter your id: ");
                        int loginId = int.Parse(Console.ReadLine());
                        Console.Write("Enter your passcode: ");
                        int loginPass = int.Parse(Console.ReadLine());

                        var acc = search(loginId, loginPass);

                        if (acc != null)
                        {
                            Console.WriteLine($"Welcome back {acc.First_Name} {acc.Last_Name}!");
                            account_menu(acc);
                        }
                        else
                        {
                            Console.WriteLine("Account not found or wrong passcode!");
                        }
                        break;

                    default:
                        Console.WriteLine("Enter a valid number");
                        break;
                }
            }
        }

        static Data search(int id2, int pass2)
        {
            foreach (var account in data)
            {
                if (account.Id == id2 && account.passcode == pass2)
                {
                    return account;
                }
            }
            return null;
        }

        static void add_account(int id, string firstname, string lastname, double money, int pass)
        {
            Data newacc = new Data(id, firstname, lastname, money, pass);
            data.Add(newacc);
        }

        static void account_menu(Data acc)
        {
            bool isLoggedIn = true;

            while (isLoggedIn)
            {
                Console.WriteLine("\n------ Account Menu ------");
                Console.WriteLine("1 - View Balance");
                Console.WriteLine("2 - Deposit Money");
                Console.WriteLine("3 - Withdraw Money");
                Console.WriteLine("4 - Logout");
                Console.Write("Choose an option: ");

                int option = int.Parse(Console.ReadLine());

                switch (option)
                {
                    case 1:
                        Console.WriteLine($"Your balance: {acc.money}");
                        break;

                    case 2:
                        Console.Write("Enter amount to deposit: ");
                        double deposit = double.Parse(Console.ReadLine());
                        acc.money += deposit;
                        Console.WriteLine("Deposit successful!");
                        break;

                    case 3:
                        Withdraw();
                        void Withdraw()
                        {
                            Console.Write("Enter amount to withdraw: ");
                            double withdraw = double.Parse(Console.ReadLine());
                            if (withdraw <= acc.money)
                            {
                                acc.money -= withdraw;
                                Console.WriteLine("Withdrawal successful!");
                            }
                            else
                            {
                                Console.WriteLine($"Insufficient balance!\n your balance ={acc.money}");
                                Withdraw();
                            }
                        }
                        break;

                    case 4:
                        Console.WriteLine("Logged out successfully!");
                        isLoggedIn = false;
                        break;

                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        break;
                }
            }
        }
    }
}
