using Library.Entities;
using Library.database;
using Microsoft.EntityFrameworkCore;

namespace Library.Repositories;

public sealed class GenreRepository : IGenreRepository
{
    private readonly LibraryDbContext _db;

    public GenreRepository(LibraryDbContext db)
    {
        _db = db;
    }

    public IReadOnlyList<Genre> GetAll()
    {
        return _db.Genres.AsNoTracking().ToList();
    }

    public Genre? GetById(int id)
    {
        return _db.Genres.FirstOrDefault(g => g.Id == id);
    }

    public void Add(Genre genre)
    {
        _db.Genres.Add(genre);
        _db.SaveChanges();
    }
    public void Update(Genre genre)
    {
        _db.Genres.Update(genre);
        _db.SaveChanges();
    }

    public void Delete(int id)
    {
        var genre = _db.Genres.FirstOrDefault(g => g.Id == id);
        if (genre is null)
        {
            return;
        }

        _db.Genres.Remove(genre);
        _db.SaveChanges();
    }

    public int GetNextId()
    {
        var max = _db.Genres.Any() ? _db.Genres.Max(g => g.Id) : 0;
        return max + 1;
    }
}
