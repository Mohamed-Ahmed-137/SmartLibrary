using System;
using System.Collections.Generic;
using System.Text;
using SmartLibrary.Common;

namespace SmartLibrary.Items
{
    public class PrintedBook : PrintedItem
    {
        private List<BookCopy> _copies = new List<BookCopy>();

        public PrintedBook(
            string title,
            string author,
            string category,
            string isbn
        ) : base(title, author, category, isbn)
        {
        }

        public int CopiesCount
        {
            get { return _copies.Count; }
        }

        internal void RegisterCopy(BookCopy copy)
        {
            if (copy == null)
                throw new LibraryException("Copy cannot be null");

            _copies.Add(copy);
        }

        internal void UnregisterCopy(BookCopy copy)
        {
            _copies.Remove(copy);
        }

        public override int GetLoanDays()
        {
            return 14;
        }

        public override bool IsAvailable()
        {
            for (int i = 0; i < _copies.Count; i++)
            {
                if (_copies[i].Status == CopyStatus.Available)
                    return true;
            }
            return false;
        }

        public override void TakeOne()
        {
            for (int i = 0; i < _copies.Count; i++)
            {
                if (_copies[i].Status == CopyStatus.Available)
                {
                    _copies[i].ChangeStatus(CopyStatus.Borrowed);
                    return;
                }
            }
            throw new LibraryException("No available copies of this book");
        }

        public override void ReturnOne()
        {
            for (int i = 0; i < _copies.Count; i++)
            {
                if (_copies[i].Status == CopyStatus.Borrowed)
                {
                    _copies[i].ChangeStatus(CopyStatus.Available);
                    return;
                }
            }
            throw new LibraryException("No borrowed copies to return");
        }

        public override string ToString()
        {
            return $"{base.ToString()} | ISBN: {ISBN}";
        }
    }
}