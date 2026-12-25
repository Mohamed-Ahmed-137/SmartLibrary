using SmartLibrary.Branchs;
using SmartLibrary.Common;

namespace SmartLibrary.Items
{
    public class CatalogService
    {
        private List<LibraryItem> _items = new List<LibraryItem>();

        private List<Branch> _branches = new List<Branch>();

        public void AddBranch(Branch branch)
        {
            if (branch == null)
                throw new LibraryException("Branch cannot be null");

            if (_branches.Contains(branch))
                throw new LibraryException("Branch already exists");

            _branches.Add(branch);
        }

        public void AddItem(LibraryItem item)
        {
            if (item == null)
                throw new LibraryException("Item cannot be null");

            if (_items.Contains(item))
                throw new LibraryException("Item already exists");

            _items.Add(item);
        }

        public void RemoveItem(int itemId)
        {
            LibraryItem? item = _items.FirstOrDefault(x => x.Id == itemId);

            if (item == null)
                throw new LibraryException("Item not found");

            if (item is PrintedBook)
            {
                bool hasCopies = _branches.Any(
                    branch => branch.Copies.Any(copy => copy.Book.Id == itemId)
                );

                if (hasCopies)
                    throw new LibraryException("Remove all copies before removing this book");
            }

            if (item is DigitalItem digitalItem)
            {
                if (digitalItem.AvailableLicenses != digitalItem.TotalLicenses)
                    throw new LibraryException("Cannot remove a borrowed digital item");
            }

            _items.Remove(item);
        }

        public List<LibraryItem> Search(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                throw new LibraryException("Search keyword cannot be empty");

            return _items.Where(item => item.Matches(keyword)).ToList();
        }
        public void AddCopy(BookCopy copy)
        {
            if (copy == null)
                throw new LibraryException("Copy cannot be null");

            if (!_items.Contains(copy.Book))
                throw new LibraryException("Book is not in the catalog");

            if (!_branches.Contains(copy.CurrentBranch))
                throw new LibraryException("Branch is not in the catalog");

            copy.CurrentBranch.AddCopy(copy);
        }

        public void MoveCopy(BookCopy copy, Branch destination)
        {
            if (copy == null || destination == null)
                throw new LibraryException("Invalid copy or destination");

            if (!_branches.Contains(destination))
                throw new LibraryException("Destination branch not found");

            Branch source = copy.CurrentBranch;

            if (!_branches.Contains(source) || !source.Copies.Contains(copy))
                throw new LibraryException("Copy not found in its current branch");

            if (copy.Status != CopyStatus.Available)
                throw new LibraryException("Only available copies can be moved");

            source.RemoveCopy(copy);
            copy.ChangeBranch(destination);
            destination.AddCopy(copy);
        }
        public void RemoveCopy(BookCopy copy)
        {
            if (copy == null)
                throw new LibraryException("Copy cannot be null");

            Branch branch = copy.CurrentBranch;

            if (!branch.Copies.Contains(copy))
                throw new LibraryException("Copy not found");

            if (copy.Status != CopyStatus.Available)
                throw new LibraryException("Cannot remove a borrowed or reserved copy");

            branch.RemoveCopy(copy);
            copy.Book.UnregisterCopy(copy);
        }

        public void RemoveBranch(Branch branch)
        {
            if (branch == null)
                throw new LibraryException("Branch cannot be null");

            if (!_branches.Contains(branch))
                throw new LibraryException("Branch not found");

            if (branch.Copies.Count > 0)
                throw new LibraryException("Cannot remove a branch that has copies");

            _branches.Remove(branch);
        }

        public List<BookCopy> SearchByBranch(string branchName)
        {
            if (string.IsNullOrWhiteSpace(branchName))
                throw new LibraryException("Branch name cannot be empty");

            Branch? branch = _branches.FirstOrDefault(
             b => b.Name.Equals(branchName, StringComparison.OrdinalIgnoreCase)
             );

            if (branch == null)
                throw new LibraryException("Branch not found");

            return branch.Copies.ToList();
        }

        public LibraryItem FindById(int id)
        {
            for (int i = 0; i < _items.Count; i++)
            {
                if (_items[i].Id == id)
                    return _items[i];
            }
            throw new LibraryException("Item not found");
        }

        public List<LibraryItem> GetAllItems()
        {
            return new List<LibraryItem>(_items);
        }

        public Branch FindBranch(string name)
        {
            for (int i = 0; i < _branches.Count; i++)
            {
                if (_branches[i].Name.ToLower() == name.ToLower())
                    return _branches[i];
            }
            throw new LibraryException("Branch not found");
        }
        public List<Branch> GetAllBranches()
        {
            return new List<Branch>(_branches);
        }
    }
}

