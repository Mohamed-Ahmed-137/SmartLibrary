using System;
using System.Collections.Generic;
using System.Text;

namespace SmartLibrary.Items
{
    public class AudioBook : DigitalItem
    {
        public AudioBook(
            string title,
            string author,
            string category,
            int totalLicenses
        ) : base(title, author, category, totalLicenses)
        {
        }

        public override int GetLoanDays()
        {
            return 7;
        }
    }
}
