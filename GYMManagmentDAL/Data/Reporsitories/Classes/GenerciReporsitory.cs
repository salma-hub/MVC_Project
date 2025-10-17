using GYMManagmentDAL.Data.contexts;
using GYMManagmentDAL.Data.Reporsitories.Interfaces;
using GYMManagmentDAL.Entity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace GYMManagmentDAL.Data.Reporsitories.Classes
{
    public class GenerciReporsitory<TEntity> : IGenerciReporsitory<TEntity> where TEntity : BaseEntity
    {
        private readonly GymDbContext _context;
        public GenerciReporsitory(GymDbContext dbContext)
        {
            _context = dbContext;
        }


        public void add(TEntity entity)
        {
            _context.Add(entity);
             
        }

        public void delete(TEntity entity)
        {
        _context.Remove(entity);
         
        }

        public IEnumerable<TEntity> getAll(Func<TEntity, bool>? cond = null)
        {
            if(cond != null)
            {
                return _context.Set<TEntity>().AsNoTracking().Where(cond).ToList();
            }
            return _context.Set<TEntity>().ToList();
        }

        public TEntity? getById(int Id)
        {
            return _context.Set<TEntity>().Find(Id);
        }

        public void update(TEntity entity)
        {

            _context.Update(entity);
            


        }
    }
}
