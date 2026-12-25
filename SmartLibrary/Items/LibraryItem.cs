using SmartLibrary.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartLibrary.Items
{
    public abstract class LibraryItem : ISearchable
    {
        private static int _nextId = 1;

        internal static void SetNextId(int id)
        {
            if (id < 1)
                throw new LibraryException("Invalid id");
            _nextId = id;
        }

        private string _title = "";
        private string _author = "";
        private string _category = "";

        public int Id { get; }

        public string Title
        {
            get { return _title; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new LibraryException("Title can't be empty");
                _title = value;
            }
        }

        public string Author
        {
            get { return _author; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new LibraryException("Author can't be empty");
                _author = value;
            }
        }

        public string Category
        {
            get { return _category; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new LibraryException("Category can't be empty");
                _category = value;
            }
        }

        protected LibraryItem(string title, string author, string category)
        {
            Id = _nextId;
            _nextId++;
            Title = title;
            Author = author;
            Category = category;
        }

        public abstract int GetLoanDays();

        public abstract bool IsAvailable();

        public abstract void TakeOne();

        public abstract void ReturnOne();

        public override string ToString()
        {
            return $"[{Id}] {Title} - {Author} ({Category})";
        }

        public bool Matches(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return false;

            return Title.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                || Author.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                || Category.Contains(keyword, StringComparison.OrdinalIgnoreCase);
        }
    }
}