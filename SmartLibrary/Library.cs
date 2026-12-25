using SmartLibrary.Branchs;
using SmartLibrary.Common;
using SmartLibrary.Items;
using SmartLibrary.Members;
using SmartLibrary.Reservations;

namespace SmartLibrary
{
    public class Library
    {
        private const int HoldDays = 3;

        private int _dayOffset = 0;

        public CatalogService Catalog { get; }
        public MemberRegistry Registry { get; }
        public LoanManager Loans { get; }
        public ReservationList Reservations { get; }

        public Library()
        {
            Catalog = new CatalogService();
            Registry = new MemberRegistry();   
            Loans = new LoanManager(Catalog, Registry);
            Reservations = new ReservationList();
        }

        public DateTime Now
        {
            get { return DateTime.Now.AddDays(_dayOffset); }
        }

        public void AdvanceDays(int days)
        {
            if (days <= 0)
                throw new LibraryException("Days must be greater than zero");
            _dayOffset += days;
        }

        public Loan BorrowItem(int memberId, int itemId)
        {
            Member member = Registry.FindById(memberId);
            LibraryItem item = Catalog.FindById(itemId);

            Reservation? ready = Reservations.FindReady(item);
            if (ready != null && ready.Member.Id != member.Id)
                throw new LibraryException("This item is held for another member");

            Loan loan = Loans.Borrow(memberId, itemId, Now);

            if (ready != null)
                Reservations.Cancel(ready.Id);

            return loan;
        }

        public Reservation? ReturnItem(int loanId)
        {
            Loan loan = Loans.FindLoan(loanId);
            Loans.Return(loanId, Now);
            return Reservations.NotifyNext(loan.Item, Now, HoldDays);
        }

        public Reservation ReserveItem(int memberId, int itemId)
        {
            Member member = Registry.FindById(memberId);
            LibraryItem item = Catalog.FindById(itemId);

            if (item.IsAvailable())
                throw new LibraryException("Item is available, borrow it instead");

            return Reservations.Add(item, member, Now);
        }

        public int CleanExpiredReservations()
        {
            int removed = Reservations.RemoveExpired(Now);

            if (removed > 0)
            {
                List<LibraryItem> items = Catalog.GetAllItems();
                for (int i = 0; i < items.Count; i++)
                {
                    if (items[i].IsAvailable() && Reservations.FindReady(items[i]) == null)
                        Reservations.NotifyNext(items[i], Now, HoldDays);
                }
            }
            return removed;
        }
        public void PayFine(int memberId, decimal amount)
        {
            Loans.PayFine(memberId, amount);
        }

        public int DayOffset
        {
            get { return _dayOffset; }
        }

        public List<BookCopy> GetCopiesOf(int bookId)
        {
            List<BookCopy> result = new List<BookCopy>();
            List<Branch> branches = Catalog.GetAllBranches();

            for (int b = 0; b < branches.Count; b++)
            {
                for (int c = 0; c < branches[b].Copies.Count; c++)
                {
                    if (branches[b].Copies[c].Book.Id == bookId)
                        result.Add(branches[b].Copies[c]);
                }
            }
            return result;
        }

        public void MoveCopy(int copyId, string branchName)
        {
            BookCopy? found = null;
            List<Branch> branches = Catalog.GetAllBranches();

            for (int b = 0; b < branches.Count; b++)
            {
                for (int c = 0; c < branches[b].Copies.Count; c++)
                {
                    if (branches[b].Copies[c].Id == copyId)
                        found = branches[b].Copies[c];
                }
            }

            if (found == null)
                throw new LibraryException("Copy not found");

            Branch destination = Catalog.FindBranch(branchName);
            Catalog.MoveCopy(found, destination);
        }

        public void RemoveItem(int itemId)
        {
            Catalog.FindById(itemId);

            for (int i = 0; i < Loans.Loans.Count; i++)
            {
                if (Loans.Loans[i].Item.Id == itemId)
                    throw new LibraryException("Cannot remove an item that has loan history");
            }

            List<Reservation> reservations = Reservations.GetAll();
            for (int i = 0; i < reservations.Count; i++)
            {
                if (reservations[i].Item.Id == itemId)
                    throw new LibraryException("Cannot remove an item that has reservations");
            }

            List<BookCopy> copies = GetCopiesOf(itemId);
            for (int i = 0; i < copies.Count; i++)
                Catalog.RemoveCopy(copies[i]);

            Catalog.RemoveItem(itemId);
        }

    }
}