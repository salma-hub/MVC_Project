using GymManagementBLL.ViewModels.SessionViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GYMManagmentBLL.Services.Interfaces
{
    public  interface ISessionServices
    {
        IEnumerable<SessionViewModel> GetAllSessions();
        SessionViewModel? GetSessionById(int sessionId);
        bool CreateSession(CreateSessionViewModel model);
        bool UpdateSession(int sessionId, UpdateSessionViewModel model);
        bool RemoveSession(int sessionId);
        UpdateSessionViewModel? GetSessionForUpdate(int sessionId);
    }
}
