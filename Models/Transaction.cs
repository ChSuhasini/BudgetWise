class Transaction
{
    public int Id { get; set; }
    public string Description { get; set; }
    public decimal Amount { get; set; }
    public string Category { get; set; }
    public string PaymentMethod { get; set; }
    public string TransactionType { get; set; }
    public string Merchant { get; set; }

    public DateTime Date { get; set; }
}