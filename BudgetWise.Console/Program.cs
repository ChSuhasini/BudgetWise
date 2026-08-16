using BudgetWise.Models;

List<Transaction> transactions = new();

bool isRunning = true;

while (isRunning)
{
    Console.WriteLine("Please choose from Menu Card:");
    Console.WriteLine("1. Add Income");
    Console.WriteLine("2. Add Expenses");
    Console.WriteLine("3. View Transactions");
    Console.WriteLine("4. Calculate Balance");
    Console.WriteLine("5. Show Largest Expense");
    Console.WriteLine("6. Show Spending by Category");
    Console.WriteLine("7. Exit");
    Console.Write("Choose an option: ");

    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            AddIncome(transactions);
            break;

        case "2":
            AddExpense(transactions);
            break;

        case "3":
            ViewTransactions(transactions);
            break;

        case "4":
            CalculateBalance(transactions);
            break;
        case "5":
            ShowLargestExpense(transactions);
            break;
        case "6":
            ShowSpendingByCategory(transactions);
            break;
        case "7":
            isRunning = false;
            Console.WriteLine("Exiting the application. Goodbye!");
            break;

        default:
            Console.WriteLine("Invalid choice.");
            break;
    }
}

static void AddExpense(List<Transaction> transactions)
{
    Console.Write("Enter Description: ");
    string? description = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(description))
    {
        Console.WriteLine("Invalid description. Please enter a valid description.");
        return;
    }

    Console.Write("Enter Amount: ");
    string? amountInput = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(amountInput))
    {
        Console.WriteLine("Invalid amount. Please enter a valid  number.");
        return;
    }

    if (!decimal.TryParse(amountInput, out decimal amount))
    {
        Console.WriteLine("Invalid amount. Please enter a valid  number.");
        return;
    }

    if (amount <= 0)
    {
        Console.WriteLine("Invalid amount. Please enter a valid  number.");
        return;
    }

    Transaction expenseTransaction = new Transaction(
        description,
        amount,
        Category.Food,
        PaymentMethod.Cash,
        TransactionType.Expense,
        DateTime.Now);

    transactions.Add(expenseTransaction);

    Console.WriteLine("Expense added successfully.");
    Console.WriteLine($"Total transactions: {transactions.Count}");
    Console.WriteLine();
}


static void ViewTransactions(List<Transaction> transactions)
{
    if (transactions.Count == 0)
    {
        Console.WriteLine("No transactions to display.");
        return;
    }

    foreach (Transaction item in transactions)
    {
        Console.WriteLine($"Description: {item.Description}");
        Console.WriteLine($"Amount: ${item.Amount}");
        Console.WriteLine($"Category: {item.Category}");
        Console.WriteLine($"Payment Method: {item.PaymentMethod}");
        Console.WriteLine($"Transaction Type: {item.TransactionType}");
        Console.WriteLine($"Date: {item.Date:dd/MM/yyyy}");
        Console.WriteLine();
    }
}

static void CalculateBalance(List<Transaction> transactions)
{
    decimal totalIncome = transactions
        .Where(t => t.TransactionType == TransactionType.Income)
        .Sum(t => t.Amount);

    decimal totalExpenses = transactions
        .Where(t => t.TransactionType == TransactionType.Expense)
        .Sum(t => t.Amount);

    decimal balance = totalIncome - totalExpenses;

    Console.WriteLine($"Total Income: ${totalIncome}");
    Console.WriteLine($"Total Expenses: ${totalExpenses}");
    Console.WriteLine($"Balance: ${balance}");
    Console.WriteLine();
}

 
static void AddIncome(List<Transaction> transactions)
{
    Console.Write("Enter Description: ");
    string? description = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(description))
    {
        Console.WriteLine("Invalid description. Please enter a valid description.");
        return;
    }

    Console.Write("Enter Amount: ");
    string? amountInput = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(amountInput))
    {
        Console.WriteLine("Invalid amount. Please enter a valid  number.");
        return;
    }

    if (!decimal.TryParse(amountInput, out decimal amount))
    {
        Console.WriteLine("Invalid amount. Please enter a valid decimal number.");
        return;
    }

    if (amount <= 0)
    {
        Console.WriteLine("Invalid amount. Please enter a valid decimal number.");
        return;
    }

    Transaction incomeTransaction = new Transaction(
        description,
        amount,
        Category.Income,
        PaymentMethod.Cash,
        TransactionType.Income,
        DateTime.Now);

    transactions.Add(incomeTransaction);

    Console.WriteLine("Income added successfully.");
    Console.WriteLine($"Total transactions: {transactions.Count}");
    Console.WriteLine();
}

static void ShowLargestExpense(List<Transaction> transactions)
{
    Transaction? largestExpense = transactions
        .Where(t => t.TransactionType == TransactionType.Expense)
        .OrderByDescending(t => t.Amount)
        .FirstOrDefault();

    if (largestExpense != null)
    {
        Console.WriteLine(
            $"Largest Expense: {largestExpense.Description} - ${largestExpense.Amount}");
    }
    else
    {
        Console.WriteLine("No expenses found.");
    }

    Console.WriteLine();
}

static void ShowSpendingByCategory(List<Transaction> transactions)
{
    var groups = transactions
        .Where(t => t.TransactionType == TransactionType.Expense)
        .GroupBy(t => t.Category);

    foreach (var group in groups)
    {
        decimal total = group.Sum(g => g.Amount);

        Console.WriteLine($"{group.Key}: ${total}");
    }

    Console.WriteLine();
}