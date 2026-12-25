using SmartLibrary.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartLibrary.Members;

public class StandardMember : Member
{
    public StandardMember(string name) : base(name, MemberType.Standard)
    {

    }
    public override int GetMaxLoans()
    {
        return 5;
    }
}
