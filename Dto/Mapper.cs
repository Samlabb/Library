using System;
using System.Linq;
using Library.Dto.response;
using Library.Entities;

namespace Library.Dto;

public sealed class Mapper : IMapper
{
    public BookResponse Map(Book book)
    {
        return new BookResponse(book.Id, book.GenreId, book.Title, book.Author, book.Price, book.TotalCopies, book.AvailableCopies);
    }

    public ReaderResponse Map(Reader reader)
    {
        return new ReaderResponse(reader.Id, reader.FullName, reader.Email, reader.RegisteredAt)
        {
            BorrowedBooks = Enumerable.Empty<BorrowedBookResponse>()
        };
    }

    public LibrarianResponse Map(Librarian librarian)
    {
        return new LibrarianResponse(librarian.Id, librarian.FullName, librarian.Email, librarian.EmployedAt);
    }

    public LoanResponse Map(Loan loan)
    {
        var items = loan.Items.Select(i => new LoanItemResponse(i.BookId, i.DueDate, i.ReturnedAt)).ToArray();
        DateTime dueAt = items.Length == 0 ? loan.CreatedAt : items.Max(i => i.DueDate);
        return new LoanResponse
        {
            Id = loan.Id,
            ReaderId = loan.ReaderId,
            ReaderName = loan.Reader?.FullName ?? string.Empty,
            LibrarianId = loan.LibrarianId,
            LibrarianName = loan.Librarian?.FullName ?? string.Empty,
            IssuedAt = loan.CreatedAt,
            DueAt = dueAt,
            Status = loan.Status.ToString(),
            IsReturned = loan.Status == LoanStatus.Returned,
            Items = items
        };
    }

    public DebtResponse Map(Debt debt)
    {
        return new DebtResponse(debt.Id, debt.ReaderId, debt.LoanId, debt.Amount, debt.Reason, debt.CreatedAt, debt.Paid, debt.PaidAt);
    }

    public GenreResponse Map(Genre genre)
    {
        return new GenreResponse(genre.Id, genre.Name);
    }

    public ExpenseResponse Map(ExpenseTransaction transaction)
    {
        return new ExpenseResponse(transaction.Id, transaction.Description, transaction.Amount, transaction.OccurredOn);
    }
}