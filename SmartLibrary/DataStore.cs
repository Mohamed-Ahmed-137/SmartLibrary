using System.Globalization;
using SmartLibrary.Branchs;
using SmartLibrary.Common;
using SmartLibrary.Items;
using SmartLibrary.Members;
using SmartLibrary.Reservations;

namespace SmartLibrary
{
    public static class DataStore
    {
        private const string DateFormat = "yyyy-MM-dd HH:mm:ss";


        public static void Save(Library library, string path)
        {
            List<string> lines = new List<string>();

            lines.Add("OFFSET|" + library.DayOffset);

            List<Branch> branches = library.Catalog.GetAllBranches();
            for (int i = 0; i < branches.Count; i++)
                lines.Add("BRANCH|" + branches[i].Id + "|" + branches[i].Name);

            List<LibraryItem> items = library.Catalog.GetAllItems();
            for (int i = 0; i < items.Count; i++)
            {
                PrintedBook? book = items[i] as PrintedBook;
                DigitalItem? digital = items[i] as DigitalItem;

                if (book != null)
                {
                    lines.Add("PRINTED|" + book.Id + "|" + book.Title + "|" + book.Author
                        + "|" + book.Category + "|" + book.ISBN);
                }
                else if (digital != null)
                {
                    string kind = (digital is EBook) ? "EBOOK" : "AUDIOBOOK";
                    lines.Add(kind + "|" + digital.Id + "|" + digital.Title + "|" + digital.Author
                        + "|" + digital.Category + "|" + digital.TotalLicenses
                        + "|" + digital.AvailableLicenses);
                }
            }

            for (int b = 0; b < branches.Count; b++)
            {
                for (int c = 0; c < branches[b].Copies.Count; c++)
                {
                    BookCopy copy = branches[b].Copies[c];
                    lines.Add("COPY|" + copy.Id + "|" + copy.Book.Id + "|" + branches[b].Id
                        + "|" + (int)copy.Status);
                }
            }

            for (int i = 0; i < library.Registry.Members.Count; i++)
            {
                Member m = library.Registry.Members[i];
                lines.Add("MEMBER|" + m.Id + "|" + m.Type + "|" + m.Name
                    + "|" + FormatDecimal(m.GetAmountDue()));
            }

            for (int i = 0; i < library.Loans.Loans.Count; i++)
            {
                Loan loan = library.Loans.Loans[i];
                string returned = loan.ReturnDate.HasValue ? FormatDate(loan.ReturnDate.Value) : "-";
                lines.Add("LOAN|" + loan.Id + "|" + loan.Member.Id + "|" + loan.Item.Id
                    + "|" + FormatDate(loan.BorrowDate) + "|" + returned);
            }

            List<Reservation> reservations = library.Reservations.GetAll();
            for (int i = 0; i < reservations.Count; i++)
            {
                Reservation r = reservations[i];
                string ready = r.IsReady ? "1" : "0";
                string until = r.IsReady ? FormatDate(r.ReadyUntil) : "-";
                lines.Add("RESERVATION|" + r.Id + "|" + r.Item.Id + "|" + r.Member.Id
                    + "|" + FormatDate(r.CreatedAt) + "|" + ready + "|" + until);
            }

            string tempPath = path + ".tmp";
            try
            {
                File.WriteAllLines(tempPath, lines);
                File.Move(tempPath, path, true);
            }
            catch (IOException)
            {
                throw new LibraryException("Could not save the data file");
            }
            catch (UnauthorizedAccessException)
            {
                throw new LibraryException("No permission to save the data file");
            }
        }


        public static bool Load(Library library, string path)
        {
            if (!File.Exists(path))
                return false;

            string[] lines;
            try
            {
                lines = File.ReadAllLines(path);
            }
            catch (IOException)
            {
                throw new LibraryException("Could not read the data file");
            }

            for (int n = 0; n < lines.Length; n++)
            {
                if (lines[n].Trim() == "")
                    continue;

                try
                {
                    LoadLine(library, lines[n]);
                }
                catch (FormatException)
                {
                    throw new LibraryException("Data file is corrupted at line " + (n + 1));
                }
                catch (IndexOutOfRangeException)
                {
                    throw new LibraryException("Data file is corrupted at line " + (n + 1));
                }
                catch (LibraryException ex)
                {
                    throw new LibraryException("Data file error at line " + (n + 1) + ": " + ex.Message);
                }
            }

            int maxCopyId = 0;
            List<Branch> branches = library.Catalog.GetAllBranches();
            for (int b = 0; b < branches.Count; b++)
            {
                for (int c = 0; c < branches[b].Copies.Count; c++)
                {
                    if (branches[b].Copies[c].Id > maxCopyId)
                        maxCopyId = branches[b].Copies[c].Id;
                }
            }
            BookCopy.SetNextId(maxCopyId + 1);

            return true;
        }

        private static void LoadLine(Library library, string line)
        {
            string[] parts = line.Split('|');
            string kind = parts[0];

            if (kind == "OFFSET")
            {
                int offset = int.Parse(parts[1]);
                if (offset > 0)
                    library.AdvanceDays(offset);
            }
            else if (kind == "BRANCH")
                LoadBranch(library, parts);
            else if (kind == "PRINTED")
                LoadPrinted(library, parts);
            else if (kind == "EBOOK" || kind == "AUDIOBOOK")
                LoadDigital(library, parts);
            else if (kind == "COPY")
                LoadCopy(library, parts);
            else if (kind == "MEMBER")
                LoadMember(library, parts);
            else if (kind == "LOAN")
                LoadLoan(library, parts);
            else if (kind == "RESERVATION")
                LoadReservation(library, parts);
            else
                throw new LibraryException("Unknown record type: " + kind);
        }

        private static void LoadBranch(Library library, string[] parts)
        {
            Branch.SetNextId(int.Parse(parts[1]));
            library.Catalog.AddBranch(new Branch(parts[2]));
        }

        private static void LoadPrinted(Library library, string[] parts)
        {
            LibraryItem.SetNextId(int.Parse(parts[1]));
            library.Catalog.AddItem(new PrintedBook(parts[2], parts[3], parts[4], parts[5]));
        }

        private static void LoadDigital(Library library, string[] parts)
        {
            int total = int.Parse(parts[5]);
            int available = int.Parse(parts[6]);

            if (available < 0 || available > total)
                throw new LibraryException("Invalid number of licenses");

            LibraryItem.SetNextId(int.Parse(parts[1]));

            DigitalItem item;
            if (parts[0] == "EBOOK")
                item = new EBook(parts[2], parts[3], parts[4], total);
            else
                item = new AudioBook(parts[2], parts[3], parts[4], total);

            for (int i = 0; i < total - available; i++)
                item.TakeOne();

            library.Catalog.AddItem(item);
        }

        private static void LoadCopy(Library library, string[] parts)
        {
            PrintedBook? book = library.Catalog.FindById(int.Parse(parts[2])) as PrintedBook;
            if (book == null)
                throw new LibraryException("Copy refers to a missing book");

            Branch? branch = FindBranchById(library, int.Parse(parts[3]));
            if (branch == null)
                throw new LibraryException("Copy refers to a missing branch");

            BookCopy.SetNextId(int.Parse(parts[1]));
            BookCopy copy = new BookCopy(book, branch);
            library.Catalog.AddCopy(copy);
            copy.ChangeStatus((CopyStatus)int.Parse(parts[4]));
        }

        private static void LoadMember(Library library, string[] parts)
        {
            string type = parts[2];
            string name = parts[3];
            decimal fines = ParseDecimal(parts[4]);

            Member.SetNextId(int.Parse(parts[1]));

            Member member;
            if (type == "Student")
                member = new StudentMember(name);
            else if (type == "Standard")
                member = new StandardMember(name);
            else if (type == "Premium")
                member = new PremiumMember(name);
            else
                throw new LibraryException("Unknown member type: " + type);

            if (fines > 0)
                member.AddFine(fines);

            library.Registry.Add(member);
        }

        private static void LoadLoan(Library library, string[] parts)
        {
            Member member = library.Registry.FindById(int.Parse(parts[2]));
            LibraryItem item = library.Catalog.FindById(int.Parse(parts[3]));
            DateTime borrowDate = ParseDate(parts[4]);

            Loan.SetNextId(int.Parse(parts[1]));
            Loan loan = new Loan(member, item, borrowDate);

            if (parts[5] != "-")
                loan.MarkReturned(ParseDate(parts[5]));

            library.Loans.RestoreLoan(loan);
        }

        private static void LoadReservation(Library library, string[] parts)
        {
            LibraryItem item = library.Catalog.FindById(int.Parse(parts[2]));
            Member member = library.Registry.FindById(int.Parse(parts[3]));
            DateTime createdAt = ParseDate(parts[4]);

            Reservation.SetNextId(int.Parse(parts[1]));
            Reservation reservation = library.Reservations.Add(item, member, createdAt);

            if (parts[5] == "1")
                reservation.RestoreReady(ParseDate(parts[6]));
        }


        private static Branch? FindBranchById(Library library, int id)
        {
            List<Branch> branches = library.Catalog.GetAllBranches();
            for (int i = 0; i < branches.Count; i++)
            {
                if (branches[i].Id == id)
                    return branches[i];
            }
            return null;
        }

        private static string FormatDate(DateTime date)
        {
            return date.ToString(DateFormat, CultureInfo.InvariantCulture);
        }

        private static DateTime ParseDate(string text)
        {
            return DateTime.ParseExact(text, DateFormat, CultureInfo.InvariantCulture);
        }

        private static string FormatDecimal(decimal value)
        {
            return value.ToString(CultureInfo.InvariantCulture);
        }

        private static decimal ParseDecimal(string text)
        {
            return decimal.Parse(text, CultureInfo.InvariantCulture);
        }
    }
}