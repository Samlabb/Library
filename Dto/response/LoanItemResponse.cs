namespace Library.Dto.response;

public record LoanItemResponse
(
    int BookId,
    DateTime DueDate,
    DateTime? ReturnedAt
);
