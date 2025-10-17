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
    public class MemberShipReporsitory : IMemberShipReporsitory
    {
       private readonly GymDbContext _context;
        public MemberShipReporsitory(GymDbContext dbContext) {
            _context = dbContext;
        }


        public int addMemberShip(MemberShip memberShip)
        {
            _context.Add(memberShip);
            return _context.SaveChanges();
        
        }

        public int deleteMemberShip(int Id)
        {
            var memberShip = getById(Id);
            if (memberShip != null)
            {
                _context.Remove(memberShip);
                return _context.SaveChanges();
            }
            return 0;

        }

        public MemberShip? getById(int Id)=> _context.MemberShips.Find(Id);
        

        public IEnumerable<MemberShip> getMemberShips()=> _context.MemberShips.ToList();

     

        public int updateMemberShip(MemberShip memberShip)
        {
           
           _context.Update(memberShip);
                return _context.SaveChanges();
           

        }
    }
}
