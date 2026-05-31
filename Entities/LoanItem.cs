namespace Library.Entities;

public sealed class LoanItem
{
    public int Id { get; set; }
    public int LoanId { get; set; }
    public int BookId { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime? ReturnedAt { get; set; }
    public Book? Book { get; set; }
    public Loan? Loan { get; set; }

    public LoanItem()
    {
    }

    public LoanItem(int bookId, DateTime dueDate)
    {
        BookId = bookId;
        DueDate = dueDate;
    }

    public void MarkReturned(DateTime returnedAt)
    {
        if (ReturnedAt.HasValue)
        {
            throw new InvalidOperationException("Эта книга уже возвращена");
        }

        ReturnedAt = returnedAt;
    }
}
