using Library.Entities;

namespace Library.Repositories;

public interface ILibrarianRepository
{
    IReadOnlyList<Librarian> GetAll();
    Librarian? GetById(int id);
    void Add(Librarian librarian);
    void Update(Librarian librarian);
    void Delete(int id);
    int GetNextId();
}
