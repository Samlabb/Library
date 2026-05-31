namespace Library.Dto.response;

public record LibrarianResponse
(
    int Id,
    string FullName,
    string Email,
    DateTime EmployedAt
);
