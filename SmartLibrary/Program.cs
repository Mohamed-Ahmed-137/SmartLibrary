using SmartLibrary.Common;
using SmartLibrary.Items;
using SmartLibrary.Members;

namespace SmartLibrary
{
    class TempItem : LibraryItem
    {
        public TempItem(string title, string author, string category)
            : base(title, author, category) { }

        public override int GetLoanDays() { return 14; }
    }

    class TempMember : Member
    {
        public TempMember(string name) : base(name, MemberType.Student) { }

        public override int GetMaxLoans() { return 3; }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            TempItem item = new TempItem("C# Basics", "Ali", "Programming");
            Console.WriteLine(item);
            Console.WriteLine("Loan Days: " + item.GetLoanDays());

            TempMember member = new TempMember("Sara");
            Console.WriteLine(member);
            Console.WriteLine("Max loan days: " + member.GetMaxLoans());

            try
            {
                TempItem bad = new TempItem("", "Ali", "Programming");
            }
            catch (LibraryException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}
