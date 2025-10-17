using GYMManagmentBLL.Services.Interfaces;
using GYMManagmentBLL.ViewModels.AnalyticsViewModels;
using GYMManagmentDAL.Data.Reporsitories.Classes;
using GYMManagmentDAL.Data.Reporsitories.Interfaces;
using GYMManagmentDAL.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace GYMManagmentBLL.Services.Classes
{
    public class AnalyticsService : IAnaylticsService
    {

        private readonly IUnitOfWorking _unitOfWorking;
        public AnalyticsService(IUnitOfWorking unitOfWorking)
        {

            _unitOfWorking = unitOfWorking;

        }
        public AnalyticsViewModel GetAnalytics()
        {
            var result = new AnalyticsViewModel


            {
                ActiveMembers = _unitOfWorking.getRepository<MemberShip>().getAll(x => x.status == "Active").Count(),
                TotalMembers = _unitOfWorking.getRepository<Member>().getAll().Count(),
                TotalTrainers = _unitOfWorking.getRepository<Trainer>().getAll().Count(),
                UpcomingSessions = _unitOfWorking.getRepository<Session>().getAll(x => x.StartDate > DateTime.Now).Count(),
                OngoingSessions = _unitOfWorking.getRepository<Session>().getAll(x => x.StartDate <= DateTime.Now && x.EndDate > DateTime.Now).Count(),
                CompletedSessions = _unitOfWorking.getRepository<Session>().getAll(x => x.EndDate < DateTime.Now).Count(),

            };
            return result;
        }

      
    }

}
