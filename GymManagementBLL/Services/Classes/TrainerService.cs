using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.MemberViewModel;
using GymManagementBLL.ViewModels.TrainerViewModels;
using GymManagementDAL.Entities;
using GymManagementDAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly IUnitOfWork _unitOfWork;

        public TrainerService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public bool CreateTrainer(CreateTrainerViewModel CreateTrainer)
        {
            try
            {
                if (IsEmailExist(CreateTrainer.Email) || IsPhoneExist(CreateTrainer.Phone)) return false;

                var trainer = new Trainer()
                {
                    Name = CreateTrainer.Name,
                    Email = CreateTrainer.Email,
                    Phone = CreateTrainer.Phone,
                    Gender = CreateTrainer.Gender,
                    DateOfBirth = CreateTrainer.DateOfBirth,
                    Address = new Address()
                    {
                        BuildingNumber = CreateTrainer.BuildingNumber,
                        Street = CreateTrainer.Street,
                        City = CreateTrainer.City
                    },
                    

                };
                _unitOfWork.GetRepository<Trainer>().Add(trainer);
                return _unitOfWork.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }
        }

        public IEnumerable<TrainerViewModel> GetAllTrainers()
        {
            var Trainers = _unitOfWork.GetRepository<Trainer>().GetAll();
            if (Trainers == null || !Trainers.Any()) return [];

           
            var TrainerViewModels = Trainers.Select(X => new TrainerViewModel()
            {
               
                Name = X.Name,
                Email = X.Email,
                Phone = X.Phone,
                Specialities = X.Specialities.ToString() 
            });
            
            return TrainerViewModels;
        }

        public UpdateTrainerViewModel? GetTrainerToUpdate(int TrainerId)
        {
            var trainer = _unitOfWork.GetRepository<Trainer>().GetById(TrainerId);
            if (trainer == null) return null;

            return new UpdateTrainerViewModel()
            {
                Email = trainer.Email,
                BuildingNumber = trainer.Address.BuildingNumber,
                Street = trainer.Address.Street,
                City = trainer.Address.City,
                Phone = trainer.Phone,
                Specialization = trainer.Specialities
            };
        }

        public TrainerViewModel? GetTrainerDetails(int TrainerId)
        {
            var trainer = _unitOfWork.GetRepository<Trainer>().GetById(TrainerId);
            if (trainer == null) return null;

            var viewModel = new TrainerViewModel()
            {
                Name = trainer.Name,
                Email = trainer.Email,
                Phone = trainer.Phone,
                Specialities = trainer.Specialities.ToString()
            };
            return viewModel;
        }

        public bool UpdateTrainerDetails(int TrainerId, UpdateTrainerViewModel TrainerToUpdate)
        {
            try
            {
                if (IsEmailExist(TrainerToUpdate.Email) || IsPhoneExist(TrainerToUpdate.Phone)) return false;

                var TrainerRepo = _unitOfWork.GetRepository<Trainer>();
                var trainer = TrainerRepo.GetById(TrainerId);
                if (trainer == null) return false;

                trainer.Email = TrainerToUpdate.Email;
                trainer.Phone = TrainerToUpdate.Phone;
                trainer.Address.BuildingNumber = TrainerToUpdate.BuildingNumber;
                trainer.Address.Street = TrainerToUpdate.Street;
                trainer.Address.City = TrainerToUpdate.City;
                trainer.UpdatedAt = DateTime.Now;

                TrainerRepo.Update(trainer);
                return _unitOfWork.SaveChanges() > 0;

            }
            catch
            {
                return false;
            }
        }

        public bool RemoveTrainer(int TrainerId)
        {
            throw new NotImplementedException();
        }

        

        #region Helper Methods
        private bool IsEmailExist(string email)
        {
            return _unitOfWork.GetRepository<Trainer>().GetAll(X => X.Email == email).Any();
        }

        private bool IsPhoneExist(string phone)
        {
            return _unitOfWork.GetRepository<Trainer>().GetAll(X => X.Phone == phone).Any();
        }


        #endregion
    }
}
