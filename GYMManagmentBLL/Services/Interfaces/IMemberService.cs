using GYMManagmentBLL.ViewModels.MemberViewModels;
using GYMManagmentDAL.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace GYMManagmentBLL.Services.Interfaces
{
    public interface IMemberService
    {
        IEnumerable<MemberViewModel> GetMembers();
        bool CreateMember(AnalyticsViewModel model);
        bool UpdateMember(int  memberId, Member2Update model);
        bool DeleteMember(int memberId);

        MemberViewModel? GetMemberDetails(int memberId);
        HealthRecord? GetMemberHealthRecordDetails(int memberId);
        Member2Update GetMember2Update(int memberId);
    }
}