using System.Collections.Generic;
using Library.Entities;

namespace Library.Services;

public interface IExpenseService
{
    ExpenseTransaction AddTransaction(string description, decimal amount, string occurredOnText);
    ExpenseTransaction? GetTransactionById(int id);
    bool DeleteTransaction(int id);
    IReadOnlyList<ExpenseTransaction> GetAllTransactions();
    IReadOnlyList<ExpenseTransaction> GetRecentTransactions(int count);
}