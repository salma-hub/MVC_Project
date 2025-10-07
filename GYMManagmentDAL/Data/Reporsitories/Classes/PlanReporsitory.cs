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
    internal class PlanReporsitory : IPlanReporsitory
    {
       private readonly GymDbContext _context;
        public PlanReporsitory(GymDbContext dbContext) {
            _context = dbContext;
        }


        public int addPlan(Plan plan)
        {
            _context.Add(plan);
            return _context.SaveChanges();
        
        }

        public int deletePlan(int Id)
        {
            var plan = getById(Id);
            if (plan != null)
            {
                _context.Remove(plan);
                return _context.SaveChanges();
            }
            return 0;

        }

        public Plan? getById(int Id)=> _context.Plans.Find(Id);
        

        public IEnumerable<Plan> getPlans()=> _context.Plans.ToList();

     

        public int updatePlan(Plan plan)
        {
           
           _context.Update(plan);
                return _context.SaveChanges();
           

        }
    }
}
