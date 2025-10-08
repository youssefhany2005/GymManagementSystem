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
    
    public class HealthRecordRepository : IHealthRecordRepository
    {
        private readonly GymDbContext _dbcontext;

        public HealthRecordRepository(GymDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }
        public int Add(HealthRecord HR)
        {
            _dbcontext.HealthRecords.Add(HR);
            return _dbcontext.SaveChanges();
        }

        public int Delete(int Id)
        {
            var HR = _dbcontext.HealthRecords.Find(Id);
            if (HR == null) return 0;
            _dbcontext.Remove(HR);
            return _dbcontext.SaveChanges();
        }

        public IEnumerable<HealthRecord> GetAll()=> _dbcontext.HealthRecords.ToList();

        public HealthRecord? GetById(int id)=> _dbcontext.HealthRecords.Find(id);

        public int Update(HealthRecord HR)
        {
            _dbcontext.HealthRecords.Update(HR);
            return _dbcontext.SaveChanges();
        }
    }
}
