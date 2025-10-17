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
    public class MemberReporsitory : GenerciReporsitory<Member>, IMemberReporsitory
    {
       private readonly GymDbContext _context;

        public MemberReporsitory(GymDbContext dbContext) : base(dbContext)
        {
            _context= dbContext;
        }



        IEnumerable<Session> IMemberReporsitory.getMemberSessions(int Id)
        {
            return _context.Sessions.ToList();
        }
    }
}
