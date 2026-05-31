using Library.Entities;

namespace Library.Services;

public interface IReaderService
{
    IReadOnlyList<Reader> GetAll();
    Reader? GetById(int id);
    Reader Add(string fullName, string email, DateTime? registeredAt = null);
}
