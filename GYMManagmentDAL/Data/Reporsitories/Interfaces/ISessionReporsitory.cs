using GYMManagmentDAL.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GYMManagmentDAL.Data.Reporsitories.Interfaces
{
    public interface ISessionReporsitory:IGenerciReporsitory<Session>
    {
      IEnumerable<Session> GetAllSessionsWithTrainerAndCategroies();
        int GetCountOfBookedSlote(int sessionId);
        Session  GetSessionWithTrainerAndCategroies(int sessionId);
    }
}
