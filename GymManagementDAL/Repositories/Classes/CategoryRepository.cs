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
    public class CategoryRepository : ICategoryRepository
    {
        private readonly GymDbContext _dbcontext;

        public CategoryRepository(GymDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }
        public int Add(Category category)
        {
            _dbcontext.Categories.Add(category);
            return _dbcontext.SaveChanges();
        }

        public int Delete(int Id)
        {
            var category = _dbcontext.Categories.Find(Id);
            if (category == null) return 0;
            _dbcontext.Categories.Remove(category);
            return _dbcontext.SaveChanges();
        }

        public IEnumerable<Category> GetAll()=> _dbcontext.Categories.ToList();

        public Category? GetById(int id)=> _dbcontext.Categories.Find(id);

        public int Update(Category category)
        {
           _dbcontext.Categories.Update(category);
            return _dbcontext.SaveChanges();
        }
    }
}
