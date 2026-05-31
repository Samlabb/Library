using System;
using System.Collections.Generic;
using System.Linq;
using Library.Entities;
using Library.Repositories;

namespace Library.Services;

public sealed class LoanService : ILoanService
{
    private readonly ILoanRepository _loanRepository;
    private readonly IReaderRepository _readerRepository;
    private readonly IBookRepository _bookRepository;
    private readonly ILibrarianRepository _librarianRepository;
    private readonly IDebtService _debtService;

    public LoanService(
        ILoanRepository loanRepository,
        IReaderRepository readerRepository,
        IBookRepository bookRepository,
        ILibrarianRepository librarianRepository,
        IDebtService debtService)
    {
        _loanRepository = loanRepository;
        _readerRepository = readerRepository;
        _bookRepository = bookRepository;
        _librarianRepository = librarianRepository;
        _debtService = debtService;
    }

    public IReadOnlyList<Reader> GetReaders()
    {
        return _readerRepository.GetAll()
            .OrderBy(reader => reader.FullName)
            .ToList();
    }

    public IReadOnlyList<Librarian> GetLibrarians()
    {
        return _librarianRepository.GetAll()
            .OrderBy(librarian => librarian.FullName)
            .ToList();
    }

    public Reader RegisterReader(string fullName, string email, DateTime? registeredAt = null)
    {
        DateTime createdAt = registeredAt.HasValue
            ? ToUtc(registeredAt.Value)
            : ToUtc(DateTime.UtcNow);

        Reader reader = new Reader(fullName, email, createdAt);
        _readerRepository.Add(reader);
        return reader;
    }

    public IReadOnlyList<Loan> GetAllLoans()
    {
        RefreshLoanStatuses(ToUtc(DateTime.UtcNow));
        return _loanRepository.GetAll()
            .OrderByDescending(loan => loan.CreatedAt)
            .ToList();
    }

    public IReadOnlyList<Loan> GetLoansByStatus(LoanStatus status)
    {
        RefreshLoanStatuses(ToUtc(DateTime.UtcNow));
        return _loanRepository.GetAll()
            .Where(loan => loan.Status == status)
            .OrderByDescending(loan => loan.CreatedAt)
            .ToList();
    }

    public IReadOnlyList<Loan> GetLoansByReader(int readerId)
    {
        RefreshLoanStatuses(ToUtc(DateTime.UtcNow));
        return _loanRepository.GetAll()
            .Where(loan => loan.ReaderId == readerId)
            .OrderByDescending(loan => loan.CreatedAt)
            .ToList();
    }

    public Loan CreateLoan(int readerId, int librarianId, IReadOnlyList<int> bookIds, int loanDays, DateTime? borrowedAt = null)
    {
        Reader? reader = _readerRepository.GetById(readerId);
        if (reader is null)
        {
            throw new InvalidOperationException("Читатель не найден.");
        }

        Librarian? librarian = _librarianRepository.GetById(librarianId);
        if (librarian is null)
        {
            throw new InvalidOperationException("Библиотекарь не найден.");
        }

        if (bookIds.Count == 0)
        {
            throw new InvalidOperationException("Нужно выбрать хотя бы одну книгу для выдачи.");
        }

        if (loanDays <= 0)
        {
            throw new InvalidOperationException("Срок выдачи должен быть больше нуля дней.");
        }

        var books = new List<Book>();

        foreach (int id in bookIds)
        {
            Book? book = _bookRepository.GetById(id);
            if (book is null)
            {
                throw new InvalidOperationException($"Книга с идентификатором {id} не найдена.");
            }

            if (book.AvailableCopies <= 0)
            {
                throw new InvalidOperationException($"Книга \"{book.Title}\" сейчас недоступна.");
            }

            if (books.All(existing => existing.Id != book.Id))
            {
                books.Add(book);
            }
        }

        DateTime issuedAt = borrowedAt.HasValue
            ? ToUtc(borrowedAt.Value)
            : ToUtc(DateTime.UtcNow);

        Loan loan = new Loan(reader.Id, librarian.Id, issuedAt)
        {
            Reader = reader,
            Librarian = librarian
        };

        foreach (Book book in books)
        {
            book.BorrowCopy();
            _bookRepository.Update(book);

            DateTime dueDate = issuedAt.AddDays(loanDays);
            loan.AddItem(new LoanItem(book.Id, dueDate));
        }

        loan.RefreshStatus(issuedAt);
        _loanRepository.Add(loan);
        return loan;
    }

    public bool ReturnBook(int loanId, int bookId, DateTime returnedAt)
    {
        Loan? loan = _loanRepository.GetById(loanId);
        Book? book = _bookRepository.GetById(bookId);

        if (loan == null || book == null)
        {
            return false;
        }

        DateTime returnedUtc = ToUtc(returnedAt);

        bool returned = loan.BookReturned(bookId, returnedUtc);
        if (!returned)
        {
            return false;
        }

        book.ReturnCopy();
        _bookRepository.Update(book);

        LoanItem? returnedItem = loan.Items.FirstOrDefault(i =>
            i.BookId == bookId &&
            i.ReturnedAt.HasValue &&
            i.ReturnedAt.Value == returnedUtc);

        if (returnedItem != null && returnedItem.DueDate < returnedUtc)
        {
            int daysLate = (returnedUtc.Date - returnedItem.DueDate.Date).Days;
            if (daysLate > 0)
            {
                decimal amount = daysLate * 10m;
                string reason = $"Просрочка возврата книги {book.Title}: {daysLate} дн.";
                _debtService.CreateDebt(loan.ReaderId, amount, reason, ToUtc(DateTime.UtcNow), loan.Id);
            }
        }

        loan.RefreshStatus(returnedUtc);
        _loanRepository.Update(loan);
        return true;
    }

    public bool Delete(int id)
    {
        Loan? existing = _loanRepository.GetById(id);
        if (existing is null)
        {
            return false;
        }

        if (existing.Items.Any(i => !i.ReturnedAt.HasValue))
        {
            return false;
        }

        _loanRepository.Delete(id);
        return true;
    }

    private void RefreshLoanStatuses(DateTime currentDateUtc)
    {
        DateTime utc = ToUtc(currentDateUtc);

        foreach (Loan loan in _loanRepository.GetAll())
        {
            LoanStatus original = loan.Status;
            loan.RefreshStatus(utc);

            if (loan.Status != original)
            {
                _loanRepository.Update(loan);
            }
        }
    }

    private static DateTime ToUtc(DateTime value)
    {
        return value.Kind switch
        {
            DateTimeKind.Utc => value,
            DateTimeKind.Local => value.ToUniversalTime(),
            _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
        };
    }
}