using System;
using System.Linq;
using PersonalFinanceManager.Models;
using PersonalFinanceManager.Services;

namespace PersonalFinanceManager
{
    class Program
    {
        static FileService fileService = new FileService();
        static UserService userService;

        static void Main(string[] args)
        {
            var users = fileService.Load();
            userService = new UserService(users);

            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("\n=== Personal Finance Manager ===");
                Console.WriteLine("1. Create User");
                Console.WriteLine("2. Add Transaction");
                Console.WriteLine("3. View Transactions");
                Console.WriteLine("4. View Report");
                Console.WriteLine("5. Save & Exit");
                Console.Write("Choose an option: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        CreateUser();
                        break;
                    case "2":
                        AddTransaction();
                        break;
                    case "3":
                        ViewTransactions();
                        break;
                    case "4":
                        ViewReport();
                        break;
                    case "5":
                        fileService.Save(userService.GetAllUsers());
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Invalid option!");
                        break;
                }
            }
        }

        static void CreateUser()
        {
            Console.Write("Name: ");
            string name = Console.ReadLine();

            Console.Write("Password: ");
            string password = Console.ReadLine();

            var user = userService.CreateUser(name, password);
            Console.WriteLine($"User created with ID {user.Id}");
        }

        static void AddTransaction()
        {
            Console.Write("User ID: ");
            int userId = int.Parse(Console.ReadLine());

            var user = userService.GetUserById(userId);
            if (user == null)
            {
                Console.WriteLine("User not found");
                return;
            }

            Console.Write("Type (Income/Expense): ");
            string type = Console.ReadLine();

            Console.Write("Category: ");
            string category = Console.ReadLine();

            Console.Write("Amount: ");
            double amount = double.Parse(Console.ReadLine());

            user.Transactions.Add(new Transaction
            {
                Id = user.Transactions.Count + 1,
                Type = type,
                Category = category,
                Amount = amount
            });

            Console.WriteLine("Transaction added");
        }

        static void ViewTransactions()
{
    Console.Write("User ID: ");
    int userId = int.Parse(Console.ReadLine());

    var user = userService.GetUserById(userId);
    if (user == null)
    {
        Console.WriteLine("User not found");
        return;
    }

    if (user.Transactions.Count == 0)
    {
        Console.WriteLine("No transactions found for this user.");
        return;
    }

    foreach (var t in user.Transactions)
    {
        Console.WriteLine($"{t.Type} | {t.Category} | ${t.Amount} | {t.Date}");
    }
}


        static void ViewReport()
        {
            Console.Write("User ID: ");
            int userId = int.Parse(Console.ReadLine());

            var user = userService.GetUserById(userId);
            if (user == null)
            {
                Console.WriteLine("User not found");
                return;
            }

            var income = user.Transactions
                .Where(t => t.Type.Equals("Income", StringComparison.OrdinalIgnoreCase))
                .Sum(t => t.Amount);

            var expense = user.Transactions
                .Where(t => t.Type.Equals("Expense", StringComparison.OrdinalIgnoreCase))
                .Sum(t => t.Amount);

            Console.WriteLine($"\nTotal Income: ${income}");
            Console.WriteLine($"Total Expense: ${expense}");

            Console.WriteLine("\nExpenses by Category:");
            var categoryTotals = user.Transactions
                .Where(t => t.Type.Equals("Expense", StringComparison.OrdinalIgnoreCase))
                .GroupBy(t => t.Category)
                .Select(g => new { Category = g.Key, Total = g.Sum(t => t.Amount) });

            foreach (var c in categoryTotals)
            {
                Console.WriteLine($"{c.Category}: ${c.Total}");
            }
        }
    }
}
