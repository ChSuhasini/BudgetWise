namespace BudgetWise.Models;

public class Budget
{
    public int Id { get; set; }
    public Category Category { get; set; }
    public decimal Limit { get; set; }
    public int Month { get; set; }
    public int Year { get; set; }

    public Budget(Category category, decimal limit, int month, int year)
    {
        Category = category;
        Limit = limit;
        Month = month;
        Year = year;
    }
}
