using SmartLibrary.Branchs;
using SmartLibrary.Common;
using SmartLibrary.Items;
using SmartLibrary.Members;
using SmartLibrary.Reservations;

namespace SmartLibrary
{
    public class Menu
    {
        private Library _library = new Library();
        private const string DataFile = "library_data.txt";

        public void Run()
        {
            try
            {
                bool loaded = DataStore.Load(_library, DataFile);
                if (loaded)
                    Console.WriteLine("Saved data loaded");
            }
            catch (LibraryException ex)
            {
                Console.WriteLine("Could not load saved data: " + ex.Message);
                Console.WriteLine("Fix or delete " + DataFile + " and run again");
                return;
            }

            bool running = true;
            while (running)
            {
                try
                {
                    _library.CleanExpiredReservations();
                    ShowMenu();
                    int choice = ReadInt("Choose: ");

                    switch (choice)
                    {
                        case 1: AddBranch(); break;
                        case 2: AddPrintedBook(); break;
                        case 3: AddDigitalItem(); break;
                        case 4: RegisterMember(); break;
                        case 5: Borrow(); break;
                        case 6: Return(); break;
                        case 7: Reserve(); break;
                        case 8: SearchItems(); break;
                        case 9: ReportService.PrintMonthlyReport(_library); break;
                        case 10: MoveTime(); break;
                        case 11: PayFine(); break;
                        case 12: MoveCopy(); break;
                        case 13: RemoveItem(); break;
                        case 0: running = false; break;
                        default: throw new LibraryException("Invalid choice");
                    }

                    DataStore.Save(_library, DataFile);
                }
                catch (LibraryException ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }

        private void ShowMenu()
        {
            Console.WriteLine("\n===== Smart Library =====");
            Console.WriteLine("Now: " + _library.Now.ToString("yyyy-MM-dd"));
            Console.WriteLine("1) Add branch");
            Console.WriteLine("2) Add printed book");
            Console.WriteLine("3) Add e-book / audiobook");
            Console.WriteLine("4) Register member");
            Console.WriteLine("5) Borrow");
            Console.WriteLine("6) Return");
            Console.WriteLine("7) Reserve");
            Console.WriteLine("8) Search / list items");
            Console.WriteLine("9) Monthly report");
            Console.WriteLine("10) Move time forward (testing)");
            Console.WriteLine("11) Pay fine");
            Console.WriteLine("12) Move a copy to another branch");
            Console.WriteLine("13) Remove item");
            Console.WriteLine("0) Exit");
        }

        private void AddBranch()
        {
            string name = ReadText("Branch name: ");
            _library.Catalog.AddBranch(new Branch(name));
            Console.WriteLine("Branch added");
        }

        private void AddPrintedBook()
        {
            string title = ReadText("Title: ");
            string author = ReadText("Author: ");
            string category = ReadText("Category: ");
            string isbn = ReadText("ISBN: ");
            string branchName = ReadText("Branch name: ");
            int copies = ReadInt("Number of copies: ");

            if (copies < 1)
                throw new LibraryException("Copies must be at least 1");

            Branch branch = _library.Catalog.FindBranch(branchName);
            PrintedBook book = new PrintedBook(title, author, category, isbn);
            _library.Catalog.AddItem(book);

            for (int i = 0; i < copies; i++)
            {
                BookCopy copy = new BookCopy(book, branch);
                _library.Catalog.AddCopy(copy);
            }
            Console.WriteLine("Added: " + book);
        }

        private void AddDigitalItem()
        {
            string title = ReadText("Title: ");
            string author = ReadText("Author: ");
            string category = ReadText("Category: ");
            int licenses = ReadInt("Number of licenses: ");
            Console.WriteLine("1) E-book  2) Audiobook");
            int type = ReadInt("Type: ");

            LibraryItem item;
            if (type == 1)
                item = new EBook(title, author, category, licenses);
            else if (type == 2)
                item = new AudioBook(title, author, category, licenses);
            else
                throw new LibraryException("Invalid type");

            _library.Catalog.AddItem(item);
            Console.WriteLine("Added: " + item);
        }

        private void RegisterMember()
        {
            string name = ReadText("Member name: ");
            Console.WriteLine("1) Student  2) Standard  3) Premium");
            int type = ReadInt("Type: ");

            Member member;
            if (type == 1)
                member = new StudentMember(name);
            else if (type == 2)
                member = new StandardMember(name);
            else if (type == 3)
                member = new PremiumMember(name);
            else
                throw new LibraryException("Invalid member type");

            _library.Registry.Add(member);
            Console.WriteLine("Registered: " + member);
        }

        private void Borrow()
        {
            int memberId = ReadInt("Member id: ");
            int itemId = ReadInt("Item id: ");
            Loan loan = _library.BorrowItem(memberId, itemId);
            Console.WriteLine("Done: " + loan);
        }

        private void Return()
        {
            int loanId = ReadInt("Loan id: ");
            Reservation? ready = _library.ReturnItem(loanId);
            Console.WriteLine("Returned");

            if (ready != null)
                Console.WriteLine("Notify: " + ready);
        }

        private void Reserve()
        {
            int memberId = ReadInt("Member id: ");
            int itemId = ReadInt("Item id: ");
            Reservation reservation = _library.ReserveItem(memberId, itemId);
            Console.WriteLine("Reserved: " + reservation);
        }

        private void SearchItems()
        {
            Console.Write("Keyword (empty = all): ");
            string? keyword = Console.ReadLine();

            List<LibraryItem> results;
            if (string.IsNullOrWhiteSpace(keyword))
                results = _library.Catalog.GetAllItems();
            else
                results = _library.Catalog.Search(keyword);

            if (results.Count == 0)
                Console.WriteLine("No items found");

            for (int i = 0; i < results.Count; i++)
            {
                string state = results[i].IsAvailable() ? "[available]" : "[not available]";
                Console.WriteLine(results[i] + " " + state);
            }
        }

        private void MoveTime()
        {
            int days = ReadInt("Days to move forward: ");
            _library.AdvanceDays(days);
            Console.WriteLine("Now: " + _library.Now.ToString("yyyy-MM-dd"));
        }

        private string ReadText(string prompt)
        {
            Console.Write(prompt);
            string? text = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(text))
                throw new LibraryException("Input can't be empty");
            if (text.Contains('|'))
                throw new LibraryException("The character | is not allowed");
            return text;
        }

        private int ReadInt(string prompt)
        {
            Console.Write(prompt);
            string? text = Console.ReadLine();
            int value;
            if (!int.TryParse(text, out value))
                throw new LibraryException("Please enter a valid number");
            return value;
        }

        private void PayFine()
        {
            int memberId = ReadInt("Member id: ");
            decimal amount = ReadDecimal("Amount: ");
            _library.PayFine(memberId, amount);
            Console.WriteLine("Paid");
        }

        private decimal ReadDecimal(string prompt)
        {
            Console.Write(prompt);
            string? text = Console.ReadLine();
            decimal value;
            if (!decimal.TryParse(text, out value))
                throw new LibraryException("Please enter a valid amount");
            return value;
        }

        private void MoveCopy()
        {
            int bookId = ReadInt("Book id: ");
            LibraryItem item = _library.Catalog.FindById(bookId);

            if (!(item is PrintedBook))
                throw new LibraryException("Only printed books have copies");

            List<BookCopy> copies = _library.GetCopiesOf(bookId);
            for (int i = 0; i < copies.Count; i++)
                Console.WriteLine(copies[i]);

            int copyId = ReadInt("Copy id: ");
            string branchName = ReadText("Move to branch: ");
            _library.MoveCopy(copyId, branchName);
            Console.WriteLine("Copy moved");
        }

        private void RemoveItem()
        {
            int itemId = ReadInt("Item id: ");
            _library.RemoveItem(itemId);
            Console.WriteLine("Item removed");
        }
    }
}