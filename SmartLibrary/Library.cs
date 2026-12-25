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
            Loans = new LoanManager();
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

            Loan loan = Loans.Borrow(member, item, Now);

            if (ready != null)
                Reservations.Cancel(ready.Id);

            return loan;
        }

        public Reservation? ReturnItem(int loanId)
        {
            List<Loan> all = Loans.GetAllLoans();
            Loan? found = null;
            for (int i = 0; i < all.Count; i++)
            {
                if (all[i].Id == loanId)
                    found = all[i];
            }

            if (found == null)
                throw new LibraryException("Loan not found");

            Loans.Return(loanId, Now);
            return Reservations.NotifyNext(found.Item, Now, HoldDays);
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
    }
}