using GymManagement.Data;
using GymManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Repositories
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext _context;

        public PlanRepository(GymDbContext context)
        {
            _context = context;
        }

        public List<Plan> GetAll()
        {
            return _context.Plans.AsNoTracking().ToList();
        }

        public Plan? GetById(int id)
        {
            return _context.Plans.FirstOrDefault(p => p.Id == id);
        }

        public void Update(Plan plan)
        {
            _context.Plans.Update(plan);
        }

        public int SaveChanges()
        {
            return _context.SaveChanges();
        }
    }
}
