using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GYMManagmentDAL.Entity
{
    public abstract class BaseEntity
    {
        public int Id { get; set; }
        public DateTime createdAt { get; set; }= DateTime.Now;
        public DateTime? updatedAt { get; set; }
    }
}
