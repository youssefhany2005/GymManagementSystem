using AutoMapper;
using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.SessionViewModels;
using GymManagementDAL.Entities;
using GymManagementDAL.Repositories.Classes;
using GymManagementDAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public SessionService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public ISessionRepository SessionRepository { get; }

        public IEnumerable<SessionViewModel> GetAllSessions()
        {
            var Sessions = _unitOfWork.SessionRepository.GetAllSessionsWithTrainersAndCategories();

            if (Sessions == null || !Sessions.Any()) return [];

            var mappedSession = _mapper.Map<IEnumerable<Session>, IEnumerable<SessionViewModel>>(Sessions);
            return mappedSession;
        }

        public SessionViewModel GetSessionById(int id)
        {
            var Sessions = _unitOfWork.SessionRepository.GetSessionByIdWithTrainersAndCategories(id);
            if (Sessions == null) return null;

            #region Manual Mapping
            // Manual Mapping
            //return new SessionViewModel
            //{
            //    Capacity = Session.Capacity,
            //    Description = Session.Description,
            //    EndDate = Session.EndDate,
            //    StartDate = Session.StartDate,
            //    TrainerName = Session.SessionTrainer.Name,
            //    CategoryName = Session.SessionCategory.CategoryName,
            //    AvailableSlots = Session.Capacity - _unitOfWorks.SessionRepository.GetCountOfBookedSlots(Session.Id)
            //};
            #endregion

            #region Automatic Mapping
            var mappedSession = _mapper.Map<Session, SessionViewModel>(Sessions);
            return mappedSession;
            #endregion
        }

        public bool CreateSession(CreateSessionViewModel createSession)
        {
            try
            {
                if (!IsTrainerExists(createSession.TrainerId)) return false;
                if (!IsCategoryExists(createSession.CategoryId)) return false;
                if (!IsValidDateRange(createSession.StartDate, createSession.EndDate)) return false;

                var mappedSessions = _mapper.Map<CreateSessionViewModel, Session>(createSession);

                _unitOfWork.SessionRepository.Add(mappedSessions);

                return _unitOfWork.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }
        }

        public UpdateSessionViewModel GetSessionToUpdate(int id)
        {
            var Sessions = _unitOfWork.SessionRepository.GetById(id);
            if (!IsSessionAvailableForUpdate(Sessions!)) return null;
            return _mapper.Map<UpdateSessionViewModel>(Sessions!);
        }

        public bool UpdateSession(int id, UpdateSessionViewModel updateSession)
        {
            try
            {
                var Sessions = _unitOfWork.SessionRepository.GetById(id);
                if (IsSessionAvailableForUpdate(Sessions!)) return false;
                if (!IsTrainerExists(updateSession.TrainerId)) return false;
                if (!IsValidDateRange(updateSession.StartDate, updateSession.EndDate)) return false;

                _mapper.Map(updateSession, Sessions);
                Sessions!.UpdatedAt = DateTime.Now;
                return _unitOfWork.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }
        }

        public bool DeleteSession(int id)
        {
            try
            {
                var Sessions = _unitOfWork.SessionRepository.GetById(id);
                if (!IsSessionAvailableForDeleting(Sessions!)) return false;

                _unitOfWork.SessionRepository.Delete(Sessions!);
                return _unitOfWork.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }
        }

        #region Helpers
        private bool IsTrainerExists(int TrainerId)
        {
            return _unitOfWork.GetRepository<Trainer>().GetById(TrainerId) is not null;

        }
        private bool IsCategoryExists(int CategoryId)
        {
            return _unitOfWork.GetRepository<Category>().GetById(CategoryId) is not null;

        }
        private bool IsValidDateRange(DateTime StartDate, DateTime EndDate)
        {
            return StartDate < EndDate && StartDate > DateTime.Now;
        }
        private bool IsSessionAvailableForUpdate(Session session)
        {
            if (session == null) return false;
            if (session.EndDate < DateTime.Now) return false;
            if (session.StartDate <= DateTime.Now) return false;
            var HasActiveBookings = _unitOfWork.SessionRepository.GetCountOfBookedSlots(session.Id) > 0;
            if (HasActiveBookings) return false;
            return true;
        }
        private bool IsSessionAvailableForDeleting(Session session)
        {
            if (session == null) return false;
            if (session.StartDate > DateTime.Now) return false;
            if (session.StartDate <= DateTime.Now && session.EndDate > DateTime.Now) return false;
            var HasActiveBookings = _unitOfWork.SessionRepository.GetCountOfBookedSlots(session.Id) > 0;
            if (HasActiveBookings) return false;
            return true;
        }
        #endregion
    }
}

