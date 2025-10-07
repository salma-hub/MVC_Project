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
    internal class MemberReporsitory : IMemberReporsitory
    {
       private readonly GymDbContext _context;
        public MemberReporsitory(GymDbContext dbContext) {
            _context = dbContext;
        }


        public int addMember(Member member)
        {
            _context.Add(member);
            return _context.SaveChanges();
        
        }

        public int deleteMember(int Id)
        {
            var member = getById(Id);
            if (member != null)
            {
                _context.Remove(member);
                return _context.SaveChanges();
            }
            return 0;

        }

        public Member? getById(int Id)=> _context.Members.Find(Id);
        

        public IEnumerable<Member> getMembers()=> _context.Members.ToList();

     

        public int updateMember(Member member)
        {
           
           _context.Update(member);
                return _context.SaveChanges();
           

        }
    }
}
