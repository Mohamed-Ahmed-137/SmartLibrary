using System;
using System.Collections.Generic;
using System.Text;
using SmartLibrary.Common;
using SmartLibrary.Branchs;


namespace SmartLibrary.Items
{
    public class BookCopy
    {
        private static int _nextId = 1;

        internal static void SetNextId(int id)
        {
            if (id < 1)
                throw new LibraryException("Invalid id");
            _nextId = id;
        }

        public int Id { get; }

        public PrintedBook Book { get; }

        public Branch CurrentBranch { get; private set; }

        public CopyStatus Status { get; private set; }

        public BookCopy(PrintedBook book, Branch branch)
        {
            if (book == null)
                throw new LibraryException("Book cannot be null");

            if (branch == null)
                throw new LibraryException("Branch cannot be null");

            Id = _nextId;
            _nextId++;

            Book = book;
            CurrentBranch = branch;
            Status = CopyStatus.Available;

            book.RegisterCopy(this);
        }

        public void ChangeStatus(CopyStatus newStatus)
        {
            if (!System.Enum.IsDefined(typeof(CopyStatus), newStatus))
                throw new LibraryException("Invalid copy status");

            Status = newStatus;
        }

        public void ChangeBranch(Branch newBranch)
        {
            if (newBranch == null)
                throw new LibraryException("Branch cannot be null");

            if (Status != CopyStatus.Available)
                throw new LibraryException("Only available copies can be moved");

            CurrentBranch = newBranch;
        }

        public override string ToString()
        {
            return $"Copy ID: {Id} | {Book.Title} | Branch: {CurrentBranch.Name} | Status: {Status}";
        }
    }
}
