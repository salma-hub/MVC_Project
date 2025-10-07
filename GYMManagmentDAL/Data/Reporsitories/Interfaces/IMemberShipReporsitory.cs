using GYMManagmentDAL.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GYMManagmentDAL.Data.Reporsitories.Interfaces
{
    public interface IMemberShipReporsitory
    {
        MemberShip? getById(int Id);

        IEnumerable<MemberShip> getMemberShips();
        int addMemberShip(MemberShip memberShip);
        int deleteMemberShip(int Id);
        int updateMemberShip(MemberShip memberShip);
    }
}
