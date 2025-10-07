using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace GYMManagmentDAL.Entity
{
    public class Member:GymUser
    {
        public string? Photo { get; set; }
        public HealthRecord HealthRecord { get; set; }
        public ICollection<MemberShip> MemberPlans { get; set; } = null!;
        public ICollection<Booking> MemberSessions{ get; set; } = null!;

    }
}
