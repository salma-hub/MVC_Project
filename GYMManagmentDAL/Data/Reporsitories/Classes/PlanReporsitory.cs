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
    internal class PlanReporsitory :GenerciReporsitory<Plan>, IPlanReporsitory
    {
       private readonly GymDbContext _context;
        public PlanReporsitory(GymDbContext dbContext):base(dbContext) {
            _context = dbContext;
        }


       
    }
}
