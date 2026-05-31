using Library.Entities;
using Library.database;
using Microsoft.EntityFrameworkCore;

namespace Library.Repositories;

public sealed class BookRepository : IBookRepository
{
    private readonly LibraryDbContext _db;

    public BookRepository(LibraryDbContext db)
    {
        _db = db;
    }

    public IReadOnlyList<Book> GetAll()
    {
        return _db.Books.AsNoTracking().Include(b => b.Genre).ToList();
    }

    public Book? GetById(int id)
    {
        return _db.Books.Include(b => b.Genre).FirstOrDefault(b => b.Id == id);
    }

    public void Add(Book book)
    {
        _db.Books.Add(book);
        _db.SaveChanges();
    }

    public void Update(Book book)
    {
        _db.Books.Update(book);
        _db.SaveChanges();
    }

    public void Delete(int id)
    {
        var book = _db.Books.Find(id);
        if (book != null)
        {
            _db.Books.Remove(book);
            _db.SaveChanges();
        }
    }

    public int GetNextId()
    {
        var max = _db.Books.Any() ? _db.Books.Max(b => b.Id) : 0;
        return max + 1;
    }
}
