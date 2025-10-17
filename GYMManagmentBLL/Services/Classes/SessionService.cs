using AutoMapper;
using GymManagementBLL.ViewModels.SessionViewModels;
using GYMManagmentBLL.Services.Interfaces;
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
    public class SessionService : ISessionServices
    {
         
        private readonly IUnitOfWorking _unitOfWorking;
        private readonly IMapper _mapper;
        public SessionService (IUnitOfWorking unitOfWorking,IMapper mapper)
        {
            _unitOfWorking = unitOfWorking;
            _mapper = mapper;

        }
        public bool CreateSession(CreateSessionViewModel input)
        {
            if(!isTrainerExist(input.TrainerId) || !isCategoryrExist(input.CategoryId) || !isValidDateRange(input.StartDate,input.EndDate))
                return false;
            var mappedSession= _mapper.Map<CreateSessionViewModel,Session>(input);
            _unitOfWorking.getRepository<Session>().add(mappedSession);
            _unitOfWorking.saveChanges();
            return true;
        }

        public bool RemoveSession(int  sessionId)
        {
            var sessionToBeRemoved = _unitOfWorking.getRepository<Session>().getById( sessionId);
            if (!isSessionAvaliableForRemove(sessionToBeRemoved))
                return false;
            _unitOfWorking.getRepository<Session>().delete(sessionToBeRemoved);
            _unitOfWorking.saveChanges();
            return true;
        }

        public IEnumerable<SessionViewModel> GetAllSessions()
        {
           var sessions= _unitOfWorking.SessionReporsitory.GetAllSessionsWithTrainerAndCategroies();
            if (sessions == null || !sessions.Any())
                return [];

            var mappedSessions = _mapper.Map<IEnumerable<Session>, IEnumerable<SessionViewModel>>(sessions);
            foreach (var session in mappedSessions)
            {
                session.AvailableSlots = session.Capacity - _unitOfWorking.SessionReporsitory.GetCountOfBookedSlote(session.Id);
            }
            return mappedSessions;
        }

        public SessionViewModel? GetSessionById(int  sessionId)
        {
            var session = _unitOfWorking.SessionReporsitory.GetSessionWithTrainerAndCategroies( sessionId);
            if (session == null)
                return null;
            var mappedSession = _mapper.Map<Session, SessionViewModel>(session);
            mappedSession.AvailableSlots = mappedSession.Capacity - _unitOfWorking.SessionReporsitory.GetCountOfBookedSlote(session.Id);
            return mappedSession;
        }
        public bool UpdateSession(int sessionId, UpdateSessionViewModel model)
        { 
            var sessionToBeUpdated = _unitOfWorking.getRepository<Session>().getById( sessionId);
            if (!isSessionAvaliableForUpdate(sessionToBeUpdated))
                return false;
            if (!isTrainerExist(model.TrainerId) || !isValidDateRange(model.StartDate,model.EndDate))
                return false;
            
           sessionToBeUpdated.updatedAt = DateTime.Now;
             _mapper.Map<Session>(model);
            _unitOfWorking.getRepository<Session>().update(sessionToBeUpdated);
            _unitOfWorking.saveChanges();
            return true;
        }

      public  UpdateSessionViewModel? GetSessionForUpdate(int sessionId)
        {
            var session = _unitOfWorking.getRepository<Session>().getById(sessionId);
            if ( session==null)
                return null;
           var sessionToupdate=_mapper.Map<Session, UpdateSessionViewModel>(session);
            return sessionToupdate;
        }
        #region helper methods
        bool isTrainerExist(int trainerId)
        {
            var trainer = _unitOfWorking.getRepository<Trainer>().getById(trainerId);
            if (trainer == null)
                return false;
            return true;
        }
        bool isCategoryrExist(int categoryId)
        {
            var category = _unitOfWorking.getRepository<Trainer>().getById(categoryId);
            if (category == null)
                return false;
            return true;
        }
        bool isValidDateRange(DateTime startDate,DateTime endDate)
        {
         return  endDate > startDate && startDate > DateTime.Now;
        }
        bool isSessionAvaliableForUpdate(Session session)
        {
            if (session == null) return false;
           if(session.StartDate <= DateTime.Now)
                return false;   
           if(session.EndDate <= DateTime.Now) 
                return false;
           var hasActiveBooking=_unitOfWorking.SessionReporsitory.GetCountOfBookedSlote(session.Id)>0;
            if (hasActiveBooking)
                return false;
            return true;
        }
        bool isSessionAvaliableForRemove(Session session)
        {
            if (session == null) return false;
            if (session.StartDate> DateTime.Now)
                return false;
            if (session.StartDate <=DateTime.Now && session.EndDate > DateTime.Now)
                return false;
            var hasActiveBooking = _unitOfWorking.SessionReporsitory.GetCountOfBookedSlote(session.Id) > 0;
            if (hasActiveBooking)
                return false;
            return true;
        }
        #endregion
    }
}
