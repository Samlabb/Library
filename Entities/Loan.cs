using System;
using System.Collections.Generic;

namespace Library.Entities;

public sealed class Loan
{
    public int Id { get; set; }
    public int ReaderId { get; set; }
    public int LibrarianId { get; set; }
    public DateTime CreatedAt { get; set; }
    public LoanStatus Status { get; set; }

    public Reader? Reader { get; set; }
    public Librarian? Librarian { get; set; }
    public List<LoanItem> Items { get; set; } = new();

    public Loan() { }

    public Loan(int readerId, int librarianId, DateTime createdAt)
    {
        ReaderId = readerId;
        LibrarianId = librarianId;
        CreatedAt = createdAt;
        Status = LoanStatus.Active;
    }

    public void AddItem(LoanItem item)
    {
        item.Loan = this;
        Items.Add(item);
        RefreshStatus(CreatedAt);
    }

    public bool BookReturned(int bookId, DateTime returnedAt)
    {
        LoanItem? foundItem = null;

        foreach (LoanItem item in Items)
        {
            if (item.BookId == bookId && !item.ReturnedAt.HasValue)
            {
                foundItem = item;
                break;
            }
        }

        if (foundItem == null)
        {
            return false;
        }

        foundItem.MarkReturned(returnedAt);
        RefreshStatus(returnedAt);
        return true;
    }

    public void RefreshStatus(DateTime currentDate)
    {
        bool allReturned = true;
        bool hasOverdueItems = false;

        foreach (LoanItem item in Items)
        {
            if (!item.ReturnedAt.HasValue)
            {
                allReturned = false;

                if (item.DueDate.Date < currentDate.Date)
                {
                    hasOverdueItems = true;
                }
            }
        }

        if (allReturned)
        {
            Status = LoanStatus.Returned;
            return;
        }

        if (hasOverdueItems)
        {
            Status = LoanStatus.Overdue;
        }
        else
        {
            Status = LoanStatus.Active;
        }
    }
}