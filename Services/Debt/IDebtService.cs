using Library.Entities;

namespace Library.Services;

public interface IDebtService
{
    IReadOnlyList<Debt> GetAll();
    IReadOnlyList<Debt> GetByReader(int readerId);
    Debt? GetById(int id);
    Debt CreateDebt(int readerId, decimal amount, string reason, DateTime createdAt, int? loanId = null);
    bool MarkPaid(int id, DateTime paidAt);
}
