namespace Library.Entities;

public sealed class Book
{
    public int Id { get; set; }
    public int GenreId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int TotalCopies { get; set; }
    public int AvailableCopies { get; set; }

    public Genre? Genre { get; set; }
    public List<LoanItem> LoanItems { get; set; } = new List<LoanItem>();

    public Book() { }

    public Book(int genreId, string title, string author, decimal price, int totalCopies)
    {
        GenreId = genreId;
        Title = title;
        Author = author;
        Price = price;
        TotalCopies = totalCopies;
        AvailableCopies = totalCopies;
    }

    public void BorrowCopy()
    {
        if (AvailableCopies <= 0) throw new InvalidOperationException("Нет доступных экземпляров");
        AvailableCopies--;
    }

    public void ReturnCopy()
    {
        if (AvailableCopies < TotalCopies)
        {
            AvailableCopies++;
        }
    }
}
