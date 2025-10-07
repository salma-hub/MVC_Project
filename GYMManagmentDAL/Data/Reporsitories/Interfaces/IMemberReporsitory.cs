using GYMManagmentDAL.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GYMManagmentDAL.Data.Reporsitories.Interfaces
{
    public interface IMemberReporsitory
    {
        Member? getById(int Id);

        IEnumerable<Member> getMembers();
        int addMember(Member member);
        int deleteMember(int Id);
        int updateMember(Member member);
    }
}
