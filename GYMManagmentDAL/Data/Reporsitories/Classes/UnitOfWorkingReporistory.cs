using GYMManagmentDAL.Data.contexts;
using GYMManagmentDAL.Data.Reporsitories.Interfaces;
using GYMManagmentDAL.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GYMManagmentDAL.Data.Reporsitories.Classes
{
    public class UnitOfWorkingReporistory : IUnitOfWorking
    {
        private readonly GymDbContext _context;
        public ISessionReporsitory SessionReporsitory { get; set; }

        Dictionary<string, object> reporsotries = [];
        public UnitOfWorkingReporistory(GymDbContext dbContext, ISessionReporsitory sessionReporsitory) {
            _context = dbContext;
            SessionReporsitory = sessionReporsitory;
        }

      
        public IGenerciReporsitory<TEntity> getRepository<TEntity>() where TEntity : BaseEntity
        {
            string entityName=typeof(TEntity).Name;
            if(reporsotries.TryGetValue(entityName,out object? value))
            {
                return (IGenerciReporsitory<TEntity>)value;
            }
            var repository=new GenerciReporsitory<TEntity>(_context);
            reporsotries.Add(entityName,repository);
            return repository;
        }

        public int saveChanges()
        {
          return _context.SaveChanges();
        }
    }
}
