using SmartLibrary.Common;
using SmartLibrary.Items;
using SmartLibrary.Members;
using SmartLibrary.Reservations;

namespace SmartLibrary
{
    public static class ReportService
    {
        public static void PrintMonthlyReport(Library library)
        {
            Console.WriteLine("===== Monthly Report =====");
            PrintMostBorrowed(library);
            PrintOverdue(library);
            PrintOwingMembers(library);
            PrintReservations(library);
        }

        private static void PrintMostBorrowed(Library library)
        {
            Console.WriteLine("\n-- Most borrowed items --");
            List<LibraryItem> items = library.Catalog.GetAllItems();
            List<Loan> loans = library.Loans.GetAllLoans();

            int[] counts = new int[items.Count];
            for (int i = 0; i < items.Count; i++)
            {
                for (int j = 0; j < loans.Count; j++)
                {
                    if (loans[j].Item.Id == items[i].Id)
                        counts[i]++;
                }
            }

            bool any = false;
            for (int rank = 1; rank <= 3; rank++)
            {
                int best = -1;
                for (int i = 0; i < counts.Length; i++)
                {
                    if (counts[i] > 0 && (best == -1 || counts[i] > counts[best]))
                        best = i;
                }

                if (best == -1)
                    break;

                Console.WriteLine($"{rank}. {items[best].Title} ({counts[best]} loans)");
                counts[best] = 0;
                any = true;
            }

            if (!any)
                Console.WriteLine("No loans yet");
        }

        private static void PrintOverdue(Library library)
        {
            Console.WriteLine("\n-- Overdue loans --");
            List<Loan> overdue = library.Loans.GetOverdue(library.Now);

            if (overdue.Count == 0)
                Console.WriteLine("None");

            for (int i = 0; i < overdue.Count; i++)
                Console.WriteLine(overdue[i]);
        }

        private static void PrintOwingMembers(Library library)
        {
            Console.WriteLine("\n-- Members who owe money --");
            List<Member> members = library.Registry.GetAll();
            bool any = false;

            for (int i = 0; i < members.Count; i++)
            {
                IPayable? payable = members[i] as IPayable;
                if (payable != null && payable.GetAmountDue() > 0)
                {
                    Console.WriteLine($"{members[i].Name} owes {payable.GetAmountDue()}");
                    any = true;
                }
            }

            if (!any)
                Console.WriteLine("None");
        }

        private static void PrintReservations(Library library)
        {
            Console.WriteLine("\n-- Reservations --");
            List<Reservation> all = library.Reservations.GetAll();

            if (all.Count == 0)
                Console.WriteLine("None");

            for (int i = 0; i < all.Count; i++)
            {
                IReportable line = all[i];
                Console.WriteLine(line.GetReportLine());
            }
        }
    }
}