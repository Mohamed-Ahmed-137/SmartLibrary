using System;
using System.Collections.Generic;
using System.Text;

namespace SmartLibrary.Common
{
    public interface ISearchable
    {
        bool Matches(string keyword);
    }

    public interface IPayable
    {
        decimal GetAmountDue();
    }

    public interface IReportable
    {
        string GetReportLine();
    }
}
