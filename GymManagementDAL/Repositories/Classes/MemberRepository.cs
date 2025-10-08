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
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _dbcontext;

        //private readonly GymDbContext _dbcontext = new GymDbContext();

        public MemberRepository(GymDbContext dbcontext)
        {
           _dbcontext = dbcontext;
        }
        public int Add(Member member)
        {
            _dbcontext.Members.Add(member);
            return _dbcontext.SaveChanges();
        }

        public int Delete(int Id)
        {
            var Member = _dbcontext.Members.Find(Id);
            if(Member== null) return 0;

            _dbcontext.Remove(Member);
            return _dbcontext.SaveChanges();
        }

        public IEnumerable<Member> GetAll() => _dbcontext.Members.ToList();
        
        public Member? GetById(int Id) => _dbcontext.Members.Find(Id);
        public int Update(Member member)
        {
            _dbcontext.Members.Update(member);
            return _dbcontext.SaveChanges();
        }
   
    }
}
