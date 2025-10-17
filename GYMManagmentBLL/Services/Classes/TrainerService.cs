using GYMManagmentBLL.Services.Interfaces;
using GYMManagmentBLL.ViewModels.TrainerViewModels;
using GYMManagmentDAL.Data.Reporsitories.Interfaces;
using GYMManagmentDAL.Entity;


namespace GYMManagmentBLL.Services.Classes
{
    public class TrainerService: ITrainerService
    {
        private readonly IUnitOfWorking _unitOfWorking;
        public TrainerService(IUnitOfWorking unitOfWorking) { 
            _unitOfWorking = unitOfWorking;
        }

        public bool CreateTrainer(createTrainerViewModel model)
        {
            try
            {

                if (model == null)
                return false;
            if (isEmailExisit(model.Email))
                return false;

            if (isPhoneExisit(model.Phone))
                return false;
        
            var trainer = new Trainer
            {
                Name = model.Name,
                Phone = model.Phone,
                Email = model.Email,
                DateOfBirth = model.DateOfBirth,
                Gender = model.Gender,
                Specialties = model.Specialties,
                Address = new Address
                {
                    BuildingNo = model.BuildingNo,
                    City = model.city,
                    Street = model.street

                }
            };

            _unitOfWorking.getRepository<Trainer>().add(trainer);
                _unitOfWorking.saveChanges();
                return true;

        }
            catch {
            return false;
            }
         
        }


        public bool deleteTrainer(Trainer trainer)
        {
           var trainerToDelete= _unitOfWorking.getRepository<Trainer>().getById(trainer.Id);
            if(trainerToDelete != null)
            {
                var sessions = _unitOfWorking.getRepository<Session>().getAll(x => x.TrainerId == trainerToDelete.Id && x.StartDate >DateTime.Now);
               if(sessions.Any())
                {
                    return false;
                }
                foreach (var session in sessions)
                {
                  
                    _unitOfWorking.getRepository<Session>().delete(session);
                }
                _unitOfWorking.getRepository<Trainer>().delete(trainerToDelete);
                _unitOfWorking.saveChanges();
                return true;
            }
            return false;
        }

        public Trainer2Update GetTrainer2Update(int trainerId)
        {
            var trainer = _unitOfWorking.getRepository<Trainer>().getById(trainerId);
            if (trainer != null)
                return new Trainer2Update
                {
                    Name = trainer.Name,
                    Phone = trainer.Phone,
                    Email = trainer.Email,
                    Specialization = trainer.Specialties

                };
            return null;
        }

        public TrainerViewModel? GetTrainerDetails(int trainerId)
        {
          var trainer=_unitOfWorking.getRepository<Trainer>().getById(trainerId);
            if(trainer != null)
            {
                return new TrainerViewModel
                {
                  
                    Phone = trainer.Phone,
                    Email = trainer.Email,
                   DateOfBirth=trainer.DateOfBirth.ToShortDateString(),
                   Address=formattedAddress(trainer.Address)
                };
            }
            return null;
        }

        public IEnumerable<TrainerViewModel> getTrainers()
        {
           var getTrainers = _unitOfWorking.getRepository<Trainer>().getAll() ?? [];
            if (getTrainers.Any())
            {
                return getTrainers.Select(trainer => new TrainerViewModel
                {
                    Name = trainer.Name,
                    Phone = trainer.Phone,
                    Email = trainer.Email,
                    Specialties =  trainer.Specialties.ToString()

                });
                 
            }
            return null;
        }

        public bool updateTrainer(int Id, Trainer2Update trainer2Update)
        {
           var trainer=_unitOfWorking.getRepository<Trainer>().getById(Id);
            if(trainer != null)
            {
            if (isEmailExisit(trainer.Email))
                return false;

            if (isPhoneExisit(trainer.Phone))
                return false;
                var updateTrainer = new Trainer
                {

                    Name = trainer2Update.Name,
                    Phone = trainer2Update.Phone,
                    Email = trainer2Update.Email,
                    Specialties =trainer2Update.Specialization,

                    updatedAt = DateTime.Now,
                    Address = new Address
                    {
                        BuildingNo = trainer2Update.BuildingNo,
                        City = trainer2Update.city,
                        Street = trainer2Update.street

                    } };
                  _unitOfWorking.getRepository<Trainer>().update(trainer);
                _unitOfWorking.saveChanges();
                return true;
            };
                return false;
        }
        #region helper Methods
        string formattedAddress(Address address)
        {
            if (address != null)
            {
                return $"{address.BuildingNo}, {address.Street},  {address.City}";
            }
            return "N/A";
        }
        bool isEmailExisit(string email)
        {
            var isExisitMember = _unitOfWorking.getRepository<Member>().getAll(x => x.Email == email);

            return isExisitMember is not null;
        }
        bool isPhoneExisit(string phone)
        {
            var isExisitMember = _unitOfWorking.getRepository<Member>().getAll(x => x.Phone == phone);

            return isExisitMember is not null;
        }

        #endregion
    }
}
