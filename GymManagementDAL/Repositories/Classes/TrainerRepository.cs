using GymManagementDAL.Data.Contexts;
using GymManagementDAL.Entities;
using GymManagementDAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementDAL.Repositories.Classes
{
    public class TrainerRepository : ITrainerRepository
    {
        private readonly GymDbContext _dbcontext;

        public TrainerRepository(GymDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }
        public int Add(Trainer trainer)
        {
            _dbcontext.Trainers.Add(trainer);
            return _dbcontext.SaveChanges();
        }

        public int Delete(int Id)
        {
            var Trainer = _dbcontext.Trainers.Find(Id);
            if (Trainer == null) return 0;

            _dbcontext.Remove(Trainer);
            return _dbcontext.SaveChanges();
        }

        public IEnumerable<Trainer> GetAll()=> _dbcontext.Trainers.ToList();

        public Trainer? GetById(int id)=> _dbcontext.Trainers.Find(id);

        public int Update(Trainer trainer)
        {
            _dbcontext.Trainers.Update(trainer);
            return _dbcontext.SaveChanges();
        }
    }
}
