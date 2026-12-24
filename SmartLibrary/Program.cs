using SmartLibrary.Branchs;
using SmartLibrary.Common;
using SmartLibrary.Items;
using SmartLibrary.Members;

namespace SmartLibrary
{
    //class TempItem : LibraryItem
    //{
    //    public TempItem(string title, string author, string category)
    //        : base(title, author, category) { }

    //    public override int GetLoanDays() { return 14; }
    //}

    //class TempMember : Member
    //{
    //    public TempMember(string name) : base(name, MemberType.Student) { }

    //    public override int GetMaxLoans() { return 3; }
    //}
    internal class Program
    {
        static void Main(string[] args)
        {
            //TempItem item = new TempItem("C# Basics", "Ali", "Programming");
            //Console.WriteLine(item);
            //Console.WriteLine("Loan Days: " + item.GetLoanDays());

            //TempMember member = new TempMember("Sara");
            //Console.WriteLine(member);
            //Console.WriteLine("Max loan days: " + member.GetMaxLoans());

            //try
            //{
            //    TempItem bad = new TempItem("", "Ali", "Programming");
            //}
            //catch (LibraryException ex)
            //{
            //    Console.WriteLine("Error: " + ex.Message);
            //}

            //test  module 1

            var catalog = new CatalogService();

            // Create branches
            var branch1 = new Branch("Cairo");
            var branch2 = new Branch("Alexandria");

            // Add branches to catalog
            catalog.AddBranch(branch1);
            catalog.AddBranch(branch2);

            // Create a printed book
            var book = new PrintedBook(
                "Clean Code",
                "Robert Martin",
                "Programming",
                "12345"
            );

            // Add book to catalog
            catalog.AddItem(book);

            // Create two physical copies
            var copy1 = new BookCopy(book, branch1);
            var copy2 = new BookCopy(book, branch1);

            // Add copies to branch
            catalog.AddCopy(copy1);
            catalog.AddCopy(copy2);

            // Display branch information
            Console.WriteLine(branch1);
            Console.WriteLine(copy1);
            Console.WriteLine(copy2);

            // Move first copy to another branch
            catalog.MoveCopy(copy1, branch2);

            Console.WriteLine("\nAfter moving copy:");

            Console.WriteLine(branch1);
            Console.WriteLine(branch2);
            Console.WriteLine(copy1);
            Console.WriteLine("\nSearch Results:");

            var results = catalog.Search("clean");

            foreach (var bookResult in results)
            {
                Console.WriteLine(bookResult);
            }
            var ebook = new EBook(
             "C# Fundamentals",
               "John Smith",
                "Programming",
                       3);


            catalog.AddItem(ebook);

            Console.WriteLine("\nDigital Book:");
            Console.WriteLine(ebook);

            ebook.BorrowLicense();

            Console.WriteLine("\nAfter Borrowing:");
            Console.WriteLine(ebook);

            ebook.ReturnLicense();

            Console.WriteLine("\nAfter Returning:");
            Console.WriteLine(ebook);

            Console.WriteLine("\nTesting Digital Book Removal:");

            ebook.BorrowLicense();

            try
            {
                catalog.RemoveItem(ebook.Id);
            }
            catch (LibraryException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            ebook.ReturnLicense();

            catalog.RemoveItem(ebook.Id);

            Console.WriteLine("EBook removed successfully!");

            Console.WriteLine("\nTesting Polymorphism:");

            foreach (LibraryItem libraryItem in new List<LibraryItem>
            {

                 new PrintedBook("Book 1", "Author 1", "Programming", "111"),
                 new EBook("Book 2", "Author 2", "Programming", 3),
                new AudioBook("Book 3", "Author 3", "Programming", 2)
            })
            {
                Console.WriteLine(
                    $"{libraryItem.Title} - Loan Days: {libraryItem.GetLoanDays()}"
                );
            }
            // اختبار العقد الجديد
            var testBranch = new Branch("Giza");
            catalog.AddBranch(testBranch);
            var testBook = new PrintedBook("Test", "A", "Cat", "999");
            catalog.AddItem(testBook);
            var tc1 = new BookCopy(testBook, testBranch);
            var tc2 = new BookCopy(testBook, testBranch);
            catalog.AddCopy(tc1);
            catalog.AddCopy(tc2);

            Console.WriteLine("\n--- Contract test ---");
            Console.WriteLine(testBook.IsAvailable());          // True
            testBook.TakeOne();
            testBook.TakeOne();
            Console.WriteLine(testBook.IsAvailable());          // False
            try { testBook.TakeOne(); }
            catch (LibraryException ex) { Console.WriteLine("Error: " + ex.Message); }
            testBook.ReturnOne();
            Console.WriteLine(testBook.IsAvailable());          // True
            Console.WriteLine(catalog.FindById(testBook.Id).Title);   // Test

            LibraryItem generic = new AudioBook("Audio", "B", "Cat", 1);
            generic.TakeOne();
            Console.WriteLine(generic.IsAvailable());           // False

        }
    }
}
