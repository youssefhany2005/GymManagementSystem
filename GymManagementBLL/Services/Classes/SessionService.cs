using AutoMapper;
using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.SessionViewModels;
using GymManagementDAL.Entities;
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

        public SessionService(IUnitOfWork unitOfWork , IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public IEnumerable<SessionViewModel> GetAllSessions()
        {
            var Sessions = _unitOfWork.SessionRepository.GetAllSessionsWithTrainersAndCategories();
            if (Sessions is null || !Sessions.Any()) return [];
            #region Manual Mapping
            //Manual Mapping


            //    return sessions.Select(X => new SessionViewModel()
            //    {
            //        Id = X.Id,
            //        Capacity = X.Capacity,
            //        Description = X.Description,
            //        EndDate = X.EndDate,
            //        StartDate = X.StartDate,
            //        TrainerName = X.SessionTrainer.Name,
            //        CategoryName = X.SessionCategory.CategoryName,
            //        AvailableSlots = X.Capacity - _unitOfWork.SessionRepository.GetCountOfBookedSlots(X.Id)
            //    }).ToList();   
            #endregion

            #region Automatic Mapping
            var MappedSessions = _mapper.Map<IEnumerable<Session>,
                IEnumerable<SessionViewModel>>(Sessions);
            return MappedSessions;

            #endregion



        }

        public SessionViewModel? GetSessionById(int id)
        {
            var session = _unitOfWork.SessionRepository.GetSessionByIdWithTrainersAndCategories(id);
            if (session is null) return null;

            var MappedSession = _mapper.Map <Session, SessionViewModel>(session);
            return MappedSession;

            //Manual Mapping
            

            //return new SessionViewModel()
            //{
            //    Capacity = session.Capacity,
            //    Description = session.Description,
            //    EndDate = session.EndDate,
            //    StartDate = session.StartDate,
            //    TrainerName = session.SessionTrainer.Name,
            //    CategoryName = session.SessionCategory.CategoryName,
            //    AvailableSlots = session.Capacity - _unitOfWork.SessionRepository.GetCountOfBookedSlots(session.Id)
            //};
        }
    }
}
