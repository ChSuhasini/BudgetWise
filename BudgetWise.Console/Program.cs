
using BudgetWise.Models;
bool isRunning = true;
List<Transaction> transactions = new();
while (isRunning)
{
    
    Console.WriteLine("Please choose from Menu Card:");
    Console.WriteLine("1. Add Income");
    Console.WriteLine("2.Add  Expenses");
    Console.WriteLine("3. View Transactions");
    Console.WriteLine("4. Calculate Balance");
    Console.WriteLine("5. Exit");
    Console.Write("Choose an option: ");
    string? choice = Console.ReadLine();
    switch(choice)
    {
        case "1":
            Console.WriteLine("Income PlaceHolder.");
            break;
        case "2":
            Console.WriteLine("Expenses PlaceHolder.");
            Console.Write("Enter Description: ");
            string? description = Console.ReadLine();

            Console.Write("Enter Amount: ");
            string? amountInput = Console.ReadLine();

            if (!decimal.TryParse(amountInput, out decimal amount))
            {
                Console.WriteLine("Invalid amount. Please enter a valid decimal number.");
                break;
            }

            Transaction  transaction = new Transaction(
                description, 
                amount,
                Category.Food,
                PaymentMethod.Cash,
                TransactionType.Expense,
                DateTime.Now);
            transactions.Add(transaction);
            Console.WriteLine("Expense added successfully.");
            Console.WriteLine($"Total transactions: {transactions.Count}");
            Console.WriteLine();
            break;
        case "3":
            foreach (Transaction item in transactions)
            {
                Console.WriteLine($"{item.Description} - ${item.Amount}");
            }
            break;
 
        case "4":
            Console.WriteLine("Calculate Balance.");
            break;
        case "5":
            isRunning = false;
            Console.WriteLine("Exiting the application. Goodbye!");
            break;
        default:
            Console.WriteLine("Invalid choice. Please choose between 1 and 5.");
            break;
    }
}