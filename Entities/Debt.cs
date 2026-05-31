namespace Library.Entities;

public sealed class Debt
{
    public int Id { get; set; }
    public int ReaderId { get; set; }
    public int? LoanId { get; set; }
    public decimal Amount { get; set; }
    public string Reason { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public bool Paid { get; private set; }
    public DateTime? PaidAt { get; private set; }

    public Debt() { }

    public Debt(int readerId, decimal amount, string reason, DateTime createdAt, int? loanId = null)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Сумма задолженности должна быть больше нуля", nameof(amount));
        }

        ReaderId = readerId;
        LoanId = loanId;
        Amount = amount;
        Reason = reason ?? string.Empty;
        CreatedAt = createdAt;
        Paid = false;
    }

    public void MarkPaid(DateTime paidAt)
    {
        if (Paid)
        {
            throw new InvalidOperationException("Задолжность уже оплачена");
        }

        Paid = true;
        PaidAt = paidAt;
    }
}
