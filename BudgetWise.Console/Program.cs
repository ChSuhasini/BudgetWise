bool isRunning = true;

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
            break;
        case "3":
            Console.WriteLine("View Transactions.");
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