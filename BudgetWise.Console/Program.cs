using BudgetWise.Models;

List<Transaction> transactions = new();

List<Budget> budgets = new();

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
    Console.WriteLine("7. Create Budget");
    Console.WriteLine("8. Exit");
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
            CreateBudget(budgets);
            break;
        case "8":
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

    Console.WriteLine("Choose Category:");
Console.WriteLine("1. Food");
Console.WriteLine("2. Transport");
Console.WriteLine("3. Rent");
Console.WriteLine("4. Entertainment");
Console.WriteLine("5. Healthcare");
Console.WriteLine("6. Utilities");
Console.WriteLine("7. Education");
Console.WriteLine("8. Shopping");
Console.WriteLine("9. Other");

string? categoryChoice = Console.ReadLine();

Category category;

switch (categoryChoice)
{
    case "1":
        category = Category.Food;
        break;

    case "2":
        category = Category.Transport;
        break;

    case "3":
        category = Category.Rent;
        break;

    case "4":
        category = Category.Entertainment;
        break;

    case "5":
        category = Category.Healthcare;
        break;

    case "6":
        category = Category.Utilities;
        break;

    case "7":
        category = Category.Education;
        break;

    case "8":
        category = Category.Shopping;
        break;

    case "9":
        category = Category.Other;
        break;

    default:
        Console.WriteLine("Invalid category.");
        return;
}
   Console.WriteLine("Choose Payment Method:");
   Console.WriteLine("1. Cash");
    Console.WriteLine("2. Credit Card");
    Console.WriteLine("3. Debit Card");
    Console.WriteLine("4. Bank Transfer");
    Console.WriteLine("5. UPI");
    Console.WriteLine("6. Other");
    string? paymentMethodChoice = Console.ReadLine();

    PaymentMethod paymentMethod;

    switch (paymentMethodChoice)
    {
        case "1":
            paymentMethod = PaymentMethod.Cash;
            break;

        case "2":
            paymentMethod = PaymentMethod.CreditCard;
            break;

        case "3":
            paymentMethod = PaymentMethod.DebitCard;
            break;

        case "4":
            paymentMethod = PaymentMethod.BankTransfer;
            break;

        case "5":
            paymentMethod = PaymentMethod.UPI;
            break;

        case "6":
            paymentMethod = PaymentMethod.Other;
            break;

        default:
            Console.WriteLine("Invalid payment method.");
            return;
    }

    Transaction expenseTransaction = new Transaction(
        description,
        amount,
        category,
        paymentMethod,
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

static void CreateBudget(List<Budget> budgets)
{
    Console.WriteLine("Choose Budget Category:");
    Console.WriteLine("1. Food");
    Console.WriteLine("2. Transport");
    Console.WriteLine("3. Rent");
    Console.WriteLine("4. Entertainment");
    Console.WriteLine("5. Healthcare");
    Console.WriteLine("6. Utilities");
    Console.WriteLine("7. Education");
    Console.WriteLine("8. Shopping");
    Console.WriteLine("9. Other");

    string? categoryChoice = Console.ReadLine();

    Category category;

   switch (categoryChoice)
{
    case "1":
        category = Category.Food;
        break;
    case "2":
        category = Category.Transport;
        break;
    case "3":
        category = Category.Rent;
        break;
    case "4":
        category = Category.Entertainment;
        break;
    case "5":
        category = Category.Healthcare;
        break;
    case "6":
        category = Category.Utilities;
        break;
    case "7":
        category = Category.Education;
        break;
    case "8":
        category = Category.Shopping;
        break;
    case "9":
        category = Category.Other;
        break;
    default:
        Console.WriteLine("Invalid category.");
        return;
}

    Console.Write("Enter Budget Limit: ");
    string? limitInput = Console.ReadLine();

   
    if (!decimal.TryParse(limitInput, out decimal limit))
{
    Console.WriteLine("Invalid budget limit.");
    return;
}

if (limit <= 0)
{
    Console.WriteLine("Budget limit must be greater than 0.");
    return;
}
    Console.Write("Enter Month (1-12): ");
    string? monthInput = Console.ReadLine();
    if (!int.TryParse(monthInput, out int month) || month < 1 || month > 12)
    {
        Console.WriteLine("Invalid month. Please enter a number between 1 and 12.");
        return;
    }
    Console.Write("Enter Year (e.g., 2024): ");
    string? yearInput = Console.ReadLine();
    if (!int.TryParse(yearInput, out int year))
    {
        Console.WriteLine("Invalid year. Please enter a valid year.");
        return;
    }
    Budget budget = new Budget(category, limit, month, year);
    budgets.Add(budget);
    Console.WriteLine("Budget created successfully.");
}