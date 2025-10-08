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
    public class SessionRepository : ISessionRepository
    {
        private readonly GymDbContext _dbcontext;

        public SessionRepository(GymDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }
        public int Add(Session session)
        {
            _dbcontext.Sessions.Add(session);
            return _dbcontext.SaveChanges();
        }

        public int Delete(int Id)
        {
            var session = _dbcontext.Sessions.Find(Id);
            if (session == null) return 0;

            _dbcontext.Remove(session);
            return _dbcontext.SaveChanges();
        }

        public IEnumerable<Session> GetAll()=> _dbcontext.Sessions.ToList();

        public Session? GetById(int id)=> _dbcontext.Sessions.Find(id);

        public int Update(Session session)
        {
            _dbcontext.Sessions.Update(session);
            return _dbcontext.SaveChanges();
        }
    }
}
