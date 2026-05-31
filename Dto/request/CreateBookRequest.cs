namespace Library.Dto.request;

public record CreateBookRequest
(
    int GenreId,
    string Title,
    string Author,
    decimal Price,
    int TotalCopies
);
