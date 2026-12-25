using SmartLibrary.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartLibrary.Members;

public class MemberRegistry
{
    private List<Member> _members = new List<Member>();

    public void Add(Member member) 
    {
        if(member == null) throw new LibraryException("You haven't entered a member");
        if (_members.Contains(member)) throw new LibraryException("This member is already added");
        _members.Add(member);
    }
    public Member FindById(int id) 
    {
        foreach (Member member in _members) 
        {
            if (member.Id == id) return member;
        }
        throw new LibraryException("There is no member with this ID");
    }

    public List<Member> GetMembersWithDebt()
    {
        List<Member> membersWithDebt = new List<Member>();

        foreach (Member member in _members)
        {
            if (member.GetAmountDue() > 0)
                membersWithDebt.Add(member);
        }
        return membersWithDebt;
    }

    public IReadOnlyList<Member> Members
    {
        get { return _members; }
    }

}
