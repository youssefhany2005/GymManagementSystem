using GymManagementDAL.Data.Contexts;
using GymManagementDAL.Entities;
using GymManagementDAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementDAL.Repositories.Classes
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext _dbcontext;

        public PlanRepository(GymDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }
        public int Add(Plan plan)
        {
            _dbcontext.Plans.Add(plan);
            return _dbcontext.SaveChanges();
        }

        public int Delete(int Id)
        {
            var plan = _dbcontext.Plans.Find(Id);
            if (plan == null) return 0;
            _dbcontext.Plans.Remove(plan);
            return _dbcontext.SaveChanges();
        }

        public IEnumerable<Plan> GetAll()=> _dbcontext.Plans.ToList();

        public Plan? GetById(int id)=> _dbcontext.Plans.Find(id);

        public int Update(Plan plan)
        {
            _dbcontext.Plans.Update(plan);
            return _dbcontext.SaveChanges();
        }
    }
}
