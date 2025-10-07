using GYMManagmentDAL.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GYMManagmentDAL.Data.Reporsitories.Interfaces
{
    public interface ITrainerReporsitory
    {
        Trainer? getById(int Id);

        IEnumerable<Trainer> getTrainers();
        int addTrainer(Trainer trainer);
        int updateTrainer(Trainer trainer);
        int deleteTrainer(int Id);

    }
}
