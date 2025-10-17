using GYMManagmentDAL.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GYMManagmentDAL.Data.Reporsitories.Interfaces
{
    public interface IUnitOfWorking
    {
        IGenerciReporsitory<TEntity> getRepository<TEntity>() where TEntity : BaseEntity;
        ISessionReporsitory SessionReporsitory { get; set; }
        int saveChanges();
    }
}
