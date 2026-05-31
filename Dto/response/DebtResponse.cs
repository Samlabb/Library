namespace Library.Dto.response;

public record DebtResponse
(
    int Id,
    int ReaderId,
    int? LoanId,
    decimal Amount,
    string Reason,
    DateTime CreatedAt,
    bool Paid,
    DateTime? PaidAt
);
