using Library.Entities;

namespace Library.Repositories;

public interface IReaderRepository
{
    IReadOnlyList<Reader> GetAll();
    Reader? GetById(int id);
    void Add(Reader reader);
    void Update(Reader reader);
    void Delete(int id);
    int GetNextId();
}
