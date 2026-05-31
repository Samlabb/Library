using Library.Entities;
using Library.Dto.response;

namespace Library.Dto;

public interface IMapper
{
    BookResponse Map(Book book);
    ReaderResponse Map(Reader reader);
    LibrarianResponse Map(Librarian librarian);
    LoanResponse Map(Loan loan);
    DebtResponse Map(Debt debt);
    GenreResponse Map(Genre genre);
    ExpenseResponse Map(ExpenseTransaction transaction);
}