using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.PlanViewModels;
using GymManagementDAL.Entities;
using GymManagementDAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IUnitOfWork _unitOfWork;

        public PlanService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public IEnumerable<PlanViewModel> GetAllPlans()
        {
            var Plans = _unitOfWork.GetRepository<Plan>().GetAll();
            if (Plans == null || !Plans.Any()) return [];

            return Plans.Select(X => new PlanViewModel
            {
                Id = X.Id,
                Name = X.Name,
                Description = X.Description,
                DurationDays = X.DurationDays,
                Price = X.Price,
                IsActive = X.IsActive
            });
        }

        public PlanViewModel? GetPlanDetails(int PlanId)
        {
            var Plan = _unitOfWork.GetRepository<Plan>().GetById(PlanId);
            if (Plan == null) return null;

            return new PlanViewModel
            {
                Id = Plan.Id,
                Name = Plan.Name,
                Description = Plan.Description,
                DurationDays = Plan.DurationDays,
                Price = Plan.Price,
                IsActive = Plan.IsActive
            };
        }

        public UpdatePlanViewModel? GetPlanToUpdate(int PlanId)
        {
            var Plan = _unitOfWork.GetRepository<Plan>().GetById(PlanId);
            if (Plan == null || Plan.IsActive == false || HasActiveMembership(PlanId)) return null;

            return new UpdatePlanViewModel
            {
                PlanName = Plan.Name,
                Description = Plan.Description,
                DurationDays = Plan.DurationDays,
                Price = Plan.Price
            };

        }

        public bool ToggleStatus(int PlanId)
        {
            var PlanRepo = _unitOfWork.GetRepository<Plan>();
            var Plan = PlanRepo.GetById(PlanId);
            if (Plan is null || HasActiveMembership(PlanId)) return false;

            Plan.IsActive = Plan.IsActive == true ? false : true;

            try
            {
                PlanRepo.Update(Plan);
                return _unitOfWork.SaveChanges() > 0;
            }
            catch { return false;
            }
        }

        public bool UpdatePlan(int PlanId, UpdatePlanViewModel PlanToUpdate)
        {
            try
            {
                var PlanRepo = _unitOfWork.GetRepository<Plan>();
                var Plan = PlanRepo.GetById(PlanId);
                if (Plan == null || HasActiveMembership(PlanId)) return false;

                (Plan.Name, Plan.Description, Plan.DurationDays, Plan.Price, Plan.UpdatedAt) =
                    (PlanToUpdate.PlanName, PlanToUpdate.Description, PlanToUpdate.DurationDays, PlanToUpdate.Price, DateTime.Now);

                PlanRepo.Update(Plan);
                return _unitOfWork.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }
        }

        #region Helper Methods
        private bool HasActiveMembership(int planId)
        {
            return _unitOfWork.GetRepository<Membership>()
                .GetAll(X => X.PlanId == planId && X.Status=="Active").Any();
        }
        #endregion
    }
}
