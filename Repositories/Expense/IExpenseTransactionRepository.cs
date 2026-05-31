using Library.Entities;

namespace Library.Repositories;

public interface IExpenseTransactionRepository
{
    IReadOnlyList<ExpenseTransaction> GetAll();
    ExpenseTransaction? GetById(int id);
    void Add(ExpenseTransaction transaction);
    void Update(ExpenseTransaction transaction);
    void Delete(int id);
    int GetNextId();
}
