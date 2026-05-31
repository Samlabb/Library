using Library.Entities;
using Library.database;
using Microsoft.EntityFrameworkCore;

namespace Library.Repositories;

public sealed class ReaderRepository : IReaderRepository
{
    private readonly LibraryDbContext _db;

    public ReaderRepository(LibraryDbContext db)
    {
        _db = db;
    }

    public IReadOnlyList<Reader> GetAll()
    {
        return _db.Readers.AsNoTracking().ToList();
    }

    public Reader? GetById(int id)
    {
        return _db.Readers.FirstOrDefault(r => r.Id == id);
    }

    public void Add(Reader reader)
    {
        _db.Readers.Add(reader);
        _db.SaveChanges();
    }

    public void Update(Reader reader)
    {
        _db.Readers.Update(reader);
        _db.SaveChanges();
    }

    public void Delete(int id)
    {
        var r = _db.Readers.Find(id);
        if (r != null)
        {
            _db.Readers.Remove(r);
            _db.SaveChanges();
        }
    }

    public int GetNextId()
    {
        var max = _db.Readers.Any() ? _db.Readers.Max(r => r.Id) : 0;
        return max + 1;
    }
}
