using System;
using System.Collections.Generic;
using System.Text;
using SmartLibrary.Common;

namespace SmartLibrary.Items
{
    public abstract class DigitalItem : LibraryItem
    {
        private int _totalLicenses;
        private int _availableLicenses;

        public int TotalLicenses
        {
            get { return _totalLicenses; }
        }

        public int AvailableLicenses
        {
            get { return _availableLicenses; }
        }

        protected DigitalItem(
            string title,
            string author,
            string category,
            int totalLicenses
        ) : base(title, author, category)
        {
            if (totalLicenses <= 0)
                throw new LibraryException("Licenses must be greater than zero");

            _totalLicenses = totalLicenses;
            _availableLicenses = totalLicenses;
        }

        public bool HasAvailableLicense()
        {
            return _availableLicenses > 0;
        }

        public void BorrowLicense()
        {
            if (!HasAvailableLicense())
                throw new LibraryException("No available licenses");

            _availableLicenses--;
        }

        public void ReturnLicense()
        {
            if (_availableLicenses >= _totalLicenses)
                throw new LibraryException("All licenses are already available");

            _availableLicenses++;
        }

        public override bool IsAvailable()
        {
            return HasAvailableLicense();
        }

        public override void TakeOne()
        {
            BorrowLicense();
        }

        public override void ReturnOne()
        {
            ReturnLicense();
        }

        public override string ToString()
        {
            return $"{base.ToString()} | Available Licenses: {_availableLicenses}/{_totalLicenses}";
        }
    }
}