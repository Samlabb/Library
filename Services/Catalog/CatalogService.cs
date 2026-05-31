using Library.Dto;
using Library.Entities;
using Library.Repositories;

namespace Library.Services;

public sealed class CatalogService : ICatalogService
{
    private readonly IBookRepository _bookRepository;
    private readonly IGenreRepository _genreRepository;

    public CatalogService(IBookRepository bookRepository, IGenreRepository genreRepository)
    {
        _bookRepository = bookRepository;
        _genreRepository = genreRepository;
    }

    public IReadOnlyList<Book> GetAllBooks()
    {
        return _bookRepository.GetAll().OrderBy(book => book.Title).ToList();
    }

    public IReadOnlyList<Book> GetAvailableBooks()
    {
        return _bookRepository.GetAll().Where(book => book.AvailableCopies > 0).OrderBy(book => book.Title).ToList();
    }

    public IReadOnlyList<Book> SearchBooks(string searchTerm)
    {
        string normalizedTerm = searchTerm;
        return _bookRepository.GetAll().Where(book => book.Title.Contains(normalizedTerm, StringComparison.OrdinalIgnoreCase) || book.Author.Contains(normalizedTerm, StringComparison.OrdinalIgnoreCase)).OrderBy(book => book.Title).ToList();
    }

    public IReadOnlyList<Book> GetTopExpensiveBooks(int count)
    {
        return _bookRepository.GetAll().OrderByDescending(book => book.Price).Take(count).ToList();
    }

    public IEnumerable<GenreStatResult> GetGenreStatistics()
    {
        List<GenreStatResult> result = new List<GenreStatResult>();
        IReadOnlyList<Book> books = _bookRepository.GetAll();

        foreach (Genre genre in _genreRepository.GetAll())
        {
            List<Book> booksInGenre = books.Where(book => book.GenreId == genre.Id).ToList();

            GenreStatResult item = new GenreStatResult();
            item.GenreName = genre.Name;
            item.BookCount = booksInGenre.Count;
            item.TotalCopies = booksInGenre.Sum(book => book.TotalCopies);
            item.TotalCatalogValue = booksInGenre.Sum(book => book.Price * book.TotalCopies);
            result.Add(item);
        }

        return result.OrderByDescending(item => item.TotalCatalogValue).ToList();
    }

    public IReadOnlyList<Genre> GetGenres()
    {
        return _genreRepository.GetAll().OrderBy(genre => genre.Name).ToList();
    }

    public Genre? GetGenreById(int id)
    {
        return _genreRepository.GetById(id);
    }

    public bool DeleteGenre(int id)
    {
        var existing = _genreRepository.GetById(id);
        if (existing is null)
        {
            return false;
        }

        _genreRepository.Delete(id);
        return true;
    }

    public Genre AddGenre(string name)
    {
        Genre genre = new Genre(name);
        _genreRepository.Add(genre);
        return genre;
    }

    public Book AddBook(string title, string author, int genreId, decimal price, int totalCopies)
    {
        if (_genreRepository.GetById(genreId) == null)
        {
            throw new InvalidOperationException("Выбранный жанр не найден");
        }

        Book book = new Book(genreId, title, author, price, totalCopies);
        _bookRepository.Add(book);
        return book;
    }
}