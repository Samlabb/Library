using Library.Entities;
using Library.database;
using Microsoft.EntityFrameworkCore;

namespace Library.Repositories;

public sealed class ExpenseTransactionRepository : IExpenseTransactionRepository
{
    private readonly LibraryDbContext _db;

    public ExpenseTransactionRepository(LibraryDbContext db)
    {
        _db = db;
    }

    public IReadOnlyList<ExpenseTransaction> GetAll()
    {
        return _db.ExpenseTransactions.AsNoTracking().ToList();
    }

    public ExpenseTransaction? GetById(int id)
    {
        return _db.ExpenseTransactions.FirstOrDefault(t => t.Id == id);
    }

    public void Add(ExpenseTransaction transaction)
    {
        _db.ExpenseTransactions.Add(transaction);
        _db.SaveChanges();
    }
    public void Update(ExpenseTransaction transaction)
    {
        _db.ExpenseTransactions.Update(transaction);
        _db.SaveChanges();
    }

    public void Delete(int id)
    {
        var transaction = _db.ExpenseTransactions.FirstOrDefault(t => t.Id == id);
        if (transaction is null)
        {
            return;
        }

        _db.ExpenseTransactions.Remove(transaction);
        _db.SaveChanges();
    }

    public int GetNextId()
    {
        var max = _db.ExpenseTransactions.Any() ? _db.ExpenseTransactions.Max(t => t.Id) : 0;
        return max + 1;
    }
}
