using Library.Entities;

namespace Library.Services;

public interface ILibrarianService
{
    IReadOnlyList<Librarian> GetAll();
    Librarian Add(string fullName, string email, DateTime? employedAt = null);
}
