using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.MemberViewModel;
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

        public MemberService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public bool CreateMember(CreateMemberViewModel CreateMember)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<MemberViewModel> GetAllMembers()
        {
            throw new NotImplementedException();
        }

        public MemberViewModel? GetMemberDetails(int MemberId)
        {
            throw new NotImplementedException();
        }

        public HealthRecordViewModel? GetMemberHealthRecordDetails(int MemberId)
        {
            throw new NotImplementedException();
        }

        public MemberToUpdateViewModel? GetMemberToUpdate(int MemberId)
        {
            throw new NotImplementedException();
        }

        public bool RemoveMember(int MemberId)
        {
            throw new NotImplementedException();
        }

        public bool UpdateMemberDetails(int MemberId, MemberToUpdateViewModel MemberToUpdate)
        {
            throw new NotImplementedException();
        }
    }
}
