using SmartLibrary.Common;
using SmartLibrary.Items;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartLibrary.Members;

public class Loan
{
    private static int _nextId = 1;
    internal static void SetNextId(int id)
    {
        if (id < 1)
            throw new LibraryException("Invalid id");
        _nextId = id;
    }

    public int Id { get; }
    public Member Member { get; }
    public LibraryItem Item { get; }
    public DateTime BorrowDate { get; }
    public DateTime DueDate { get; }
    public DateTime? ReturnDate { get; private set; }

    public Loan(Member member, LibraryItem item , DateTime now) 
    {
        if(member == null) throw new LibraryException("You haven't entered the member");
        if(item == null) throw new LibraryException("You haven't entered the item");

        Id = _nextId;
        _nextId++;

        Member = member;
        Item = item;
        BorrowDate = now;
        DueDate = now.AddDays(item.GetLoanDays());


    }

    public void MarkReturned(DateTime now) 
    {
        if(ReturnDate.HasValue) throw new LibraryException("This Item is already returned");
        ReturnDate = now;
    }

    public int GetDaysLate(DateTime now) 
    {
        DateTime endDate = ReturnDate ?? now;
        int days = (endDate.Date - DueDate.Date).Days;

        if (days < 0) return 0;
        return days;
    }

    public override string ToString()
    {
        return $"Loan ID : {Id} - Member Name: {Member.Name} - Item : {Item.Title} - " +
            $"Due Date : {DueDate:yyyy-MM-dd} - Status: {(ReturnDate.HasValue ? "Returned" : "Not Returned")}";
    }
}
