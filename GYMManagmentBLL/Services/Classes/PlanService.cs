using GYMManagmentBLL.Services.Interfaces;
using GYMManagmentBLL.ViewModels.MemberViewModels;
using GYMManagmentBLL.ViewModels.PlanViewModels;
using GYMManagmentDAL.Data.Reporsitories.Interfaces;
using GYMManagmentDAL.Entity;
using System.Reflection.Metadata.Ecma335;


namespace GYMManagmentBLL.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IUnitOfWorking _unitOfWorking;
        public PlanService(IUnitOfWorking unitOfWorking)
        {
            _unitOfWorking = unitOfWorking;
        }

 

       public  bool Activate(int planId)
        {
            var plan = _unitOfWorking.getRepository<Plan>().getById(planId);
            if(plan == null || HasActiveMemberShip(planId)) 
             return false;

           plan.IsActive = !plan.IsActive;
            plan.updatedAt = DateTime.Now;
            _unitOfWorking.getRepository<Plan>().update(plan);
            _unitOfWorking.saveChanges();
            return true;
        }
      public   PlanViewModel? GetPlanById(int planId)
        {
            var plan = _unitOfWorking.getRepository<Plan>().getById(planId);
           if (plan != null)
                return new PlanViewModel
            {
Name = plan.Name,
                Description = plan.Description,
                Price = plan.Price,
                isActive=plan.IsActive
                };
            return null;
        }

        public UpdatePlanViewModel GetPlan2Update(int planId)
        {
            var plan = _unitOfWorking.getRepository<Plan>().getById(planId);
            if (plan != null || plan.IsActive==true)
                return new UpdatePlanViewModel
                {
                    PlanName = plan.Name,
                    Description = plan.Description,
                    Price = plan.Price,
                    DurationDays = plan.DurationDays,


                };
            return null;
        }

        public IEnumerable<PlanViewModel>  GetAllPlans()
        {
            var plans = _unitOfWorking.getRepository<Plan>().getAll();
            if (plans != null)
            {
                var planViewModels = plans.Select(plan => new PlanViewModel
                {

                    Description = plan.Description,
                    Price = plan.Price,
                    Name = plan.Name,
                    DurationInDays = plan.DurationDays

                });
                return planViewModels;
            }
            return null;
        }
   
        public bool UpdatePlan(int Id, UpdatePlanViewModel plan2Update)
        {
            var plan = _unitOfWorking.getRepository<Plan>().getById(Id);
            if (plan == null || HasActiveMemberShip(Id))
            {
            
                    return false;

                plan.Name = plan2Update.PlanName;
                plan.Description = plan2Update.Description;
                plan.DurationDays = plan2Update.DurationDays;
                plan.Price = plan2Update.Price;
                plan.updatedAt = DateTime.Now;
                _unitOfWorking.getRepository<Plan>().update(plan);
                _unitOfWorking.saveChanges();
                return true;
            }
            ;
            return false;
        }
        #region HelperMehtod
        bool HasActiveMemberShip(int planId)
        {
                       var activeMemberships = _unitOfWorking
                .getRepository<MemberShip>().getAll
                (m => m.PlanId == planId && m.status=="Active");
            return activeMemberships.Any();
        }
        #endregion
    }
}
