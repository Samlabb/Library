using System;
using System.Collections.Generic;
using System.Linq;
using Library.database;
using Library.Entities;
using Microsoft.EntityFrameworkCore;

namespace Library.Repositories;

public sealed class LoanRepository : ILoanRepository
{
    private readonly LibraryDbContext _db;

    public LoanRepository(LibraryDbContext db)
    {
        _db = db;
    }

    public IReadOnlyList<Loan> GetAll()
    {
        return _db.Loans
            .Include(l => l.Reader)
            .Include(l => l.Librarian)
            .Include(l => l.Items)
            .AsNoTracking()
            .ToList();
    }

    public Loan? GetById(int id)
    {
        return _db.Loans
            .Include(l => l.Reader)
            .Include(l => l.Librarian)
            .Include(l => l.Items)
            .FirstOrDefault(l => l.Id == id);
    }

    public void Update(Loan loan)
    {
        NormalizeDates(loan);
        _db.Loans.Update(loan);
        _db.SaveChanges();
    }

    public void Delete(int id)
    {
        var loan = _db.Loans
            .Include(l => l.Items)
            .FirstOrDefault(l => l.Id == id);

        if (loan is null)
        {
            return;
        }

        _db.Loans.Remove(loan);
        _db.SaveChanges();
    }

    public void Add(Loan loan)
    {
        NormalizeDates(loan);
        _db.Loans.Add(loan);
        _db.SaveChanges();
    }

    public int GetNextId()
    {
        var max = _db.Loans.Any() ? _db.Loans.Max(l => l.Id) : 0;
        return max + 1;
    }

    private static void NormalizeDates(Loan loan)
    {
        loan.CreatedAt = ToUtc(loan.CreatedAt);

        foreach (var item in loan.Items)
        {
            item.DueDate = ToUtc(item.DueDate);

            if (item.ReturnedAt.HasValue)
            {
                item.ReturnedAt = ToUtc(item.ReturnedAt.Value);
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