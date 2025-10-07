using GYMManagmentDAL.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GYMManagmentDAL.Data.Reporsitories.Interfaces
{
    public interface IPlanReporsitory
    {
        Plan? getById(int Id);

        IEnumerable<Plan> getPlans();
        int addPlan(Plan plan);
        int deletePlan(int Id);
        int updatePlan(Plan plan);
    }
}
