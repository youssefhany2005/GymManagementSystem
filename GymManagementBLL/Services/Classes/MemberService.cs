using AutoMapper;
using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.MemberViewModel;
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
    public class MemberService : IMemberService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public MemberService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public IEnumerable<MemberViewModel> GetAllMembers()
        {
            var Members = _unitOfWork.GetRepository<Member>().GetAll();
            if (Members == null || !Members.Any()) return [];

            var MemberViewModels = _mapper.Map<IEnumerable<Member>, IEnumerable<MemberViewModel>>(Members);

            return MemberViewModels;
        }

        public bool CreateMember(CreateMemberViewModel createMember)
        {
            try
            {
                if (IsEmailExist(createMember.Email) || IsPhoneExist(createMember.Phone)) return false;

                var MappedMember = _mapper.Map<CreateMemberViewModel, Member>(createMember);

                _unitOfWork.GetRepository<Member>().Add(MappedMember);
                return _unitOfWork.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }
        }

        public MemberViewModel? GetMemberDetails(int MemberId)
        {
            var member = _unitOfWork.GetRepository<Member>().GetById(MemberId);
            if (member == null) return null;

            var memberViewModel = _mapper.Map<MemberViewModel>(member);

            var ActiveMemberShip = _unitOfWork.GetRepository<Membership>().GetAll(X => X.MemberId == MemberId && X.Status == "Active").FirstOrDefault();

            if (ActiveMemberShip is not null)
            {
                memberViewModel.MembershipStartDate = ActiveMemberShip.CreatedAt.ToShortDateString();
                memberViewModel.MembershipEndDate = ActiveMemberShip.EndDate.ToShortDateString();
                var plan = _unitOfWork.GetRepository<Plan>().GetById(ActiveMemberShip.PlanId);
                memberViewModel.PlanName = plan?.Name;
            }
            return memberViewModel;
        }

        public HealthRecordViewModel? GetMemberHealthRecordDetails(int MemberId)
        {
            var memberHealthRecord = _unitOfWork.GetRepository<HealthRecord>().GetById(MemberId);

            if (memberHealthRecord == null) return null;

            return _mapper.Map<HealthRecordViewModel>(memberHealthRecord);
        }

        public MemberToUpdateViewModel? GetMemberToUpdate(int MemberId)
        {
            var member = _unitOfWork.GetRepository<Member>().GetById(MemberId);
            if (member == null) return null;

            return _mapper.Map<MemberToUpdateViewModel>(member);
        }

        public bool UpdateMemberDetails(int Id, MemberToUpdateViewModel memberToUpdate)
        {
            try
            {
                var emailExist = _unitOfWork.GetRepository<Member>().GetAll(X => X.Email == memberToUpdate.Email && X.Id != Id).Any();

                var phoneExist = _unitOfWork.GetRepository<Member>().GetAll(X => X.Phone == memberToUpdate.Phone && X.Id != Id).Any();

                if (emailExist || phoneExist) return false;

                var MemberRepo = _unitOfWork.GetRepository<Member>();
                var member = MemberRepo.GetById(Id);
                if (member == null) return false;


                _mapper.Map(memberToUpdate, member);

                MemberRepo.Update(member);
                return _unitOfWork.SaveChanges() > 0;

            }
            catch
            {
                return false;
            }

        }

        public bool RemoveMember(int MemberId)
        {
            try
            {
                var member = _unitOfWork.GetRepository<Member>().GetById(MemberId);
                if (member == null) return false;

                var SessionsIds = _unitOfWork.GetRepository<MemberSession>().GetAll(X => X.MemberId == MemberId).Select(X => X.SessionId);

                var ActiveMemberSession = _unitOfWork.GetRepository<Session>().GetAll(X => SessionsIds.Contains(X.Id) && X.StartDate > DateTime.Now).Any();



                if (ActiveMemberSession) return false;



                var memberShipRepo = _unitOfWork.GetRepository<Membership>();
                var memberShips = memberShipRepo.GetAll(X => X.MemberId == MemberId);

                if (memberShips.Any())
                {
                    foreach (var memberShip in memberShips)
                    {
                        memberShipRepo.Delete(memberShip);
                    }
                }

                _unitOfWork.GetRepository<Member>().Delete(member);
                return _unitOfWork.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }
        }

        #region Helper Methods
        private bool IsEmailExist(string email)
        {
            return _unitOfWork.GetRepository<Member>().GetAll(X => X.Email == email).Any();
        }

        private bool IsPhoneExist(string phone)
        {
            return _unitOfWork.GetRepository<Member>().GetAll(X => X.Phone == phone).Any();
        }
        #endregion
    }
}