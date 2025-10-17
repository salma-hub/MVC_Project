using GYMManagmentDAL.Data.contexts;
using GYMManagmentDAL.Data.Reporsitories.Interfaces;
using GYMManagmentDAL.Entity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GYMManagmentDAL.Data.Reporsitories.Classes
{
    public class SessionReporsitory :GenerciReporsitory<Session>, ISessionReporsitory
    {
       private readonly GymDbContext _context;
        public SessionReporsitory(GymDbContext dbContext):base(dbContext) {
            _context = dbContext;
        }

        public IEnumerable<Session> GetAllSessionsWithTrainerAndCategroies()
        {
            return _context.Sessions.Include(s => s.Trainer).
                Include(s => s.Category).ToList();
        }
        public int GetCountOfBookedSlote(int sessionId)
        {
            return _context.Bookings.Where(b => b.SessionId == sessionId).Count();
               
        }
        public Session GetSessionWithTrainerAndCategroies(int sessionId)
        {
           return _context.Sessions.Include(s => s.Trainer).
                Include(s => s.Category).FirstOrDefault(s=>s.Id==sessionId);
        }
    }
}
