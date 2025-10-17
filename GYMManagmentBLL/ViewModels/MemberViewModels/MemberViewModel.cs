using GYMManagmentDAL.Entity;
using GYMManagmentDAL.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GYMManagmentBLL.ViewModels.MemberViewModels
{
    public class MemberViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string? Photo { get; set; }
        public string DateOfBirth { get; set; } = null!;
        public string Gender { get; set; }=null!;
        public string? Address { get; set; } = null;
        public string planName { get; set; } = null!;
        public string memberShipStartDate { get; set; } = null!;
        public string memberShipEndDate { get; set; } = null!;
    }
}
