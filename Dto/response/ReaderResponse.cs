using System;
using System.Collections.Generic;
using System.Linq;

namespace Library.Dto.response;

public record ReaderResponse
(
    int Id,
    string FullName,
    string Email,
    DateTime RegisteredAt
)
{
    public IEnumerable<BorrowedBookResponse> BorrowedBooks { get; init; } = Enumerable.Empty<BorrowedBookResponse>();
}