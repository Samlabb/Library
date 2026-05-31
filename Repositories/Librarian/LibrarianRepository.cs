using Library.Entities;
using Library.database;
using Microsoft.EntityFrameworkCore;

namespace Library.Repositories;

public sealed class LibrarianRepository : ILibrarianRepository
{
    private readonly LibraryDbContext _db;

    public LibrarianRepository(LibraryDbContext db)
    {
        _db = db;
    }

    public IReadOnlyList<Librarian> GetAll()
    {
        return _db.Librarians.AsNoTracking().ToList();
    }

    public Librarian? GetById(int id)
    {
        return _db.Librarians.FirstOrDefault(l => l.Id == id);
    }

    public void Add(Librarian librarian)
    {
        _db.Librarians.Add(librarian);
        _db.SaveChanges();
    }

    public void Update(Librarian librarian)
    {
        _db.Librarians.Update(librarian);
        _db.SaveChanges();
    }

    public void Delete(int id)
    {
        var l = _db.Librarians.Find(id);
        if (l != null)
        {
            _db.Librarians.Remove(l);
            _db.SaveChanges();
        }
    }

    public int GetNextId()
    {
        var max = _db.Librarians.Any() ? _db.Librarians.Max(l => l.Id) : 0;
        return max + 1;
    }
}
