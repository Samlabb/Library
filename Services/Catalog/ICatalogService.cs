using Library.Dto;
using Library.Entities;

namespace Library.Services;

public interface ICatalogService
{
    IReadOnlyList<Book> GetAllBooks();
    IReadOnlyList<Book> GetAvailableBooks();
    IReadOnlyList<Book> SearchBooks(string searchTerm);
    IReadOnlyList<Book> GetTopExpensiveBooks(int count);
    IEnumerable<GenreStatResult> GetGenreStatistics();
    IReadOnlyList<Genre> GetGenres();
    Genre? GetGenreById(int id);
    bool DeleteGenre(int id);
    Genre AddGenre(string name);
    Book AddBook(string title, string author, int genreId, decimal price, int totalCopies);
}