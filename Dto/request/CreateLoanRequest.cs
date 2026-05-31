namespace Library.Dto.request;

public record CreateLoanRequest
{
    public int ReaderId { get; init; }
    public int LibrarianId { get; init; } 
    public IReadOnlyList<int> BookIds { get; init; } = Array.Empty<int>();
    public int LoanDays { get; init; } = 14;
}