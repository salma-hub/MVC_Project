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
    internal class TrainerReporsitory : ITrainerReporsitory
    {
        private readonly GymDbContext _context;
        public TrainerReporsitory(GymDbContext dbContext)
        {
            _context = dbContext;
        }


        public int addTrainer(Trainer trainer)
        {
            _context.Add(trainer);
            return _context.SaveChanges();

        }

        public int deleteTrainer(int Id)
        {
            var trainer = getById(Id);
            if (trainer != null)
            {
                _context.Remove(trainer);
                return _context.SaveChanges();
            }
            return 0;

        }

        public Trainer? getById(int Id) => _context.Trainers.Find(Id);


        public IEnumerable<Trainer> getTrainers() => _context.Trainers.ToList();
        public int updateTrainer(Trainer trainer)
        {
           
                _context.Update(trainer);
                return _context.SaveChanges();
            

        }


    }
}
