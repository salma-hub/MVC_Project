using GYMManagmentDAL.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GYMManagmentDAL.Data.Reporsitories.Interfaces
{
    public interface ISessionReporsitory
    {
        Session? getById(int Id);

        IEnumerable<Session> getSessions();
        int addSession(Session session);
        int deleteSession(int Id);
        int updateSession(Session session);
    }
}
