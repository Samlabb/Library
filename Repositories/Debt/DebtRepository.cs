using Library.Entities;
using Library.database;
using Microsoft.EntityFrameworkCore;

namespace Library.Repositories;

public sealed class DebtRepository : IDebtRepository
{
    private readonly LibraryDbContext _db;

    public DebtRepository(LibraryDbContext db)
    {
        _db = db;
    }

    public IReadOnlyList<Debt> GetAll()
    {
        return _db.Debts.AsNoTracking().ToList();
    }

    public Debt? GetById(int id)
    {
        return _db.Debts.FirstOrDefault(d => d.Id == id);
    }

    public void Add(Debt debt)
    {
        _db.Debts.Add(debt);
        _db.SaveChanges();
    }

    public void Update(Debt debt)
    {
        _db.Debts.Update(debt);
        _db.SaveChanges();
    }

    public void Delete(int id)
    {
        var d = _db.Debts.Find(id);
        if (d != null)
        {
            _db.Debts.Remove(d);
            _db.SaveChanges();
        }
    }

    public int GetNextId()
    {
        var max = _db.Debts.Any() ? _db.Debts.Max(d => d.Id) : 0;
        return max + 1;
    }
}
