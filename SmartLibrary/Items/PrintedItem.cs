using System;
using System.Collections.Generic;
using System.Text;
using SmartLibrary.Common;

namespace SmartLibrary.Items
{
    public abstract class PrintedItem : LibraryItem
    {
        private string _isbn = "";

        public string ISBN
        {
            get { return _isbn; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new LibraryException("ISBN can't be empty");

                _isbn = value;
            }


        }
        protected PrintedItem(
            string title,
            string author,
            string category,
            string isbn
        ) : base(title, author, category)
        {
            ISBN = isbn;
        }
    }
}
