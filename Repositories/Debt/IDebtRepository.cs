using Library.Entities;

namespace Library.Repositories;

public interface IDebtRepository
{
    IReadOnlyList<Debt> GetAll();
    Debt? GetById(int id);
    void Add(Debt debt);
    void Update(Debt debt);
    void Delete(int id);
    int GetNextId();
}
