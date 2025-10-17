using GYMManagmentBLL.ViewModels.PlanViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GYMManagmentBLL.Services.Interfaces
{
    public interface IPlanService
    {
        IEnumerable<PlanViewModel> GetAllPlans();
       // bool CreatePlan(PlanViewModel model);
        bool UpdatePlan(int planId, UpdatePlanViewModel model);
        UpdatePlanViewModel GetPlan2Update(int planId);

     //   bool DeletePlan(int planId);
        PlanViewModel? GetPlanById(int planId);
        bool Activate(int planId);

    }
}
