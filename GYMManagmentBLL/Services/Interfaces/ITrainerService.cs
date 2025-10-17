using GYMManagmentBLL.ViewModels.MemberViewModels;
using GYMManagmentBLL.ViewModels.TrainerViewModels;
using GYMManagmentDAL.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GYMManagmentBLL.Services.Interfaces
{
    public interface ITrainerService
    {
        IEnumerable<TrainerViewModel> getTrainers();
        TrainerViewModel? GetTrainerDetails(int trainerId);
        bool CreateTrainer(createTrainerViewModel model);
        bool deleteTrainer(Trainer trainer);
        bool updateTrainer(int trainerId,Trainer2Update trainer2Update);
        Trainer2Update GetTrainer2Update(int trainerId);

    }
}
