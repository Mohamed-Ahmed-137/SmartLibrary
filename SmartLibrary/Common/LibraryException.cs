using System;
using System.Collections.Generic;
using System.Text;

namespace SmartLibrary.Common
{
    public class LibraryException : Exception
    {
        public LibraryException(string message) : base(message)
        {
        }
    }
}
