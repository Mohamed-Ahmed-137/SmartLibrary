using SmartLibrary.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartLibrary.Members;

public class PremiumMember : Member
{
    public PremiumMember(string name) :base(name , MemberType.Premium)
    {
        
    }
    public override int GetMaxLoans()
    {
        return 10;
    }
}
