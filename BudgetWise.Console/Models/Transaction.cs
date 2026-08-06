

namespace BudgetWise.Models;

public class Transaction
{
    public int Id { get; set; }

    public string Description { get; set; }

    public decimal Amount { get; set; }

    public Category Category { get; set; }

    public PaymentMethod PaymentMethod { get; set; }

    public TransactionType TransactionType { get; set; }

    public string? Merchant { get; set; }

    public DateTime Date { get; set; }

    public Transaction(
        string description,
        decimal amount,
        Category category,
        PaymentMethod paymentMethod,
        TransactionType transactionType,
        DateTime date)
    {
        Description = description;
        Amount = amount;
        Category = category;
        PaymentMethod = paymentMethod;
        TransactionType = transactionType;
        Date = date;
    }
}