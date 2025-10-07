using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GYMManagmentDAL.Enum;
namespace GYMManagmentDAL.Entity
{
    public class Trainer:GymUser
    {
        public Enum.Specialties Specialties { get; set; }
        public ICollection<Session> Sessions { get; set; } = null!;
    }
}
