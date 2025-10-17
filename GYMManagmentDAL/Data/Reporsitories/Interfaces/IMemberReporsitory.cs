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

        IEnumerable<Session> getMemberSessions(int Id);
      
    }
}
