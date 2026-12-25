using SmartLibrary.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartLibrary.Members
{
    public abstract class Member : ISearchable , IPayable
    {
        private static int _nextId = 1;
        internal static void SetNextId(int id)
        {
            if (id < 1)
                throw new LibraryException("Invalid id");
            _nextId = id;
        }

        private string _name = "";

        private decimal _amountDue;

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

        public decimal GetAmountDue() 
        {
            return _amountDue;
        }
        public void AddFine(decimal amount) 
        {
            if (amount <= 0)
                throw new LibraryException("Fine must be greater than zero");
            _amountDue += amount;
        }
        public void Pay(decimal amount) 
        {
            if (amount <= 0)
                throw new LibraryException("Payment must be greater than zero");
            if (amount > _amountDue)
                throw new LibraryException("You can't pay more than you owe");

            _amountDue -= amount;
        }
    }
}
