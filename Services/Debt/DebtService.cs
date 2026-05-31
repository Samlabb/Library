using Library.Entities;
using Library.Repositories;

namespace Library.Services;

public sealed class DebtService : IDebtService
{
    private readonly IDebtRepository _debtRepository;

    public DebtService(IDebtRepository debtRepository)
    {
        _debtRepository = debtRepository;
    }

    public IReadOnlyList<Debt> GetAll()
    {
        return _debtRepository.GetAll().OrderByDescending(d => d.CreatedAt).ToList();
    }

    public IReadOnlyList<Debt> GetByReader(int readerId)
    {
        return _debtRepository.GetAll().Where(d => d.ReaderId == readerId).OrderByDescending(d => d.CreatedAt).ToList();
    }

    public Debt? GetById(int id)
    {
        return _debtRepository.GetById(id);
    }

    public Debt CreateDebt(int readerId, decimal amount, string reason, DateTime createdAt, int? loanId = null)
    {
        Debt debt = new Debt(readerId, amount, reason, createdAt, loanId);
        _debtRepository.Add(debt);
        return debt;
    }

    public bool MarkPaid(int id, DateTime paidAt)
    {
        Debt? debt = _debtRepository.GetById(id);
        if (debt == null) return false;
        if (debt.Paid) return false;
        debt.MarkPaid(paidAt);
        return true;
    }
}
