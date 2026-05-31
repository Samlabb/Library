namespace Library.Dto.response;

public record BookResponse
(
    int Id,
    int GenreId,
    string Title,
    string Author,
    decimal Price,
    int TotalCopies,
    int AvailableCopies
);
