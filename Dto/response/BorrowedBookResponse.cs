using System;

namespace Library.Dto.response;

public sealed record BorrowedBookResponse(int LoanId, int BookId, DateTime DueDate);