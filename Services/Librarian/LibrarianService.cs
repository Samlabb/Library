using Library.Entities;
using Library.Repositories;

namespace Library.Services;

public sealed class LibrarianService : ILibrarianService
{
    private readonly ILibrarianRepository _librarianRepository;

    public LibrarianService(ILibrarianRepository librarianRepository)
    {
        _librarianRepository = librarianRepository;
    }

    public IReadOnlyList<Librarian> GetAll()
    {
        return _librarianRepository.GetAll().OrderBy(l => l.FullName).ToList();
    }

    public Librarian Add(string fullName, string email, DateTime? employedAt = null)
    {
        DateTime created = NormalizeToUtc(employedAt);
        Librarian librarian = new Librarian(fullName, email, created);
        _librarianRepository.Add(librarian);
        return librarian;
    }

    private static DateTime NormalizeToUtc(DateTime? employedAt)
    {
        if (!employedAt.HasValue)
        {
            return DateTime.UtcNow;
        }

        DateTime value = employedAt.Value;
        return value.Kind switch
        {
            DateTimeKind.Utc => value,
            DateTimeKind.Local => value.ToUniversalTime(),
            _ => DateTime.SpecifyKind(value, DateTimeKind.Local).ToUniversalTime()
        };
    }
}