using System;
using System.Collections.Generic;
using System.Text;

namespace SmartLibrary.Common
{
    public enum MemberType
    {
        Student,
        Standard,
        Premium
    }
    // Enum for the status of a copy of an item module 1
    public enum CopyStatus
    {
        Available,
        Borrowed,
        Reserved,
        InTransit
    }
}
