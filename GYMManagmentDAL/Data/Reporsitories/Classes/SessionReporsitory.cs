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
    internal class SessionReporsitory : ISessionReporsitory
    {
       private readonly GymDbContext _context;
        public SessionReporsitory(GymDbContext dbContext) {
            _context = dbContext;
        }


        public int addSession(Session session)
        {
            _context.Add(session);
            return _context.SaveChanges();
        
        }

        public int deleteSession(int Id)
        {
            var session = getById(Id);
            if (session != null)
            {
                _context.Remove(session);
                return _context.SaveChanges();
            }
            return 0;

        }

        public Session? getById(int Id)=> _context.Sessions.Find(Id);
        

        public IEnumerable<Session> getSessions()=> _context.Sessions.ToList();

     

        public int updateSession(Session session)
        {
           
           _context.Update(session);
                return _context.SaveChanges();
           

        }
    }
}
