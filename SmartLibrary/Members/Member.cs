using SmartLibrary.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartLibrary.Members
{
    public abstract class Member : ISearchable
    {
        private static int _nextId = 1;

        private string _name = "";

        public int Id { get; }

        public MemberType Type { get; }

        public string Name
        {
            get { return _name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new LibraryException("can't be empty");
                _name = value;
            }
        }

        protected Member(string name, MemberType type)
        {
            Id = _nextId;
            _nextId++;
            Name = name;
            Type = type;
        }

        public abstract int GetMaxLoans();

        public override string ToString()
        {
            return $"[{Id}] {Name} ({Type})";
        }

        public bool Matches(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return false;

            return Name.Contains(keyword, StringComparison.OrdinalIgnoreCase);
        }
    }
}
