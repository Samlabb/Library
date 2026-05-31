using Library.Entities;

namespace Library.Repositories;

public interface ILoanRepository
{
    IReadOnlyList<Loan> GetAll();
    Loan? GetById(int id);
    void Add(Loan loan);
    void Update(Loan loan);
    void Delete(int id);
    int GetNextId();
}
