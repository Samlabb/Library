using System;
using System.Collections.Generic;
using Library.Entities;

namespace Library.Services;

public interface ILoanService
{
    IReadOnlyList<Reader> GetReaders();
    IReadOnlyList<Librarian> GetLibrarians();
    Reader RegisterReader(string fullName, string email, DateTime? registeredAt = null);
    IReadOnlyList<Loan> GetAllLoans();
    IReadOnlyList<Loan> GetLoansByStatus(LoanStatus status);
    IReadOnlyList<Loan> GetLoansByReader(int readerId);
    Loan CreateLoan(int readerId, int librarianId, IReadOnlyList<int> bookIds, int loanDays, DateTime? borrowedAt = null);
    bool ReturnBook(int loanId, int bookId, DateTime returnedAt);
    bool Delete(int id);
}