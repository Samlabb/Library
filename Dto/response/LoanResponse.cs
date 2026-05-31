using System;
using System.Collections.Generic;

namespace Library.Dto.response;

public record LoanResponse
{
    public int Id { get; init; }
    public int ReaderId { get; init; }
    public string ReaderName { get; init; } = string.Empty;
    public int LibrarianId { get; init; }
    public string LibrarianName { get; init; } = string.Empty;
    public DateTime IssuedAt { get; init; }
    public DateTime DueAt { get; init; }
    public string Status { get; init; } = string.Empty;
    public bool IsReturned { get; init; }
    public IReadOnlyList<LoanItemResponse> Items { get; init; } = Array.Empty<LoanItemResponse>();
}