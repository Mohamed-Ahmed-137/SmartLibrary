using System;
using System.Collections.Generic;
using System.Text;

namespace SmartLibrary.Items
{
    public class PrintedBook : PrintedItem
    {
        public PrintedBook(
            string title,
            string author,
            string category,
            string isbn
        ) : base(title, author, category, isbn)
        {
        }

        public override int GetLoanDays()
        {
            return 14;
        }

        public override string ToString()
        {
            return $"{base.ToString()} | ISBN: {ISBN}";
        }
    }
}
