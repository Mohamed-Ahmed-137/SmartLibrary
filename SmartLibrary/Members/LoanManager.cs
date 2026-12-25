using SmartLibrary.Common;
using SmartLibrary.Items;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartLibrary.Members;

public class LoanManager
{
    
    private List<Loan> _loans = new List<Loan>();
    private CatalogService _catalog;
    private MemberRegistry _members;

    private const decimal FinePerDay = 5;

    public LoanManager(CatalogService catalog , MemberRegistry members) 
    {
        _catalog = catalog;
        _members = members;
    }

    public int CountActiveLoans(Member member) 
    {
        int count = 0;

        foreach(Loan loan in _loans) 
        {
            if (loan.Member.Id == member.Id && !loan.ReturnDate.HasValue)
                count++;
        }
        return count;

    }
    public Loan Borrow(int memberId, int itemId, DateTime now)
    {
        Member member = _members.FindById(memberId);

        LibraryItem item = _catalog.FindById(itemId);

        if(CountActiveLoans(member) >= (member.GetMaxLoans()))
            throw new LibraryException("You have reached your loan limit");

        if (!item.IsAvailable()) throw new LibraryException("Item is not available");


        Loan loan = new Loan(member,item,now);
        item.TakeOne();
        _loans.Add(loan);
        return loan;

    }

    public Loan FindLoan(int loanId) 
    {
        foreach (Loan loan in _loans) 
        {
            if (loan.Id == loanId) return loan;
        }
        throw new LibraryException("There is no loan with this ID");
    }

    public void Return(int loanId,DateTime now) 
    {
        var loan = FindLoan(loanId);

        loan.MarkReturned(now);

        loan.Item.ReturnOne();

        int daysLate = loan.GetDaysLate(now);

        if (daysLate > 0) loan.Member.AddFine(daysLate * FinePerDay);

    }

    public void PayFine(int memberId, decimal amount) 
    {
        Member member = _members.FindById(memberId);
        member.Pay(amount);
    }

    public List<Loan> GetOverdueLoans(DateTime now) 
    {
        List<Loan> overdue = new List<Loan>();

        foreach (Loan loan in _loans) 
        {
            if (!loan.ReturnDate.HasValue && loan.GetDaysLate(now) > 0)
                overdue.Add(loan);
        }
        return overdue;
    }
    public IReadOnlyList<Loan> Loans
    {
        get { return _loans; }
    }

    public void RestoreLoan(Loan loan)
    {
        if (loan == null)
            throw new LibraryException("Loan cannot be null");
        _loans.Add(loan);
    }

}
