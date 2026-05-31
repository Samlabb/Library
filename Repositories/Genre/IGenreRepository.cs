using Library.Entities;

namespace Library.Repositories;

public interface IGenreRepository
{
    IReadOnlyList<Genre> GetAll();
    Genre? GetById(int id);
    void Add(Genre genre);
    void Update(Genre genre);
    void Delete(int id);
    int GetNextId();
}
