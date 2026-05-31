using System;
using System.Linq;
using Library.Entities;
using Library.Repositories;

namespace Library.Services;

public sealed class ReaderService : IReaderService
{
    private readonly IReaderRepository _readerRepository;

    public ReaderService(IReaderRepository readerRepository)
    {
        _readerRepository = readerRepository;
    }

    public IReadOnlyList<Reader> GetAll()
    {
        return _readerRepository.GetAll().OrderBy(r => r.FullName).ToList();
    }

    public Reader? GetById(int id)
    {
        return _readerRepository.GetById(id);
    }
// Чтобы не забыть, тут была проблема с временем, поэтому переводим в UTC
    public Reader Add(string fullName, string email, DateTime? registeredAt = null)
    {
        DateTime registeredUtc = registeredAt.HasValue ? registeredAt.Value.Kind switch
            {
                DateTimeKind.Unspecified => DateTime.SpecifyKind(registeredAt.Value, DateTimeKind.Utc),
                DateTimeKind.Local => registeredAt.Value.ToUniversalTime(),
                DateTimeKind.Utc => registeredAt.Value
            }
            : DateTime.UtcNow;

        Reader reader = new Reader(fullName, email, registeredUtc);
        _readerRepository.Add(reader);
        return reader;
    }

    public bool Delete(int id)
    {
        var existing = _readerRepository.GetById(id);
        if (existing is null)
        {
            return false;
        }

        _readerRepository.Delete(id);
        return true;
    }
}