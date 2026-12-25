using System;
using System.Collections.Generic;
using System.Text;
using SmartLibrary.Common;
using SmartLibrary.Items;

namespace SmartLibrary.Branchs
{

    public class Branch
    {
        private static int _nextId = 1;
        internal static void SetNextId(int id)
        {
            if (id < 1)
                throw new LibraryException("Invalid id");
            _nextId = id;
        }
        private string _name = "";

        private List<BookCopy> _copies = new List<BookCopy>();

        public int Id { get; }

        public string Name
        {
            get { return _name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new LibraryException("Branch name cannot be empty");

                _name = value;
            }
        }

        public IReadOnlyList<BookCopy> Copies
        {
            get { return _copies; }
        }

        public Branch(string name)
        {
            Id = _nextId;
            _nextId++;

            Name = name;
        }

        public void AddCopy(BookCopy copy)
        {
            if (copy == null)
                throw new LibraryException("Copy cannot be null");

            if (_copies.Contains(copy))
                throw new LibraryException("Copy already exists in this branch");

            if (copy.CurrentBranch != this)
                throw new LibraryException("Copy belongs to another branch");

            _copies.Add(copy);
        }

        public void RemoveCopy(BookCopy copy)
        {
            if (copy == null || !_copies.Contains(copy))
                throw new LibraryException("Copy not found in this branch");

            if (copy.Status != CopyStatus.Available)
                throw new LibraryException("Cannot remove a borrowed or reserved copy");

            _copies.Remove(copy);
        }

        public override string ToString()
        {
            return $"Branch ID: {Id} | Name: {Name} | Copies: {_copies.Count}";
        }
    }
}
