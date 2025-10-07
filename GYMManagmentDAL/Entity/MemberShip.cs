using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GYMManagmentDAL.Entity
{
    public class MemberShip:BaseEntity
    {
        public DateTime EndDate { get; set; }
        public string status { get {
                if (EndDate >= DateTime.Now)
                    return "Active";
                else
                    return "Expired";
            } }
        public int MemberId { get; set; }
        public Member Member { get; set; }

        public int PlanId { get; set; }
        public Plan Plan{ get; set; }
   


    }
}
