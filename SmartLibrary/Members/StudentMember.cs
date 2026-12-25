using SmartLibrary.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartLibrary.Members;

public class StudentMember : Member
{
    public StudentMember(string name) : base(name, MemberType.Student)
    {
    }

    public override int GetMaxLoans()
    {
        return 3;
    }
}
