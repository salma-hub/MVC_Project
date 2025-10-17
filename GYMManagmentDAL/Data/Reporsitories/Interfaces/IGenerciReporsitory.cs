using GYMManagmentDAL.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GYMManagmentDAL.Data.Reporsitories.Interfaces
{
    public interface IGenerciReporsitory<TEntity> where TEntity : BaseEntity
    {
        TEntity? getById(int Id);
        IEnumerable<TEntity> getAll(Func<TEntity,bool>? cond=null);
        void add(TEntity entity);
        void delete(TEntity entity);
        void update(TEntity entity);
    }
}
